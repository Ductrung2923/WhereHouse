using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using project_V3.Models; 
namespace project_V3
{
    public partial class ApproveOutbound : Window
    {
        public ApproveOutbound()
        {
            InitializeComponent();
            LoadData();
            ListInboundCPXDataGrid.SelectionChanged += OutboundDataGrid_SelectionChanged;
        }

        private void LoadData()
        {
            try
            {
                using (var context = new SwpV12Context())
                {
                    var data = context.Orders
                        .Where(o => o.OrderType == "Xuất kho" && o.OrderStatus == "Đã phê duyệt")
                        .Select(o => new
                        {
                            o.OrderId,
                            o.PartnerId,
                            o.ProductId,
                            o.Product.ProductName,
                            o.Product.Description,
                            o.Product.Quantity,
                            o.Product.UnitPrice,
                            o.OrderType,
                            o.OrderStatus,
                            o.CreatedAt,
                            o.UpdatedAt,
                            o.ZoneId
                        })
                        .ToList();

                    ListInboundCPXDataGrid.ItemsSource = data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void OutboundDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListInboundCPXDataGrid.SelectedItem != null)
            {
                dynamic selectedRow = ListInboundCPXDataGrid.SelectedItem;

                ProductNameTextBox.Text = selectedRow.ProductName ?? "";
                DescriptionTextBox.Text = selectedRow.Description ?? "";
                QuantityTextBox.Text = selectedRow.Quantity?.ToString() ?? "";
                UnitPriceTextBox.Text = selectedRow.UnitPrice != null
                    ? Convert.ToDecimal(selectedRow.UnitPrice).ToString("C")
                    : "";
                IDParrtTextBox.Text = selectedRow.PartnerId ?? "";
                IDProductTextBox.Text = selectedRow.ProductId ?? "";
                IDZoneTextBox.Text = selectedRow.ZoneId ?? "";
            }
            else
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
}
