using Microsoft.AspNetCore.Mvc;

namespace APIVersoningDemo.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/products")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class ProductController : ControllerBase
    {
        /// <summary>
        /// Version 1
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [MapToApiVersion("1.0")]
        public IActionResult GetV1()
        {
            var result = new[]
            {
                new {id = 1, Name = "Laptop"},
                new {id = 1, Name = "Mobile"}
            };
            return Ok(result);
        }


        [HttpGet]
        [MapToApiVersion("2.0")]
        public IActionResult GetV2()
        {
            var result = new[]
            {
                new {id = 1, Name = "Laptop", Price = 800000, Category = "Electronics", Discount = 10},
                new {id = 1, Name = "Mobile", Price = 150000, Category = "Electronics", Discount = 20},
            };
            return Ok(result);

        }
    }
}
