using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_DoQuangHuy_Buoi12.Models
{
    public class Khoa
    {
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }

        public virtual ICollection<Lop> Lops { get; set; }

        public Khoa()
        {
            Lops = new HashSet<Lop>();
        }
    }
}
