using System;
using System.Collections.Generic;
using System.Data;
using WebApplication2.Helper;
using System.Web.Http;

namespace WebApplication2.Controllers
{
  [RoutePrefix("api/admission")]
  public class AdmissionController : ApiController
    {
    DbHelper db = new DbHelper();
    [HttpPost]
    [Route("getAdmissions")]
    public IHttpActionResult GetAdmissions(Dictionary<string, object> filters)
    {
      try
      {
        // Stored Procedure: GetAdmissions
        DataTable dt = db.ExecuteProcedure("GetAdmissions", filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }

    // SAVE Admission (Insert / Update)
    [HttpPost]
    [Route("saveAdmission")]
    public IHttpActionResult SaveAdmission(Dictionary<string, object> filters)
    {
      try
      {
        // Stored Procedure: SaveAdmission
        DataTable dt = db.ExecuteProcedure("SaveAdmission", filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }
  }
}
