using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalEntityLayer.DAL.Entities;
using SignalRBusinessLayer.Abstract;
using SignalRDtoLayer.ProductDtos;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductController(IProductService productService, IMapper mapper)
        {
            _productService=productService;
            _mapper=mapper;
        }

        [HttpGet("ListProduct")]
        public IActionResult GetAllProduct()
        {
            var result = _mapper.Map<List<ResultProductDto>>(_productService.TGetListAll());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _mapper.Map<GetProductDto>(_productService.TGetById(id));
            if(product == null)
            {
                return NotFound("Ürün Bilgisi Bulunamadı.");
            }

            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct(CreateProductDto createProductDto)
        {
         var productEntity = _mapper.Map<Product>(createProductDto);
            _productService.TAdd(productEntity);
            return Ok("Ürün Bilgisi Başarılı Bir Şekilde Eklendi.");
        }

        [HttpPut("UpdateProduct")]
        public IActionResult UpdateProduct(UpdateProductDto updateProductDto)
        {
            var productEntity = _mapper.Map<Product>(updateProductDto);
            if (productEntity == null)
            {
                return NotFound("Güncellenecek Ürün Bilgisi Bulunamadı.");
            }
            _productService.TUpdate(productEntity);

            return Ok("Ürün Bilgisi Başarılı Bir Şekilde Güncellendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var productEntity = _mapper.Map<Product>(_productService.TGetById(id));
            if (productEntity == null)
            {
                return NotFound("Silinecek Ürün Bilgisi Bulunamadı.");
            }
            _productService.TDelete(productEntity);
            return Ok("Ürün Bilgisi Başarılı Bir Şekilde Silindi.");
        }

        [HttpGet("GetProductWithCategory")]
        public IActionResult GetProductWithCategory()
        {
            
            var result = _mapper.Map<List<GetCategoryWithProductDto>>(_productService.TGetProductsWithCategory());
            return Ok(result);
        }
    }
}
