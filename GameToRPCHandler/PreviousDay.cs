using System;
using System.IO;
using System.Xml;
using DisForLС.XML;

namespace DisForLС.GTRPCH
{
    public class PreviousDay
    {
        // Idk how to comment this class.
        // I just wrote this mess and forget ab it(i hate working with xml).
        // Basically it working with xml and stores info about last finished day in it
        public int day = 1;
        public string grade = "S";
        public int promoted = 0, deadAgents = 0, lobRecieved = 0;
        public bool imported;
        private object l_xml = new object();

        private string _path;
        public string Path
        {
            set
            {
                if (Directory.Exists(value))
                {
                    _path = value + "\\previousDay.xml";
                    ReadOrCreate(_path);
                }
                else{
                    PresenceController.logger.Warning("Path for prevDay file is unvalid");
                    imported = false;
                }
            }
            get
            {
                // getter working as bool returning method
                if (File.Exists(_path))
                    return "";
                return null;
            }
        }

        private void ReadOrCreate(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                PresenceController.logger.Warning("Path for prevDay file is unvalid");
                imported = false;
                return;
            }
            if (File.Exists(path))
            {
                try
                {
                    lock (l_xml)
                    {
                        XmlDocument doc = new XmlDocument();
                        doc.Load(path);
                        XmlNode prevDay = doc.SelectSingleNode("previousDay");
                        int.TryParse(prevDay.SelectSingleNode("day").InnerText, out day);
                        grade = prevDay.SelectSingleNode("grade").InnerText;
                        int.TryParse(prevDay.SelectSingleNode("promoted").InnerText, out promoted);
                        int.TryParse(prevDay.SelectSingleNode("deadAgents").InnerText, out deadAgents);
                        int.TryParse(prevDay.SelectSingleNode("lobs").InnerText, out lobRecieved);
                        imported = true;
                    }
                }
                catch (Exception)
                {
                    //crashout
                    File.Delete(path);
                    CreateANewXml();
                    imported = false;
                }
            }
            else
            {
                CreateANewXml();
                imported = false;
            }
        }
        private void CreateANewXml()
        {
            lock (l_xml)
            {
                XmlDocument doc = new XmlDocument();
                doc.AppendChild(doc.CreateXmlDeclaration("1.0", "UTF-8", null));
                XmlElement root = doc.CreateElement("previousDay");
                doc.AppendChild(root);

                root.AppendChild(doc.CreateComment("info about your last finished day"));
                XMLWork.AddEl(root, "day", day.ToString());
                XMLWork.AddEl(root, "grade", grade);
                XMLWork.AddEl(root, "promoted", promoted.ToString());
                XMLWork.AddEl(root, "deadAgents", deadAgents.ToString());
                XMLWork.AddEl(root, "lobs", lobRecieved.ToString());//, "amount of LOB recieved for previous day");
                
                try
                {
                    doc.Save(_path);
                }
                catch (Exception)
                {
                    PresenceController.logger.Warning("Path for prevDay file is unvalid");
                }
            }
        }


        public void UpdateXml()
        {
            lock (l_xml)
            {
                try
                {
                    XmlDocument doc = new XmlDocument();
                    doc.Load(_path);
                    XmlElement newRoot = doc.CreateElement("previousDay");

                    newRoot.AppendChild(doc.CreateComment("info about your last finished day"));
                    XMLWork.AddEl(newRoot, "day", day.ToString());
                    XMLWork.AddEl(newRoot, "grade", grade);
                    XMLWork.AddEl(newRoot, "promoted", promoted.ToString());
                    XMLWork.AddEl(newRoot, "deadAgents", deadAgents.ToString());
                    XMLWork.AddEl(newRoot, "lobs", lobRecieved.ToString());

                    doc.ReplaceChild(newRoot, doc.SelectSingleNode("previousDay"));
                    doc.Save(_path);
                }
                catch (Exception e)
                {
                    PresenceController.logger.Warning($"Something gone wrong during updating prevDay file: {e.Message}");
                    CreateANewXml();
                }
                imported = true;
            }
        }
    }
}
