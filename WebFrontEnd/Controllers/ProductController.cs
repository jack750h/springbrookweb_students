using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebFrontEnd.Controllers
{
    [RoutePrefix("api")]
    public class ProductController : ApiController
    {
        private readonly SetupService service = new SetupService();

        [Route("productlist")]
        [HttpGet]
        public IHttpActionResult GetProductList()
        {
            return Ok(service.GetProducts());
        }

        [Route("productlistwithquantity")]
        [HttpGet]
        public IHttpActionResult GetProductListWithQuantity()
        {
            return Ok(service.GetProductsForAPI());
        }
    }
}
