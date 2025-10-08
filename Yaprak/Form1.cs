using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Yaprak
{
    public partial class Form1: Form
    {
        bool FormIlkAcildi = true;
        int BoyaKalinligi = 10;
        float Pi = 3.1416f;
        byte bR = 98;
        byte kR = 57;
        int KaliteIndex = 93;
        int  buyutecIndex = 350;
        Pen Boyakalemi;
        Color Boya = new Color() ;
        Graphics grafik;
        Pen silBoyaKalemi;
        Color silBoya;
        float Periyot;
        float OX;
        float OY;
        Point[] Nokta;
        Bitmap bitmap;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Boya = Color.DarkOrange;
            Boyakalemi = new Pen(Boya, BoyaKalinligi);
            silBoya = picBax.BackColor;
            silBoyaKalemi = new Pen(silBoya, BoyaKalinligi);
            updwBuYaricap.Maximum = 100;
            updwBuYaricap.Minimum = 1;
            updwBuYaricap.Value = bR;
            updwKuYaricap.Value = kR;
            updwKuYaricap.Minimum = 1;
            updwKalite.Value = KaliteIndex;
            nmBuyutec.Value = buyutecIndex;
            btRenk.BackColor = Boya;
            Ciz();
            FormIlkAcildi = false;
    }
        private void Ciz()
        {
            if (kR == 0)
                return;
            else
            {
                if (picBax.Width != 0)
                {
                    if (bitmap != null) 
                    { 
                        bitmap.Dispose();
                        grafik.Dispose();
                        Memory.FlushMemory();
             
                    }
                    OX = picBax.Width * 5;
                    OY = picBax.Height * 5;
                    diziOluþtur();


                    bitmap = new Bitmap(picBax.Width * 10, picBax.Height * 10);
                    bitmap.MakeTransparent();
                    grafik = Graphics.FromImage(bitmap);
                    grafik.DrawLines(Boyakalemi, Nokta);
                    picBax.Image = bitmap;

                }



            }
        }
        private void updwKuYaricap_ValueChanged(object sender, EventArgs e)
        {

            if(FormIlkAcildi==false)
            {
                kR = Convert.ToByte(updwKuYaricap.Value);
                Ciz();
            }

        }

        private void updwBuYaricap_ValueChanged(object sender, EventArgs e)
        {
            if( FormIlkAcildi == false)
            {
                bR = Convert.ToByte(updwBuYaricap.Value);
                Ciz();
            }

        }

        private bool Sadelestir(ref  Int16 B,ref Int16 K)
        {
            byte i = 3;

            if(K==1 || B == 1)
            {
                return false;
            }
            else
            {
                while( K % 2 == 0 && B % 2 == 0)
                {
                    K = Convert.ToByte(K / 2);
                    B = Convert.ToByte(B / 2);

                }
                if(K==1 || B == 1)
                {
                    return true;
                }
                else
                {

                    do
                    {
                        if( K % i ==0 && B % i % i == 0)
                        {
                            K = Convert.ToByte(K / i);
                            B = Convert.ToByte(B / i);

                        }
                        else
                        {
                            i = Convert.ToByte(i + 2);

                        }

                    } while (i<=K && i<=B);
                }

            }
            return true;
        }

        private int MaxBuyukYCapHesapla()
        {
            if (picBax.Height < picBax.Width)
                return picBax.Height / 2;
            else
                return picBax.Width / 2;

        }

        private void updwKalite_ValueChanged(object sender, EventArgs e)
        {
            if(FormIlkAcildi==false)
            {
                KaliteIndex =Convert .ToInt32( updwKalite.Value);
                Ciz();
            }
        }

        private void nmBuyutec_ValueChanged(object sender, EventArgs e)
        {
            if(FormIlkAcildi==false)
            {
                buyutecIndex =Convert.ToInt32( nmBuyutec.Value);
                Ciz();
            }
        }

        private void nmKalinlik_ValueChanged(object sender, EventArgs e)
        {
            if(FormIlkAcildi ==false)
            {
                BoyaKalinligi = Convert.ToInt32(nmKalinlik.Value);
                Boyakalemi = new Pen(Boya, BoyaKalinligi);
                Ciz();
            }
        }
        private void diziOluþtur()
        {
            if (kR == 0)
                return;
            float  k3, k4, k5;
            float Alfa;
            int alfaIndex;
            float X, Y;
            Int16 sadeKR = kR;
            Int16 sadeBR = bR;
            float sbR = bR * (buyutecIndex / 10f);
            float skR = kR * (buyutecIndex / 10f);
            Sadelestir(ref  sadeBR, ref sadeKR);

            if (sadeBR % 2 == 0)
                Periyot = 2 * Pi * sadeKR;
            else
                Periyot = 4 * Pi * sadeKR;
            float k2 = Periyot / KaliteIndex;
            Nokta = new Point[KaliteIndex];

            for (alfaIndex  = 0; alfaIndex  <  KaliteIndex; alfaIndex ++)
            {
                Alfa = alfaIndex * k2;
                k3 = Alfa * bR / (2 * kR);
                k4 = Alfa + k3;
                k5 = Convert .ToInt32(  2 * skR * Math .Sin(k3));

                X =Convert .ToSingle( sbR * Math.Cos(Alfa) - k5 * Math.Sin(k4));

                Y = Convert.ToSingle(sbR * Math.Sin(Alfa) + k5 * Math.Cos(k4));
                Nokta[alfaIndex] = new Point(Convert.ToInt32(OX + X), Convert.ToInt32(OY + Y));

            }
        }

        private void btRenk_Click(object sender, EventArgs e)
        {
            DialogResult Secim = colorDialog1.ShowDialog();
            if (Secim == DialogResult.OK)
            {
                Boya = colorDialog1.Color;
                Boyakalemi = new Pen(Boya, BoyaKalinligi);
                btRenk.BackColor = Boya;
                Ciz();

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Ciz();
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
                           saveFileDialog1.Title = "Resmi Kaydeceðiniz Yeri Seçin";
     saveFileDialog1.Filter = "PNG Dosyasý|*.png | JPG Dosyasý|*.jpg";
            DialogResult secim = saveFileDialog1.ShowDialog();
        if (secim == DialogResult.OK)
            {
                if (saveFileDialog1.FilterIndex == 2)
                {
                    if (bitmap != null)
                    {
                        bitmap.Dispose();
                        grafik.Dispose();
                        Memory.FlushMemory();

                    }
                    diziOluþtur();
                    bitmap = new Bitmap(picBax.Width * 10, picBax.Height * 10);
                    grafik = Graphics.FromImage(bitmap);
                    grafik.FillRectangle(new SolidBrush(picBax.BackColor), new Rectangle(0, 0, bitmap.Width, bitmap.Height));
                    grafik.DrawLines(Boyakalemi, Nokta);
                    picBax.Image = bitmap;



                    //bitmap.Save(saveFileDialog1.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                    picBax.Image.Save(saveFileDialog1.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                }
                else
                {
                    picBax.Image.Save(saveFileDialog1.FileName, System.Drawing.Imaging.ImageFormat.Png);

                }

            }
        }

        private void çýkýþToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult secim = colorDialog1.ShowDialog();
            if(secim == DialogResult.OK)
            {
                picBax.BackColor = colorDialog1.Color;
                btArkaPlanRengi.BackColor = colorDialog1.Color;
            }
        }
    }

    public class Memory
    {
        [DllImportAttribute("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]

        private static extern int SetProcessWorkingSetSize(IntPtr process, int minimumWorkingSetSize, int maximumWorkingSetSize);

        public static void FlushMemory()
        {

            GC.Collect();

            GC.WaitForPendingFinalizers();

            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {

                SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle, -1, -1);

            }

        }
    }

}
