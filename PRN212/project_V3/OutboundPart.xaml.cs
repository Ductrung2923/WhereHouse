using Microsoft.EntityFrameworkCore;
using project_V3.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for OutboundPart.xaml
    /// </summary>
    public partial class OutboundPart : Window
    {
        private int? partnerId;
        public OutboundPart(int? partnerId)
        {
            InitializeComponent();
            this.partnerId = partnerId;
            LoadData();
            outboundDataGrid.SelectionChanged += OutboundDataGrid_SelectionChanged;
        }

        private void LoadData()
        {
            try
            {
                using (var context = new SwpV12Context())
                {
                    var data = context.Orders
                        .Where(o => o.OrderType == "Nhập kho"
                                    && o.OrderStatus == "Hoàn thành"
                                    && o.PartnerId == partnerId)
                        .Include(o => o.Product)
                        .Select(o => new
                        {
                            o.OrderId,
                            o.PartnerId,
                            o.ProductId,
                            ProductName = o.Product.ProductName,
                            Description = o.Product.Description,
                            Quantity = o.Product.Quantity,
                            UnitPrice = o.Product.UnitPrice,
                            o.OrderType,
                            o.OrderStatus,
                            o.CreatedAt,
                            o.UpdatedAt,
                            o.ZoneId
                        })
                        .ToList();

                    outboundDataGrid.ItemsSource = data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void OutboundDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (outboundDataGrid.SelectedItem != null)
            {
                dynamic selectedRow = outboundDataGrid.SelectedItem;

                PartnerIDTextBox.Text = selectedRow.PartnerId.ToString();
                ProductIDTextBox.Text = selectedRow.ProductId.ToString();
                ProductNameTextBox.Text = selectedRow.ProductName;
                DescriptionTextBox.Text = selectedRow.Description;
                QuantityTextBox.Text = selectedRow.Quantity.ToString();
                UnitPriceTextBox.Text = selectedRow.UnitPrice.ToString();
                ZoneTextBox.Text = selectedRow.ZoneId.ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int PartnerID = int.Parse(PartnerIDTextBox.Text);
            string ProductName = ProductNameTextBox.Text;
            string description = DescriptionTextBox.Text;

            int quantityUser = int.Parse(QuantityTextBox.Text);
            int productID = int.Parse(ProductIDTextBox.Text);
            int ZoneID = int.Parse(ZoneTextBox.Text);

            decimal oldPrice = GetUnitPriceByID(productID);
            int quantityProduct = GetQuantityByProID(productID);

            if (quantityUser > quantityProduct)
            {
                MessageBox.Show("Khối lượng hàng xuất nhiều hơn khối lượng bạn đang có!!!");
                return;
            }

            using (var context = new SwpV12Context())
            {
                if (quantityUser == quantityProduct)
                {
                    // xuất hết
                    var order = context.Orders.FirstOrDefault(o => o.ProductId == productID);
                    if (order != null)
                    {
                        order.OrderType = "Xuất kho";
                        order.OrderStatus = "Chờ phê duyệt";
                        context.SaveChanges();
                    }
                }
                else
                {
                    // tạo đơn hàng mới
                    decimal newPrice = (quantityUser * oldPrice) / quantityProduct;

                    // Thêm product mới cho đơn hàng mới
                    var newProduct = new Product
                    {
                        ProductName = ProductName,
                        Description = description,
                        Quantity = quantityUser,
                        UnitPrice = newPrice
                    };
                    context.Products.Add(newProduct);
                    context.SaveChanges();

                    // Thêm order mới
                    var newOrder = new Order
                    {
                        PartnerId = PartnerID,
                        ProductId = newProduct.ProductId,
                        OrderType = "Xuất kho",
                        OrderStatus = "Chờ phê duyệt",
                        ZoneId = ZoneID,
                        CreatedAt = DateTime.Now
                    };
                    context.Orders.Add(newOrder);

                    // Cập nhật đơn hàng cũ
                    var oldOrder = context.Orders.FirstOrDefault(o => o.ProductId == productID);
                    if (oldOrder != null)
                    {
                        oldOrder.OrderType = "Nhập kho";
                        oldOrder.OrderStatus = "Hoàn thành";
                    }

                    // Cập nhật product cũ
                    var oldProduct = context.Products.FirstOrDefault(p => p.ProductId == productID);
                    if (oldProduct != null)
                    {
                        oldProduct.Quantity = quantityProduct - quantityUser;
                        oldProduct.UnitPrice = oldPrice - newPrice;
                    }

                    context.SaveChanges();
                }
            }

            // Clear form và load lại dữ liệu
            PartnerIDTextBox.Text = "";
            ProductIDTextBox.Text = "";
            ZoneTextBox.Text = "";
            ProductNameTextBox.Text = "";
            DescriptionTextBox.Text = "";
            QuantityTextBox.Text = "";
            UnitPriceTextBox.Text = "";

            LoadData();
        }

        private int GetQuantityByProID(int productId)
        {
            using (var context = new SwpV12Context())
            {
                var product = context.Products.FirstOrDefault(p => p.ProductId == productId);
                return product?.Quantity ?? 0;
            }
        }

        private decimal GetUnitPriceByID(int productId)
        {
            using (var context = new SwpV12Context())
            {
                var product = context.Products.FirstOrDefault(p => p.ProductId == productId);
                return product?.UnitPrice ?? 0;
            }
        }
    }
}
