using Microsoft.Data.SqlClient;
using project_V3.Models;
using System;
using System.Collections.Generic;
using System.Data;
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
using Microsoft.EntityFrameworkCore;
using project_V3.Models;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for CompleteInbound.xaml
    /// </summary>
    public partial class CompleteInbound : Window
    {
        public CompleteInbound()
        {
            InitializeComponent();
            LoadData();
            ListInboundCPXDataGrid.SelectionChanged += OutboundDataGrid_SelectionChanged;
        }

        private string partnerName;
        private string contactName;
        private string phoneNumber;
        private string address;
        private string CreatedAt;


        private void LoadData()
        {
            try
            {
                using (var context = new SwpV12Context())
                {
                    var data = context.Orders
                        .Include(o => o.Product)
                        .Include(o => o.Partner)
                        .Include(o => o.Zone)
                        .Where(o => o.OrderType == "Nhập kho" && o.OrderStatus == "Hoàn thành")
                        .Select(o => new
                        {
                            o.OrderId,
                            o.PartnerId,
                            o.Partner.PartnerName,
                            o.Partner.ContactName,
                            o.Partner.PhoneNumber,
                            o.Partner.Address,
                            o.ProductId,
                            o.Product.ProductName,
                            o.Product.Description,
                            o.Product.Quantity,
                            o.Product.UnitPrice,
                            o.OrderType,
                            o.OrderStatus,
                            o.CreatedAt,
                            o.UpdatedAt,
                            ZoneName = o.Zone.ZoneName
                        })
                        .ToList();

                    ListInboundCPXDataGrid.ItemsSource = data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}");
            }
        }

        private void OutboundDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
            if (ListInboundCPXDataGrid.SelectedItem is DataRowView selectedRow)
            {
                
                ProductNameTextBox.Text = selectedRow["ProductName"].ToString();
                DescriptionTextBox.Text = selectedRow["Description"].ToString();
                QuantityTextBox.Text = selectedRow["Quantity"].ToString();
                UnitPriceTextBox.Text = selectedRow["UnitPrice"].ToString();
                IDParrtTextBox.Text = selectedRow["PartnerID"].ToString();
                IDProductTextBox.Text = selectedRow["ProductID"].ToString();
                IDZoneTextBox.Text = selectedRow["ZoneName"].ToString();

               
                CreatedAt = selectedRow["CreatedAt"].ToString();
                partnerName = selectedRow["PartnerName"].ToString();
                contactName = selectedRow["ContactName"].ToString();
                phoneNumber = selectedRow["PhoneNumber"].ToString();
                address = selectedRow["Address"].ToString();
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

               
                CreatedAt = string.Empty;
                partnerName = string.Empty;
                contactName = string.Empty;
                phoneNumber = string.Empty;
                address = string.Empty;
            }
        }


        private void ExportBillButton_Click(object sender, RoutedEventArgs e)
        {
            string productName = ProductNameTextBox.Text;
            string description = DescriptionTextBox.Text;
            string quantity = QuantityTextBox.Text;
            string unitPrice = UnitPriceTextBox.Text;
            string partnerID = IDParrtTextBox.Text;
            string zoneName = IDZoneTextBox.Text;


            BillInbound billInbound = new BillInbound(productName, description, quantity, unitPrice, zoneName, partnerName, contactName, phoneNumber, address, CreatedAt);
            billInbound.Show();
        }
    }
}
