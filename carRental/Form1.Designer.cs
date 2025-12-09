namespace carRental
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
            label1 = new Label();
            label2 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtName = new TextBox();
            txtAddress = new TextBox();
            txtContactnumber = new TextBox();
            txtLisencenumber = new TextBox();
            txtCarid = new TextBox();
            monthCalendar1 = new MonthCalendar();
            btnClose = new Button();
            btnRent = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(347, 39);
            label1.TabIndex = 0;
            label1.Text = "Please fill-up the form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(105, 124);
            label2.Name = "label2";
            label2.Size = new Size(195, 23);
            label2.TabIndex = 1;
            label2.Text = "Name of Applicant:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Rounded MT Bold", 10F);
            label7.Location = new Point(124, 235);
            label7.Name = "label7";
            label7.Size = new Size(176, 23);
            label7.TabIndex = 1;
            label7.Text = "Lisence Number:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial Rounded MT Bold", 10F);
            label8.Location = new Point(730, 56);
            label8.Name = "label8";
            label8.Size = new Size(240, 23);
            label8.TabIndex = 1;
            label8.Text = "Choose a date of return";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial Rounded MT Bold", 10F);
            label9.Location = new Point(12, 272);
            label9.Name = "label9";
            label9.Size = new Size(288, 23);
            label9.TabIndex = 1;
            label9.Text = "Car ID of the chosen vehicle:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Arial Rounded MT Bold", 10F);
            label10.Location = new Point(123, 198);
            label10.Name = "label10";
            label10.Size = new Size(177, 23);
            label10.TabIndex = 1;
            label10.Text = "Contact Number:";
            // 
            // txtName
            // 
            txtName.Location = new Point(306, 190);
            txtName.Name = "txtName";
            txtName.Size = new Size(343, 31);
            txtName.TabIndex = 2;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(306, 116);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(343, 31);
            txtAddress.TabIndex = 2;
            // 
            // txtContactnumber
            // 
            txtContactnumber.Location = new Point(306, 153);
            txtContactnumber.Name = "txtContactnumber";
            txtContactnumber.Size = new Size(343, 31);
            txtContactnumber.TabIndex = 2;
            // 
            // txtLisencenumber
            // 
            txtLisencenumber.Location = new Point(306, 264);
            txtLisencenumber.Name = "txtLisencenumber";
            txtLisencenumber.Size = new Size(343, 31);
            txtLisencenumber.TabIndex = 2;
            // 
            // txtCarid
            // 
            txtCarid.Location = new Point(306, 227);
            txtCarid.Name = "txtCarid";
            txtCarid.Size = new Size(343, 31);
            txtCarid.TabIndex = 2;
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(698, 79);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 3;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Arial Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(12, 360);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(124, 54);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // btnRent
            // 
            btnRent.Font = new Font("Arial Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRent.Location = new Point(910, 360);
            btnRent.Name = "btnRent";
            btnRent.Size = new Size(124, 54);
            btnRent.TabIndex = 4;
            btnRent.Text = "Rent";
            btnRent.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(201, 161);
            label3.Name = "label3";
            label3.Size = new Size(99, 23);
            label3.TabIndex = 1;
            label3.Text = "Address:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1046, 426);
            Controls.Add(btnRent);
            Controls.Add(btnClose);
            Controls.Add(monthCalendar1);
            Controls.Add(txtCarid);
            Controls.Add(txtLisencenumber);
            Controls.Add(txtContactnumber);
            Controls.Add(txtAddress);
            Controls.Add(txtName);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtName;
        private TextBox txtAddress;
        private TextBox txtContactnumber;
        private TextBox txtLisencenumber;
        private TextBox txtCarid;
        private MonthCalendar monthCalendar1;
        private Button btnClose;
        private Button btnRent;
        private Label label3;
    }
}
