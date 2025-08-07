using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User.Model.RequestModel
{
    public  class UserRequestModel
    {
        //[Column("UserSID")]
        //[StringLength(100)]
        //[Unicode(false)]
        //public string? UserSid { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? UserName { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? Password { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? Email { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? PhoneNumber { get; set; }

        public int? Age { get; set; }
        public int? status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
    }
}
