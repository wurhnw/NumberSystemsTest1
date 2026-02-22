using System;
using System.Drawing;
using System.IO;
using System.Reflection.Emit;
using System.Windows.Forms;
using static NumberSystemsTest.AppData;

namespace NumberSystemsTest
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private bool OpenFile(string f, int type)
        {
            FileStream fFile = null;
            StreamReader reader = null;
            var backup = AppData.Data;
            bool result = true;

            try
            {
                if (type == 0) // .test
                {
                    fFile = new FileStream(f, FileMode.Open);
                    reader = new StreamReader(fFile);

                    AppData.Data.Test.Questions = new TDataTest.TQuestion[1];

                    AppData.Data.Test.Name = reader.ReadLine();
                    AppData.Data.Test.Desc = reader.ReadLine();
                    AppData.Data.Test.Time = int.Parse(reader.ReadLine());

                    while (!reader.EndOfStream)
                    {
                        int idx = AppData.Data.Test.Questions.Length - 1;

                        var q = AppData.Data.Test.Questions[idx];

                        q.Question = reader.ReadLine().Replace("|", "\r");
                        q.Answers = reader.ReadLine().Split('|');
                        q.Type = (TDataTest.TQuestionType)int.Parse(reader.ReadLine());

                        string flag = reader.ReadLine();
                        if (flag != "*")
                        {
                            q.Image = (Bitmap)Image.FromFile(AppData.BDir + flag);
                        }

                        q.Ball = double.Parse(reader.ReadLine());
                        q.Opt = reader.ReadLine().Split('|');
                        if (q.Opt[0] == "*")
                        {
                            q.Opt = null;
                        }

                        AppData.Data.Test.Questions[idx] = q;

                        if (!reader.EndOfStream)
                        {
                            Array.Resize(ref AppData.Data.Test.Questions,
                                         AppData.Data.Test.Questions.Length + 1);
                        }
                    }
                }
                else if (type == 1) // .theory
                {
                    fFile = new FileStream(f, FileMode.Open);
                    reader = new StreamReader(fFile);

                    AppData.Data.Theory.Title = reader.ReadLine();
                    AppData.Data.Theory.Desc = reader.ReadLine();
                    AppData.Data.Theory.Weight = reader.ReadLine();
                    AppData.Data.Theory.FilePath = AppData.BDir + reader.ReadLine();
                }
                else if (type == 2) // .stat
                {
                    fFile = new FileStream(f, FileMode.Open);
                    reader = new StreamReader(fFile);

                    AppData.Data.Stat.TestName = reader.ReadLine();
                    AppData.Data.Stat.Student = reader.ReadLine();
                    AppData.Data.Stat.Wrong = int.Parse(reader.ReadLine());
                    AppData.Data.Stat.Right = int.Parse(reader.ReadLine());
                    AppData.Data.Stat.NoTime = int.Parse(reader.ReadLine());
                    AppData.Data.Stat.Time = int.Parse(reader.ReadLine());
                    AppData.Data.Stat.Balls = double.Parse(reader.ReadLine());
                }

                reader?.Close();
                fFile?.Close();
            }
            catch
            {
                result = false;
                AppData.Data = backup;
                reader?.Close();
                fFile?.Close();
            }

            return result;
        }

        public void ShowStat()
        {
            int total = AppData.Data.Stat.Right +
                        AppData.Data.Stat.Wrong +
                        AppData.Data.Stat.NoTime;

            label1.Text = "Название теста:\r" + AppData.Data.Stat.TestName + "\r";
            label1.Text += "Студент:\r" + AppData.Data.Stat.Student + "\r";
            label1.Text += "Всего вопросов: " + total + "\r";
            label1.Text += "Верно: " + AppData.Data.Stat.Right + "\r";
            label1.Text += "Неверно: " + AppData.Data.Stat.Wrong + "\r";
            label1.Text += "Без ответа: " + AppData.Data.Stat.NoTime + "\r";

            double k = total > 0
                ? Math.Round((double)AppData.Data.Stat.Right / total, 2) * 100
                : 0;

            label1.Text += "Коэффициент: " + k + "%\r";
            label1.Text += "Затраченное время: " +
                           (AppData.Data.Stat.Time / 60) + " м. " +
                           (AppData.Data.Stat.Time % 60) + " с.\r";
            label1.Text += "Оценка: " + Math.Round(AppData.Data.Stat.Balls) + "\r";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Доп. инициализация не обязательна
        }

        // "Загрузить тест"
        private void button5_Click(object sender, EventArgs e)
        {
            openFileDialog1.Reset();
            openFileDialog1.Filter = "Тестовые задания|*.test";
            openFileDialog1.ShowDialog();

            if (string.IsNullOrEmpty(openFileDialog1.FileName))
                return;

            if (OpenFile(openFileDialog1.FileName, 0))
            {
                label3.Text = "Название теста:\r" + AppData.Data.Test.Name + "\r";
                label3.Text += "Описание теста:\r" + AppData.Data.Test.Desc + "\r";
                label3.Text += "Количество вопросов:" +
                               AppData.Data.Test.Questions.Length + "\r";
                button1.Enabled = true;
            }
            else
            {
                MessageBox.Show("Ошибка открытия файла.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            button1.Focus();
        }

        // "Загрузить теорию"
        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog1.Reset();
            openFileDialog1.Filter = "Документы|*.theory";
            openFileDialog1.ShowDialog();

            if (string.IsNullOrEmpty(openFileDialog1.FileName))
                return;

            if (OpenFile(openFileDialog1.FileName, 1))
            {
                label2.Text = "Название:\r" + AppData.Data.Theory.Title + "\r";
                label2.Text += "Описание:\r" + AppData.Data.Theory.Desc + "\r";
                label2.Text += "Объем:" + AppData.Data.Theory.Weight;
                button6.Enabled = true;
            }
            else
            {
                MessageBox.Show("Ошибка открытия файла.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            button6.Focus();
        }

        // "Начать тестирование"
        private void button1_Click(object sender, EventArgs e)
        {
            var tf = new TestForm();
            tf.Show();
            this.Visible = false;
        }

        // "Читать теорию"
        private void button6_Click(object sender, EventArgs e)
        {
            var rf = new ReaderForm();
            rf.Show();
            this.Visible = false;
        }

        // "Сохранить результаты"
        private void button4_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.CheckPathExists = true;
                dlg.AddExtension = true;
                dlg.Filter = "Результаты|*.stat";
                dlg.FileName = DateTime.Now.Ticks + "_" +
                               AppData.Data.Stat.Student + "_" + ".stat";

                if (dlg.ShowDialog() == DialogResult.Cancel)
                    return;

                using (var f = new FileStream(dlg.FileName, FileMode.CreateNew))
                using (var stw = new StreamWriter(f))
                {
                    stw.WriteLine(AppData.Data.Stat.TestName);
                    stw.WriteLine(AppData.Data.Stat.Student);
                    stw.WriteLine(AppData.Data.Stat.Wrong);
                    stw.WriteLine(AppData.Data.Stat.Right);
                    stw.WriteLine(AppData.Data.Stat.NoTime);
                    stw.WriteLine(AppData.Data.Stat.Time);
                    stw.WriteLine(AppData.Data.Stat.Balls);
                }
            }
        }

        // "Просмотреть результаты"
        private void button3_Click(object sender, EventArgs e)
        {
            openFileDialog1.Reset();
            openFileDialog1.Filter = "Результаты|*.stat";
            openFileDialog1.ShowDialog();

            if (string.IsNullOrEmpty(openFileDialog1.FileName))
                return;

            if (OpenFile(openFileDialog1.FileName, 2))
            {
                ShowStat();
            }
            else
            {
                MessageBox.Show("Ошибка открытия файла.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            button1.Focus();
        }
    }
}
