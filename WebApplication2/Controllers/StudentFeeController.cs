using System;
using System.Collections.Generic;
using System.Data;
using WebApplication2.Managers;
using System.Web.Http;

namespace WebApplication2.Controllers
{
    [RoutePrefix("api/StudentMark")]
    public class StudentMarkController : ApiController
    {
        private readonly StudentMarkManager _manager;

        public StudentMarkController()
        {
            _manager = new StudentMarkManager();
        }

        [HttpPost]
        [Route("GetAllStudentMarks")]
        public IHttpActionResult GetAllStudentMarks(Dictionary<string, object> filters)
        {
            try
            {
                DataTable dt = _manager.GetAllStudentMarks(filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // SAVE Student Mark (Insert / Update)
        [HttpPost]
        [Route("SaveStudentMark")]
        public IHttpActionResult SaveStudentMarks(Dictionary<string, object> filters)
        {
            try
            {
                DataTable dt = _manager.SaveStudentMarks(filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }
}
