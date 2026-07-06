using System;
using System.Collections.Generic;
using System.Data;
using WebApplication2.Managers;
using System.Web.Http;

namespace WebApplication2.Controllers
{
  [RoutePrefix("api/admission")]
  public class AdmissionController : ApiController
    {
    private readonly AdmissionManager _manager;

    public AdmissionController()
    {
        _manager = new AdmissionManager();
    }

    [HttpPost]
    [Route("getAdmissions")]
    public IHttpActionResult GetAdmissions(Dictionary<string, object> filters)
    {
            try
            {
                _manager.GetAdmissions(filters);
                {
        // Stored Procedure: GetAdmissions
        DataTable dt = _manager.GetAdmissions(filters);
        return Ok(dt);
      }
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
        DataTable dt = _manager.SaveAdmission(filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }
  }
}
