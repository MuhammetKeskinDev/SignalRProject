using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalRBusinessLayer.Abstract;
using SignalRDtoLayer.TestimonialDtos;
using SignalREntityLayer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialController : ControllerBase
    {
        private readonly ITestimonialService _testimonialService;
        private readonly IMapper _mapper;

        public TestimonialController(ITestimonialService testimonialService, IMapper mapper)
        {
            _testimonialService=testimonialService;
            _mapper=mapper;
        }

        [HttpGet("ListTestimonials")]
        public IActionResult GetAllTestimonial()
        {
            var result = _mapper.Map<List<ResultTestimonialDto>>(_testimonialService.TGetListAll());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetTestimonial(int id)
        {
            var testimonial = _mapper.Map<GetTestimonialDto>(_testimonialService.TGetById(id));
            if (testimonial == null)
            {
                return NotFound("Referans Bilgisi Bulunamadı.");
            }
            return Ok(testimonial);
        }

        [HttpPost]
        public IActionResult CreateTestimonial(CreateTestimonialDto createTestimonialDto)
        {
       
            var testimonialEntity = _mapper.Map<Testimonial>(createTestimonialDto);
            _testimonialService.TAdd(testimonialEntity);
            return Ok("Referans Bilgisi Başarılı Bir Şekilde Eklendi.");
        }

        [HttpPut("UpdateTestimonial")]
        public IActionResult UpdateTestimonial(UpdateTestimonialDto updateTestimonialDto)
        {
            var testimonialEntity = _mapper.Map<Testimonial>(updateTestimonialDto);
            if (testimonialEntity == null)
            {
                return NotFound("Güncellenecek Referans Bilgisi Bulunamadı.");
            }
          

            return Ok("Referans Bilgisi Başarılı Bir Şekilde Güncellendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTestimonial(int id)
        {
            var testimonialEntity = _mapper.Map<Testimonial>(_testimonialService.TGetById(id));
            if (testimonialEntity == null)
            {
                return NotFound("Silinecek Referans Bilgisi Bulunamadı.");
            }
            _testimonialService.TDelete(testimonialEntity);
            return Ok("Referans Bilgisi Başarılı Bir Şekilde Silindi.");
        }

    }
}
