using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BD
{
    public partial class Form6 : Form
    {
        // Багцуудын үнэ, нэр (дээрээс доош, зүүнээс баруун тийш: 3 мөр, мөр бүрд 3)
        private int[] une = { 35000, 25000, 30000, 15000, 55000, 85000, 70000, 50000, 100000 };
        private string[] ner = { "Candies", "Chocolate", "Cup", "Dessert", "Kid's Dress", "Men hoodie", "Hoodie", "Pants", "Rose" };

        private List<DomainUpDown> toonuud = new List<DomainUpDown>();
        private List<TextBox> medeelel = new List<TextBox>();
        private Button zahialahButton = null;
        private Label niitLabel = null;

        public Form6()
        {
            InitializeComponent();

            // Форм дээрх бүх control-ийг (panel дотор байгааг ч оруулаад) цуглуулна
            List<Control> buh = new List<Control>();
            Tsugluulakh(this, buh);

            foreach (Control c in buh)
            {
                if (c is Label && c.Name == "NiitUniinDun")
                {
                    niitLabel = (Label)c;
                }

                if (c is DomainUpDown)
                {
                    toonuud.Add((DomainUpDown)c);
                }
                else if (c is TextBox)
                {
                    medeelel.Add((TextBox)c);
                }
                else if (c is Button && c.Text.Contains("Захиал"))
                {
                    zahialahButton = (Button)c;
                }
            }

            // Тоо оруулах талбаруудыг дээрээс доош, зүүнээс баруун тийш эрэмбэлнэ
            toonuud.Sort(delegate (DomainUpDown a, DomainUpDown b)
            {
                Point pa = Bairshil(a);
                Point pb = Bairshil(b);
                if (Math.Abs(pa.Y - pb.Y) > 30)
                {
                    return pa.Y.CompareTo(pb.Y);
                }
                return pa.X.CompareTo(pb.X);
            });

            // Нэр, утас, хаяг талбаруудыг дээрээс доош эрэмбэлнэ
            medeelel.Sort(delegate (TextBox a, TextBox b)
            {
                return Bairshil(a).Y.CompareTo(Bairshil(b).Y);
            });

            // Тоо өөрчлөгдөх бүрт нийт дүнг шинэчилнэ
            foreach (DomainUpDown n in toonuud)
            {
                // 99-өөс 0 хүртэл буурах дарааллаар жагсаана.
                // Дээш товч өмнөх (илүү их) тоо руу, доош товч дараагийн (бага) тоо руу шилждэг тул
                // ингэж хийснээр дээш дарахад +1, доош дарахад -1 болно.
                n.Items.Clear();
                for (int i = 99; i >= 0; i--)
                {
                    n.Items.Add(i.ToString());
                }
                n.SelectedIndex = n.Items.Count - 1; // 0-ээс эхэлнэ
                n.ReadOnly = true;                   // гараар бичихгүй, зөвхөн сумаар
                n.SelectedItemChanged += ToonuudChanged;
            }

            if (zahialahButton != null)
            {
                zahialahButton.Click += Zahialah_Click;
            }

            NiitUniinDunShinechleh();
        }

        // ---------- Туслах функцүүд ----------
        private void Tsugluulakh(Control ehlel, List<Control> jagsaalt)
        {
            foreach (Control c in ehlel.Controls)
            {
                jagsaalt.Add(c);

                // DomainUpDown дотор өөрийн TextBox байдаг тул дотогш нь орохгүй
                if (c is UpDownBase)
                {
                    continue;
                }

                Tsugluulakh(c, jagsaalt);
            }
        }

        private Point Bairshil(Control c)
        {
            int x = 0;
            int y = 0;
            while (c != null && c != this)
            {
                x += c.Left;
                y += c.Top;
                c = c.Parent;
            }
            return new Point(x, y);
        }

        private int TooAvah(DomainUpDown d)
        {
            int too = 0;
            int.TryParse(d.Text, out too);
            return too;
        }

        private int NiitDun()
        {
            int niit = 0;
            for (int i = 0; i < toonuud.Count && i < une.Length; i++)
            {
                niit += une[i] * TooAvah(toonuud[i]);
            }
            return niit;
        }

        private void NiitUniinDunShinechleh()
        {
            if (niitLabel != null)
            {
                niitLabel.Text = "Нийт: " + NiitDun().ToString("N0") + "₮";
            }
        }

        private void ToonuudChanged(object sender, EventArgs e)
        {
            NiitUniinDunShinechleh();
        }

        // ---------- Захиалах товч ----------
        private void Zahialah_Click(object sender, EventArgs e)
        {
            int niit = NiitDun();

            if (niit == 0)
            {
                MessageBox.Show("Багцаа сонгож тоогоо оруулна уу.", "GiftShop");
                return;
            }

            if (medeelel.Count < 3 ||
                medeelel[0].Text.Trim() == "" ||
                medeelel[1].Text.Trim() == "" ||
                medeelel[2].Text.Trim() == "")
            {
                MessageBox.Show("Нэр, утас, хаягаа бүгдийг нь бөглөнө үү.", "GiftShop");
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Таны захиалга амжилттай боллоо!");
            sb.AppendLine();
            sb.AppendLine("Нэр: " + medeelel[0].Text);
            sb.AppendLine("Утас: " + medeelel[1].Text);
            sb.AppendLine("Хаяг: " + medeelel[2].Text);
            sb.AppendLine();

            for (int i = 0; i < toonuud.Count && i < ner.Length; i++)
            {
                int too = TooAvah(toonuud[i]);
                if (too > 0)
                {
                    sb.AppendLine(ner[i] + " x " + too + " = " + (une[i] * too).ToString("N0") + "₮");
                }
            }

            sb.AppendLine();
            sb.AppendLine("Нийт үнийн дүн: " + niit.ToString("N0") + "₮");

            MessageBox.Show(sb.ToString(), "Захиалга амжилттай");
            this.Close();
        }
    }
}