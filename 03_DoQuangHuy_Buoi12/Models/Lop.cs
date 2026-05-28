using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_DoQuangHuy_Buoi12.Models
{
    public class Lop
    {
        public string MaLop { get; set; }
        public string MaKhoa { get; set; }

        public virtual Khoa Khoa { get; set; }
        public virtual ICollection<SinhVien> SinhViens { get; set; }

        public Lop()
        {
            SinhViens = new HashSet<SinhVien>();
        }
    }
}
