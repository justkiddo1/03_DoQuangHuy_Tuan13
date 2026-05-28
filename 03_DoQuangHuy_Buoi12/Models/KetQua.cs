using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_DoQuangHuy_Buoi12.Models
{
    public class KetQua
    {
        public string MaSinhVien { get; set; }
        public string MaMonHoc { get; set; }
        public string NamHoc { get; set; }
        public int HocKy { get; set; }
        public double Diem { get; set; }

        public virtual SinhVien SinhVien { get; set; }
        public virtual MonHoc MonHoc { get; set; }
    }
}
