using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProjct
{
    
    public partial class Form1 : Form
    {
       private void CalculPrice()
        {
         int Price = 0 ;
            String sandt = "";
            if (RB1.Checked)
            {
                Price += 10;
                sandt += " Small ";
            }
            else if (RB2.Checked)
            {
                Price += 20;
                sandt += " Medium ";
            }

            else if (RB3.Checked)
            { Price += 30;
                sandt += " Big "; 
            }

            if (RB4chess.Checked)
            {
                Price += 7;
                sandt += " 4 Formage ";
            }
            else if (RBthon.Checked)
            {
                Price += 5;
                sandt += " Thon ";
            }
            else if (RBscalope.Checked)
            {
                Price += 10;
                sandt += " Scalope ";
            }
            if (chkbExtraChess.Checked)
                Price += 3;
            if (chkbfrite.Checked)
                Price += 2; 
            if (chkbJus.Checked) 
                Price += 2;
            totalPrice.Text = Price.ToString("0.00") +"DT";
            labelsizendtype.Text = sandt; 
        } 
        private void WhereYouEat()
        {
            string eat="";
            if (RBtakeout.Checked)
                eat = "Take out ";
            else if (RBeatin.Checked)
                eat = "Eat In";
            labelEat.Text = eat;   

        } 
        private void Topping()
        {
            string Top = "";
            if (chkbExtraChess.Checked)
                Top += " Extra Chees";
            if (chkbfrite.Checked)
                Top += " Frite";
            if (chkbJus.Checked)
                Top += " Jus"; 
            toppinglabel.Text = Top; 
        }
       
        public Form1()
        {
            InitializeComponent();
            RB1.Checked = false;
            RB2.Checked = false;
            RB3.Checked = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
          
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            CalculPrice();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void chkbExtraChess_CheckedChanged(object sender, EventArgs e)
        {
            CalculPrice();
            Topping();  
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            CalculPrice();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void totalPrice_Click(object sender, EventArgs e)
        {
              
        }

        private void RB1_CheckedChanged(object sender, EventArgs e)
        {
            CalculPrice();
        }

        private void RB3_CheckedChanged(object sender, EventArgs e)
        {
            CalculPrice();
        }

        private void chkbfrite_CheckedChanged(object sender, EventArgs e)
        {
            Topping();
            CalculPrice();
        }

        private void chkbJus_CheckedChanged(object sender, EventArgs e)
        {
            CalculPrice();
            Topping(); 
        }

        private void RBscalope_CheckedChanged(object sender, EventArgs e)
        {
            CalculPrice(); 
        }

        private void RB4chess_CheckedChanged(object sender, EventArgs e)
        {
            CalculPrice(); 
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void sizendtype_Click(object sender, EventArgs e)
        {
         
        }

        private void label5_Click(object sender, EventArgs e)
        {
          
        }

        private void RBtakeout_CheckedChanged(object sender, EventArgs e)
        {
            WhereYouEat(); 
        }

        private void RBeatin_CheckedChanged(object sender, EventArgs e)
        {
            WhereYouEat(); 
        }

        private void toppinglabel_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

         groupBox1.Enabled = false; 
         groupBox2.Enabled = false;
         groupBox3.Enabled = false;
         groupBox4.Enabled = false;
            MessageBox.Show("Your Order is Confirmed", "Confirm Order", MessageBoxButtons.OK, MessageBoxIcon.Information); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            groupBox1.Enabled = true;
            groupBox2.Enabled = true;
            groupBox3.Enabled = true;
            groupBox4.Enabled = true;   
        }

        private void chkbfrite_CheckedChanged_1(object sender, EventArgs e)
        {
            CalculPrice();
            Topping(); 
        }

        private void chkbExtraChess_CheckedChanged_1(object sender, EventArgs e)
        {
            CalculPrice();
            Topping();
        }

        private void chkbJus_CheckedChanged_1(object sender, EventArgs e)
        {
            CalculPrice();
            Topping();
        }
    }
}
