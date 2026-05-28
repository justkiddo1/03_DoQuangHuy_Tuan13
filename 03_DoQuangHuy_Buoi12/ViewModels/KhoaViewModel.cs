using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using _03_DoQuangHuy_Buoi12.Helpers;
using _03_DoQuangHuy_Buoi12.Models;

namespace _03_DoQuangHuy_Buoi12.ViewModels
{
    public class KhoaViewModel : BaseViewModel
    {
        private readonly QLSinhVienContext _db = new QLSinhVienContext();

        private ObservableCollection<Khoa> _dsKhoa;
        public ObservableCollection<Khoa> DS_Khoa
        {
            get => _dsKhoa;
            set { _dsKhoa = value; OnPropertyChanged(); }
        }

        private Khoa _selectedKhoa;
        public Khoa SelectedKhoa
        {
            get => _selectedKhoa;
            set
            {
                _selectedKhoa = value;
                OnPropertyChanged();
                if (_selectedKhoa != null)
                {
                    InputMaKhoa = _selectedKhoa.MaKhoa;
                    InputTenKhoa = _selectedKhoa.TenKhoa;
                }
            }
        }

        private string _inputMaKhoa;
        public string InputMaKhoa
        {
            get => _inputMaKhoa;
            set { _inputMaKhoa = value; OnPropertyChanged(); }
        }

        private string _inputTenKhoa;
        public string InputTenKhoa
        {
            get => _inputTenKhoa;
            set { _inputTenKhoa = value; OnPropertyChanged(); }
        }

        public ICommand ThemCommand { get; }
        public ICommand SuaCommand { get; }
        public ICommand XoaCommand { get; }

        public KhoaViewModel()
        {
            ThemCommand = new RelayCommand(_ => Them());
            SuaCommand = new RelayCommand(_ => Sua(), _ => SelectedKhoa != null);
            XoaCommand = new RelayCommand(_ => Xoa(), _ => SelectedKhoa != null);
            LoadData();
        }


        private void LoadData()
        {
            // sp_Khoa_GetAll
            DS_Khoa = new ObservableCollection<Khoa>(
                _db.Database.SqlQuery<Khoa>("EXEC sp_Khoa_GetAll").ToList());
        }

        private void Them()
        {
            if (string.IsNullOrWhiteSpace(InputMaKhoa))
            {
                MessageBox.Show("Vui lòng nhập Mã khoa.", "Thông báo");
                return;
            }

            var pMa = new SqlParameter("@MaKhoa", InputMaKhoa.Trim());
            var pTen = new SqlParameter("@TenKhoa", InputTenKhoa ?? "");
            var pResult = new SqlParameter("@Result", System.Data.SqlDbType.Int)
            { Direction = System.Data.ParameterDirection.Output };

            // sp_Khoa_Insert
            _db.Database.ExecuteSqlCommand(
                "EXEC sp_Khoa_Insert @MaKhoa, @TenKhoa, @Result OUTPUT",
                pMa, pTen, pResult);

            int result = (int)pResult.Value;
            if (result == 1)
            {
                MessageBox.Show("Mã khoa đã tồn tại!", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadData();
            XoaForm();
            MessageBox.Show("Thêm thành công!", "Thông báo");
        }

        private void Sua()
        {
            if (SelectedKhoa == null) return;
            if (string.IsNullOrWhiteSpace(InputTenKhoa))
            {
                MessageBox.Show("Vui lòng nhập Tên khoa.", "Thông báo");
                return;
            }

            var pMa = new SqlParameter("@MaKhoa", SelectedKhoa.MaKhoa);
            var pTen = new SqlParameter("@TenKhoa", InputTenKhoa.Trim());

            // sp_Khoa_Update
            _db.Database.ExecuteSqlCommand(
                "EXEC sp_Khoa_Update @MaKhoa, @TenKhoa", pMa, pTen);

            LoadData();
            XoaForm();
            MessageBox.Show("Cập nhật thành công!", "Thông báo");
        }

        private void Xoa()
        {
            if (SelectedKhoa == null) return;
            if (MessageBox.Show($"Xóa khoa '{SelectedKhoa.MaKhoa}'?",
                "Xác nhận", MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            var pMa = new SqlParameter("@MaKhoa", SelectedKhoa.MaKhoa);
            var pResult = new SqlParameter("@Result", System.Data.SqlDbType.Int)
            { Direction = System.Data.ParameterDirection.Output };

            // sp_Khoa_Delete
            _db.Database.ExecuteSqlCommand(
                "EXEC sp_Khoa_Delete @MaKhoa, @Result OUTPUT", pMa, pResult);

            int result = (int)pResult.Value;
            if (result == 1)
            {
                MessageBox.Show("Không thể xóa! Khoa đang có lớp liên kết.",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadData();
            XoaForm();
            MessageBox.Show("Xóa thành công!", "Thông báo");
        }

        private void XoaForm()
        {
            InputMaKhoa = string.Empty;
            InputTenKhoa = string.Empty;
            SelectedKhoa = null;
        }
    }
}
