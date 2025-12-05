using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRDtoLayer.TestimonialDtos
{
   public class UpdateTestimonialDto
    {
        public int TestimonialId { get; set; }
        public string AuthorName { get; set; }
        public string ImageUrl { get; set; }
        public string Content { get; set; }
        public bool TestimonialStatus { get; set; }

    }
}
