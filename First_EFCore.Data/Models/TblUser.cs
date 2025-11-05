using System;
using System.Collections.Generic;

namespace First_EFCore.Data.Models;

public partial class TblUser
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public DateOnly? Date { get; set; }

    public string? Email { get; set; }

    public string? Gender { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? Createdon { get; set; }

    public int? CreatedBy { get; set; }
}
