using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;

namespace WebApplication2.Managers
{
    public class InquiryManager
    {
        private readonly DbHelper _db;

        public InquiryManager()
        {
            _db = new DbHelper();
        }

        public DataTable GetInquiries(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("GetStudentInquiries", filters);
        }

        public DataTable SaveInquiry(Dictionary<string, object> filters)
        {
            return _db.ExecuteProcedure("SaveStudentInquiry", filters);
        }
    }
}
