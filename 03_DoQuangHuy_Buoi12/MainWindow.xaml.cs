using _03_DoQuangHuy_Buoi12.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _03_DoQuangHuy_Buoi12
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MnSaoLuu_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chuc nang Sao luu (chua trien khai).", "Thong bao");
        }

        private void MnPhucHoi_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chuc nang Phuc hoi (chua trien khai).", "Thong bao");
        }

        private void MnDangXuat_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Da dang xuat.", "Thong bao");
        }

        private void MnThoat_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // ── Danh muc ──────────────────────────────────────────────
        private void MnKhoa_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new KhoaView();
            tbStatus.Text = "Dang xem danh sach Khoa";
        }

        private void MnLop_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new LopView();
            tbStatus.Text = "Dang xem danh sach Lop";
        }

        private void MnMonHoc_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new MonHocView();
            tbStatus.Text = "Dang xem danh sach Mon hoc";
        }

        private void MnSinhVien_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new SinhVienView();
            tbStatus.Text = "Dang xem danh sach Sinh vien";
        }

        // ── Quan ly diem ──────────────────────────────────────────
        private void MnNhapDiem_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new NhapDiemView();
            tbStatus.Text = "Nhap diem sinh vien";
        }

        private void MnXemDiemSV_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new XemDiemView();
            tbStatus.Text = "Xem bang diem sinh vien";
        }

        private void MnXemDiemLop_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new XemDiemView();
            tbStatus.Text = "Xem diem theo Lop";
        }

        // ── Bao cao ───────────────────────────────────────────────
        private void MnBaoCaoSV_Click(object sender, RoutedEventArgs e)
        {
            ReportView reportWindow = new ReportView();
            reportWindow.Show();
            tbStatus.Text = "Xem bao cao danh sach sinh vien";
        }

        private void MnBaoCaoSVLop_Click(object sender, RoutedEventArgs e)
        {
            ReportView reportWindow = new ReportView();
            reportWindow.Show();
            tbStatus.Text = "Xem bao cao sinh vien theo lop";
        }
    }
}
