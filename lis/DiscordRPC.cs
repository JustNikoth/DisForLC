using DiscordRPC.LogTools;
using DiscordRPC.PayLoad;
using Lachee.IO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace DiscordRPC
{
    public class ConThings
    {
        private PipeHandler handedPipe;
        public ILogger Logger;
        private int processID;
        
        public bool Initialize()
        {
            return handedPipe.Initialize();
        }

        public ConThings(string nativeDllPath, ILogger logger = null)
        {
            if (logger == null) Logger = new NullLogger();
            else Logger = logger;
            //Logger = new FileLogger("B:\\loggiest.txt", 0);
            //Logger = new ConsoleLogger(0);
            //Logger = new NullLogger();
            processID = Process.GetCurrentProcess().Id;
            handedPipe = new PipeHandler() { logger = Logger, nativeDllPath = nativeDllPath };
        }
        ~ConThings(){ handedPipe.Dispose(); }
        public void Dispose()
        {
            handedPipe.Dispose();
        }
        
        public void SetPrefence(PayLoad.Activity prefence) 
        {
            if (prefence == null) prefence = new PayLoad.Activity() { state = "nullobj" };
            Logger.Info("adding command");
            if(handedPipe.isDisposed)
            {
                Logger.Error("too late, be-be-be");
                return;
            }
            PayLoad.PayLoad ver = new PayLoad.PayLoad(processID) { activity = prefence };
            handedPipe.ProcessCommand(ver);
        }
    }

    public class PipeHandler : IDisposable
    {
        public ILogger logger;
        #region Flags
        public bool isClosed = true, isDisposed = false;
        public bool IsConnected
        {
            get
            {
                if (isClosed) return false;
                lock (l_stream)
                {
                    return stream != null && stream.IsConnected;
                }
            }
        }
        #endregion

        #region Pipe's elements
        public string nativeDllPath;
        private NamedPipeClientStream stream;
        private byte[] _buffer = new byte[16384];
        private object l_stream = new object();
        #endregion

        #region Connection
        private static IEnumerable<string> GetWin(int itr) { yield return $"discord-ipc-{itr}"; }
        private bool Connect(int startPipe = 0)
        {
            foreach (string pipename in Enumerable.Range(startPipe, 10).SelectMany(GetWin))
            {
                if (AttemptConnect(pipename))
                {
                    return true;
                }
            }
            return false;
        }
        private bool AttemptConnect(string pipename)
        {
            try
            {
                lock (l_stream)
                {
                    stream = new NamedPipeClientStream(".", pipename, nativeDllPath);
                    logger.Trace("trying pipe {0}", pipename);
                    stream.Connect();
                    do
                    {
                        Thread.Sleep(10);
                    } while (!stream.IsConnected);
                    isClosed = false;
                }
                logger.Info("connected to {0}", pipename);
            }
            catch (FileNotFoundException fe)
            {
                throw fe;
            }
            catch (Exception e)
            {
                logger.Warning(e.Message);
                Close();
            }
            return !isClosed;
        }

        public bool Initialize()
        {
            try
            {
                if (Connect())
                {
                    logger.Trace("sanding handshake");
                    if (!WriteFrame(new PipeFrame(Opcode.Handshake, (new Handshake("1415850308315250698")).Serialize())))
                    {
                        logger.Error("failed handshake");
                        Dispose();
                        return false;
                    }
                    return true;
                }
                else
                {
                    logger.Error("unable connect to any of pipe :(");
                    return false;
                }
            }
            catch (FileNotFoundException)
            {
                string[] s = nativeDllPath.Split('\\');
                logger.Error($"cant find Native file on path \"{s[s.Length - 2]}\\{s.Last()}\"");
                return false;
            }
        }
        #endregion

        #region read methods
        private bool ReadInstantReply(ref Response rep, bool garanteedReply)
        {
            do
            {
                if (garanteedReply) Thread.Sleep(200);
                int byteReaded = 0;
                byteReaded = stream.Read(_buffer, 0, _buffer.Length);
                if (byteReaded > 0)
                {
                    logger.Trace("read {0} bytes, yappi!", byteReaded);
                    using (MemoryStream ms = new MemoryStream(_buffer, 0, byteReaded))
                    {
                        try
                        {
                            PipeFrame item = default(PipeFrame);
                            if (item.ReadStream(ms))
                            {
                                rep = new Response(item.Massage, item.Opcode);
                                logger.Info("mess from dis contained :D");
                                return true;
                            }
                            else
                            {
                                logger.Error("receiving unvalid massage");
                                Close();
                                return false;
                            }
                        }
                        catch (Exception e)
                        {
                            logger.Error("error during read frame: {0}", e.Message);
                            return false;
                        }
                    }
                }
                logger.Trace("reading delay");
            } while (garanteedReply);
            return false;
        }
        private void ProcessReply()
        {
            if (isDisposed) throw new ObjectDisposedException("pipehandler");
            try 
            {
                Response rep = null;
                if (ReadInstantReply(ref rep, true))
                {
                    logger.Info("reading reply with opcode {0}", rep.opcode);
                    logger.Trace("mes from dis: {0}", rep.GetRawMess);
                    switch (rep.opcode)
                    {
                        case Opcode.Frame:
                            if (rep.GetRawMess == "")
                            {
                                logger.Error("no data from dis, hmm");
                                break;
                            }
                            //ProcessResponse
                            break;
                        case Opcode.Close:
                            logger.Warning("closed by dis for some reason");
                            //process
                            throw new DisDisposed();
                        case Opcode.Ping:
                            logger.Trace("PING");
                            WriteFrame(new PipeFrame(Opcode.Pong, rep.GetRawMess));
                            break;
                        case Opcode.Pong:
                            logger.Trace("PONG?");
                            break;
                        default:
                            logger.Error("yo, what a opcode {0}", rep.opcode);
                            throw new Exception("unhandled opcode from dis");
                    }
                }
            }
            catch (DisDisposed)
            {
                logger.Warning("forced to close by discord");
                Dispose();
            }
            catch (Exception e)
            {
                logger.Error("something bad happend during reading: {0}", e.Message);
                logger.Error("some info: {0} ; {1}", e.GetType().FullName, e.StackTrace);
                Dispose();
            }
        }
        #endregion

        #region write methods
        public void ProcessCommand(PayLoad.PayLoad command)
        {
            string message = command.Serialize();
            logger.Trace("sending this shit: {0}", message);
            PipeFrame frame = new PipeFrame(Opcode.Frame, message);
            try
            {
                if(WriteFrame(frame))
                PayLoad.PayLoad.NonceUpper();
            }
            catch (Exception e)
            {
                logger.Warning("something bad happend during snding payload: {0}", e.Message);
            }
            
        }
        private bool WriteFrame(PipeFrame frame)
        {
            if (isDisposed) throw new ObjectDisposedException("pipehandler");
            if (!IsConnected)
            {
                logger.Error("Failed to write frame because the stream is closed");
                return false;
            }
            try
            {
                frame.WriteStream(stream);
                logger.Trace("sended succ");
                ProcessReply();
                return true;
            }
            catch (IOException io)
            {
                logger.Error("Failed to write frame because of a IO Exception: {0}", io.Message);
            }
            catch (ObjectDisposedException)
            {
                logger.Warning("Failed to write frame as the stream was already disposed");
            }
            catch (InvalidOperationException)
            {
                logger.Warning("Failed to write frame because of a invalid operation");
            }catch(Exception e)
            {
                logger.Warning("discord is not started or something: ");
                logger.Warning(e.Message);
            }

            return false;
        }
        #endregion

        #region Closing
        public void Close()
        {
            if (isClosed)
            {
                logger.Warning("tried to close already closed pipe");
                return;
            }
            try
            {
                object bj = l_stream;
                lock (bj)
                {
                    if(stream != null)
                    try
                    {
                        //stream.Flush();
                        stream.Dispose();
                    }
                    catch (Exception e)
                    {
                        logger.Warning("something goes wrong during closing pipe: {0}", e.Message);
                    }
                    stream = null;
                    isClosed = true;
                }
            }finally{
                isClosed = true;
            }
        }
        public void Dispose()
        {
            Close();
            isDisposed = true;
            NamedPipeClientStream.Unload();
            logger.Info("pipe handler disposed");
        }
        private class DisDisposed : Exception
        {
            public DisDisposed() { }
            public DisDisposed(string s) : base(s) { }
        }
        #endregion
    }


}


