using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;

namespace WebApplication2.Managers
{
    public class MasterManager
    {
        private readonly DbHelper _db;

        public MasterManager()
        {
            _db = new DbHelper();
        }

        public DataTable GetStandards(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("getStandards", filters);
        }

        public DataTable SaveStandards(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("saveStandards", filters);
        }

        public DataTable GetInquirySources(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("getInquirySources", filters);
        }

        public DataTable SaveInquirySources(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("saveInquirySources", filters);
        }

        public DataTable SaveSubjects(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("SaveSubjects", filters);
        }

        public DataTable GetSubjects(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("GetSubjects", filters);
        }

        public DataTable GetSchools(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("getSchools", filters);
        }

        public DataTable SaveSchools(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("saveSchools", filters);
        }
    }
}
