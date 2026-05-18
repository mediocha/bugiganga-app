namespace PdfSplitter.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer
            components = null;

        private System.Windows.Forms.Button
            abrirDivisorButton;

        private System.Windows.Forms.Button
            abrirCompressorButton;

        protected override void Dispose(
            bool disposing
        )
        {
            if (
                disposing &&
                (components != null)
            )
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.abrirDivisorButton =
                new System.Windows.Forms.Button();

            this.abrirCompressorButton =
                new System.Windows.Forms.Button();

            this.SuspendLayout();

            // =========================
            // abrirDivisorButton
            // =========================
            this.abrirDivisorButton.Location =
                new System.Drawing.Point(90, 40);

            this.abrirDivisorButton.Name =
                "abrirDivisorButton";

            this.abrirDivisorButton.Size =
                new System.Drawing.Size(200, 50);

            this.abrirDivisorButton.Text =
                "Dividir PDF";

            this.abrirDivisorButton.UseVisualStyleBackColor =
                true;

            this.abrirDivisorButton.Click +=
                new System.EventHandler(
                    this.abrirDivisorButton_Click
                );

            // =========================
            // abrirCompressorButton
            // =========================
            this.abrirCompressorButton.Location =
                new System.Drawing.Point(90, 120);

            this.abrirCompressorButton.Name =
                "abrirCompressorButton";

            this.abrirCompressorButton.Size =
                new System.Drawing.Size(200, 50);

            this.abrirCompressorButton.Text =
                "Comprimir PDF";

            this.abrirCompressorButton.UseVisualStyleBackColor =
                true;

            this.abrirCompressorButton.Click +=
                new System.EventHandler(
                    this.abrirCompressorButton_Click
                );

            // =========================
            // MainForm
            // =========================
            this.ClientSize =
                new System.Drawing.Size(400, 240);

            this.Controls.Add(
                this.abrirDivisorButton
            );

            this.Controls.Add(
                this.abrirCompressorButton
            );

            this.Name = "MainForm";

            this.Text = "Bugiganga PDF";

            this.ResumeLayout(false);
        }
    }
}