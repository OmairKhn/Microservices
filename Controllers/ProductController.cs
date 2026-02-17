using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Products1.Application.DTOs;
using Products1.Infrastucture.Services.Interfaces;

namespace Products1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet("GetAllProduct")]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await _service.GetAllProducts();
          if (result !null && result.Count>0)
            return Ok(new ApiResponse<List<AddProductDTO>>
            {
                Data = productDTOs, // You can map products to a DTO if needed
                Success = true,
                Message = "Products retrieved successfully.",
                TotalCount = products.Count
            });
        }

        [HttpPost("Add")]

        public async Task<IActionResult> AddProduct(AddProductDTO product)
        {
            var result = await _service.AddProduct(product);
            if (result > 0)
            {
                return Ok(new ApiResponse<AddProductDTO>
                {
                    Data = product,
                    Success = true,
                    Message = "Product added successfully.",
                    TotalCount = 1


                });
            }
            else
            {
                return BadRequest(new ApiResponse<AddProductDTO>
                { 
                Data = product,
                    Success = false,
                    Message = "Failed to add product.",
                    TotalCount = 0

                });
            }
        }

        [HttpPut("Update")]

        public async Task<IActionResult> UpdateProduct(UpdateProductDTO product)
        {
            var result = await _service.UpdateProduct(product);
            if (result > 0)
            {
                return Ok(new ApiResponse<UpdateProductDTO>
                {
                    Data = product,
                    Success = true,
                    Message = "Product updated successfully.",
                    TotalCount = 1

                });
            }
            else
            {
                return BadRequest("Failed to update product.");
            }
        }

        [HttpDelete("Delete/{id}")]

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _service.DeleteProduct(id);
            if (result > 0)
            {
                return Ok(new ApiResponse<int>
                {
                    Data = id ,
                    Success = true,
                    Message = "Product deleted successfully.",
                    TotalCount = 1
                });
            }
            else
            {
                return NotFound(new ApiResponse<int>
                {
                    Data = 0,
                    Success = false,
                    Message = "Product not found.",
                    TotalCount = 0
                });
            }
        }

        [HttpGet("GetById/{id}")]


        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _service.GetProductById(id);
            if (product != null)
            {
                return Ok(new ApiResponse<ProductDTO>
                {
                    Data = product,
                    Success = true,
                    Message = "Product retrieved successfully.",
                    TotalCount = 1
                });
            }
            else
            {
                return NotFound("Product not found.");
            }
        }



    }
}
