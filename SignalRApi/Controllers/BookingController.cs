using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalEntityLayer.DAL.Entities;
using SignalRBusinessLayer.Abstract;
using SignalRDtoLayer.BookingDtos;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IMapper _mapper;

        public BookingController(IBookingService bookingService, IMapper mapper)
        {
            _bookingService=bookingService;
            _mapper=mapper;
        }

        [HttpGet("ListBooking")]
        public IActionResult ListBooking()
        {
            var result = _mapper.Map<List<ResultBookingDto>>(_bookingService.TGetListAll());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetBookingById(int id)
        {
            var bookingEntity = _mapper.Map<GetBookingDto>(_bookingService.TGetById(id));
            if (bookingEntity == null)
            {
                return NotFound();
            }
            return Ok(bookingEntity);
        }

        [HttpPost]
        public IActionResult CreateBooking(CreateBookingDto createBookingDto)
        {

            var bookingEntity = _mapper.Map<Booking>(createBookingDto);
            _bookingService.TAdd(bookingEntity);
            return Ok("Rezervasyon Yapıldı.");
        }

        [HttpPut]
        public IActionResult UpdateBooking(UpdateBookingDto updateBookingDto)
        {
            var bookingEntity = _mapper.Map<Booking>(updateBookingDto);
            if (bookingEntity == null)
            {
                return NotFound();
            }
            _bookingService.TUpdate(bookingEntity);
      
            return Ok("Rezervasyon Güncellendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBooking(int id)
        {
            var bookingEntity = _mapper.Map<Booking>(_bookingService.TGetById(id));
            if (bookingEntity == null)
            {
                return NotFound();
            }
            _bookingService.TDelete(bookingEntity);
            return Ok("Rezervasyon Silindi.");
        }

        }
}
