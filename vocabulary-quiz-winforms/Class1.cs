//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace donem_2_proje_2
//{
//    internal class Class1
//    {
//        using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.IO;
//using static System.Windows.Forms.DataFormats;

//namespace donem_2_proje_2
//    {
//        public partial class Menu : Form
//        {
//            private List<string> kelimeler = new List<string>();
//            private List<string> anlamlar = new List<string>();
//            public bool dosyaYuklendiMi = false;

//            public Menu()
//            {
//                InitializeComponent();
//                button2.Enabled = false; // Başlangıçta Başlat butonunu devre dışı bırak
//            }

//            private void Menu_Load(object sender, EventArgs e)
//            {
//                string klasorYolu = Application.StartupPath;

//                if (Directory.Exists(klasorYolu))
//                {
//                    string[] dosyalar = Directory.GetFiles(klasorYolu, "*.txt");
//                    comboBox1.Items.Clear();

//                    foreach (string dosya in dosyalar)
//                    {
//                        comboBox1.Items.Add(Path.GetFileName(dosya));
//                    }
//                }
//                else
//                {
//                    MessageBox.Show("Sözlük klasörü bulunamadı.");
//                }
//            }

//            private void button1_Click(object sender, EventArgs e)
//            {
//                if (comboBox1.SelectedItem != null)
//                {
//                    string secilenDosyaAdi = comboBox1.SelectedItem.ToString();
//                    string tamDosyaYolu = Path.Combine(Application.StartupPath, secilenDosyaAdi);

//                    try
//                    {
//                        string[] satirlar = File.ReadAllLines(tamDosyaYolu);
//                        kelimeler.Clear();
//                        anlamlar.Clear();

//                        foreach (string satir in satirlar)
//                        {
//                            string[] parcalar = satir.Split('\t');
//                            if (parcalar.Length == 2)
//                            {
//                                kelimeler.Add(parcalar[0]);
//                                anlamlar.Add(parcalar[1]);
//                            }
//                        }

//                        if (kelimeler.Count > 0)
//                        {
//                            dosyaYuklendiMi = true;
//                            button2.Enabled = true;
//                            MessageBox.Show("Sözlük başarıyla yüklendi!", "Bilgi");
//                        }
//                        else
//                        {
//                            MessageBox.Show("Sözlük dosyası boş veya hatalı format!", "Hata");
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        MessageBox.Show("Dosya yüklenirken hata oluştu: " + ex.Message, "Hata");
//                    }
//                }
//                else
//                {
//                    MessageBox.Show("Lütfen bir sözlük seçin.", "Uyarı");
//                }
//            }

//            private void button2_Click(object sender, EventArgs e)
//            {
//                if (dosyaYuklendiMi)
//                {
//                    Sorular sorularFormu = new Sorular();
//                    sorularFormu.Kelimeler = kelimeler;
//                    sorularFormu.Anlamlar = anlamlar;
//                    sorularFormu.Show();
//                    this.Hide();
//                }
//                else
//                {
//                    MessageBox.Show("Lütfen önce bir sözlük yükleyin!", "Uyarı");
//                }
//            }

//            private void button3_Click(object sender, EventArgs e)
//            {
//                Application.Exit();
//            }

//            private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
//            {

//            }

//            private void label1_Click(object sender, EventArgs e)
//            {

//            }
//        }
//    }

//}
//}
