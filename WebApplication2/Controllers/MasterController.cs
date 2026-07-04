using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Http;
using WebApplication2.Managers;

namespace WebApplication2.Controllers
{
  [RoutePrefix("api/master")]
  public class MasterController : ApiController
  {
    private readonly MasterManager _manager;

    public MasterController()
    {
        _manager = new MasterManager();
    }

    // GET WITH FILTER
    [HttpPost]
    [Route("getStandards")]
    public IHttpActionResult getStandards(Dictionary<string, object> filters)
    {
        try
        {
        DataTable dt = _manager.GetStandards(filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }
    [HttpPost]
    [Route("saveStandards")]
    public IHttpActionResult saveStandards(Dictionary<string, object> filters)
    {
        try
        {
        DataTable dt = _manager.SaveStandards(filters);
        return Ok(dt);
      }

      catch (Exception ex)
      {
        return InternalServerError(ex);
      }

    }

    [HttpPost]
    [Route("getInquirySources")]
    public IHttpActionResult getInquirySources(Dictionary<string, object> filters)
    {
        try
        {
        DataTable dt = _manager.GetInquirySources(filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }

    [HttpPost]
    [Route("saveInquirySources")]
    public IHttpActionResult saveInquirySources(Dictionary<string, object> filters)
    {
        try
        {
        DataTable dt = _manager.SaveInquirySources(filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }

    [HttpPost]
    [Route("saveSubjects")]
    public IHttpActionResult saveSubjects(Dictionary<string, object> filters)
    {
        try
        {
        DataTable dt = _manager.SaveSubjects(filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }

    [HttpPost]
    [Route("getSubjects")]
    public IHttpActionResult getSubjects(Dictionary<string, object> filters)
    {
        try
        {
        DataTable dt = _manager.GetSubjects(filters);
        return Ok(dt);
      }
      catch (Exception ex)
      {
        return InternalServerError(ex);
      }
    }

        [HttpPost]
        [Route("getSchools")]
        public IHttpActionResult getSchools(Dictionary<string, object> filters)
        {
                try
                {
                DataTable dt = _manager.GetSchools(filters);
                return Ok(dt);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
        [HttpPost]
        [Route("saveSchools")]
        public IHttpActionResult saveSchools(Dictionary<string, object> filters)
        {
                try
                {
                DataTable dt = _manager.SaveSchools(filters);
                return Ok(dt);
            }

            catch (Exception ex)
            {
                return InternalServerError(ex);
            }

        }



    }


}
