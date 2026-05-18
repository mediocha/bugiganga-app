using System;
using System.Windows.Forms;
using System.Drawing;

namespace PdfSplitter.Forms
{
    public partial class MainForm : BaseForm
    {
        
        public MainForm()
        {
            InitializeComponent();
            
            this.Load += MainForm_Load;

        }
        private void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                // Descobre exatamente onde o programa está rodando
                string pastaDoExe = AppDomain.CurrentDomain.BaseDirectory;
                string caminhoDoIcone = Path.Combine(pastaDoExe, "Assets", "bugiganga_logo.ico");

                if (File.Exists(caminhoDoIcone))
                {
                    // Força o carregamento direto do arquivo do disco
                    this.Icon = new Icon(caminhoDoIcone);
                }
                else
                {
                    MessageBox.Show($"O arquivo não foi encontrado neste caminho:\n{caminhoDoIcone}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"O arquivo existe, mas deu erro ao ler: {ex.Message}");
            }
        }

        private void abrirDivisorButton_Click(
            object? sender,
            EventArgs e
        )
        {
            PdfSplitterForm tela =
                new PdfSplitterForm();

            tela.ShowDialog();
        }

        private void abrirCompressorButton_Click(
            object? sender,
            EventArgs e
        )
        {
            PdfCompressForm tela =
                new PdfCompressForm();

            tela.ShowDialog();
        }
    }
}