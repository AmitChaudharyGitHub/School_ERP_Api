using System;
using System.Collections.Generic;
using System.Data;
using WebApplication2.Managers;
using System.Web.Http;

namespace WebApplication2.Controllers
{
  [RoutePrefix("api/inquiry")]
  public class InquiryController : ApiController  
    {
    private readonly InquiryManager _manager;

    public InquiryController()
    {
        _manager = new InquiryManager();
    }

    [HttpPost]
    [Route("getInquiries")]
    public IHttpActionResult getInquiries(Dictionary<string, object> filters)
    {
      try
      {
        DataTable dt = _manager.GetInquiries(filters);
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
        DataTable dt = _manager.SaveInquiry(filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }
  }
}
