using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models
{
    public class UserModel
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; } 
        public bool AcceptTerms { get; set; }
    }
}
