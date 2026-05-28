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
using System.Data.SqlClient;

namespace _03_DoQuangHuy_Buoi12.ViewModels
{
    public class NhapDiemRow : BaseViewModel
    {
        public string MaSinhVien { get; set; }
        public string HoTen { get; set; }
        public string MaLop { get; set; }

        private double? _diem;
        public double? Diem
        {
            get => _diem;
            set { _diem = value; OnPropertyChanged(); }
        }
    }

    public class NhapDiemViewModel : BaseViewModel
    {
        private readonly QLSinhVienContext _db = new QLSinhVienContext();

        private ObservableCollection<MonHoc> _dsMonHoc;
        public ObservableCollection<MonHoc> DS_MonHoc
        {
            get => _dsMonHoc;
            set { _dsMonHoc = value; OnPropertyChanged(); }
        }

        private MonHoc _selectedMH;
        public MonHoc SelectedMonHoc
        {
            get => _selectedMH;
            set { _selectedMH = value; OnPropertyChanged(); }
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

        private ObservableCollection<NhapDiemRow> _dsSinhVien;
        public ObservableCollection<NhapDiemRow> DS_SinhVien
        {
            get => _dsSinhVien;
            set { _dsSinhVien = value; OnPropertyChanged(); }
        }

        public ICommand TaiCommand { get; }
        public ICommand LuuCommand { get; }
        public ICommand InBangDiemCommand { get; }

        public NhapDiemViewModel()
        {
            TaiCommand = new RelayCommand(_ => TaiDanhSach());
            LuuCommand = new RelayCommand(_ => LuuDiem(),
                _ => DS_SinhVien != null && DS_SinhVien.Count > 0);

            InBangDiemCommand = new RelayCommand(_ => InBangDiem(),
                _ => SelectedMonHoc != null && SelectedNamHoc != null && SelectedHocKy != null);

            DS_MonHoc = new ObservableCollection<MonHoc>(
                _db.Database.SqlQuery<MonHoc>("EXEC sp_MonHoc_GetAll").ToList());

            DS_SinhVien = new ObservableCollection<NhapDiemRow>();
        }


        private void TaiDanhSach()
        {
            if (SelectedMonHoc == null || SelectedNamHoc == null || SelectedHocKy == null)
            {
                MessageBox.Show("Vui long chon day du Mon hoc, Nam hoc va Hoc ky.", "Thong bao");
                return;
            }

            var pMaMH = new SqlParameter("@MaMonHoc", SelectedMonHoc.MaMonHoc);
            var pNamHoc = new SqlParameter("@NamHoc", SelectedNamHoc.PadRight(10));
            var pHocKy = new SqlParameter("@HocKy", SelectedHocKy.Value);

            // sp_KetQua_GetByMonHocHocKy
            var rows = _db.Database
                .SqlQuery<NhapDiemRow>(
                    "EXEC sp_KetQua_GetByMonHocHocKy @MaMonHoc, @NamHoc, @HocKy",
                    pMaMH, pNamHoc, pHocKy)
                .ToList();

            DS_SinhVien = new ObservableCollection<NhapDiemRow>(rows);
        }

        private void LuuDiem()
        {
            if (SelectedMonHoc == null || SelectedNamHoc == null || SelectedHocKy == null)
                return;

            string namHoc = SelectedNamHoc.PadRight(10);
            int hocKy = SelectedHocKy.Value;
            string maMH = SelectedMonHoc.MaMonHoc;

            foreach (var row in DS_SinhVien)
            {
                if (!row.Diem.HasValue) continue; 

                var pMaSV = new SqlParameter("@MaSinhVien", row.MaSinhVien);
                var pMaMH = new SqlParameter("@MaMonHoc", maMH);
                var pNamHoc = new SqlParameter("@NamHoc", namHoc);
                var pHocKy = new SqlParameter("@HocKy", hocKy);
                var pDiem = new SqlParameter("@Diem", row.Diem.Value);

                // sp_KetQua_Upsert (them moi hoac cap nhat)
                _db.Database.ExecuteSqlCommand(
                    "EXEC sp_KetQua_Upsert @MaSinhVien, @MaMonHoc, @NamHoc, @HocKy, @Diem",
                    pMaSV, pMaMH, pNamHoc, pHocKy, pDiem);
            }

            MessageBox.Show("Luu diem thanh cong!", "Thong bao");
        }

        private void InBangDiem()
        {
            if (SelectedMonHoc == null || SelectedNamHoc == null || SelectedHocKy == null)
            {
                MessageBox.Show("Vui long chon day du Mon hoc, Nam hoc va Hoc ky.", "Thong bao");
                return;
            }

            var frm = new _03_DoQuangHuy_Buoi12.Views.ViewInBangDiem(
                SelectedMonHoc.MaMonHoc,   
                SelectedNamHoc,
                SelectedHocKy.Value
            );
            frm.ShowDialog();
        }
    }
}
