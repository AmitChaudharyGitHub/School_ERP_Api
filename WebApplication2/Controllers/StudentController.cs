
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Http;
using WebApplication2.Managers;

namespace WebApplication2.Controllers
{
    [RoutePrefix("api/student")]
    public class StudentController : ApiController
    {
        private readonly StudentManager _manager;

        public StudentController()
        {
            _manager = new StudentManager();
        }

        // SAVE
        [HttpPost]
        [Route("save")]
        public IHttpActionResult Save(Dictionary<string, object> data)
        {
            _manager.Save(data);
            return Ok("Saved Successfully");
        }

        // GET WITH FILTER
        [HttpPost]
        [Route("get")]
        public IHttpActionResult Get(Dictionary<string, object> filters)
        {
            DataTable dt = _manager.Get(filters);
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
                DataTable dt = _manager.GetStudentProfileByStudentID(studentId);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }   
}