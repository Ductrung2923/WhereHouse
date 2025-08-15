using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using project_V3.Models;

namespace project_V3
{
    public partial class ProsessingOutbound : Window
    {
        private readonly SwpV12Context _context;

        public ProsessingOutbound()
        {
            InitializeComponent();
            _context = new SwpV12Context();
            LoadData();
            ListOutboundCPXDataGrid.SelectionChanged += ListOutboundCPXDataGrid_SelectionChanged;
        }

        private void LoadData()
        {
            try
            {
                var outboundOrders = _context.Orders
                    .Where(o => o.OrderType == "Xuất kho" && o.OrderStatus == "Đang xử lý")
                    .Select(o => new
                    {
                        o.OrderId,
                        o.PartnerId,
                        o.ProductId,
                        ProductName = o.Product.ProductName,
                        Description = o.Product.Description,
                        Quantity = o.Product.Quantity,
                        UnitPrice = o.Product.UnitPrice,
                        o.ZoneId
                    })
                    .ToList();

                ListOutboundCPXDataGrid.ItemsSource = outboundOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load dữ liệu: {ex.Message}");
            }
        }

        private void ListOutboundCPXDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListOutboundCPXDataGrid.SelectedItem is null)
            {
                ClearTextBoxes();
                return;
            }

            dynamic row = ListOutboundCPXDataGrid.SelectedItem;

            ProductNameTextBox.Text = row.ProductName ?? "";
            DescriptionTextBox.Text = row.Description ?? "";
            QuantityTextBox.Text = row.Quantity?.ToString() ?? "";
            UnitPriceTextBox.Text = row.UnitPrice?.ToString() ?? "";
            IDParrtTextBox.Text = row.PartnerId?.ToString() ?? "";
            IDProductTextBox.Text = row.ProductId?.ToString() ?? "";
            IDZoneTextBox.Text = row.ZoneId?.ToString() ?? "";
        }

        private void ClearTextBoxes()
        {
            ProductNameTextBox.Clear();
            DescriptionTextBox.Clear();
            QuantityTextBox.Clear();
            UnitPriceTextBox.Clear();
            IDParrtTextBox.Clear();
            IDProductTextBox.Clear();
            IDZoneTextBox.Clear();
        }
    }
}
