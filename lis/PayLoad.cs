using System;
using System.IO;
using System.Text;

namespace DiscordRPC.PayLoad
{
    //command
    public class PayLoad
    {
        public int PID { get; private set; }
        public static ulong nonce = 0;
        public Activity activity;
        public PayLoad(int pID)
        {
            PID = pID;
        }
        public static void NonceUpper() => nonce++;
        public string Serialize()
        {
            StringBuilder result = new StringBuilder("{");
            result.Append(Form("args", '{', false, true));
            result.Append(Form("pid", PID, false));
            if (activity != null) result.Append(Form("activity", activity.Serialize(), att: true));
            result.Append('}');
            result.Append(Form("cmd", "SET_ACTIVITY"));
            result.Append(Form("nonce", $"{nonce}"));
            result.Append('}');
            return result.ToString();
        }
        string Form(string name, object value, bool punct = true, bool att = false)
        {
            if (att) return string.Format("{3}{0}{1}{0}:{2}", '"', name, value, punct ? "," : "");
            if (value is string) return string.Format("{3}{0}{1}{0}:{0}{2}{0}", '"', name, value, punct ? "," : "");
            if (value is int) return string.Format("{3}{0}{1}{0}:{2}", '"', name, value, punct ? "," : "");
            else throw new Exception("wrong value for forming method");
        }

    }

    //to do
    public class Response
    {
        private string data = "";
        public Opcode opcode;
        public string GetRawMess { get { return data; } }
        public Response(string data, Opcode op) { this.data = data; opcode = op; }
        public void DeSerialise()
        {

        }
    }
   
    public class Handshake
    {
        //public int version = 1;
        public string clientID { get; set; }
        public Handshake(string clientID)
        {
            this.clientID = clientID;
        }
        public string Serialize()
        {
            return string.Format("{2}{0}v{0}:1,{0}client_id{0}:{0}{1}{0}{3}", '"', clientID, '{', '}');
        }
    }

    #region RPC Activity stuff
    public class Activity 
    {
        //public string? stateURL, detailsURL

        public string state, details, name;
        public Assets assets;
        public ActivityType type;
        public StatusDisplayType statusDisplay;
        public TimeSteps timeSteps;
        public Button[] buttons;

        //not sure if i gonna use it
        public Agents agents = null;

        public Activity()
        {
            name = "Lobotomy Corporation";
            assets = new Assets();
            state = null;
            details = null;
            type = 0;
            statusDisplay = 0;
            timeSteps = new TimeSteps();
            buttons = new Button[0];
        }
        public Activity Clone()
        {
            return new Activity()
            {
                name = name,
                state = state,
                details = details,
                type = type,
                statusDisplay = statusDisplay,
                timeSteps = timeSteps,
                assets = Assets.Clone(assets),
                buttons = (Button[])buttons.Clone()
            };
        }
        public bool Equals(Activity o)
        {
            if(state != o.state) return false;
            if (details != o.details) return false;
            if (!assets.Equals(o.assets)) return false;
            if (name != o.name) return false;
            if (!Button.Equals(buttons, o.buttons)) return false;
            if (statusDisplay != o.statusDisplay) return false;
            if (type != o.type) return false;
            return true;
        }
        public string Serialize()
        {
            StringBuilder result = new StringBuilder("{");
            bool flag = false;
            if (assets != null) { result.Append(Form("assets", assets.Serialize(), flag, att: true)); flag = true; }
            if (state != null) { result.Append(Form("state", state, flag)); flag = true; }
            if (name != null) { result.Append(Form("name", name, flag)); flag = true; }
            if (details != null) { result.Append(Form("details", details, flag)); flag = true; }
            if (timeSteps != null) { result.Append(Form("timestamps", timeSteps.Serialize(), flag, true)); flag = true; }
            
            if (buttons.Length != 0)
            {
                bool inFlag = false;
                result.Append(Form("buttons", "[", flag, true));
                foreach (Button b in buttons)
                {
                    result.Append(string.Format("{1}{0}", b.Serialize(), inFlag ? "," : ""));
                    inFlag = true;
                }
                result.Append(']');
                flag = true;
            }
            if (agents != null) { result.Append(agents.Serialize(flag)); flag = true; }

            result.Append(Form("type", (int)type, flag)); 
            flag = true;
            result.Append(Form("status_display_type", (int)statusDisplay, flag));

            result.Append("}");
            return result.ToString();
        }
        string Form(string name, object value, bool punct = true, bool att = false)
        {
            if (att) return string.Format("{3}{0}{1}{0}:{2}", '"', name, value, punct ? "," : "");
            if (value is string) return string.Format("{3}{0}{1}{0}:{0}{2}{0}", '"', name, value, punct ? "," : "");
            if (value is int) return string.Format("{3}{0}{1}{0}:{2}", '"', name, value, punct ? "," : "");
            else throw new ArgumentException("wrong value for forming method");
        }
    }

    public class Assets 
    {
        //public string? LargeImageURL, SmallImageURL;
        public string LargeImage, LargeImageText, SmallImage, SmallImageText;

        public Assets()
        {
            LargeImage = null;
            LargeImageText = null;
            SmallImage = null;
            SmallImageText = null;
        }

