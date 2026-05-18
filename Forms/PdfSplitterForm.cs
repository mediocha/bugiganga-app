using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using UglyToad.PdfPig;
using System.Drawing;

namespace PdfSplitter.Forms
{
    public class PdfSplitterForm : BaseForm
    {
        private Button selecionarButton;
        private Button dividirButton;
        private TextBox tamanhoTextBox;
        private Label label;

        private string arquivoSelecionado = "";

        public PdfSplitterForm()
        {
            //this.Icon = AppIcon.GetIcon();


            // Configuração da janela
            this.Text = "Bugiganga - Divisor de PDF por MB";
            this.Width = 500;
            this.Height = 300;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Botão selecionar PDF
            selecionarButton = new Button();
            selecionarButton.Text = "Selecionar PDF";
            selecionarButton.Width = 150;
            selecionarButton.Top = 30;
            selecionarButton.Left = 30;
            selecionarButton.Click += SelecionarButton_Click;

            // Label
            label = new Label();
            label.Text = "Tamanho máximo por arquivo (MB):";
            label.Top = 90;
            label.Left = 30;
            label.Width = 300;

            // Campo tamanho
            tamanhoTextBox = new TextBox();
            tamanhoTextBox.Top = 120;
            tamanhoTextBox.Left = 30;
            tamanhoTextBox.Width = 100;

            // Botão dividir
            dividirButton = new Button();
            dividirButton.Text = "Dividir PDF";
            dividirButton.Width = 150;
            dividirButton.Top = 120;
            dividirButton.Left = 160;
            dividirButton.Click += DividirButton_Click;

            // Adiciona elementos
            this.Controls.Add(selecionarButton);
            this.Controls.Add(label);
            this.Controls.Add(tamanhoTextBox);
            this.Controls.Add(dividirButton);
        }

        private void SelecionarButton_Click(object? sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "PDF Files|*.pdf";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                arquivoSelecionado = openFileDialog.FileName;

                MessageBox.Show("PDF selecionado com sucesso!");
            }
        }

        private void DividirButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(arquivoSelecionado))
            {
                MessageBox.Show("Selecione um PDF primeiro.");
                return;
            }

            if (!double.TryParse(tamanhoTextBox.Text, out double tamanhoMB))
            {
                MessageBox.Show("Digite um tamanho válido.");
                return;
            }

            try
            {
                DividirPdf(arquivoSelecionado, tamanhoMB);

                MessageBox.Show("PDF dividido com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}");
            }
        }

        private void DividirPdf(string caminhoPdf, double tamanhoMaximoMB)
        {
            string pastaSaida = Path.Combine(
                Path.GetDirectoryName(caminhoPdf)!,
                "PDF_DIVIDIDO"
            );

            Directory.CreateDirectory(pastaSaida);

            // Ghostscript no PATH do Windows
            // Ghostscript
            string gsPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Ghostscript",
                "gswin64c.exe"
            );

            long margemSeguranca =
                200 * 1024; // 200 KB

            long tamanhoMaximoBytes =
                (long)(
                    tamanhoMaximoMB
                    * 1024
                    * 1024
                ) - margemSeguranca;

            int totalPaginas;

            using (PdfDocument pdf =
                PdfDocument.Open(caminhoPdf))
            {
                totalPaginas = pdf.NumberOfPages;
            }

            int paginaAtual = 1;
            int parte = 1;

            while (paginaAtual <= totalPaginas)
            {
                int ultimaPaginaValida = paginaAtual;

                for (
                    int paginaFim = paginaAtual;
                    paginaFim <= totalPaginas;
                    paginaFim++
                )
                {
                    string arquivoTeste = Path.Combine(
                        pastaSaida,
                        "teste_temp.pdf"
                    );

                    string argumentosTeste =
                        $"-sDEVICE=pdfwrite " +
                        $"-dNOPAUSE -dBATCH -dSAFER " +
                        $"-dFirstPage={paginaAtual} " +
                        $"-dLastPage={paginaFim} " +
                        $"-sOutputFile=\"{arquivoTeste}\" " +
                        $"\"{caminhoPdf}\"";

                    Process processoTeste = new Process();

                    processoTeste.StartInfo.FileName = gsPath;
                    processoTeste.StartInfo.Arguments =
                        argumentosTeste;

                    processoTeste.StartInfo.CreateNoWindow = true;
                    processoTeste.StartInfo.UseShellExecute = false;

                    processoTeste.Start();

                    processoTeste.WaitForExit();

                    long tamanhoArquivo =
                        new FileInfo(arquivoTeste).Length;

                    if (File.Exists(arquivoTeste))
                    {
                        File.Delete(arquivoTeste);
                    }

                    if (tamanhoArquivo > tamanhoMaximoBytes)
                    {
                        break;
                    }

                    ultimaPaginaValida = paginaFim;
                }

               string nomeArquivo =
                    Path.GetFileNameWithoutExtension(
                        caminhoPdf
                    );

                string outputFile = Path.Combine(
                    pastaSaida,
                    $"{nomeArquivo}_parte_{parte}.pdf"
                );

                string argumentosFinal =
                    $"-sDEVICE=pdfwrite " +
                    $"-dNOPAUSE -dBATCH -dSAFER " +
                    $"-dFirstPage={paginaAtual} " +
                    $"-dLastPage={ultimaPaginaValida} " +
                    $"-sOutputFile=\"{outputFile}\" " +
                    $"\"{caminhoPdf}\"";

                Process processoFinal = new Process();

                processoFinal.StartInfo.FileName = gsPath;
                processoFinal.StartInfo.Arguments =
                    argumentosFinal;

                processoFinal.StartInfo.CreateNoWindow = true;
                processoFinal.StartInfo.UseShellExecute = false;

                processoFinal.Start();

                processoFinal.WaitForExit();

                paginaAtual = ultimaPaginaValida + 1;

                parte++;
            }
        }

    }
}