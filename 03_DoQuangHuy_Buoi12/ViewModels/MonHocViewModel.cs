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
    public class MonHocViewModel : BaseViewModel
    {
        private readonly QLSinhVienContext _db = new QLSinhVienContext();

        public List<string> DS_TinhChat { get; } = new List<string> { "Bat buoc", "Tu chon" };

        private ObservableCollection<MonHoc> _dsMonHoc;
        public ObservableCollection<MonHoc> DS_MonHoc
        {
            get => _dsMonHoc;
            set { _dsMonHoc = value; OnPropertyChanged(); }
        }

        private MonHoc _selected;
        public MonHoc SelectedMonHoc
        {
            get => _selected;
            set
            {
                _selected = value;
                OnPropertyChanged();
                if (_selected != null)
                {
                    InputMa = _selected.MaMonHoc;
                    InputTen = _selected.TenMonHoc;
                    InputSoTC = _selected.SoTC?.ToString() ?? "";
                    InputTinhChat = _selected.TinhChat;
                }
            }
        }

        private string _inputMa;
        public string InputMa
        {
            get => _inputMa;
            set { _inputMa = value; OnPropertyChanged(); }
        }

        private string _inputTen;
        public string InputTen
        {
            get => _inputTen;
            set { _inputTen = value; OnPropertyChanged(); }
        }

        private string _inputSoTC;
        public string InputSoTC
        {
            get => _inputSoTC;
            set { _inputSoTC = value; OnPropertyChanged(); }
        }

        private string _inputTinhChat = "Bat buoc";
        public string InputTinhChat
        {
            get => _inputTinhChat;
            set { _inputTinhChat = value; OnPropertyChanged(); }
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

        public MonHocViewModel()
        {
            ThemCommand = new RelayCommand(_ => BatDauThem());
            SuaCommand = new RelayCommand(_ => BatDauSua(), _ => SelectedMonHoc != null && !IsEditing);
            XoaCommand = new RelayCommand(_ => Xoa(), _ => SelectedMonHoc != null && !IsEditing);
            LuuCommand = new RelayCommand(_ => Luu(), _ => IsEditing);
            HuyCommand = new RelayCommand(_ => Huy(), _ => IsEditing);
            LoadData();
        }

        private void LoadData()
        {
            // sp_MonHoc_GetAll
            DS_MonHoc = new ObservableCollection<MonHoc>(
                _db.Database.SqlQuery<MonHoc>("EXEC sp_MonHoc_GetAll").ToList());
        }

        private void BatDauThem() { _isNew = true; IsEditing = true; XoaForm(); }
        private void BatDauSua() { _isNew = false; IsEditing = true; }

        private void Luu()
        {
            if (string.IsNullOrWhiteSpace(InputMa))
            {
                MessageBox.Show("Vui long nhap Ma mon hoc.", "Thong bao"); return;
            }
            if (!int.TryParse(InputSoTC, out int soTC) || soTC <= 0)
            {
                MessageBox.Show("So tin chi phai la so nguyen duong.", "Thong bao"); return;
            }

            if (_isNew)
            {
                var pMa = new SqlParameter("@MaMonHoc", InputMa.Trim());
                var pTen = new SqlParameter("@TenMonHoc", InputTen ?? "");
                var pSoTC = new SqlParameter("@SoTC", soTC);
                var pTC = new SqlParameter("@TinhChat", InputTinhChat ?? "");
                var pResult = new SqlParameter("@Result", System.Data.SqlDbType.Int)
                { Direction = System.Data.ParameterDirection.Output };

                // sp_MonHoc_Insert
                _db.Database.ExecuteSqlCommand(
                    "EXEC sp_MonHoc_Insert @MaMonHoc, @TenMonHoc, @SoTC, @TinhChat, @Result OUTPUT",
                    pMa, pTen, pSoTC, pTC, pResult);

                if ((int)pResult.Value == 1)
                {
                    MessageBox.Show("Ma mon hoc da ton tai!", "Loi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            else
            {
                var pMa = new SqlParameter("@MaMonHoc", SelectedMonHoc.MaMonHoc);
                var pTen = new SqlParameter("@TenMonHoc", InputTen ?? "");
                var pSoTC = new SqlParameter("@SoTC", soTC);
                var pTC = new SqlParameter("@TinhChat", InputTinhChat ?? "");

                // sp_MonHoc_Update
                _db.Database.ExecuteSqlCommand(
                    "EXEC sp_MonHoc_Update @MaMonHoc, @TenMonHoc, @SoTC, @TinhChat",
                    pMa, pTen, pSoTC, pTC);
            }

            IsEditing = false;
            LoadData();
            XoaForm();
            MessageBox.Show("Luu thanh cong!", "Thong bao");
        }

        private void Xoa()
        {
            if (SelectedMonHoc == null) return;
            if (MessageBox.Show($"Xoa mon '{SelectedMonHoc.TenMonHoc}'?",
                "Xac nhan", MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            var pMa = new SqlParameter("@MaMonHoc", SelectedMonHoc.MaMonHoc);
            var pResult = new SqlParameter("@Result", System.Data.SqlDbType.Int)
            { Direction = System.Data.ParameterDirection.Output };

            // sp_MonHoc_Delete
            _db.Database.ExecuteSqlCommand(
                "EXEC sp_MonHoc_Delete @MaMonHoc, @Result OUTPUT", pMa, pResult);

            if ((int)pResult.Value == 1)
            {
                MessageBox.Show("Khong the xoa! Mon hoc da co ket qua lien ket.",
                    "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadData();
            XoaForm();
            MessageBox.Show("Xoa thanh cong!", "Thong bao");
        }

        private void Huy() { IsEditing = false; XoaForm(); }

        private void XoaForm()
        {
            InputMa = "";
            InputTen = "";
            InputSoTC = "";
            InputTinhChat = "Bat buoc";
            SelectedMonHoc = null;
        }
    }
}
