using System;
using System.Drawing;
using System.Windows.Forms;

namespace HelloWorldApp
{
    public class MainForm : Form
    {
        private Button btnShowMessage;
        private TextBox txtMessage;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnShowMessage = new Button();
            this.txtMessage = new TextBox();

            // 
            // txtMessage
            // 
            this.txtMessage.Location = new Point(50, 50);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new Size(180, 20);
            this.txtMessage.TabIndex = 0;
            this.txtMessage.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));

            // 
            // btnShowMessage
            // 
            this.btnShowMessage.Location = new Point(50, 80);
            this.btnShowMessage.Name = "btnShowMessage";
            this.btnShowMessage.Size = new Size(180, 40);
            this.btnShowMessage.TabIndex = 1;
            this.btnShowMessage.Text = "Click Me";
            this.btnShowMessage.UseVisualStyleBackColor = true;
            this.btnShowMessage.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.btnShowMessage.Click += new EventHandler(this.btnShowMessage_Click);

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(280, 180);
            this.Controls.Add(this.btnShowMessage);
            this.Controls.Add(this.txtMessage);
            this.Name = "MainForm";
            this.Text = "My First App";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnShowMessage_Click(object sender, EventArgs e)
        {
            this.txtMessage.Text = "Hello World";
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
