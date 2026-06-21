using System;
using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;
using System.Web.Http;

namespace WebApplication2.Controllers
{
    [RoutePrefix("api/StudentFee")]
    public class StudentFeeController : ApiController
    {
        DbHelper db = new DbHelper();
        [HttpPost]
        [Route("GetAllStudentFees")]
        public IHttpActionResult GetAllStudentFees(Dictionary<string, object> filters)
        {
            try
            {
                // Stored Procedure: GetAdmissions
                DataTable dt = db.ExecuteProcedure("GetAllStudentFees", filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // SAVE Admission (Insert / Update)
        [HttpPost]
        [Route("SaveStudentFee")]
        public IHttpActionResult SaveStudentFees(Dictionary<string, object> filters)
        {
            try
            {
                // Stored Procedure: SaveAdmission
                DataTable dt = db.ExecuteProcedure("SaveStudentFees", filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }



    }
}
