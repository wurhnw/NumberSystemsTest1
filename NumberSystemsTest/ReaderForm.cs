using System;
using System.Windows.Forms;
using static NumberSystemsTest.AppData;

namespace NumberSystemsTest
{
    public partial class ReaderForm : Form
    {
        public ReaderForm()
        {
            InitializeComponent();
        }

        private void ReaderForm_Load(object sender, EventArgs e)
        {
            this.Text = AppData.Data.Theory.Title;
            webBrowser1.Navigate(AppData.Data.Theory.FilePath);
        }

        private void ReaderForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            var testForm = Application.OpenForms["TestForm"];
            var mainForm = Application.OpenForms["MainForm"];

            if (testForm == null || !testForm.Visible)
            {
                if (mainForm != null)
                    mainForm.Visible = true;
            }
        }

        // "Начать тестирование"
        private void button3_Click(object sender, EventArgs e)
        {
            var tf = new TestForm();
            tf.Show();
            this.Close();
        }

        // "Закончить"
        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // "Главная"
        private void button2_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate(AppData.Data.Theory.FilePath);
        }

        // "Назад"
        private void button1_Click(object sender, EventArgs e)
        {
            if (webBrowser1.CanGoBack)
                webBrowser1.GoBack();
        }

        private void webBrowser1_DocumentCompleted(object sender,
            WebBrowserDocumentCompletedEventArgs e)
        {
            var mainForm = Application.OpenForms["MainForm"];
            if (webBrowser1.Document != null && mainForm != null)
            {
                webBrowser1.Document.BackColor = mainForm.BackColor;
            }
        }
    }
}

