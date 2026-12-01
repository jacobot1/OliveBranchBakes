namespace OliveBranchBakes.Branches.Huntsville.Forms
{
    partial class WelcomeForm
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
            btnPlaceOrder = new Button();
            btnAdminPortal = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.BackColor = Color.BlanchedAlmond;
            btnPlaceOrder.FlatStyle = FlatStyle.Flat;
            btnPlaceOrder.ForeColor = Color.SaddleBrown;
            btnPlaceOrder.Location = new Point(59, 35);
            btnPlaceOrder.Margin = new Padding(2);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(105, 90);
            btnPlaceOrder.TabIndex = 0;
            btnPlaceOrder.Text = "Place an Order";
            btnPlaceOrder.UseVisualStyleBackColor = false;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // btnAdminPortal
            // 
            btnAdminPortal.BackColor = Color.BlanchedAlmond;
            btnAdminPortal.FlatStyle = FlatStyle.Flat;
            btnAdminPortal.ForeColor = Color.SaddleBrown;
            btnAdminPortal.Location = new Point(239, 35);
            btnAdminPortal.Margin = new Padding(2);
            btnAdminPortal.Name = "btnAdminPortal";
            btnAdminPortal.Size = new Size(105, 90);
            btnAdminPortal.TabIndex = 1;
            btnAdminPortal.Text = "Administrator Portal";
            btnAdminPortal.UseVisualStyleBackColor = false;
            btnAdminPortal.Click += btnAdminPortal_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.BlanchedAlmond;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.SaddleBrown;
            button1.Location = new Point(151, 129);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(105, 29);
            button1.TabIndex = 2;
            button1.Text = "Back to Console";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.BlanchedAlmond;
            ClientSize = new Size(405, 176);
            Controls.Add(button1);
            Controls.Add(btnAdminPortal);
            Controls.Add(btnPlaceOrder);
            Margin = new Padding(2);
            Name = "WelcomeForm";
            Text = "Welcome";
            ResumeLayout(false);
        }

        #endregion

        private Button btnPlaceOrder;
        private Button btnAdminPortal;
        private Button button1;
    }
}
