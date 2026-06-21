using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Http;
using WebApplication2.Helper;

namespace WebApplication2.Controllers
{
  [RoutePrefix("api/master")]
  public class MasterController : ApiController
  {
    DbHelper db = new DbHelper();

    // GET WITH FILTER
    [HttpPost]
    [Route("getStandards")]
    public IHttpActionResult getStandards(Dictionary<string, object> filters)
    {
      try
      {
        DataTable dt = db.ExecuteProcedure("getStandards", filters);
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
        DataTable dt = db.ExecuteProcedure("saveStandards", filters);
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
        DataTable dt = db.ExecuteProcedure("getInquirySources", filters);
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
        DataTable dt = db.ExecuteProcedure("saveInquirySources", filters);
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
        DataTable dt = db.ExecuteProcedure("SaveSubjects", filters);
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
        DataTable dt = db.ExecuteProcedure("GetSubjects", filters);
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
                DataTable dt = db.ExecuteProcedure("getSchools", filters);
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
                DataTable dt = db.ExecuteProcedure("saveSchools", filters);
                return Ok(dt);
            }

            catch (Exception ex)
            {
                return InternalServerError(ex);
            }

        }



    }


}
