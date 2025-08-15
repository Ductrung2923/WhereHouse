using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using project_V3.Models; 
namespace project_V3
{
    public partial class Abort : Window
    {
        public Abort()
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
                        .Where(o => o.OrderType == "Nhập kho" && o.OrderStatus == "Đã hủy")
                        .Join(context.Products,
                              o => o.ProductId,
                              p => p.ProductId,
                              (o, p) => new
                              {
                                  OrderID = o.OrderId,
                                  PartnerID = o.PartnerId,
                                  ProductID = o.ProductId,
                                  ProductName = p.ProductName,
                                  Description = p.Description,
                                  Quantity = p.Quantity,
                                  UnitPrice = p.UnitPrice,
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

                ProductNameTextBox.Text = selectedRow.ProductName?.ToString();
                DescriptionTextBox.Text = selectedRow.Description?.ToString();
                QuantityTextBox.Text = selectedRow.Quantity?.ToString();
                UnitPriceTextBox.Text = selectedRow.UnitPrice?.ToString();
                IDParrtTextBox.Text = selectedRow.PartnerID?.ToString();
                IDProductTextBox.Text = selectedRow.ProductID?.ToString();
            }
            else
            {
                ProductNameTextBox.Clear();
                DescriptionTextBox.Clear();
                QuantityTextBox.Clear();
                UnitPriceTextBox.Clear();
                IDParrtTextBox.Clear();
                IDProductTextBox.Clear();
            }
        }
    }
}
