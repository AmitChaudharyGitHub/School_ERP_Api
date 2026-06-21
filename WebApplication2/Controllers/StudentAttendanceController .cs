
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Http;
using WebApplication2.Helper;

namespace WebApplication2.Controllers
{
    [RoutePrefix("api/student")]
    public class StudentController : ApiController
    {
        DbHelper db = new DbHelper();

        // SAVE
        [HttpPost]
        [Route("save")]
        public IHttpActionResult Save(Dictionary<string, object> data)
        {
            db.ExecuteNonQuery("spSaveStudent", data);
            return Ok("Saved Successfully");
        }

        // GET WITH FILTER
        [HttpPost]
        [Route("get")]
        public IHttpActionResult Get(Dictionary<string, object> filters)
        {
            DataTable dt = db.ExecuteProcedure("spGetStudents", filters);
            return Ok(dt);
        }


        [HttpGet]
        [Route("GetStudentProfileByStudentID/{studentId}")]
        public IHttpActionResult GetStudentProfileByStudentID(int studentId)
        {
            var filters = new Dictionary<string, object>
                {
                    { "StudentId", studentId }
                };
            try
            {
                // Stored Procedure: GetAdmissions
                DataTable dt = db.ExecuteProcedure("GetStudentProfileByStudentID", filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }   
}