namespace CarRepairShop.Contractors.CarForm.View
{
    partial class CarForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CarForm));
            btnCancel = new System.Windows.Forms.Button();
            btnConfirm = new System.Windows.Forms.Button();
            gbLicensePlate = new System.Windows.Forms.GroupBox();
            txtLicensePlate = new System.Windows.Forms.TextBox();
            gbVIN = new System.Windows.Forms.GroupBox();
            txtVIN = new System.Windows.Forms.TextBox();
            gbModelName = new System.Windows.Forms.GroupBox();
            txtModelName = new System.Windows.Forms.TextBox();
            gbBrandName = new System.Windows.Forms.GroupBox();
            txtBrandName = new System.Windows.Forms.TextBox();
            gbYear = new System.Windows.Forms.GroupBox();
            txtYear = new System.Windows.Forms.TextBox();
            gbEngineCapacity = new System.Windows.Forms.GroupBox();
            txtEngineCapacity = new System.Windows.Forms.TextBox();
            cmbFuelTypes = new System.Windows.Forms.ComboBox();
            gbFuelType = new System.Windows.Forms.GroupBox();
            gbMileage = new System.Windows.Forms.GroupBox();
            txtMileage = new System.Windows.Forms.TextBox();
            gbLicensePlate.SuspendLayout();
            gbVIN.SuspendLayout();
            gbModelName.SuspendLayout();
            gbBrandName.SuspendLayout();
            gbYear.SuspendLayout();
            gbEngineCapacity.SuspendLayout();
            gbFuelType.SuspendLayout();
            gbMileage.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancel
            // 
            resources.ApplyResources(btnCancel, "btnCancel");
            btnCancel.Name = "btnCancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnConfirm
            // 
            resources.ApplyResources(btnConfirm, "btnConfirm");
            btnConfirm.Name = "btnConfirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // gbLicensePlate
            // 
            gbLicensePlate.Controls.Add(txtLicensePlate);
            resources.ApplyResources(gbLicensePlate, "gbLicensePlate");
            gbLicensePlate.ForeColor = System.Drawing.Color.SteelBlue;
            gbLicensePlate.Name = "gbLicensePlate";
            gbLicensePlate.TabStop = false;
            // 
            // txtLicensePlate
            // 
            resources.ApplyResources(txtLicensePlate, "txtLicensePlate");
            txtLicensePlate.Name = "txtLicensePlate";
            // 
            // gbVIN
            // 
            gbVIN.Controls.Add(txtVIN);
            resources.ApplyResources(gbVIN, "gbVIN");
            gbVIN.ForeColor = System.Drawing.Color.SteelBlue;
            gbVIN.Name = "gbVIN";
            gbVIN.TabStop = false;
            // 
            // txtVIN
            // 
            resources.ApplyResources(txtVIN, "txtVIN");
            txtVIN.Name = "txtVIN";
            // 
            // gbModelName
            // 
            gbModelName.Controls.Add(txtModelName);
            resources.ApplyResources(gbModelName, "gbModelName");
            gbModelName.ForeColor = System.Drawing.Color.SteelBlue;
            gbModelName.Name = "gbModelName";
            gbModelName.TabStop = false;
            // 
            // txtModelName
            // 
            resources.ApplyResources(txtModelName, "txtModelName");
            txtModelName.Name = "txtModelName";
            // 
            // gbBrandName
            // 
            gbBrandName.Controls.Add(txtBrandName);
            resources.ApplyResources(gbBrandName, "gbBrandName");
            gbBrandName.ForeColor = System.Drawing.Color.SteelBlue;
            gbBrandName.Name = "gbBrandName";
            gbBrandName.TabStop = false;
            // 
            // txtBrandName
            // 
            resources.ApplyResources(txtBrandName, "txtBrandName");
            txtBrandName.Name = "txtBrandName";
            // 
            // gbYear
            // 
            gbYear.Controls.Add(txtYear);
            resources.ApplyResources(gbYear, "gbYear");
            gbYear.ForeColor = System.Drawing.Color.SteelBlue;
            gbYear.Name = "gbYear";
            gbYear.TabStop = false;
            // 
            // txtYear
            // 
            resources.ApplyResources(txtYear, "txtYear");
            txtYear.Name = "txtYear";
            // 
            // gbEngineCapacity
            // 
            gbEngineCapacity.Controls.Add(txtEngineCapacity);
            resources.ApplyResources(gbEngineCapacity, "gbEngineCapacity");
            gbEngineCapacity.ForeColor = System.Drawing.Color.SteelBlue;
            gbEngineCapacity.Name = "gbEngineCapacity";
            gbEngineCapacity.TabStop = false;
            // 
            // txtEngineCapacity
            // 
            resources.ApplyResources(txtEngineCapacity, "txtEngineCapacity");
            txtEngineCapacity.Name = "txtEngineCapacity";
            // 
            // cmbFuelTypes
            // 
            cmbFuelTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(cmbFuelTypes, "cmbFuelTypes");
            cmbFuelTypes.FormattingEnabled = true;
            cmbFuelTypes.Name = "cmbFuelTypes";
            // 
            // gbFuelType
            // 
            gbFuelType.Controls.Add(cmbFuelTypes);
            resources.ApplyResources(gbFuelType, "gbFuelType");
            gbFuelType.ForeColor = System.Drawing.Color.SteelBlue;
            gbFuelType.Name = "gbFuelType";
            gbFuelType.TabStop = false;
            // 
            // gbMileage
            // 
            gbMileage.Controls.Add(txtMileage);
            resources.ApplyResources(gbMileage, "gbMileage");
            gbMileage.ForeColor = System.Drawing.Color.SteelBlue;
            gbMileage.Name = "gbMileage";
            gbMileage.TabStop = false;
            // 
            // txtMileage
            // 
            resources.ApplyResources(txtMileage, "txtMileage");
            txtMileage.Name = "txtMileage";
            // 
            // CarForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(gbMileage);
            Controls.Add(gbFuelType);
            Controls.Add(gbEngineCapacity);
            Controls.Add(gbYear);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Controls.Add(gbLicensePlate);
            Controls.Add(gbVIN);
            Controls.Add(gbModelName);
            Controls.Add(gbBrandName);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            Name = "CarForm";
            Load += CarForm_Load;
            gbLicensePlate.ResumeLayout(false);
            gbLicensePlate.PerformLayout();
            gbVIN.ResumeLayout(false);
            gbVIN.PerformLayout();
            gbModelName.ResumeLayout(false);
            gbModelName.PerformLayout();
            gbBrandName.ResumeLayout(false);
            gbBrandName.PerformLayout();
            gbYear.ResumeLayout(false);
            gbYear.PerformLayout();
            gbEngineCapacity.ResumeLayout(false);
            gbEngineCapacity.PerformLayout();
            gbFuelType.ResumeLayout(false);
            gbMileage.ResumeLayout(false);
            gbMileage.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.GroupBox gbLicensePlate;
        private System.Windows.Forms.TextBox txtLicensePlate;
        private System.Windows.Forms.GroupBox gbVIN;
        private System.Windows.Forms.TextBox txtVIN;
        private System.Windows.Forms.GroupBox gbModelName;
        private System.Windows.Forms.TextBox txtModelName;
        private System.Windows.Forms.GroupBox gbBrandName;
        private System.Windows.Forms.TextBox txtBrandName;
        private System.Windows.Forms.GroupBox gbYear;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.GroupBox gbEngineCapacity;
        private System.Windows.Forms.TextBox txtEngineCapacity;
        private System.Windows.Forms.ComboBox cmbFuelTypes;
        private System.Windows.Forms.GroupBox gbFuelType;
        private System.Windows.Forms.GroupBox gbMileage;
        private System.Windows.Forms.TextBox txtMileage;
    }
}