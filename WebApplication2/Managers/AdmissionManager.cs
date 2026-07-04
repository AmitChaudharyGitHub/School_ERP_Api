using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;

namespace WebApplication2.Managers
{
    public class AdmissionManager
    {
        private readonly DbHelper _db;

        public AdmissionManager()
        {
            _db = new DbHelper();
        }

        public DataTable GetAdmissions(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("GetAdmissions", filters);
        }

        public DataTable SaveAdmission(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("SaveAdmission", filters);
        }
    }
}
