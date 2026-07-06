using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;

namespace WebApplication2.Managers
{
    public class StudentMarkManager
    {
        private readonly DbHelper _db;

        public StudentMarkManager()
        {
            _db = new DbHelper();
        }

        public DataTable GetAllStudentMarks(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("GetAllStudentMarks", filters);
        }

        public DataTable SaveStudentMarks(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("SaveStudentMarks", filters);
        }
    }
}
