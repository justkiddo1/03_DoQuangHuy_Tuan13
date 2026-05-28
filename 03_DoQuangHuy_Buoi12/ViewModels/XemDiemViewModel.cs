using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using _03_DoQuangHuy_Buoi12.Models;
using _03_DoQuangHuy_Buoi12.Helpers;
using System.Data.Entity;
using System.Data.SqlClient;

namespace _03_DoQuangHuy_Buoi12.ViewModels
{
    public class XemDiemRow
    {
        public int STT { get; set; }
        public string MaMH { get; set; }
        public string TenMonHoc { get; set; }
        public int? SoTC { get; set; }
        public double? Diem { get; set; }

        public string DiemChu
        {
            get
            {
                if (!Diem.HasValue) return "";
                double d = Diem.Value;
                if (d >= 8.5) return "A";
                if (d >= 7.0) return "B";
                if (d >= 5.5) return "C";
                if (d >= 4.0) return "D";
                return "F";
            }
        }
    }

    internal class KetQuaDto
    {
        public string MaSinhVien { get; set; }
        public string MaMonHoc { get; set; }
        public string TenMonHoc { get; set; }
        public int? SoTC { get; set; }
        public string NamHoc { get; set; }
        public int HocKy { get; set; }
        public double? Diem { get; set; }
    }

    public class XemDiemViewModel : BaseViewModel
    {
        private readonly QLSinhVienContext _db = new QLSinhVienContext();

        private string _inputMaSV;
        public string InputMaSV
        {
            get => _inputMaSV;
            set { _inputMaSV = value; OnPropertyChanged(); }
        }

        private string _hoTen;
        public string HoTen
        {
            get => _hoTen;
            set { _hoTen = value; OnPropertyChanged(); }
        }

        private string _lop;
        public string Lop
        {
            get => _lop;
            set { _lop = value; OnPropertyChanged(); }
        }

        public List<string> DS_NamHoc { get; } = new List<string>
            { "2022-2023", "2023-2024", "2024-2025", "2025-2026" };

        private string _selectedNamHoc;
        public string SelectedNamHoc
        {
            get => _selectedNamHoc;
            set { _selectedNamHoc = value; OnPropertyChanged(); }
        }

        public List<int> DS_HocKy { get; } = new List<int> { 1, 2, 3 };

        private int? _selectedHocKy;
        public int? SelectedHocKy
        {
            get => _selectedHocKy;
            set { _selectedHocKy = value; OnPropertyChanged(); }
        }

        private ObservableCollection<XemDiemRow> _bangDiem;
        public ObservableCollection<XemDiemRow> BangDiem
        {
            get => _bangDiem;
            set { _bangDiem = value; OnPropertyChanged(); }
        }

        private string _tongTC;
        public string TongTC
        {
            get => _tongTC;
            set { _tongTC = value; OnPropertyChanged(); }
        }

        private string _gpa;
        public string GPA
        {
            get => _gpa;
            set { _gpa = value; OnPropertyChanged(); }
        }

        private string _xepLoai;
        public string XepLoai
        {
            get => _xepLoai;
            set { _xepLoai = value; OnPropertyChanged(); }
        }

        public ICommand TimCommand { get; }
        public ICommand XemBangCommand { get; }

        private SinhVien _sv;

        public XemDiemViewModel()
        {
            TimCommand = new RelayCommand(_ => TimSinhVien());
            XemBangCommand = new RelayCommand(_ => XemBangDiem(),
                _ => !string.IsNullOrEmpty(HoTen) && SelectedNamHoc != null && SelectedHocKy != null);

            BangDiem = new ObservableCollection<XemDiemRow>();
        }

        private void TimSinhVien()
        {
            if (string.IsNullOrWhiteSpace(InputMaSV))
            {
                MessageBox.Show("Vui long nhap Ma sinh vien.", "Thong bao"); return;
            }

            var pMaSV = new SqlParameter("@MaSinhVien", InputMaSV.Trim());

            // sp_SinhVien_GetByID
            var list = _db.Database
                .SqlQuery<SinhVien>("EXEC sp_SinhVien_GetByID @MaSinhVien", pMaSV)
                .ToList();

            _sv = list.FirstOrDefault();
            if (_sv == null)
            {
                MessageBox.Show("Khong tim thay sinh vien.", "Thong bao");
                HoTen = ""; Lop = "";
                return;
            }

            HoTen = _sv.HoTen;
            Lop = _sv.MaLop;
            BangDiem.Clear();
            TongTC = ""; GPA = ""; XepLoai = "";
        }

        private void XemBangDiem()
        {
            if (_sv == null) { MessageBox.Show("Hay tim sinh vien truoc.", "Thong bao"); return; }
            if (SelectedNamHoc == null || SelectedHocKy == null)
            {
                MessageBox.Show("Vui long chon Nam hoc va Hoc ky.", "Thong bao"); return;
            }

            var pMaSV = new SqlParameter("@MaSinhVien", _sv.MaSinhVien);
            var pNamHoc = new SqlParameter("@NamHoc", SelectedNamHoc.PadRight(10));
            var pHocKy = new SqlParameter("@HocKy", SelectedHocKy.Value);

            // sp_KetQua_GetBySinhVien
            var ketQuas = _db.Database
                .SqlQuery<KetQuaDto>(
                    "EXEC sp_KetQua_GetBySinhVien @MaSinhVien, @NamHoc, @HocKy",
                    pMaSV, pNamHoc, pHocKy)
                .ToList();

            BangDiem.Clear();
            int stt = 1;
            foreach (var kq in ketQuas)
            {
                BangDiem.Add(new XemDiemRow
                {
                    STT = stt++,
                    MaMH = kq.MaMonHoc,
                    TenMonHoc = kq.TenMonHoc,
                    SoTC = kq.SoTC,
                    Diem = kq.Diem
                });
            }

            var coDiem = BangDiem.Where(r => r.Diem.HasValue && r.SoTC.HasValue).ToList();
            if (coDiem.Any())
            {
                int totalTC = coDiem.Sum(r => r.SoTC.Value);
                double tongDiem = coDiem.Sum(r => r.Diem.Value * r.SoTC.Value);
                double gpa = totalTC > 0 ? tongDiem / totalTC : 0;

                TongTC = totalTC.ToString();
                GPA = gpa.ToString("F2");
                XepLoai = gpa >= 8.5 ? "Xuat sac"
                        : gpa >= 7.0 ? "Gioi"
                        : gpa >= 5.5 ? "Kha"
                        : gpa >= 4.0 ? "Trung binh"
                        : "Yeu";
            }
            else
            {
                TongTC = "0"; GPA = "0.00"; XepLoai = "";
            }
        }
    }
}
