namespace BANK_Account_Management_System
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblAccountID = new System.Windows.Forms.Label();
            this.lblDeposit = new System.Windows.Forms.Label();
            this.lblDateCreated = new System.Windows.Forms.Label();
            this.lblAccountNmane = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtDeposit = new System.Windows.Forms.TextBox();
            this.txtDateCreated = new System.Windows.Forms.TextBox();
            this.txtAccountName = new System.Windows.Forms.TextBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnTotalCount = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblDisplay = new System.Windows.Forms.Label();
            this.btnRead = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAccountID
            // 
            this.lblAccountID.AutoSize = true;
            this.lblAccountID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccountID.Location = new System.Drawing.Point(75, 63);
            this.lblAccountID.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblAccountID.Name = "lblAccountID";
            this.lblAccountID.Size = new System.Drawing.Size(152, 32);
            this.lblAccountID.TabIndex = 0;
            this.lblAccountID.Text = "AccountID:";
            // 
            // lblDeposit
            // 
            this.lblDeposit.AutoSize = true;
            this.lblDeposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeposit.Location = new System.Drawing.Point(75, 157);
            this.lblDeposit.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblDeposit.Name = "lblDeposit";
            this.lblDeposit.Size = new System.Drawing.Size(119, 32);
            this.lblDeposit.TabIndex = 1;
            this.lblDeposit.Text = "Deposit:";
            // 
            // lblDateCreated
            // 
            this.lblDateCreated.AutoSize = true;
            this.lblDateCreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateCreated.Location = new System.Drawing.Point(601, 161);
            this.lblDateCreated.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblDateCreated.Name = "lblDateCreated";
            this.lblDateCreated.Size = new System.Drawing.Size(190, 32);
            this.lblDateCreated.TabIndex = 2;
            this.lblDateCreated.Text = "Date Created:";
            // 
            // lblAccountNmane
            // 
            this.lblAccountNmane.AutoSize = true;
            this.lblAccountNmane.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccountNmane.Location = new System.Drawing.Point(611, 70);
            this.lblAccountNmane.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblAccountNmane.Name = "lblAccountNmane";
            this.lblAccountNmane.Size = new System.Drawing.Size(223, 32);
            this.lblAccountNmane.TabIndex = 3;
            this.lblAccountNmane.Text = "Account Nmane:";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(228, 63);
            this.txtID.Margin = new System.Windows.Forms.Padding(5);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(294, 39);
            this.txtID.TabIndex = 4;
            // 
            // txtDeposit
            // 
            this.txtDeposit.Location = new System.Drawing.Point(228, 154);
            this.txtDeposit.Margin = new System.Windows.Forms.Padding(5);
            this.txtDeposit.Name = "txtDeposit";
            this.txtDeposit.Size = new System.Drawing.Size(294, 39);
            this.txtDeposit.TabIndex = 5;
            // 
            // txtDateCreated
            // 
            this.txtDateCreated.Location = new System.Drawing.Point(844, 150);
            this.txtDateCreated.Margin = new System.Windows.Forms.Padding(5);
            this.txtDateCreated.Name = "txtDateCreated";
            this.txtDateCreated.Size = new System.Drawing.Size(294, 39);
            this.txtDateCreated.TabIndex = 6;
            // 
            // txtAccountName
            // 
            this.txtAccountName.Location = new System.Drawing.Point(844, 70);
            this.txtAccountName.Margin = new System.Windows.Forms.Padding(5);
            this.txtAccountName.Name = "txtAccountName";
            this.txtAccountName.Size = new System.Drawing.Size(294, 39);
            this.txtAccountName.TabIndex = 7;
            // 
            // btnInsert
            // 
            this.btnInsert.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnInsert.Location = new System.Drawing.Point(103, 231);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(113, 47);
            this.btnInsert.TabIndex = 8;
            this.btnInsert.Text = "Insert:";
            this.btnInsert.UseVisualStyleBackColor = false;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.Location = new System.Drawing.Point(409, 231);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(113, 47);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Delete:";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Gray;
            this.btnUpdate.Location = new System.Drawing.Point(228, 231);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(148, 47);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Update:";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClear.Location = new System.Drawing.Point(555, 231);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(113, 47);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear:";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnTotalCount
            // 
            this.btnTotalCount.BackColor = System.Drawing.Color.Lime;
            this.btnTotalCount.Location = new System.Drawing.Point(708, 231);
            this.btnTotalCount.Name = "btnTotalCount";
            this.btnTotalCount.Size = new System.Drawing.Size(197, 47);
            this.btnTotalCount.TabIndex = 12;
            this.btnTotalCount.Text = "Total Count:";
            this.btnTotalCount.UseVisualStyleBackColor = false;
            this.btnTotalCount.Click += new System.EventHandler(this.btnTotalCount_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 356);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1100, 334);
            this.dataGridView1.TabIndex = 14;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.BackColor = System.Drawing.Color.Cyan;
            this.lblTotalCount.Location = new System.Drawing.Point(761, 309);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(169, 32);
            this.lblTotalCount.TabIndex = 15;
            this.lblTotalCount.Text = "Total Count:";
            this.lblTotalCount.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblDisplay
            // 
            this.lblDisplay.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblDisplay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDisplay.Cursor = System.Windows.Forms.Cursors.SizeWE;
            this.lblDisplay.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblDisplay.Location = new System.Drawing.Point(949, 295);
            this.lblDisplay.Name = "lblDisplay";
            this.lblDisplay.Size = new System.Drawing.Size(91, 58);
            this.lblDisplay.TabIndex = 16;
            this.lblDisplay.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnRead
            // 
            this.btnRead.BackColor = System.Drawing.Color.Gray;
            this.btnRead.Location = new System.Drawing.Point(1011, 231);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(148, 47);
            this.btnRead.TabIndex = 17;
            this.btnRead.Text = "Read:";
            this.btnRead.UseVisualStyleBackColor = false;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1422, 944);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.lblDisplay);
            this.Controls.Add(this.lblTotalCount);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnTotalCount);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.txtAccountName);
            this.Controls.Add(this.txtDateCreated);
            this.Controls.Add(this.txtDeposit);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblAccountNmane);
            this.Controls.Add(this.lblDateCreated);
            this.Controls.Add(this.lblDeposit);
            this.Controls.Add(this.lblAccountID);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAccountID;
        private System.Windows.Forms.Label lblDeposit;
        private System.Windows.Forms.Label lblDateCreated;
        private System.Windows.Forms.Label lblAccountNmane;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtDeposit;
        private System.Windows.Forms.TextBox txtDateCreated;
        private System.Windows.Forms.TextBox txtAccountName;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnTotalCount;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Button btnRead;
    }
}

