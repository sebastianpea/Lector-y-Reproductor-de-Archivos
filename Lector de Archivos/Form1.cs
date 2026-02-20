using NAudio.Wave;
using System;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lector_de_Archivos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Selecciona un archivo",
                Filter = "Todos los archivos (*.*)|*.*"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                FileInfo fi = new FileInfo(ofd.FileName);
                listBox1.Items.Add($"Nombre: {fi.Name} | Tamaño: {fi.Length} bytes | Ruta: {fi.FullName}");
            }
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string selectedItem = listBox1.SelectedItem.ToString();
                int rutaIndex = selectedItem.LastIndexOf("Ruta: ");
                if (rutaIndex >= 1)
                {
                    string filePath = selectedItem.Substring(rutaIndex + 6);

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                    return;
                }
            }

        }
        private WaveOutEvent outputDevice = new WaveOutEvent();
        private AudioFileReader audioFile;
        private string? rutaActual;
        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (outputDevice.PlaybackState == PlaybackState.Paused)
            {
                outputDevice.Play();
                return;
            }

            if (listBox1.SelectedItem == null)
                return;

            string texto = listBox1.SelectedItem.ToString();
            rutaActual = texto.Split("| Ruta: ")[1];

            outputDevice.Stop();
            audioFile = new AudioFileReader(rutaActual);
            outputDevice.Init(audioFile);
            outputDevice.Play();
            timer1.Start();
            outputDevice.Volume = trackBar1.Value / 100f;
            txtVol.Text = "Volumen: " + trackBar1.Value + "%";
            textBox1.Text = "Actualmente reproduciendo: " + Path.GetFileName(rutaActual);
        }


        private void btnPause_Click(object sender, EventArgs e)
        {
            outputDevice.Pause();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            outputDevice.Stop();
            timer1.Stop();
            trackBar.Value = 0;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            trackBar.Maximum = (int)audioFile.TotalTime.TotalSeconds;
            trackBar.Value = (int)audioFile.CurrentTime.TotalSeconds;
        }

        private void trackBar_Scroll(object sender, EventArgs e)
        {

            audioFile.CurrentTime = TimeSpan.FromSeconds(trackBar.Value);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            outputDevice.Volume = trackBar1.Value / 100f;
            txtVol.Text = "Volumen: " + trackBar1.Value + "%";
        }
    }
}
