using DevExpress.ExpressApp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using XAFAPIBasicAuth.Module.BusinessObjects;

namespace XAFAPIBasicAuth.WebApi.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomCustomerController : ControllerBase
    {
        readonly IObjectSpaceFactory objectSpaceFactory;
        public CustomCustomerController(IObjectSpaceFactory objectSpaceFactory)
        {
            this.objectSpaceFactory = objectSpaceFactory;
        }
        [HttpGet("customers")]
        public IActionResult GetCustomers()
        {
            using (var objectSpace = objectSpaceFactory.CreateObjectSpace(typeof(Customer)))
            {
                var customers = objectSpace.GetObjects<Customer>().Select(c => new
                {
                    c.Oid,
                    c.Name,
                    c.LastName
                }).ToList();
                return Ok(customers);
            }
        }
    }
}
