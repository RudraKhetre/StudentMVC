using DAL;

namespace BAL
{
    public class BusinessLogic
    {
        private readonly DataAccess dal = new DataAccess();

        public void SaveStudent(string name, int age, bool saveToDB)
        {
            if (saveToDB)
                dal.InsertToDB(name, age);
            else
                dal.InsertToXML(name, age);
        }
    }
}
