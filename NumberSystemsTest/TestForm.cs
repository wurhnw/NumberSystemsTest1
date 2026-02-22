using System;
using System.Drawing;
using System.Windows.Forms;
using static NumberSystemsTest.AppData;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NumberSystemsTest
{
    public partial class TestForm : Form
    {
        int Current = 0;
        int LastTime;
        string[] CAnswers;
        bool firstTick = true;

        struct TBase
        {
            public Label[] qLabel;
            public PictureBox[] qImage;
            public RadioButton[] qRadio;
        }

        TBase BaseControls;

        public TestForm()
        {
            InitializeComponent();
        }

        private void Clear_Base(bool first)
        {
            if (!first)
            {
                if (BaseControls.qImage != null)
                    foreach (var pb in BaseControls.qImage)
                        this.Controls.Remove(pb);

                if (BaseControls.qRadio != null)
                    foreach (var rb in BaseControls.qRadio)
                        this.Controls.Remove(rb);

                if (BaseControls.qLabel != null)
                    foreach (var lb in BaseControls.qLabel)
                        this.Controls.Remove(lb);
            }

            BaseControls.qImage = new PictureBox[1];
            BaseControls.qLabel = new Label[1];
            BaseControls.qRadio = new RadioButton[1];
        }

        private void Refresh_Info()
        {
            info.Text = "Осталось вопросов: " +
            (AppData.Data.Test.Questions.Length - Current - 1) +
                        "; Осталось времени: " +
                        (LastTime / 60) + " м. " +
                        (LastTime % 60) + " с.";
        }

        private void Show_Q(int nQ)
        {
            const int border = 10;

            // убираем старые контролы, если были
            Clear_Base(false);

            // берём вопрос
            var q = AppData.Data.Test.Questions[nQ];

            // создаём один Label с текстом вопроса
            BaseControls.qLabel[0] = new System.Windows.Forms.Label();
            this.Controls.Add(BaseControls.qLabel[0]);

            var lb = BaseControls.qLabel[0];
            lb.Top = border + info.Bottom;            // ниже полоски info
            lb.Left = border;
            lb.AutoSize = false;
            lb.Width = this.ClientSize.Width - border * 2;
            lb.Height = this.ClientSize.Height - info.Height - 80; // почти всё окно
            lb.Text = q.Question;
            lb.Font = new Font(this.Font.FontFamily, 14, FontStyle.Regular);
            lb.BackColor = System.Drawing.Color.White;
            lb.BorderStyle = System.Windows.Forms.BorderStyle.None;

            // картинку пока игнорируем, чтобы не мешала
        }

        private void Collect_Info(string st)
        {
            AppData.Data.Stat.Right = 0;
            AppData.Data.Stat.Wrong = 0;
            AppData.Data.Stat.NoTime = 0;
            AppData.Data.Stat.Balls = 0;
            AppData.Data.Stat.Student = st;
            AppData.Data.Stat.TestName = AppData.Data.Test.Name;
            AppData.Data.Stat.Time = AppData.Data.Test.Time - LastTime;

            for (int i = 0; i < CAnswers.Length; i++)
            {
                var answers = AppData.Data.Test.Questions[i].Answers;
                string ans = CAnswers[i];

                bool ok = answers != null &&
                          answers.Length > 0 &&
                          (answers[0] == ans ||
                           Array.IndexOf(answers, ans) > 0);

                if (ok)
                {
                    AppData.Data.Stat.Right++;
                    AppData.Data.Stat.Balls += AppData.Data.Test.Questions[i].Ball;
                }
                else
                {
                    AppData.Data.Stat.Wrong++;
                }
            }

            AppData.Data.Stat.NoTime =
                AppData.Data.Test.Questions.Length -
                AppData.Data.Stat.Right -
                AppData.Data.Stat.Wrong;
        }

        private void TestForm_Load(object sender, EventArgs e)
        {
            int n = AppData.Data.Test.Questions.Length;

            if (n == 0)
            {
                MessageBox.Show("В тесте нет вопросов.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            CAnswers = new string[n];
            Clear_Base(true);

            this.Text = AppData.Data.Test.Name;
            LastTime = AppData.Data.Test.Time;

            Refresh_Info();
            Show_Q(Current);
            textBox1.SelectAll();
            timer1.Enabled = true;
        }

        // "Пропустить"
        private void button1_Click(object sender, EventArgs e)
        {
            if (Current < AppData.Data.Test.Questions.Length - 1)
            {
                Current++;
                Show_Q(Current);
                Refresh_Info();

                if (Current == AppData.Data.Test.Questions.Length - 1)
                    button1.Enabled = false; // последний, больше пропускать нельзя
            }
        }

        private void End_Test(bool abort)
        {
            timer1.Enabled = false;

            if (abort)
            {
                var main = Application.OpenForms["MainForm"];
                if (main != null) main.Visible = true;
                this.Close();
                return;
            }

            // Свой простой InputBox
            string st = "";
            using (System.Windows.Forms.Form dlg = new System.Windows.Forms.Form())
            using (System.Windows.Forms.Label lbl = new System.Windows.Forms.Label())
            using (System.Windows.Forms.TextBox tb = new System.Windows.Forms.TextBox())
            using (System.Windows.Forms.Button ok = new System.Windows.Forms.Button())
            {
                dlg.Text = "Вы завершили тест!";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MinimizeBox = false;
                dlg.MaximizeBox = false;
                dlg.ClientSize = new System.Drawing.Size(400, 130);

                lbl.Text = "Введите ФИО и номер группы:";
                lbl.AutoSize = true;
                lbl.Location = new System.Drawing.Point(12, 15);

                tb.Location = new System.Drawing.Point(15, 40);
                tb.Width = 360;

                ok.Text = "OK";
                ok.DialogResult = DialogResult.OK;
                ok.Location = new System.Drawing.Point(300, 80);

                dlg.Controls.Add(lbl);
                dlg.Controls.Add(tb);
                dlg.Controls.Add(ok);
                dlg.AcceptButton = ok;

                DialogResult res;
                do
                {
                    res = dlg.ShowDialog(this);
                    st = tb.Text.Trim();
                    if (res != DialogResult.OK)
                    {
                        // если пользователь нажал крестик или Esc — просто вернёмся на главную
                        var mainCancel = Application.OpenForms["MainForm"];
                        if (mainCancel != null) mainCancel.Visible = true;
                        this.Close();
                        return;
                    }
                } while (string.IsNullOrWhiteSpace(st));
            }

            Collect_Info(st);

            var mainForm = (MainForm)Application.OpenForms["MainForm"];
            mainForm.Visible = true;
            mainForm.ShowStat();
            mainForm.Controls["button4"].Enabled = true;
            mainForm.Controls["button4"].Focus();
            this.Close();
        }

        // "Ответить"
        private void button2_Click(object sender, EventArgs e)
        {
            CAnswers[Current] = textBox1.Text;

            if (Current < AppData.Data.Test.Questions.Length - 1)
            {
                textBox1.Text = "Введите ответ";
                textBox1.Focus();
                textBox1.SelectAll();

                Current++;
                Show_Q(Current);
                Refresh_Info();

                if (Current == AppData.Data.Test.Questions.Length - 1)
                    button1.Enabled = false;
            }
            else
            {
                End_Test(false);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (firstTick)
            {
                textBox1.Focus();
                textBox1.SelectAll();
                timer1.Interval = 1000;
                firstTick = false;
            }

            LastTime--;
            Refresh_Info();

            if (LastTime == 0)
                End_Test(false);
        }

        // "Завершить тест"
        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите завершить тест?",
                "Внимание!", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                End_Test(true);
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                button2_Click(button2, e);
                e.Handled = true;
            }
        }
    }
}

