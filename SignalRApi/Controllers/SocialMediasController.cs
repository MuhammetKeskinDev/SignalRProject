using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalRBusinessLayer.Abstract;
using SignalRDtoLayer.SocialMediasDtos;
using SignalREntityLayer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialMediasController : ControllerBase
    {
        private readonly ISocialMediaService _socialMediaService;
        private readonly IMapper _mapper;

        public SocialMediasController(ISocialMediaService socialMediaService, IMapper mapper)
        {
            _socialMediaService=socialMediaService;
            _mapper=mapper;
        }

        [HttpGet("ListSocialMedias")]
        public IActionResult GetAllSocialMedias()
        {
            var result = _mapper.Map<List<ResultSocialMediasDto>>(_socialMediaService.TGetListAll());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetByIdSocialMedia(int id)
        {
            var socialMedia = _mapper.Map<GetSocialMediasDto>(_socialMediaService.TGetById(id));
            if (socialMedia == null)
            {
                return NotFound("Sosyal Medya Bilgisi Bulunamadı.");
            }
            return Ok(socialMedia);
        }

        [HttpPost]
        public IActionResult CreateSocialMedia(CreateSocialMediasDto createSocialMediasDto)
        {
            var socialmediaEntity = _mapper.Map<SocialMedia>(createSocialMediasDto);
            _socialMediaService.TAdd(socialmediaEntity);
            return Ok("Sosyal Medya Bilgisi Başarılı Bir Şekilde Eklendi.");

        }

        [HttpPut("UpdateSocialMedia")]
        public IActionResult UpdateSocialMedia(UpdateSocialMediasDto updateSocialMediasDto)
        {
            var socialMediaEntity = _mapper.Map<SocialMedia>(updateSocialMediasDto);
            if (socialMediaEntity == null)
            {
                return NotFound("Güncellenecek Sosyal Medya Bilgisi Bulunamadı.");
            }
         
            return Ok("Sosyal Medya Bilgisi Başarılı Bir Şekilde Güncellendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteSocialMedia(int id)
        {
            var socialMediaEntity = _mapper.Map<SocialMedia>(_socialMediaService.TGetById(id));
            if (socialMediaEntity == null)
            {
                return NotFound("Silmek istediğiniz sosyal medya bulunamadı.");
            }
            _socialMediaService.TDelete(socialMediaEntity);
            return Ok("Sosyal Medya Bilgisi Başarılı Bir Şekilde Silindi.");
        }
    }
}
