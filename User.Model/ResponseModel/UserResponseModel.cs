using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace User.Model.ResponseModel
{
    public class UserResponseModel: Profile
    {
        [Column("UserSID")]
        [StringLength(100)]
        [Unicode(false)]
        public string? UserSID { get; set; }   

        [StringLength(100)]
        [Unicode(false)]
        public string? UserName { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? Email { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? PhoneNumber { get; set; }

        public int Age { get; set; }
        public int? status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
    }
}
