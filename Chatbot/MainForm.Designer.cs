namespace Chatbot
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 640);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LLM Sohbet Botu - YMH219";
            ResumeLayout(false);
        }
    }
}
