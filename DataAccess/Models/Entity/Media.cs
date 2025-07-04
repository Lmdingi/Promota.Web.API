using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Entity
{
    public class Media
    {
        public int Id { get; set; }
        public string? ThumbnailImageBase64 { get; set; }
        public string? CoverImageBase64 { get; set; }
    }
}
