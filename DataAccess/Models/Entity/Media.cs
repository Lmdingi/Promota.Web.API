using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Entity
{
    public class Media
    {
        public string Id { get; set; }
        public string? BannerUrl { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? ProfilePicUrl { get; set; }
    }
}
