using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using _03_DoQuangHuy_Buoi12.Models;
using _03_DoQuangHuy_Buoi12.Helpers;
using System.Collections.ObjectModel;
using System.Data.SqlClient;

namespace _03_DoQuangHuy_Buoi12.ViewModels
{
    public class SinhVienViewModel : BaseViewModel
    {
        private readonly QLSinhVienContext _db = new QLSinhVienContext();

        private ObservableCollection<SinhVien> _dsSinhVien;
        public ObservableCollection<SinhVien> DS_SinhVien
        {
            get => _dsSinhVien;
            set { _dsSinhVien = value; OnPropertyChanged(); }
        }

        private ObservableCollection<Lop> _dsLop;
        public ObservableCollection<Lop> DS_Lop
        {
            get => _dsLop;
            set { _dsLop = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> DS_GioiTinh { get; } =
            new ObservableCollection<string> { "Nam", "Nữ" };

        private SinhVien _selectedSV;
        public SinhVien SelectedSinhVien
        {
            get => _selectedSV;
            set
            {
                _selectedSV = value;
                OnPropertyChanged();
                if (_selectedSV != null)
                {
                    InputMaSV = _selectedSV.MaSinhVien;
                    InputHoTen = _selectedSV.HoTen;
                    InputGioiTinh = _selectedSV.GioiTinh;
                    InputNgaySinh = _selectedSV.NgaySinh;
                    SelectedMaLop = _selectedSV.MaLop;
                }
            }
        }

        private string _inputMaSV;
        public string InputMaSV
        {
            get => _inputMaSV;
            set { _inputMaSV = value; OnPropertyChanged(); }
        }

        private string _inputHoTen;
        public string InputHoTen
        {
            get => _inputHoTen;
            set { _inputHoTen = value; OnPropertyChanged(); }
        }

        private string _inputGioiTinh = "Nam";
        public string InputGioiTinh
        {
            get => _inputGioiTinh;
            set { _inputGioiTinh = value; OnPropertyChanged(); }
        }

        private DateTime? _inputNgaySinh;
        public DateTime? InputNgaySinh
        {
            get => _inputNgaySinh;
            set { _inputNgaySinh = value; OnPropertyChanged(); }
        }

        private string _selectedMaLop;
        public string SelectedMaLop
        {
            get => _selectedMaLop;
            set { _selectedMaLop = value; OnPropertyChanged(); }
        }

        private bool _isEditing;
        public bool IsEditing
        {
            get => _isEditing;
            set { _isEditing = value; OnPropertyChanged(); }
        }

        public ICommand ThemCommand { get; }
        public ICommand SuaCommand { get; }
        public ICommand XoaCommand { get; }
        public ICommand LuuCommand { get; }
        public ICommand HuyCommand { get; }

        private bool _isNew;

        public SinhVienViewModel()
        {
            ThemCommand = new RelayCommand(_ => BatDauThem());
            SuaCommand = new RelayCommand(_ => BatDauSua(), _ => SelectedSinhVien != null && !IsEditing);
            XoaCommand = new RelayCommand(_ => Xoa(), _ => SelectedSinhVien != null && !IsEditing);
            LuuCommand = new RelayCommand(_ => Luu(), _ => IsEditing);
            HuyCommand = new RelayCommand(_ => Huy(), _ => IsEditing);
            LoadData();
        }


        private void LoadData()
        {
            // sp_Lop_GetAll
            DS_Lop = new ObservableCollection<Lop>(
                _db.Database.SqlQuery<Lop>("EXEC sp_Lop_GetAll").ToList());

            // sp_SinhVien_GetAll
            DS_SinhVien = new ObservableCollection<SinhVien>(
                _db.Database.SqlQuery<SinhVien>("EXEC sp_SinhVien_GetAll").ToList());
        }

        private void BatDauThem() { _isNew = true; IsEditing = true; XoaForm(); }
        private void BatDauSua() { _isNew = false; IsEditing = true; }

        private void Luu()
        {
            if (string.IsNullOrWhiteSpace(InputMaSV))
            {
                MessageBox.Show("Vui lòng nhập Mã sinh viên.", "Thông báo"); return;
            }
            if (string.IsNullOrWhiteSpace(InputHoTen))
            {
                MessageBox.Show("Vui lòng nhập Họ tên.", "Thông báo"); return;
            }

            if (_isNew)
            {
                var pMaSV = new SqlParameter("@MaSinhVien", InputMaSV.Trim());
                var pHoTen = new SqlParameter("@HoTen", InputHoTen.Trim());
                var pGioiTinh = new SqlParameter("@GioiTinh", InputGioiTinh ?? "Nam");
                var pNgaySinh = new SqlParameter("@NgaySinh", (object)InputNgaySinh ?? DBNull.Value);
                var pMaLop = new SqlParameter("@MaLop", (object)SelectedMaLop ?? DBNull.Value);
                var pResult = new SqlParameter("@Result", System.Data.SqlDbType.Int)
                { Direction = System.Data.ParameterDirection.Output };

                // sp_SinhVien_Insert
                _db.Database.ExecuteSqlCommand(
                    "EXEC sp_SinhVien_Insert @MaSinhVien, @HoTen, @GioiTinh, @NgaySinh, @MaLop, @Result OUTPUT",
                    pMaSV, pHoTen, pGioiTinh, pNgaySinh, pMaLop, pResult);

                if ((int)pResult.Value == 1)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            else
            {
                var pMaSV = new SqlParameter("@MaSinhVien", SelectedSinhVien.MaSinhVien);
                var pHoTen = new SqlParameter("@HoTen", InputHoTen.Trim());
                var pGioiTinh = new SqlParameter("@GioiTinh", InputGioiTinh ?? "Nam");
                var pNgaySinh = new SqlParameter("@NgaySinh", (object)InputNgaySinh ?? DBNull.Value);
                var pMaLop = new SqlParameter("@MaLop", (object)SelectedMaLop ?? DBNull.Value);

                // sp_SinhVien_Update
                _db.Database.ExecuteSqlCommand(
                    "EXEC sp_SinhVien_Update @MaSinhVien, @HoTen, @GioiTinh, @NgaySinh, @MaLop",
                    pMaSV, pHoTen, pGioiTinh, pNgaySinh, pMaLop);
            }

            IsEditing = false;
            LoadData();
            XoaForm();
            MessageBox.Show("Lưu thành công!", "Thông báo");
        }

        private void Xoa()
        {
            if (SelectedSinhVien == null) return;
            if (MessageBox.Show($"Xóa sinh viên '{SelectedSinhVien.HoTen}'?",
                "Xác nhận", MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            var pMaSV = new SqlParameter("@MaSinhVien", SelectedSinhVien.MaSinhVien);
            var pResult = new SqlParameter("@Result", System.Data.SqlDbType.Int)
            { Direction = System.Data.ParameterDirection.Output };

            // sp_SinhVien_Delete
            _db.Database.ExecuteSqlCommand(
                "EXEC sp_SinhVien_Delete @MaSinhVien, @Result OUTPUT", pMaSV, pResult);

            if ((int)pResult.Value == 1)
            {
                MessageBox.Show("Không thể xóa! Sinh viên đang có kết quả liên kết.",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadData();
            XoaForm();
            MessageBox.Show("Xóa thành công!", "Thông báo");
        }

        private void Huy() { IsEditing = false; XoaForm(); }

        private void XoaForm()
        {
            InputMaSV = string.Empty;
            InputHoTen = string.Empty;
            InputGioiTinh = "Nam";
            InputNgaySinh = null;
            SelectedMaLop = null;
            SelectedSinhVien = null;
        }
    }
}
