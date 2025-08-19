using System.Data.SqlClient;
using System.Xml;

namespace DAL
{
    public class DataAccess
    {
        private readonly string connectionString = "Data Source=DESKTOP-Q0NN952\\SQLEXPRESS;Initial Catalog=TestDB;Integrated Security=True";

        // Save to Database
        public void InsertToDB(string name, int age)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Students(Name, Age) VALUES(@Name, @Age)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Age", age);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Save to XML
        public void InsertToXML(string name, int age)
        {
            string xmlPath = "Students.xml";
            XmlDocument doc = new XmlDocument();

            if (System.IO.File.Exists(xmlPath))
            {
                doc.Load(xmlPath);
                XmlElement student = doc.CreateElement("Student");
                student.InnerXml = $"<Name>{name}</Name><Age>{age}</Age>";
                doc.DocumentElement.AppendChild(student);
            }
            else
            {
                XmlElement root = doc.CreateElement("Students");
                XmlElement student = doc.CreateElement("Student");
                student.InnerXml = $"<Name>{name}</Name><Age>{age}</Age>";
                root.AppendChild(student);
                doc.AppendChild(root);
            }

            doc.Save(xmlPath);
        }
    }
}
