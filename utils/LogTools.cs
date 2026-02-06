using System;
using UnityEngine;

namespace DisForLС.LogTools
{
    public enum LogLevel
    {
        Trace, Info, Warns, Error
    }
    public interface ILogger
    {
        LogLevel Level { get; set; }
        void Trace(string message, params object[] args);
        void Info(string message, params object[] args);
        void Warning(string message, params object[] args);
        void Error(string message, params object[] args);
    }
    public class FileLogger : ILogger
    {
        public LogLevel Level { get; set; }

        public string File { get; set; }

        private object filelock;
        public FileLogger(string path) : this(path, LogLevel.Trace) { }

        public FileLogger(string path, LogLevel level)
        {
            Level = level;
            File = path;
            filelock = new object();
        }

        public void Trace(string message, params object[] args)
        {
            if (Level > LogLevel.Trace) return;
            lock (filelock) System.IO.File.AppendAllText(File, "\r\nTRCE: " + (args.Length > 0 ? string.Format(message, args) : message));
        }

        public void Info(string message, params object[] args)
        {
            if (Level > LogLevel.Info) return;
            lock (filelock) System.IO.File.AppendAllText(File, "\r\nINFO: " + (args.Length > 0 ? string.Format(message, args) : message));
        }

        public void Warning(string message, params object[] args)
        {
            if (Level > LogLevel.Warns) return;
            lock (filelock)
                System.IO.File.AppendAllText(File, "\r\nWARN: " + (args.Length > 0 ? string.Format(message, args) : message));
        }

        public void Error(string message, params object[] args)
        {
            if (Level > LogLevel.Error) return;
            lock (filelock)
                System.IO.File.AppendAllText(File, "\r\nERR : " + (args.Length > 0 ? string.Format(message, args) : message));
        }

        public static void ErrorBeforeInit(string path, string message)
        {
            object benjamin = new object();
            lock (benjamin)
                System.IO.File.AppendAllText(path + "Error.txt", "\r\nError: " + message);
            UnityEngine.Debug.Log("[DisForLC] Error: " + message);
        }
    }
    public class DefaultLogger : ILogger
    {
        public DefaultLogger() { }
        public DefaultLogger(LogLevel level) => Level = level;
        public LogLevel Level { get; set; }
        public void Trace(string message, params object[] args)
        {
            if (Level > LogLevel.Trace) return;
            UnityEngine.Debug.Log("[DisForLC] Trace: " + message);
        }
        public void Info(string message, params object[] args)
        {
            if (Level > LogLevel.Info) return;
            UnityEngine.Debug.Log("[DisForLC] Info: " + message);
        }
        public void Warning(string message, params object[] args)
        {
            if (Level > LogLevel.Warns) return;
            UnityEngine.Debug.Log("[DisForLC] Warn: " + message);
        }
        public void Error(string message, params object[] args) => 
            UnityEngine.Debug.Log("[DisForLC] Error: " + message);
    }

    [Obsolete]
    public class ConsoleLogger : ILogger
    {
        public LogLevel Level { get; set; }

        public ConsoleLogger()
        {
            this.Level = LogLevel.Info;
        }

        public ConsoleLogger(LogLevel level)
            : this()
        {
            Level = level;
        }

        public void Trace(string message, params object[] args)
        {
            if (Level > LogLevel.Trace) return;

            string prefixedMessage = "TRACE: " + message;

            if (args.Length > 0)
            {
                Console.WriteLine(prefixedMessage, args);
            }
            else
            {
                Console.WriteLine(prefixedMessage);
            }
        }

        public void Info(string message, params object[] args)
        {
            if (Level > LogLevel.Info) return;

            string prefixedMessage = "INFO: " + message;

            if (args.Length > 0)
            {
                Console.WriteLine(prefixedMessage, args);
            }
            else
            {
                Console.WriteLine(prefixedMessage);
            }
        }

        public void Warning(string message, params object[] args)
        {
            if (Level > LogLevel.Warns) return;

            string prefixedMessage = "WARN: " + message;

            //Console.ForegroundColor = ConsoleColor.Yellow;

            if (args.Length > 0)
            {
                Console.WriteLine(prefixedMessage, args);
            }
            else
            {
                Console.WriteLine(prefixedMessage);
            }
            //Console.ForegroundColor = ConsoleColor.Gray;
        }

        public void Error(string message, params object[] args)
        {
            if (Level > LogLevel.Error) return;

            string prefixedMessage = "ERR : " + message;

            //Console.ForegroundColor = ConsoleColor.Red;

            if (args.Length > 0)
            {
                Console.WriteLine(prefixedMessage, args);
            }
            else
            {
                Console.WriteLine(prefixedMessage);
            }
            //Console.ForegroundColor = ConsoleColor.Gray;
        }

    }
    public class NullLogger : ILogger
    {
        public LogLevel Level { get; set; }
        public void Trace(string message, params object[] args) { }
        public void Info(string message, params object[] args) { }
        public void Warning(string message, params object[] args) { }
        public void Error(string message, params object[] args) { }
    }
}
