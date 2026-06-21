using System;
using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;
using System.Web.Http;

namespace WebApplication2.Controllers
{
    [RoutePrefix("api/StudentMark")]
    public class StudentMarkController : ApiController
    {
        DbHelper db = new DbHelper();
        [HttpPost]
        [Route("GetAllStudentMarks")]
        public IHttpActionResult GetAllStudentMarks(Dictionary<string, object> filters)
        {
            try
            {
                // Stored Procedure: GetAdmissions
                DataTable dt = db.ExecuteProcedure("GetAllStudentMarks", filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // SAVE Admission (Insert / Update)
        [HttpPost]
        [Route("SaveStudentMark")]
        public IHttpActionResult SaveStudentMarks(Dictionary<string, object> filters)
        {
            try
            {
                // Stored Procedure: SaveAdmission
                DataTable dt = db.ExecuteProcedure("SaveStudentMarks", filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }



    }
}
