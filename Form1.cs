using System;
using System.Windows.Forms;

namespace BD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        private void nuur_Click(object sender, EventArgs e)
        {
            
        }

        private void zahialga_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.ShowDialog();
        }

        private void tuhai_Click(object sender, EventArgs e)
        {
            MessageBox.Show("GiftShop - таны хайртай хүмүүст зориулсан бэлгийн дэлгүүр.\n\nУтас: 9900-0000",
                "Бидний тухай");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form6 f = new Form6();
            f.ShowDialog();
        }

        private void nasChanged(object sender, EventArgs e)
        {
            CheckBox daragdsan = (CheckBox)sender;
            if (daragdsan.Checked == false)
            {
                return;
            }

            if (daragdsan != checkBox1) checkBox1.Checked = false;
            if (daragdsan != checkBox2) checkBox2.Checked = false;
            if (daragdsan != checkBox3) checkBox3.Checked = false;
            if (daragdsan != checkBox4) checkBox4.Checked = false;
        }

        private void enter_Click(object sender, EventArgs e)
        {
            string sanal = "";

            if (checkBox1.Checked)
            {
                sanal = "0-10 насанд: Ухлаа, бөмбөлөг, шоколад, бялуу зэрэг бэлгүүд тохиромжтой.";
            }
            else if (checkBox2.Checked)
            {
                sanal = "11-20 насанд: Гоё аяга, шоколад, бялуу, цэцэг зэрэг бэлгүүд тохиромжтой.";
            }
            else if (checkBox3.Checked)
            {
                sanal = "21-40 насанд: Сарнай цэцэг, дарс, ээмэг/зүүлт, шоколад зэрэг бэлгүүд тохиромжтой.";
            }
            else if (checkBox4.Checked)
            {
                sanal = "41+ насанд: Дарс, цэцэг, аяга, шоколадны хайрцаг зэрэг бэлгүүд тохиромжтой.";
            }
            else
            {
                MessageBox.Show("Насны ангилалаа сонгоно уу.", "GiftShop");
                return;
            }

            MessageBox.Show(sanal, "Санал болгох бэлэг");
        }
    }
}