using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplicationWithMongoDB.Models;
using WebApplicationWithMongoDB.Repositories;

namespace WebApplicationWithMongoDB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<List<ProductDetails>> Get()
        {
            return await _productService.ProductListAsync();
        }

        [HttpGet("{productId:length(24)}")]
        public async Task<ActionResult<ProductDetails>> Get(string productId)
        {
            var productDetails = await _productService.GetProductDetailByIdAsync(productId);
            if(productDetails is null)
            {
                return NotFound();
            }

            return Ok(productDetails);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ProductDetails productDetails)
        {
            await _productService.AddProductAsync(productDetails);
            return CreatedAtAction(nameof(Get), new { id = productDetails.Id }, productDetails);
        }

        [HttpPut("{productId:length(24)}")]
        public async Task<IActionResult> Put(string productId, ProductDetails productDetails)
        {
            var productDetail = await _productService.GetProductDetailByIdAsync(productId);
            if (productDetail is null)
            {
                return NotFound();
            }
            productDetails.Id = productDetail.Id;
            await _productService.UpdateProductAsync(productId, productDetails);
            return Ok();
        }

        [HttpDelete("{productId:length(24)}")]
        public async Task<IActionResult> Delete(string productId)
        {
            var productDetail = await _productService.GetProductDetailByIdAsync(productId);
            if(productDetail is null)
            {
                return NotFound();
            }
            await _productService.DeleteProductAsync(productId);
            return Ok();

        }
    }
}
