using NAudio.Wave;
using TagLib;
using System.IO;
using File = TagLib.File;

namespace lista_de_reproduccion
{
    public partial class Form1 : Form
    {
        private WaveOutEvent outputDevice;
        private AudioFileReader audioFile;
        private string rutaArchivo = "";
        private List<string> listaRutas = new List<string>();

        // Constantes para los nombres de columna (evitan magic strings)
        private const string COL_RUTA = "colurta";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnabrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos MP3|*.mp3";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = ofd.FileName;

                var archivo = TagLib.File.Create(rutaArchivo);

                string nombre = archivo.Tag.Title;
                string artista = archivo.Tag.FirstPerformer;
                string album = archivo.Tag.Album;
                string genero = archivo.Tag.FirstGenre;
                string letra = archivo.Tag.Lyrics;
                string duracion = archivo.Properties.Duration.ToString(@"mm\:ss");

                Image portada = null;

                if (archivo.Tag.Pictures.Length > 0)
                {
                    var pic = archivo.Tag.Pictures[0];
                    MemoryStream ms = new MemoryStream(pic.Data.Data);
                    portada = Image.FromStream(ms);
                }

                // Asegurar que el orden de valores coincide con el orden de columnas:
                // Column1 (Nombre), colurta (Ruta), Colartista, colalbum, Colgenero, Colduracion, letra, Colportada
                dataGridView1.Rows.Add(
                    nombre,
                    rutaArchivo,
                    artista,
                    album,
                    genero,
                    duracion,
                    letra,
                    portada
                );

                // Mantener lista de rutas para guardar/cargar
                listaRutas.Add(rutaArchivo);
            }
        }



        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (rutaArchivo == "") return;

            if (outputDevice == null)
            {
                audioFile = new AudioFileReader(rutaArchivo);
                outputDevice = new WaveOutEvent();
                outputDevice.Init(audioFile);
            }

            outputDevice.Play();
            timer1.Start();

        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing)
            {
                outputDevice.Pause();
            }
        }

        private void btnstop6_Click(object sender, EventArgs e)
        {
            if (outputDevice != null)
            {
                if (outputDevice != null)
                {
                    outputDevice.Stop();
                    audioFile.Position = 0;
                }
            }
            timer1.Stop();
            trackBar1.Value = 0;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Usar el Name real de la columna o una constante
                var cell = dataGridView1.Rows[e.RowIndex].Cells[COL_RUTA];
                if (cell?.Value != null)
                    rutaArchivo = cell.Value.ToString();
                else
                    rutaArchivo = string.Empty;

                if (outputDevice != null)
                {
                    outputDevice.Stop();
                    outputDevice.Dispose();
                    outputDevice = null;
                }

            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("playlist.txt"))
            {
                foreach (string ruta in listaRutas)
                {
                    sw.WriteLine(ruta);
                }
            }

            MessageBox.Show("Lista guardada");
        }


        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists("playlist.txt"))
            {
                string[] rutas = System.IO.File.ReadAllLines("playlist.txt");

                foreach (string ruta in rutas)
                {
                    listaRutas.Add(ruta);

                    var archivo = TagLib.File.Create(ruta);

                    string nombre = archivo.Tag.Title;
                    string artista = archivo.Tag.FirstPerformer;
                    string album = archivo.Tag.Album;
                    string genero = archivo.Tag.FirstGenre;
                    string letra = archivo.Tag.Lyrics;
                    string duracion = archivo.Properties.Duration.ToString(@"mm\:ss");

                    Image portada = null;

                    if (archivo.Tag.Pictures.Length > 0)
                    {
                        var pic = archivo.Tag.Pictures[0];
                        MemoryStream ms = new MemoryStream(pic.Data.Data);
                        portada = Image.FromStream(ms);
                    }

                    // Igual que en btnabrir: incluir la ruta en la posición correcta
                    dataGridView1.Rows.Add(
                        nombre,
                        ruta,
                        artista,
                        album,
                        genero,
                        duracion,
                        letra,
                        portada
                    );
                }

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                lbltiempo.Text =
                    audioFile.CurrentTime.ToString(@"mm\:ss") + " / " +
                    audioFile.TotalTime.ToString(@"mm\:ss");

                if (audioFile.TotalTime.TotalSeconds > 0)
                {
                    trackBar1.Value = (int)(
                        audioFile.CurrentTime.TotalSeconds * 100 /
                        audioFile.TotalTime.TotalSeconds);
                }
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                audioFile.CurrentTime = TimeSpan.FromSeconds(
                    audioFile.TotalTime.TotalSeconds * trackBar1.Value / 100
                );
            }

        }

        private void tracbarvol_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                audioFile.Volume = tracbarvol.Value / 100f;
            }
        }
    }
}
