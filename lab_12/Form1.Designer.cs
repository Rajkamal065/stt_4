namespace Orderpipeline
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCustomerName = new TextBox();
            cmbProduct = new ComboBox();
            numQuantity = new NumericUpDown();
            btnProcessOrder = new Button();
            lblStatus = new Label();
            lblCustomerName = new Label();
            lblProduct = new Label();
            lblQuantity = new Label();
            chkExpress = new CheckBox();
            btnShipOrder = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(200, 50);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.PlaceholderText = "Enter Customer Name";
            txtCustomerName.Size = new Size(300, 31);
            txtCustomerName.TabIndex = 0;
            // 
            // cmbProduct
            // 
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Items.AddRange(new object[] { "Laptop", "Mouse", "Keyboard" });
            cmbProduct.Location = new Point(200, 120);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(300, 33);
            cmbProduct.TabIndex = 1;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(200, 190);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(300, 31);
            numQuantity.TabIndex = 2;
            // 
            // btnProcessOrder
            // 
            btnProcessOrder.Location = new Point(200, 240);
            btnProcessOrder.Name = "btnProcessOrder";
            btnProcessOrder.Size = new Size(300, 40);
            btnProcessOrder.TabIndex = 3;
            btnProcessOrder.Text = "Process Order";
            btnProcessOrder.UseVisualStyleBackColor = true;
            btnProcessOrder.Click += btnProcessOrder_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStatus.ForeColor = Color.Blue;
            lblStatus.Location = new Point(34, 400);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(166, 30);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status: Waiting...";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCustomerName.Location = new Point(34, 53);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(154, 28);
            lblCustomerName.TabIndex = 5;
            lblCustomerName.Text = "Customer Name:";
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProduct.Location = new Point(34, 123);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(87, 28);
            lblProduct.TabIndex = 6;
            lblProduct.Text = "Product:";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblQuantity.Location = new Point(34, 193);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(96, 28);
            lblQuantity.TabIndex = 7;
            lblQuantity.Text = "Quantity:";
            // 
            // chkExpress
            // 
            chkExpress.AutoSize = true;
            chkExpress.Font = new Font("Segoe UI", 10F);
            chkExpress.Location = new Point(200, 300);
            chkExpress.Name = "chkExpress";
            chkExpress.Size = new Size(183, 32);
            chkExpress.TabIndex = 8;
            chkExpress.Text = "Express Shipping";
            chkExpress.UseVisualStyleBackColor = true;
            // 
            // btnShipOrder
            // 
            btnShipOrder.Location = new Point(200, 345);
            btnShipOrder.Name = "btnShipOrder";
            btnShipOrder.Size = new Size(300, 40);
            btnShipOrder.TabIndex = 9;
            btnShipOrder.Text = "Ship Order";
            btnShipOrder.UseVisualStyleBackColor = true;
            btnShipOrder.Click += btnShipOrder_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShipOrder);
            Controls.Add(chkExpress);
            Controls.Add(lblQuantity);
            Controls.Add(lblProduct);
            Controls.Add(lblCustomerName);
            Controls.Add(lblStatus);
            Controls.Add(btnProcessOrder);
            Controls.Add(numQuantity);
            Controls.Add(cmbProduct);
            Controls.Add(txtCustomerName);
            Name = "Form1";
            Text = "OrderPipeline - Event Filtering & Dynamic Subscription";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCustomerName;
        private ComboBox cmbProduct;
        private NumericUpDown numQuantity;
        private Button btnProcessOrder;
        private Label lblStatus;
        private Label lblCustomerName;
        private Label lblProduct;
        private Label lblQuantity;
        private CheckBox chkExpress;
        private Button btnShipOrder;
    }
}
