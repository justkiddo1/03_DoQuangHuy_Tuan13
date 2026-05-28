using _03_DoQuangHuy_Buoi12.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace _03_DoQuangHuy_Buoi12.Views
{
    /// <summary>
    /// Interaction logic for ViewInBangDiem.xaml
    /// </summary>
    public partial class ViewInBangDiem : Window
    {
        private string maMon;
        private string namHoc;
        private int hocKy;

        public ViewInBangDiem(string maMon, string namHoc, int hocKy)
        {
            InitializeComponent();
            this.maMon = maMon;
            this.namHoc = namHoc;
            this.hocKy = hocKy;
            LoadReport();
        }

        void LoadReport()
        {
            InBangDiem rpt = new InBangDiem();
            rpt.SetParameterValue("LocMaMon", maMon);
            rpt.SetParameterValue("LocNamHoc", namHoc.PadRight(10));
            rpt.SetParameterValue("LocHocKy", hocKy);

            var ci = new CrystalDecisions.Shared.ConnectionInfo
            {
                ServerName = @"DESKTOP-ULUEAEE\SQLEXPRESS",  
                DatabaseName = "QLSINHVIEN",
                IntegratedSecurity = true
            };

            foreach (CrystalDecisions.CrystalReports.Engine.Table t in rpt.Database.Tables)
            {
                var tli = t.LogOnInfo;
                tli.ConnectionInfo = ci;
                t.ApplyLogOnInfo(tli);
            }

            rpt_bangdiem.ViewerCore.ReportSource = rpt;
        }
    }
}
