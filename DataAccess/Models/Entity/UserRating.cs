using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Entity
{
    public class UserRating
    {
        public string RaterId { get; set; }
        public User Rater { get; set; }

        public string RatedUserId { get; set; }
        public User RatedUser { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }
        public DateTime RatedAt { get; set; }
    }

}
