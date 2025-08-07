using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace User.Model.Models.MySocialDB;

[Table("UserTable")]
public partial class UserTable
{
    [Key]
    public int UserId { get; set; }

    [Column("UserSID")]
    [StringLength(100)]
    [Unicode(false)]
    public string? UserSID { get; set; }  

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
