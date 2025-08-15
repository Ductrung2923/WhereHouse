using LiveCharts;
using Microsoft.EntityFrameworkCore;
using project_V3.Models;
using System.Linq;
using System.Windows;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for HomeCenter.xaml
    /// </summary>
    public partial class HomeCenter : Window
    {
        private readonly SwpV12Context _context;

        public HomeCenter()
        {
            InitializeComponent();
            _context = new SwpV12Context();
            DataContext = new ChartViewModel();
        }

        // ------------------ Button click handlers ------------------
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var updateZoneInWindow = new updateZoneIn();
            updateZoneInWindow.Show();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var processingInbound = new ProcessingInbound();
            processingInbound.Show();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var completeInbound = new CompleteInbound();
            completeInbound.Show();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            var abort = new Abort();
            abort.Show();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            var prosessingOutbound = new ProsessingOutbound();
            prosessingOutbound.Show();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            var completeOutbound = new CompleteOutbound();
            completeOutbound.Show();
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            var confirmOutbound = new ConfirmOutbound();
            confirmOutbound.Show();
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            var approveInbound = new ApproveInbound();
            approveInbound.Show();
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            var approveOutbound = new ApproveOutbound();
            approveOutbound.Show();
        }

        private void Button_Click_10(object sender, RoutedEventArgs e)
        {
            var userCenter = new UserCenter();
            userCenter.Show();
        }

        private void Button_Click_11(object sender, RoutedEventArgs e)
        {
            var zone = new Zone();
            zone.Show();
        }

        private void Button_Click_12(object sender, RoutedEventArgs e)
        {
            var isactive = new Isactive();
            isactive.Show();
        }

        // ---------------- Logout_Click ----------------
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var login = new Login();
            login.Show();
            this.Close(); // bây giờ hợp lệ
        }

        private void CartesianChart_Loaded(object sender, RoutedEventArgs e)
        {
            // Nếu cần xử lý khi chart load
        }
    }

    // ------------------ ViewModel cho Chart ------------------
    public class ChartViewModel
    {
        public ChartValues<double> NhapKho { get; set; }
        public ChartValues<double> XuatKho { get; set; }
        public string[] Labels { get; set; }

        public ChartViewModel()
        {
            NhapKho = new ChartValues<double>();
            XuatKho = new ChartValues<double>();
            Labels = new[] { "Khu vực A1", "Khu vực A2", "Khu vực B1", "Khu vực B2", "Khu vực C1", "Khu vực C2" };
            LoadData();
        }

        private void LoadData()
        {
            using (var context = new SwpV12Context())
            {
                var data = context.Warehouses
                    .Include(w => w.WarehouseZones)
                    .ThenInclude(z => z.Orders)
                    .SelectMany(w => w.WarehouseZones.Select(z => new
                    {
                        w.WarehouseName,
                        z.ZoneName,
                        CompletedInboundOrders = z.Orders.Count(o => o.OrderType == "Nhập kho" && o.OrderStatus == "Hoàn thành"),
                        CompletedOutboundOrders = z.Orders.Count(o => o.OrderType == "Xuất kho" && o.OrderStatus == "Hoàn thành")
                    }))
                    .OrderBy(x => x.WarehouseName)
                    .ThenBy(x => x.ZoneName)
                    .ToList();

                NhapKho.Clear();
                XuatKho.Clear();

                foreach (var item in data)
                {
                    NhapKho.Add(item.CompletedInboundOrders);
                    XuatKho.Add(item.CompletedOutboundOrders);
                }
            }
        }
    }
}
