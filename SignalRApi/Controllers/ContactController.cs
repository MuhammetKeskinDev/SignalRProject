using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalRBusinessLayer.Abstract;
using SignalRDtoLayer.ContactDtos;
using SignalREntityLayer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IContactService _contactService;
        private readonly IMapper _mapper;

        public ContactController(IContactService contactService, IMapper mapper)
        {
            _contactService=contactService;
            _mapper=mapper;
        }

        [HttpGet("ListContact")]
        public IActionResult ListContact()
        {
            var result = _mapper.Map<List<ResultContactDto>>(_contactService.TGetListAll());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetContact(int id)
        {
            var contactEntity = _mapper.Map<GetContactDto>(_contactService.TGetById(id));
            if (contactEntity == null)
            {
                return NotFound("İletişim Bilgisi Bulunamadı.");
            }
            return Ok(contactEntity);
        }

        [HttpPost]
        public IActionResult CreateContact(CreateContactDto createContactDto)
        {
            var contactEntity = _mapper.Map<Contact>(createContactDto);
            _contactService.TAdd(contactEntity);
            return Ok("İletişim Bilgileri Başarılı Bir Şekilde Eklendi.");
        }

        [HttpPut("UpdateContact")]
        public IActionResult UpdateContact(UpdateContactDto updateContactDto)
        {
            var contactEntity = _mapper.Map<Contact>(updateContactDto);
            if (contactEntity == null)
            {
                return NotFound("Güncellenecek İletişim Bilgisi Bulunamadı.");
            }
            _contactService.TUpdate(contactEntity);
            return Ok("İletişim Bilgileri Başarılı Bir Şekilde Güncellendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteContact(int id)
        {
            var contactEntity = _mapper.Map<Contact>(_contactService.TGetById(id));
            if (contactEntity == null)
            {
                return NotFound("Silinecek İletişim Bilgisi Bulunamadı.");
            }
            _contactService.TDelete(contactEntity);
            return Ok("İletişim Bilgileri Başarılı Bir Şekilde Silindi.");
        }

    }
}
