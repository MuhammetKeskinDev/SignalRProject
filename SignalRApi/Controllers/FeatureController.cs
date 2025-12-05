using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalEntityLayer.DAL.Entities;
using SignalRBusinessLayer.Abstract;
using SignalRDtoLayer.FeatureDtos;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeatureController : ControllerBase
    {
        private readonly IFatureService _featureService;
        private readonly IMapper _mapper;

        public FeatureController(IFatureService featureService, IMapper mapper)
        {
            _featureService=featureService;
            _mapper=mapper;
        }

        [HttpGet("ListFeature")]
        public IActionResult GetAllFeature()
        {
            var result = _mapper.Map<List<ResultFeatureDto>>(_featureService.TGetListAll());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetFeatureById(int id)
        {
            var feature = _mapper.Map<GetFeatureDto>(_featureService.TGetById(id));
            if (feature == null)
            { return NotFound("Özellik Bilgisi Bulunamadı."); }
            return Ok(feature);
        }

        [HttpPost]
        public IActionResult CreateFeature(CreateFeatureDto createFeatureDto)
        {
            var featureEntity = _mapper.Map<Feature>(createFeatureDto);
            _featureService.TAdd(featureEntity);
            return Ok("Özellik Bilgisi Başarılı Bir Şekilde Eklendi.");
        }

        [HttpPut("UpdateFeature")]
        public IActionResult UpdateFeature(UpdateFeatureDto updateFeatureDto)
        {
            var featureEntity = _mapper.Map<Feature>(updateFeatureDto);
            if (featureEntity == null)
            {
                return NotFound("Güncellenecek Özellik Bilgisi Bulunamadı.");
            }
           
            _featureService.TUpdate(featureEntity);
            return Ok("Özellik Bilgisi Başarılı Bir Şekilde Güncellendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteFeature(int id)
        {
            var featureEntity = _mapper.Map<Feature>(_featureService.TGetById(id));
            if (featureEntity == null)
            {
                return NotFound("Silinecek Özellik Bilgisi Bulunamadı.");
            }
            _featureService.TDelete(featureEntity);
            return Ok("Özellik Bilgisi Başarılı Bir Şekilde Silindi.");
        }
    }
}
