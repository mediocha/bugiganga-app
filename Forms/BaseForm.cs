using System;
using System.Windows.Forms;

namespace PdfSplitter.Forms
{
    public class BaseForm : Form
    {
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            try
            {
                this.Icon = PdfSplitter.AppIcon.GetIcon();
            }
            catch (Exception ex)
            {
                // Se o arquivo sumir de novo, ele te avisa no console de saída do Visual Studio
                System.Diagnostics.Debug.WriteLine($"[AVISO] Ícone não encontrado: {ex.Message}");
            }
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Cria o texto com a versão dinâmica do seu projeto
            string versao = Application.ProductVersion; 
            string textoCreditos = $"Versão {versao} | Desenvolvido por Mádson Rocha";

            Label lblCreditos = new Label
            {
                Text = textoCreditos,
                AutoSize = true,
                ForeColor = Color.Gray, // Cor discreta
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right // Prende o texto no canto inferior direito
            };

            // Adiciona o controle à tela
            this.Controls.Add(lblCreditos);

            // Posiciona exatamente no canto inferior direito, dando um desconto (margem) de 15 pixels
            lblCreditos.Location = new Point(
                this.ClientSize.Width - lblCreditos.Width - 15,
                this.ClientSize.Height - lblCreditos.Height - 15
            );

            // Garante que o texto fique por cima de outros elementos de fundo
            lblCreditos.BringToFront();
        }
    

    }
}