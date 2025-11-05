using System;
using System.Collections.Generic;

namespace First_EFCore.Data.Models;

public partial class LoginMaster
{
    public int Id { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public decimal? MobileNo { get; set; }

    public string? Email { get; set; }

    public string? Profile { get; set; }

    public string? Name { get; set; }

    public bool? IsAcive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? CreatedBy { get; set; }
}
