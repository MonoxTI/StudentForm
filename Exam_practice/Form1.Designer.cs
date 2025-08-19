namespace Exam_practice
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtphone = new System.Windows.Forms.TextBox();
            this.txtage = new System.Windows.Forms.TextBox();
            this.txtcource = new System.Windows.Forms.TextBox();
            this.txtsurname = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtstudentnumber = new System.Windows.Forms.TextBox();
            this.Student_number = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(385, 38);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(511, 234);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // txtphone
            // 
            this.txtphone.Location = new System.Drawing.Point(207, 244);
            this.txtphone.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtphone.Name = "txtphone";
            this.txtphone.Size = new System.Drawing.Size(132, 20);
            this.txtphone.TabIndex = 2;
            // 
            // txtage
            // 
            this.txtage.Location = new System.Drawing.Point(207, 194);
            this.txtage.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtage.Name = "txtage";
            this.txtage.Size = new System.Drawing.Size(132, 20);
            this.txtage.TabIndex = 3;
            // 
            // txtcource
            // 
            this.txtcource.Location = new System.Drawing.Point(207, 158);
            this.txtcource.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtcource.Name = "txtcource";
            this.txtcource.Size = new System.Drawing.Size(132, 20);
            this.txtcource.TabIndex = 4;
            // 
            // txtsurname
            // 
            this.txtsurname.Location = new System.Drawing.Point(207, 121);
            this.txtsurname.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtsurname.Name = "txtsurname";
            this.txtsurname.Size = new System.Drawing.Size(132, 20);
            this.txtsurname.TabIndex = 5;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(207, 82);
            this.txtname.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(132, 20);
            this.txtname.TabIndex = 6;
            // 
            // txtstudentnumber
            // 
            this.txtstudentnumber.AllowDrop = true;
            this.txtstudentnumber.Location = new System.Drawing.Point(207, 38);
            this.txtstudentnumber.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtstudentnumber.Name = "txtstudentnumber";
            this.txtstudentnumber.Size = new System.Drawing.Size(132, 20);
            this.txtstudentnumber.TabIndex = 7;
            this.txtstudentnumber.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // Student_number
            // 
            this.Student_number.AccessibleName = "student number";
            this.Student_number.AutoSize = true;
            this.Student_number.Location = new System.Drawing.Point(89, 42);
            this.Student_number.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Student_number.Name = "Student_number";
            this.Student_number.Size = new System.Drawing.Size(80, 13);
            this.Student_number.TabIndex = 8;
            this.Student_number.Text = "student number";
            this.Student_number.Click += new System.EventHandler(this.label1_Click);
            // 
            // label1
            // 
            this.label1.AccessibleName = "student number";
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(87, 86);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Name";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // label2
            // 
            this.label2.AccessibleName = "student number";
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(241, 87);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AccessibleName = "student number";
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(87, 125);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Surname";
            // 
            // label4
            // 
            this.label4.AccessibleName = "student number";
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(87, 162);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Course";
            // 
            // label5
            // 
            this.label5.AccessibleName = "student number";
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(95, 198);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Age";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AccessibleName = "student number";
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(89, 248);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 13);
            this.label6.TabIndex = 14;
            this.label6.Text = "Phone";
            // 
            // btnadd
            // 
            this.btnadd.Location = new System.Drawing.Point(76, 291);
            this.btnadd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(85, 29);
            this.btnadd.TabIndex = 15;
            this.btnadd.Text = "Add student";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(174, 291);
            this.btnupdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(85, 29);
            this.btnupdate.TabIndex = 16;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.button2_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(279, 291);
            this.btndelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(85, 29);
            this.btndelete.TabIndex = 17;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(954, 439);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Student_number);
            this.Controls.Add(this.txtstudentnumber);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.txtsurname);
            this.Controls.Add(this.txtcource);
            this.Controls.Add(this.txtage);
            this.Controls.Add(this.txtphone);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtphone;
        private System.Windows.Forms.TextBox txtage;
        private System.Windows.Forms.TextBox txtcource;
        private System.Windows.Forms.TextBox txtsurname;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtstudentnumber;
        private System.Windows.Forms.Label Student_number;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btndelete;
    }
}

