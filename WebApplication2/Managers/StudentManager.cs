using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;

namespace WebApplication2.Managers
{
    public class StudentManager
    {
        private readonly DbHelper _db;

        public StudentManager()
        {
            _db = new DbHelper();
        }

        public void Save(Dictionary<string, object> data)
        {
            _db.ExecuteNonQuery("spSaveStudent", data);
        }

        public DataTable Get(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("spGetStudents", filters);
        }

        public DataTable GetStudentProfileByStudentID(int studentId)
        {
            var filters = new Dictionary<string, object> { { "StudentId", studentId } };
            return _db.ExecuteProcedure("GetStudentProfileByStudentID", filters);
        }
    }
}
