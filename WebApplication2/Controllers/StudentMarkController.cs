using System;
using System.Collections.Generic;
using System.Data;
using WebApplication2.Managers;
using System.Web.Http;

namespace WebApplication2.Controllers
{
    [RoutePrefix("api/StudentFee")]
    public class StudentFeeController : ApiController
    {
        private readonly StudentFeeManager _manager;

        public StudentFeeController()
        {
            _manager = new StudentFeeManager();
        }

        [HttpPost]
        [Route("GetAllStudentFees")]
        public IHttpActionResult GetAllStudentFees(Dictionary<string, object> filters)
        {
            try
            {
                // Stored Procedure: GetAllStudentFees
                DataTable dt = _manager.GetAllStudentFees(filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // SAVE Student Fee (Insert / Update)
        [HttpPost]
        [Route("SaveStudentFee")]
        public IHttpActionResult SaveStudentFees(Dictionary<string, object> filters)
        {
            try
            {
                DataTable dt = _manager.SaveStudentFees(filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }
}
