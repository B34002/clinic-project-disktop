namespace clincc.Forms.Manager
{
    partial class ClinicsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFormCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblSpec;
        private System.Windows.Forms.TextBox txtSpec;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.TextBox txtRoom;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel pnlTableCard;
        private System.Windows.Forms.DataGridView dgvClinics;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlFormCard = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtRoom = new System.Windows.Forms.TextBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.txtSpec = new System.Windows.Forms.TextBox();
            this.lblSpec = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlTableCard = new System.Windows.Forms.Panel();
            this.dgvClinics = new System.Windows.Forms.DataGridView();
            this.pnlFormCard.SuspendLayout();
            this.pnlTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClinics)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFormCard
            // 
            this.pnlFormCard.BackColor = System.Drawing.Color.White;
            this.pnlFormCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFormCard.Controls.Add(this.btnAdd);
            this.pnlFormCard.Controls.Add(this.txtPhone);
            this.pnlFormCard.Controls.Add(this.lblPhone);
            this.pnlFormCard.Controls.Add(this.txtRoom);
            this.pnlFormCard.Controls.Add(this.lblRoom);
            this.pnlFormCard.Controls.Add(this.txtSpec);
            this.pnlFormCard.Controls.Add(this.lblSpec);
            this.pnlFormCard.Controls.Add(this.txtName);
            this.pnlFormCard.Controls.Add(this.lblName);
            this.pnlFormCard.Controls.Add(this.lblTitle);
            this.pnlFormCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFormCard.Size = new System.Drawing.Size(908, 150);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Tajawal", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblTitle.Location = new System.Drawing.Point(620, 14);
            this.lblTitle.Size = new System.Drawing.Size(270, 28);
            this.lblTitle.Text = "إضافة عيادة جديدة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Fields
            // 
            this.lblName.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(660, 54);
            this.lblName.Size = new System.Drawing.Size(230, 22);
            this.lblName.Text = "اسم العيادة *";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtName.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtName.Location = new System.Drawing.Point(660, 80);
            this.txtName.Size = new System.Drawing.Size(230, 30);

            this.lblSpec.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSpec.Location = new System.Drawing.Point(410, 54);
            this.lblSpec.Size = new System.Drawing.Size(230, 22);
            this.lblSpec.Text = "التخصص *";
            this.lblSpec.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtSpec.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtSpec.Location = new System.Drawing.Point(410, 80);
            this.txtSpec.Size = new System.Drawing.Size(230, 30);

            this.lblRoom.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRoom.Location = new System.Drawing.Point(280, 54);
            this.lblRoom.Size = new System.Drawing.Size(110, 22);
            this.lblRoom.Text = "رقم الغرفة";
            this.lblRoom.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtRoom.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtRoom.Location = new System.Drawing.Point(280, 80);
            this.txtRoom.Size = new System.Drawing.Size(110, 30);

            this.lblPhone.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPhone.Location = new System.Drawing.Point(140, 54);
            this.lblPhone.Size = new System.Drawing.Size(120, 22);
            this.lblPhone.Text = "الهاتف الداخلي";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtPhone.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtPhone.Location = new System.Drawing.Point(140, 80);
            this.txtPhone.Size = new System.Drawing.Size(120, 30);

            this.btnAdd.Location = new System.Drawing.Point(16, 76);
            this.btnAdd.Size = new System.Drawing.Size(110, 36);
            this.btnAdd.Text = "+ إضافة";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // pnlTableCard
            // 
            this.pnlTableCard.BackColor = System.Drawing.Color.White;
            this.pnlTableCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTableCard.Controls.Add(this.dgvClinics);
            this.pnlTableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableCard.Location = new System.Drawing.Point(0, 150);
            this.pnlTableCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTableCard.Size = new System.Drawing.Size(908, 474);
            this.dgvClinics.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // ClinicsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlTableCard);
            this.Controls.Add(this.pnlFormCard);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "ClinicsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.ClinicsForm_Load);
            this.pnlFormCard.ResumeLayout(false);
            this.pnlFormCard.PerformLayout();
            this.pnlTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClinics)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
