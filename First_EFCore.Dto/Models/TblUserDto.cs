using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace First_EFCore.Dto.Models
{
    public class TblUserDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateOnly? Date { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
    }
}
