using System;
using System.Diagnostics;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace PdfSplitter.Forms
{
    public partial class PdfCompressForm : BaseForm
    {
        private Button selecionarButton;
        private Button comprimirButton;
        private Label infoLabel;

        private string arquivoSelecionado = "";

        public PdfCompressForm()
        {
            InitializeComponent();
            
            //this.Icon = AppIcon.GetIcon();
        }

        private void InitializeComponent()
        {
            this.selecionarButton = new Button();
            this.comprimirButton = new Button();
            this.infoLabel = new Label();

            // FORM
            this.Text = "Comprimir PDF";
            this.Width = 450;
            this.Height = 300;
            this.StartPosition =
                FormStartPosition.CenterScreen;

            // BOTÃO SELECIONAR
            selecionarButton.Text =
                "Selecionar PDF";

            selecionarButton.Width = 180;

            selecionarButton.Height = 45;

            selecionarButton.Top = 40;

            selecionarButton.Left = 120;

            selecionarButton.Click +=
                SelecionarButton_Click;

            // LABEL
            infoLabel.Text =
                "Compressão máxima do PDF";

            infoLabel.Top = 105;

            infoLabel.Left = 120;

            infoLabel.Width = 250;

            // BOTÃO COMPRIMIR
            comprimirButton.Text =
                "Comprimir PDF";

            comprimirButton.Width = 180;

            comprimirButton.Height = 45;

            comprimirButton.Top = 140;

            comprimirButton.Left = 120;

            comprimirButton.Click +=
                ComprimirButton_Click;

            // ADICIONA CONTROLES
            this.Controls.Add(
                selecionarButton
            );

            this.Controls.Add(
                infoLabel
            );

            this.Controls.Add(
                comprimirButton
            );
        }

        private void SelecionarButton_Click(
            object? sender,
            EventArgs e
        )
        {
            OpenFileDialog openFileDialog =
                new OpenFileDialog();

            openFileDialog.Filter =
                "PDF Files|*.pdf";

            if (
                openFileDialog.ShowDialog()
                == DialogResult.OK
            )
            {
                arquivoSelecionado =
                    openFileDialog.FileName;

                MessageBox.Show(
                    "PDF selecionado!"
                );
            }
        }

        private void ComprimirButton_Click(
            object? sender,
            EventArgs e
        )
        {
            if (
                string.IsNullOrEmpty(
                    arquivoSelecionado
                )
            )
            {
                MessageBox.Show(
                    "Selecione um PDF primeiro."
                );

                return;
            }

            try
            {
                ComprimirPdf(
                    arquivoSelecionado
                );

                MessageBox.Show(
                    "PDF comprimido com sucesso!"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro: {ex.Message}"
                );
            }
        }

        private void ComprimirPdf(
            string caminhoPdf
        )
        {
            string pastaSaida = Path.Combine(
                Path.GetDirectoryName(caminhoPdf)!,
                "PDF_COMPRIMIDO"
            );

            Directory.CreateDirectory(
                pastaSaida
            );

            string nomeArquivo =
                Path.GetFileNameWithoutExtension(
                    caminhoPdf
                );

            string outputFile = Path.Combine(
                pastaSaida,
                $"{nomeArquivo}_comprimido.pdf"
            );

            // Ghostscript
            string gsPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Ghostscript",
                "gswin64c.exe"
            );

            string argumentos =
                "-sDEVICE=pdfwrite " +
                "-dCompatibilityLevel=1.4 " +
                "-dPDFSETTINGS=/screen " +
                "-dNOPAUSE " +
                "-dQUIET " +
                "-dBATCH " +
                $"-sOutputFile=\"{outputFile}\" " +
                $"\"{caminhoPdf}\"";

            Process processo =
                new Process();

            processo.StartInfo.FileName =
                gsPath;

            processo.StartInfo.Arguments =
                argumentos;

            processo.StartInfo.CreateNoWindow =
                true;

            processo.StartInfo.UseShellExecute =
                false;

            processo.Start();

            processo.WaitForExit();
        }
    }
}