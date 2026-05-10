using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace donem_2_proje_2

{

    public partial class Sorular : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]//hatayı gideriyor diye yazdım sebebini bulamadım :D
        public string SecilenDosyaYolu { get; set; }
        public List<string> Kelimeler { get; set; }
        public List<string> Anlamlar { get; set; }
        private Random random = new Random();
        private int puan = 0;
        private int soruSayisi = 0;
        private int toplamSoru = 0;
        private string dogruCevap;
        private bool cevapVerildi = false;

        public Sorular()
        {
            InitializeComponent();
        }

        private void Sorular_Load(object sender, EventArgs e)
        {
            if (Kelimeler == null || Anlamlar == null || Kelimeler.Count == 0)
            {
                MessageBox.Show("Sözlük yüklenemedi!", "Hata");
                this.Close();
                return;
            }

            toplamSoru = Kelimeler.Count;
            YeniSoruGoster();
        }

        private void YeniSoruGoster()
        {
            if (soruSayisi >= toplamSoru)
            {
                MessageBox.Show($"Tebrikler! Tüm soruları tamamladınız.\nToplam Puan: {puan}", "Oyun Bitti");
                this.Close();
                return;
            }

            cevapVerildi = false;
            int soruIndex = random.Next(Kelimeler.Count);
            string kelime = Kelimeler[soruIndex];
            string anlam = Anlamlar[soruIndex];

            // Kelime ve anlamı listeden kaldır ki tekrar sorulmasın
            Kelimeler.RemoveAt(soruIndex);
            Anlamlar.RemoveAt(soruIndex);

            // Soruyu göster
            label1.Text = $"{kelime}";
            dogruCevap = anlam;

            // Şıkları oluştur
            List<string> siklar = new List<string> { anlam };
            List<string> kullanilanAnlamlar = new List<string> { anlam };

            // 3 yanlış şık ekle
            int denemeSayisi = 0;
            while (siklar.Count < 4 && denemeSayisi < 100) // Sonsuz döngüyü önlemek için
            {
                denemeSayisi++;
                int randomIndex = random.Next(Anlamlar.Count);
                string yanlisCevap = Anlamlar[randomIndex];

                if (!kullanilanAnlamlar.Contains(yanlisCevap))
                {
                    siklar.Add(yanlisCevap);
                    kullanilanAnlamlar.Add(yanlisCevap);
                }
            }

            // Eğer yeterli benzersiz şık bulunamadıysa, kalan şıkları tekrar kullanarak doldur
            while (siklar.Count < 4)
            {
                siklar.Add("Cevap bulunamadı");
            }

            // Şıkları karıştır
            siklar = siklar.OrderBy(x => random.Next()).ToList();

            button1.Text = siklar[0];
            button2.Text = siklar[1];
            button3.Text = siklar[2];
            button4.Text = siklar[3];

            // Puan ve soru bilgilerini güncelle
            label2.Text = $"Puan: {puan}";
            label3.Text = $"Soru: {soruSayisi + 1}/{toplamSoru}";

            // Butonları sıfırla
            button1.BackColor = SystemColors.Control;
            button2.BackColor = SystemColors.Control;
            button3.BackColor = SystemColors.Control;
            button4.BackColor = SystemColors.Control;
        }

        private void CevapKontrol(Button secilenButon)
        {
            if (cevapVerildi) return;

            string secilenCevap = secilenButon.Text;
            cevapVerildi = true;

            if (secilenCevap == dogruCevap)
            {
                puan += 10;
                secilenButon.BackColor = Color.Green;
                soruSayisi++;
                label2.Text = $"Puan: {puan}";
                Task.Delay(1000).ContinueWith(_ => this.Invoke(new Action(YeniSoruGoster)));
            }
            else
            {
                secilenButon.BackColor = Color.Red;
                // Doğru cevabı bul
                if (button1.Text == dogruCevap) button1.BackColor = Color.Green;
                else if (button2.Text == dogruCevap) button2.BackColor = Color.Green;
                else if (button3.Text == dogruCevap) button3.BackColor = Color.Green;
                else if (button4.Text == dogruCevap) button4.BackColor = Color.Green;

                Task.Delay(2000).ContinueWith(_ => this.Invoke(new Action(() =>
                {
                    soruSayisi++;
                    YeniSoruGoster();
                })));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CevapKontrol(button1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CevapKontrol(button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CevapKontrol(button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CevapKontrol(button4);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
