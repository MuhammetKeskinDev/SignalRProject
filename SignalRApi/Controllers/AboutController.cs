using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalEntityLayer.DAL.Entities;
using SignalRBusinessLayer.Abstract;
using SignalRDtoLayer.AboutDto;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutController : ControllerBase
    {
        private readonly IAboutService _aboutService;

        public AboutController(IAboutService aboutService)
        {
            _aboutService=aboutService;
        }

        [HttpGet("ListAbout")]
        public IActionResult ListAbout()
        {
            var result = _aboutService.TGetListAll();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetAboutById(int id)
        {
            var aboutEntity = _aboutService.TGetById(id);
            if (aboutEntity == null)
            {
                return NotFound();
            }
            return Ok(aboutEntity);
        }


        [HttpPost]
        public IActionResult CreateAbout(CreateAboutDto createAboutDto)
        {
            if (createAboutDto == null)
            {
                return BadRequest();
            }

            var aboutEntity = new About
            {
                ImageUrl = createAboutDto.ImageUrl,
                Title = createAboutDto.Title,
                Description = createAboutDto.Description
            };

            _aboutService.TAdd(aboutEntity);

            return Ok("Hakkımda Kısmı Başarılı Bir Şekilde Eklendi");
        }

        [HttpPut]
        public IActionResult UpdateAbout(UpdateAboutDto updateAboutDto)
        {
           var aboutEntity = _aboutService.TGetById(updateAboutDto.AboutID);
            if (aboutEntity == null)
            {
                return NotFound();
            }
            aboutEntity.ImageUrl = updateAboutDto.ImageUrl;
            aboutEntity.Title = updateAboutDto.Title;
            aboutEntity.Description = updateAboutDto.Description;
            _aboutService.TUpdate(aboutEntity);

            return Ok("Hakkımda Kısmı Başarılı Bir Şekilde Güncellendi");
        }

        [HttpDelete]
        public IActionResult DeleteAbout(int id)
        {
            var aboutEntity = _aboutService.TGetById(id);
            if (aboutEntity == null)
            {
                return NotFound();
            }
            _aboutService.TDelete(aboutEntity);
            return Ok("Hakkımda Kısmı Başarılı Bir Şekilde Silindi");
        }



    }
}
