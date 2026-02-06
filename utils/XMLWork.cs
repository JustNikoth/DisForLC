using System.Xml;

namespace DisForLС.XML
{
    public class XMLWork
    {
        /// <summary>
        /// Creating and adding simple element to the root. Adding a comment right above if one given.
        /// </summary>
        /// <param name="root"></param>
        /// <param name="varName">sdsds</param>
        /// <param name="value"></param>
        /// <param name="comment"></param>
        public static void AddEl(XmlElement root, string name, string value, string comm = null)
        {
            if (comm != null) root.AppendChild(root.OwnerDocument.CreateComment(comm));
            XmlElement temp = root.OwnerDocument.CreateElement(name);
            temp.InnerText = value;
            root.AppendChild(temp);
        }
    }

    /*public static  class XMLExtension
    {
        /// <summary>
        /// Creating and adding simple element to the root. Adding a comment right above if one given.
        /// </summary>
        /// <param name="document"></param>
        /// <param name="root"></param>
        /// <param name="varName"></param>
        /// <param name="value"></param>
        /// <param name="comment"></param>
        public static void AddEl(this XmlDocument doc, XmlElement root, string name, string value, string comm = null)
        {
            if (comm != null) root.AppendChild(doc.CreateComment(comm));
            XmlElement temp = doc.CreateElement(name);
            temp.InnerText = value;
            root.AppendChild(temp);
        }
    }*/
}
