namespace PizzaProjct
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.RB3 = new System.Windows.Forms.RadioButton();
            this.RB2 = new System.Windows.Forms.RadioButton();
            this.RB1 = new System.Windows.Forms.RadioButton();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.RBthon = new System.Windows.Forms.RadioButton();
            this.RB4chess = new System.Windows.Forms.RadioButton();
            this.RBscalope = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.RBeatin = new System.Windows.Forms.RadioButton();
            this.RBtakeout = new System.Windows.Forms.RadioButton();
            this.labelprice = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.totalPrice = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.labelsizendtype = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.toppinglabel = new System.Windows.Forms.Label();
            this.labelEat = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.chkbExtraChess = new System.Windows.Forms.CheckBox();
            this.chkbJus = new System.Windows.Forms.CheckBox();
            this.chkbfrite = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.RB3);
            this.groupBox1.Controls.Add(this.RB2);
            this.groupBox1.Controls.Add(this.RB1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 66);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(195, 118);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Size : ";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // RB3
            // 
            this.RB3.AutoSize = true;
            this.RB3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RB3.Location = new System.Drawing.Point(15, 85);
            this.RB3.Name = "RB3";
            this.RB3.Size = new System.Drawing.Size(50, 24);
            this.RB3.TabIndex = 3;
            this.RB3.Text = "Big";
            this.RB3.UseVisualStyleBackColor = true;
            this.RB3.CheckedChanged += new System.EventHandler(this.RB3_CheckedChanged);
            // 
            // RB2
            // 
            this.RB2.AutoSize = true;
            this.RB2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RB2.Location = new System.Drawing.Point(15, 55);
            this.RB2.Name = "RB2";
            this.RB2.Size = new System.Drawing.Size(83, 24);
            this.RB2.TabIndex = 2;
            this.RB2.Text = "Medium";
            this.RB2.UseVisualStyleBackColor = true;
            this.RB2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // RB1
            // 
            this.RB1.AutoSize = true;
            this.RB1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RB1.Location = new System.Drawing.Point(15, 25);
            this.RB1.Name = "RB1";
            this.RB1.Size = new System.Drawing.Size(66, 24);
            this.RB1.TabIndex = 1;
            this.RB1.Text = "Small";
            this.RB1.UseVisualStyleBackColor = true;
            this.RB1.CheckedChanged += new System.EventHandler(this.RB1_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MV Boli", 26.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(223, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(314, 46);
            this.label1.TabIndex = 1;
            this.label1.Text = "Make Your Pizza";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // RBthon
            // 
            this.RBthon.AutoSize = true;
            this.RBthon.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RBthon.Location = new System.Drawing.Point(5, 28);
            this.RBthon.Name = "RBthon";
            this.RBthon.Size = new System.Drawing.Size(69, 26);
            this.RBthon.TabIndex = 7;
            this.RBthon.TabStop = true;
            this.RBthon.Text = "Thon";
            this.RBthon.UseVisualStyleBackColor = true;
            this.RBthon.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // RB4chess
            // 
            this.RB4chess.AutoSize = true;
            this.RB4chess.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RB4chess.Location = new System.Drawing.Point(6, 92);
            this.RB4chess.Name = "RB4chess";
            this.RB4chess.Size = new System.Drawing.Size(115, 26);
            this.RB4chess.TabIndex = 8;
            this.RB4chess.TabStop = true;
            this.RB4chess.Text = "4 Formage";
            this.RB4chess.UseVisualStyleBackColor = true;
            this.RB4chess.CheckedChanged += new System.EventHandler(this.RB4chess_CheckedChanged);
            // 
            // RBscalope
            // 
            this.RBscalope.AutoSize = true;
            this.RBscalope.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RBscalope.Location = new System.Drawing.Point(5, 60);
            this.RBscalope.Name = "RBscalope";
            this.RBscalope.Size = new System.Drawing.Size(91, 26);
            this.RBscalope.TabIndex = 9;
            this.RBscalope.TabStop = true;
            this.RBscalope.Text = "Scalope";
            this.RBscalope.UseVisualStyleBackColor = true;
            this.RBscalope.CheckedChanged += new System.EventHandler(this.RBscalope_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.RBscalope);
            this.groupBox2.Controls.Add(this.RBthon);
            this.groupBox2.Controls.Add(this.RB4chess);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(12, 241);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(224, 160);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Type : ";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.RBeatin);
            this.groupBox3.Controls.Add(this.RBtakeout);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(242, 241);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(224, 120);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Where you Eat";
            // 
            // RBeatin
            // 
            this.RBeatin.AutoSize = true;
            this.RBeatin.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RBeatin.Location = new System.Drawing.Point(110, 28);
            this.RBeatin.Name = "RBeatin";
            this.RBeatin.Size = new System.Drawing.Size(73, 26);
            this.RBeatin.TabIndex = 9;
            this.RBeatin.TabStop = true;
            this.RBeatin.Text = "Eat In";
            this.RBeatin.UseVisualStyleBackColor = true;
            this.RBeatin.CheckedChanged += new System.EventHandler(this.RBeatin_CheckedChanged);
            // 
            // RBtakeout
            // 
            this.RBtakeout.AutoSize = true;
            this.RBtakeout.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RBtakeout.Location = new System.Drawing.Point(5, 28);
            this.RBtakeout.Name = "RBtakeout";
            this.RBtakeout.Size = new System.Drawing.Size(99, 26);
            this.RBtakeout.TabIndex = 7;
            this.RBtakeout.TabStop = true;
            this.RBtakeout.Text = "Take out";
            this.RBtakeout.UseVisualStyleBackColor = true;
            this.RBtakeout.CheckedChanged += new System.EventHandler(this.RBtakeout_CheckedChanged);
            // 
            // labelprice
            // 
            this.labelprice.AutoSize = true;
            this.labelprice.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelprice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.labelprice.Location = new System.Drawing.Point(575, 335);
            this.labelprice.Name = "labelprice";
            this.labelprice.Size = new System.Drawing.Size(81, 26);
            this.labelprice.TabIndex = 10;
            this.labelprice.Text = "Price :";
            this.labelprice.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(655, 372);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 12;
            // 
            // totalPrice
            // 
            this.totalPrice.AutoSize = true;
            this.totalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.totalPrice.Location = new System.Drawing.Point(638, 372);
            this.totalPrice.Name = "totalPrice";
            this.totalPrice.Size = new System.Drawing.Size(27, 29);
            this.totalPrice.TabIndex = 13;
            this.totalPrice.Text = "0";
            this.totalPrice.Click += new System.EventHandler(this.totalPrice_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("SimSun-ExtB", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label4.Location = new System.Drawing.Point(515, 75);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(273, 19);
            this.label4.TabIndex = 15;
            this.label4.Text = "Pize Size and type is : ";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // labelsizendtype
            // 
            this.labelsizendtype.AutoSize = true;
            this.labelsizendtype.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelsizendtype.Location = new System.Drawing.Point(558, 105);
            this.labelsizendtype.Name = "labelsizendtype";
            this.labelsizendtype.Size = new System.Drawing.Size(123, 19);
            this.labelsizendtype.TabIndex = 16;
            this.labelsizendtype.Text = "No Pizza chosing";
            this.labelsizendtype.Click += new System.EventHandler(this.sizendtype_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("SimSun-ExtB", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label6.Location = new System.Drawing.Point(515, 137);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(207, 19);
            this.label6.TabIndex = 17;
            this.label6.Text = "Your Topping is : ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("SimSun-ExtB", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label7.Location = new System.Drawing.Point(515, 207);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(273, 19);
            this.label7.TabIndex = 18;
            this.label7.Text = "Where You Chose to Eat: \r\n";
            // 
            // toppinglabel
            // 
            this.toppinglabel.AutoSize = true;
            this.toppinglabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toppinglabel.Location = new System.Drawing.Point(559, 161);
            this.toppinglabel.Name = "toppinglabel";
            this.toppinglabel.Size = new System.Drawing.Size(147, 16);
            this.toppinglabel.TabIndex = 19;
            this.toppinglabel.Text = "No Topping chosing";
            this.toppinglabel.Click += new System.EventHandler(this.toppinglabel_Click);
            // 
            // labelEat
            // 
            this.labelEat.AutoSize = true;
            this.labelEat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEat.Location = new System.Drawing.Point(559, 241);
            this.labelEat.Name = "labelEat";
            this.labelEat.Size = new System.Drawing.Size(129, 16);
            this.labelEat.TabIndex = 20;
            this.labelEat.Text = "No Place chosing";
            this.labelEat.Click += new System.EventHandler(this.label5_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(231, 407);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(131, 31);
            this.button1.TabIndex = 21;
            this.button1.Text = "Confirm";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(393, 407);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(131, 31);
            this.button2.TabIndex = 22;
            this.button2.Text = "Reset";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.chkbExtraChess);
            this.groupBox4.Controls.Add(this.chkbJus);
            this.groupBox4.Controls.Add(this.chkbfrite);
            this.groupBox4.Location = new System.Drawing.Point(231, 66);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(263, 156);
            this.groupBox4.TabIndex = 23;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "groupBox4";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("NSimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(7, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 16);
            this.label3.TabIndex = 18;
            this.label3.Text = "Topping :";
            // 
            // chkbExtraChess
            // 
            this.chkbExtraChess.AutoSize = true;
            this.chkbExtraChess.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkbExtraChess.ForeColor = System.Drawing.Color.Black;
            this.chkbExtraChess.Location = new System.Drawing.Point(11, 57);
            this.chkbExtraChess.Name = "chkbExtraChess";
            this.chkbExtraChess.Size = new System.Drawing.Size(121, 26);
            this.chkbExtraChess.TabIndex = 17;
            this.chkbExtraChess.Text = "Extra Chess";
            this.chkbExtraChess.UseVisualStyleBackColor = true;
            this.chkbExtraChess.CheckedChanged += new System.EventHandler(this.chkbExtraChess_CheckedChanged_1);
            // 
            // chkbJus
            // 
            this.chkbJus.AutoSize = true;
            this.chkbJus.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkbJus.Location = new System.Drawing.Point(11, 87);
            this.chkbJus.Name = "chkbJus";
            this.chkbJus.Size = new System.Drawing.Size(60, 26);
            this.chkbJus.TabIndex = 16;
            this.chkbJus.Text = "Jus ";
            this.chkbJus.UseVisualStyleBackColor = true;
            this.chkbJus.CheckedChanged += new System.EventHandler(this.chkbJus_CheckedChanged_1);
            // 
            // chkbfrite
            // 
            this.chkbfrite.AutoSize = true;
            this.chkbfrite.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkbfrite.Location = new System.Drawing.Point(11, 25);
            this.chkbfrite.Name = "chkbfrite";
            this.chkbfrite.Size = new System.Drawing.Size(66, 26);
            this.chkbfrite.TabIndex = 15;
            this.chkbfrite.Text = "Frite";
            this.chkbfrite.UseVisualStyleBackColor = true;
            this.chkbfrite.CheckedChanged += new System.EventHandler(this.chkbfrite_CheckedChanged_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labelEat);
            this.Controls.Add(this.toppinglabel);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.labelsizendtype);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.totalPrice);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelprice);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.RadioButton RB3;
        private System.Windows.Forms.RadioButton RB2;
        private System.Windows.Forms.RadioButton RB1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton RBthon;
        private System.Windows.Forms.RadioButton RB4chess;
        private System.Windows.Forms.RadioButton RBscalope;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton RBeatin;
        private System.Windows.Forms.RadioButton RBtakeout;
        private System.Windows.Forms.Label labelprice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label totalPrice;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label labelsizendtype;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label toppinglabel;
        private System.Windows.Forms.Label labelEat;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkbExtraChess;
        private System.Windows.Forms.CheckBox chkbJus;
        private System.Windows.Forms.CheckBox chkbfrite;
    }
}

