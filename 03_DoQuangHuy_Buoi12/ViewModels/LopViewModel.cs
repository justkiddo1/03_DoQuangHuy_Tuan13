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
    public class LopViewModel : BaseViewModel
    {
        private readonly QLSinhVienContext _db = new QLSinhVienContext();

        private ObservableCollection<Lop> _dsLop;
        public ObservableCollection<Lop> DS_Lop
        {
            get => _dsLop;
            set { _dsLop = value; OnPropertyChanged(); }
        }

        private ObservableCollection<Khoa> _dsKhoa;
        public ObservableCollection<Khoa> DS_Khoa
        {
            get => _dsKhoa;
            set { _dsKhoa = value; OnPropertyChanged(); }
        }

        private Lop _selectedLop;
        public Lop SelectedLop
        {
            get => _selectedLop;
            set
            {
                _selectedLop = value;
                OnPropertyChanged();
                if (_selectedLop != null)
                {
                    InputMaLop = _selectedLop.MaLop;
                    SelectedMaKhoa = _selectedLop.MaKhoa;
                }
            }
        }

        private string _inputMaLop;
        public string InputMaLop
        {
            get => _inputMaLop;
            set { _inputMaLop = value; OnPropertyChanged(); }
        }

        private string _selectedMaKhoa;
        public string SelectedMaKhoa
        {
            get => _selectedMaKhoa;
            set { _selectedMaKhoa = value; OnPropertyChanged(); }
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

        private bool _isNewRecord;

        public LopViewModel()
        {
            ThemCommand = new RelayCommand(_ => BatDauThem());
            SuaCommand = new RelayCommand(_ => BatDauSua(), _ => SelectedLop != null && !IsEditing);
            XoaCommand = new RelayCommand(_ => Xoa(), _ => SelectedLop != null && !IsEditing);
            LuuCommand = new RelayCommand(_ => Luu(), _ => IsEditing);
            HuyCommand = new RelayCommand(_ => Huy(), _ => IsEditing);
            LoadData();
        }


        private void LoadData()
        {
            // sp_Khoa_GetAll
            DS_Khoa = new ObservableCollection<Khoa>(
                _db.Database.SqlQuery<Khoa>("EXEC sp_Khoa_GetAll").ToList());

            // sp_Lop_GetAll
            DS_Lop = new ObservableCollection<Lop>(
                _db.Database.SqlQuery<Lop>("EXEC sp_Lop_GetAll").ToList());
        }

        private void BatDauThem()
        {
            _isNewRecord = true;
            IsEditing = true;
            InputMaLop = string.Empty;
            SelectedMaKhoa = null;
            SelectedLop = null;
        }

        private void BatDauSua()
        {
            _isNewRecord = false;
            IsEditing = true;
        }

        private void Luu()
        {
            if (string.IsNullOrWhiteSpace(InputMaLop))
            {
                MessageBox.Show("Vui lòng nhập Mã lớp.", "Thông báo");
                return;
            }

            if (_isNewRecord)
            {
                var pMa = new SqlParameter("@MaLop", InputMaLop.Trim());
                var pKhoa = new SqlParameter("@MaKhoa", (object)SelectedMaKhoa ?? DBNull.Value);
                var pResult = new SqlParameter("@Result", System.Data.SqlDbType.Int)
                { Direction = System.Data.ParameterDirection.Output };

                // sp_Lop_Insert
                _db.Database.ExecuteSqlCommand(
                    "EXEC sp_Lop_Insert @MaLop, @MaKhoa, @Result OUTPUT",
                    pMa, pKhoa, pResult);

                if ((int)pResult.Value == 1)
                {
                    MessageBox.Show("Mã lớp đã tồn tại!", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            else
            {
                var pMa = new SqlParameter("@MaLop", SelectedLop.MaLop);
                var pKhoa = new SqlParameter("@MaKhoa", (object)SelectedMaKhoa ?? DBNull.Value);

                // sp_Lop_Update
                _db.Database.ExecuteSqlCommand(
                    "EXEC sp_Lop_Update @MaLop, @MaKhoa", pMa, pKhoa);
            }

            IsEditing = false;
            LoadData();
            XoaForm();
            MessageBox.Show("Lưu thành công!", "Thông báo");
        }

        private void Xoa()
        {
            if (SelectedLop == null) return;
            if (MessageBox.Show($"Xóa lớp '{SelectedLop.MaLop}'?",
                "Xác nhận", MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            var pMa = new SqlParameter("@MaLop", SelectedLop.MaLop);
            var pResult = new SqlParameter("@Result", System.Data.SqlDbType.Int)
            { Direction = System.Data.ParameterDirection.Output };

            // sp_Lop_Delete
            _db.Database.ExecuteSqlCommand(
                "EXEC sp_Lop_Delete @MaLop, @Result OUTPUT", pMa, pResult);

            if ((int)pResult.Value == 1)
            {
                MessageBox.Show("Không thể xóa! Lớp đang có sinh viên liên kết.",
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
            InputMaLop = string.Empty;
            SelectedMaKhoa = null;
            SelectedLop = null;
        }
    }
}
