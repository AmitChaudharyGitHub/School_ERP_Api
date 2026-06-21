using System;
using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;
using System.Web.Http;

namespace WebApplication2.Controllers
{
  [RoutePrefix("api/inquiry")]
  public class InquiryController : ApiController  
    {
    DbHelper db = new DbHelper();
    [HttpPost]
    [Route("getInquiries")]
    public IHttpActionResult getInquiries(Dictionary<string, object> filters)
    {
      try
      {
        DataTable dt = db.ExecuteProcedure("GetStudentInquiries", filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }
    [HttpPost]
    [Route("saveInquiry")]
    public IHttpActionResult saveInquiry(Dictionary<string, object> filters)
    {
      try
      {
        DataTable dt = db.ExecuteProcedure("SaveStudentInquiry", filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }
  }
}
