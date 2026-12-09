namespace BD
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
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            tuhai = new Button();
            zahialga = new Button();
            nuur = new Button();
            label1 = new Label();
            panel4 = new Panel();
            label2 = new Label();
            label3 = new Label();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox4 = new CheckBox();
            enter = new Button();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            button2 = new Button();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SlateBlue;
            panel1.Controls.Add(tuhai);
            panel1.Controls.Add(zahialga);
            panel1.Controls.Add(nuur);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 60);
            panel1.TabIndex = 0;
            // 
            // tuhai
            // 
            tuhai.FlatAppearance.BorderSize = 0;
            tuhai.FlatStyle = FlatStyle.Flat;
            tuhai.Font = new Font("Calibri", 12F);
            tuhai.ForeColor = Color.White;
            tuhai.Location = new Point(550, 12);
            tuhai.Name = "tuhai";
            tuhai.Size = new Size(157, 38);
            tuhai.TabIndex = 5;
            tuhai.Text = "бидний тухай";
            tuhai.UseVisualStyleBackColor = true;
            tuhai.Click += tuhai_Click;
            // 
            // zahialga
            // 
            zahialga.FlatAppearance.BorderSize = 0;
            zahialga.FlatStyle = FlatStyle.Flat;
            zahialga.Font = new Font("Calibri", 12F);
            zahialga.ForeColor = Color.White;
            zahialga.Location = new Point(395, 12);
            zahialga.Name = "zahialga";
            zahialga.Size = new Size(131, 38);
            zahialga.TabIndex = 4;
            zahialga.Text = "захиалга";
            zahialga.UseVisualStyleBackColor = true;
            zahialga.Click += zahialga_Click;
            // 
            // nuur
            // 
            nuur.FlatAppearance.BorderSize = 0;
            nuur.FlatStyle = FlatStyle.Flat;
            nuur.Font = new Font("Calibri", 12F);
            nuur.ForeColor = Color.White;
            nuur.Location = new Point(238, 12);
            nuur.Name = "nuur";
            nuur.Size = new Size(131, 38);
            nuur.TabIndex = 3;
            nuur.Text = "нүүр хуудас";
            nuur.UseVisualStyleBackColor = true;
            nuur.Click += nuur_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 15F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(24, 9);
            label1.Name = "label1";
            label1.Size = new Size(152, 33);
            label1.TabIndex = 2;
            label1.Text = "🎁 GiftShop";
            // 
            // panel4
            // 
            panel4.BackColor = Color.MediumPurple;
            panel4.Controls.Add(label2);
            panel4.Location = new Point(0, 59);
            panel4.Name = "panel4";
            panel4.Size = new Size(800, 74);
            panel4.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 20F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(76, 13);
            label2.Name = "label2";
            label2.Size = new Size(648, 46);
            label2.TabIndex = 0;
            label2.Text = "Бэлгээ хамгийн хялбараар олоорой";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F);
            label3.ForeColor = Color.Indigo;
            label3.Location = new Point(24, 147);
            label3.Name = "label3";
            label3.Size = new Size(524, 24);
            label3.TabIndex = 2;
            label3.Text = "Та өөрийн бэлэг өгөх гэж байгаа хүнийхээ насыг сонгоно уу";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(49, 188);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(61, 24);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "0-10";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += nasChanged;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(151, 188);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(69, 24);
            checkBox2.TabIndex = 4;
            checkBox2.Text = "11-20";
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += nasChanged;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(247, 188);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(69, 24);
            checkBox3.TabIndex = 5;
            checkBox3.Text = "21-40";
            checkBox3.UseVisualStyleBackColor = true;
            checkBox3.CheckedChanged += nasChanged;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(354, 188);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(57, 24);
            checkBox4.TabIndex = 6;
            checkBox4.Text = "+41";
            checkBox4.UseVisualStyleBackColor = true;
            checkBox4.CheckedChanged += nasChanged;
            // 
            // enter
            // 
            enter.BackColor = Color.MediumSlateBlue;
            enter.FlatAppearance.BorderSize = 0;
            enter.FlatStyle = FlatStyle.Flat;
            enter.Font = new Font("Calibri", 12F);
            enter.ForeColor = Color.White;
            enter.Location = new Point(451, 178);
            enter.Name = "enter";
            enter.Size = new Size(97, 40);
            enter.TabIndex = 7;
            enter.Text = "Enter";
            enter.UseVisualStyleBackColor = false;
            enter.Click += enter_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 11F);
            label4.ForeColor = Color.Indigo;
            label4.Location = new Point(24, 230);
            label4.Name = "label4";
            label4.Size = new Size(496, 23);
            label4.TabIndex = 8;
            label4.Text = "Тухайн насанд таарууж тохирох бэлгийн багцуудаас үзүүлнэ.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 12F);
            label5.ForeColor = Color.Indigo;
            label5.Location = new Point(24, 279);
            label5.Name = "label5";
            label5.Size = new Size(395, 24);
            label5.TabIndex = 9;
            label5.Text = "Шууд багц эсвэл бүтээгдэхүүнээс сонгох бол:";
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Calibri", 15F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(129, 337);
            button1.Name = "button1";
            button1.Size = new Size(204, 168);
            button1.TabIndex = 10;
            button1.Text = "🎁 Бэлгийн багц";
            button1.TextAlign = ContentAlignment.BottomCenter;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Calibri", 15F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(424, 337);
            button2.Name = "button2";
            button2.Size = new Size(204, 168);
            button2.TabIndex = 11;
            button2.Text = "🛍 Бүтээгдэхүүн";
            button2.TextAlign = ContentAlignment.BottomCenter;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.GhostWhite;
            ClientSize = new Size(800, 534);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(enter);
            Controls.Add(checkBox4);
            Controls.Add(checkBox3);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(label3);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "GiftShop";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel4;
        private Button nuur;
        private Button zahialga;
        private Button tuhai;
        private Label label2;
        private Label label3;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private CheckBox checkBox4;
        private Button enter;
        private Label label4;
        private Label label5;
        private Button button1;
        private Button button2;
    }
}