using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalEntityLayer.DAL.Entities;
using SignalRBusinessLayer.Abstract;
using SignalRDtoLayer.CategoryDtos;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService categoryService, IMapper mapper)
        {
            _categoryService=categoryService;
            _mapper=mapper;
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var result = _mapper.Map<List<ResultCategoryDto>>(_categoryService.TGetListAll());
            if(result!=null)
            {
                return Ok(result);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("getbyid/{id}")]
        public IActionResult GetById(int id)
        {
            var result = _mapper.Map<GetCategoryDto>(_categoryService.TGetById(id));
            if(result == null)
            {
                return NotFound("Aradığınız Kategori Bulunamadı.");
            }

            return Ok(result);   

        }

        [HttpPost("add")]
        public IActionResult CreateCategory(CreateCategoryDto createCategoryDto)
        {
            var category = _mapper.Map<Category>(createCategoryDto);
            _categoryService.TAdd(category);

            return Ok("Kategori Başarıyla Eklendi.");
        }

        [HttpPut("update/{id}")]
        public IActionResult UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            var category = _mapper.Map<Category>(updateCategoryDto);
            _categoryService.TUpdate(category);

            return Ok("Kategori Başarıyla Güncellendi.");

        }

        [HttpDelete("delete/{id}")]
        public IActionResult DeleteCategory(int id)
        {
            var category = _categoryService.TGetById(id);
            if (category == null)
            {
                return NotFound();
            }
            _categoryService.TDelete(category);
            return Ok("Kategori Başarı ile silindi.");
        }

    }
}
