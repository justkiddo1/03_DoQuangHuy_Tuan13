using _03_DoQuangHuy_Buoi12.Report;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.Shared; 
using System.Windows;

namespace _03_DoQuangHuy_Buoi12.Views
{
    public partial class ReportView : Window
    {
        public ReportView() => InitializeComponent();

        private void btn_showreport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MyReport rpt = new MyReport();

                TableLogOnInfo logOnInfo = new TableLogOnInfo();
                logOnInfo.ConnectionInfo.ServerName = @"DESKTOP-ULUEAEE\SQLEXPRESS"; 
                logOnInfo.ConnectionInfo.DatabaseName = "QLSINHVIEN"; 
                logOnInfo.ConnectionInfo.IntegratedSecurity = true;  

                foreach (Table table in rpt.Database.Tables)
                {
                    table.ApplyLogOnInfo(logOnInfo);
                }

                report1.ViewerCore.ReportSource = rpt;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi tải báo cáo: " + ex.Message, "Thông báo lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btn_showreport2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DanhsachSVtheoLop rpt = new DanhsachSVtheoLop();

                TableLogOnInfo logOnInfo = new TableLogOnInfo();
                logOnInfo.ConnectionInfo.ServerName = @"DESKTOP-ULUEAEE\SQLEXPRESS";
                logOnInfo.ConnectionInfo.DatabaseName = "QLSINHVIEN";
                logOnInfo.ConnectionInfo.IntegratedSecurity = true;

                foreach (Table table in rpt.Database.Tables)
                {
                    table.ApplyLogOnInfo(logOnInfo);
                }

                report1.ViewerCore.ReportSource = rpt;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi tải báo cáo: " + ex.Message, "Thông báo lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}