        public static Assets Clone(Assets ass)
        {
            if (ass == null) return new Assets();
            return (Assets)ass.MemberwiseClone();
        }

        public bool Equals(Assets o)
        {
            if (LargeImage != o.LargeImage) return false;
            if (SmallImage != o.SmallImage) return false;
            if (LargeImageText != o.LargeImageText) return false;
            if (SmallImageText != o.SmallImageText) return false;
            return true;
        }
        public string Serialize()
        {
            StringBuilder result = new StringBuilder("{");
            bool flag = false;
            if (LargeImage != null) { result.Append(Form("large_image", LargeImage, flag)); flag = true; }
            if (LargeImageText != null) { result.Append(Form("large_text", LargeImageText, flag)); flag = true; }
            if (SmallImage != null) { result.Append(Form("small_image", SmallImage, flag)); flag = true; }
            if (SmallImageText != null) { result.Append(Form("small_text", SmallImageText, flag));}
            result.Append("}");
            return result.ToString();
        }
        string Form(string name, object value, bool punct = true)
        {
            return string.Format("{3}{0}{1}{0}:{0}{2}{0}", '"', name, value, punct ? "," : "");
        }
    }

    public class Button 
    {
        public string label, url;

        public Button()
        {
            label = null;
            url = "https://";
        }
        public Button Clone()
        {
            return (Button)MemberwiseClone();
        }
        public static bool Equals(Button[] bt, Button[] o)
        {
            if (bt.Length == 0 && o.Length == 0) return true;
            if (bt.Length != o.Length) return false;
            for (int i = 0; i < bt.Length; i++)
                if (!bt[i].Equals(o[i])) return false;
            return true;
        }
        public bool Equals(Button o)
        {
            if (label != o.label) return false;
            if (url != o.url) return false;
            return true;
        }
        public string Serialize()
        {
            StringBuilder result = new StringBuilder("{");
            bool flag = false;
            if (label != null) { result.Append(Form("label", label, flag)); flag = true; }
            if (url != null) { result.Append(Form("url", url, flag)); }
            result.Append("}");
            return result.ToString();
        }
        string Form(string name, object value, bool punct = true)
        {
            return string.Format("{3}{0}{1}{0}:{0}{2}{0}", '"', name, value, punct ? "," : "");
        }
    }
    public class TimeSteps
    {
        private static DateTime cut = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private DateTime _startValue;
        public ulong Start
        {
            get
            {
                return (ulong)(_startValue-cut).TotalMilliseconds;
            }
            set
            {
                _startValue = DateTime.UtcNow;
            }
        }

        public TimeSteps(int secs = 0)
        {
            Start = (ulong)secs;
        }

        public string Serialize()
        {
            return string.Format("{0}\"start\":{1}{2}", '{', Start,'}');
        }

    }
    public class Agents
    {
        public int currect = 1, max = 1;
        public string Serialize(bool punct)
        {
            return string.Format("{5}{2}party{2}:{0}{2}size{2}:[{3},{4}]{1}", '{', '}', '"', currect, max, punct ? "," : "");
        }
    }
    #endregion

    #region Enums
    public enum Opcode : uint
    {
        Handshake = 0,
        Frame = 1,
        Close = 2,
        Ping = 3,
        Pong = 4
    }
    public enum ActivityType
    {
        Playing,
        Listening = 2,
        Watching,
        Competing = 5
    }
    public enum StatusDisplayType
    {
        Name,
        State,
        Details
    }
    #endregion

    public struct PipeFrame
    {
        public Opcode Opcode { get; set; }
        public byte[] Data { get; set; }
        public string Massage
        {
            get
            {
                return this.GetMassage();
            }
            set
            {
                this.SetMassage(value);
            }
        }

        public PipeFrame(Opcode op, string value)
        {
            Opcode = op;
            Data = null;
            SetMassage(value);
        }

        private string GetMassage()
        {
            return Encoding.UTF8.GetString(this.Data);
        }
        private void SetMassage(string val)
        {
            Data = Encoding.UTF8.GetBytes(val);
        }

        public bool ReadStream(Stream stream)
        {
            uint op;
            if (!TryReadInfo(stream, out op))
                return false;

            uint len;
            if (!TryReadInfo(stream, out len))
                return false;

            Data = new byte[len];
            stream.Read(Data, 0, (int)len);

            Opcode = (Opcode)op;
            return true;
            
        }

        private bool TryReadInfo(Stream stream, out uint value)
        {
            byte[] bytes = new byte[4];
            int cnt = stream.Read(bytes, 0, bytes.Length);

            if (cnt != 4)
            {
                value = default(uint);
                return false;
            }

            value = BitConverter.ToUInt32(bytes, 0);
            return true;
        }

        public void WriteStream(Stream stream)
        {
            byte[] op = BitConverter.GetBytes((uint)Opcode);
            byte[] len = BitConverter.GetBytes((uint)Data.Length);

            byte[] buff = new byte[op.Length + len.Length + Data.Length];
            op.CopyTo(buff, 0);
            len.CopyTo(buff, op.Length);
            Data.CopyTo(buff, op.Length + len.Length);

            stream.Write(buff, 0, buff.Length);
        }
    }
}
