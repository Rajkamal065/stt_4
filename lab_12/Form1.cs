using Orderpipeline;
using System;
using System.Windows.Forms;

namespace Orderpipeline 
{
    public partial class Form1 : Form
    {
        public event EventHandler<ShipEventArgs> OrderCreated;
        public event EventHandler OrderConfirmed;
        public event EventHandler OrderRejected;
     public event EventHandler<ShipEventArgs> OrderShipped;

        private bool isOrderConfirmed = false;
        private string lastProduct = "";

        public Form1()
        {
      InitializeComponent();

        this.OrderCreated += ValidateOrder;
        this.OrderCreated += DisplayOrderInfo;
        this.OrderRejected += ShowRejection;
            this.OrderConfirmed += ShowConfirmation;
   this.OrderShipped += ShowDispatch;
        }

        private void btnProcessOrder_Click(object sender, EventArgs e)
      {
       string product = cmbProduct.Text;
   lastProduct = product;

        ShipEventArgs args = new ShipEventArgs(product, false);
     OrderCreated?.Invoke(this, args);
        }

        private void ValidateOrder(object sender, ShipEventArgs e)
        {
      if (numQuantity.Value > 0)
            {
        lblStatus.Text = "Validated";
                isOrderConfirmed = true;
     OrderConfirmed?.Invoke(this, EventArgs.Empty);
 }
         else
            {
      isOrderConfirmed = false;
         OrderRejected?.Invoke(this, EventArgs.Empty);
            }
        }

        private void DisplayOrderInfo(object sender, ShipEventArgs e)
  {
    string customerName = string.IsNullOrWhiteSpace(txtCustomerName.Text) ? "Guest" : txtCustomerName.Text;
            string orderSummary = $"Order Summary:\n\n" +
       $"Customer: {customerName}\n" +
    $"Product: {e.Product}\n" +
  $"Quantity: {numQuantity.Value}\n" +
       $"Express: {(e.Express ? "Yes" : "No")}";

            MessageBox.Show(orderSummary, "Order Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    private void ShowRejection(object sender, EventArgs e)
        {
            lblStatus.Text = "Order Invalid - Please retry";
        }

        private void ShowConfirmation(object sender, EventArgs e)
      {
       lblStatus.Text = "Order Processed Successfully for " + txtCustomerName.Text;
        }

        private void btnShipOrder_Click(object sender, EventArgs e)
      {
       if (!isOrderConfirmed)
  {
                MessageBox.Show("No confirmed order to ship. Please process an order first.", 
                  "Cannot Ship", MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
      }

     if (chkExpress.Checked)
   {
     this.OrderShipped += NotifyCourier;
        }
            else
       {
      this.OrderShipped -= NotifyCourier;
   }

 bool expressShipping = chkExpress.Checked;
       ShipEventArgs shipArgs = new ShipEventArgs(lastProduct, expressShipping);
   OrderShipped?.Invoke(this, shipArgs);

     if (chkExpress.Checked)
   {
     this.OrderShipped -= NotifyCourier;
 }

       isOrderConfirmed = false;
   }

        private void ShowDispatch(object sender, ShipEventArgs e)
    {
  lblStatus.Text = "Product dispatched: " + e.Product;
        }

        private void NotifyCourier(object sender, ShipEventArgs e)
     {
   if (e.Express)
        {
      MessageBox.Show("Express delivery initiated!", 
      "Courier Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
         }
  }
    }
}