using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;

namespace WebApplication2.Managers
{
    public class StudentFeeManager
    {
        private readonly DbHelper _db;

        public StudentFeeManager()
        {
            _db = new DbHelper();
        }

        public DataTable GetAllStudentFees(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("GetAllStudentFees", filters);
        }

        public DataTable SaveStudentFees(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("SaveStudentFees", filters);
        }
    }
}
