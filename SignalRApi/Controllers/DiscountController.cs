using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalEntityLayer.DAL.Entities;
using SignalRBusinessLayer.Abstract;
using SignalRDtoLayer.DiscountDtos;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountService _discountService;
        private readonly IMapper _mapper;

        public DiscountController(IDiscountService discountService, IMapper mapper)
        {
            _discountService=discountService;
            _mapper=mapper;
        }

        [HttpGet("ListDiscount")]
        public IActionResult GetAllDiscount()
        {
            var result = _mapper.Map<List<ResultDiscountDto>>(_discountService.TGetListAll());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetDiscountById(int id)
        {
            var discount = _mapper.Map<GetDiscountDto>(_discountService.TGetById(id));
            if (discount == null)
            { return NotFound("İndirim Bilgisi Bulunamadı."); }
            return Ok(discount);
        }

        [HttpPost]
        public IActionResult CreateDiscount(CreateDiscountDto createDiscountDto)
        {
          var discountEntity = _mapper.Map<Discount>(createDiscountDto);
            _discountService.TAdd(discountEntity);
            return Ok("İndirim Bilgisi Başarılı Bir Şekilde Eklendi.");
        }

        [HttpPut("UpdateDiscount")]
        public IActionResult UpdateDiscount(UpdateDiscountDto updateDiscountDto)
        {
            var discountEntity = _mapper.Map<Discount>(updateDiscountDto);
            if(discountEntity == null)
            {
                return NotFound("Güncellenecek İndirim Bilgisi Bulunamadı.");
            }
            _discountService.TUpdate(discountEntity);
            return Ok("İndirim Bilgisi Başarılı Bir Şekilde Güncellendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDiscount(int id)
        {
            var discountEntity = _mapper.Map<Discount>(_discountService.TGetById(id));
            if (discountEntity == null)
            {
                return NotFound("Silinecek İndirim Bilgisi Bulunamadı.");
            }
            _discountService.TDelete(discountEntity);
            return Ok("İndirim Bilgisi Başarılı Bir Şekilde Silindi.");
        }

    }
}
