using System.Data;
using System.Text;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.DanilovAS.Sprint7.Project.V8.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace Tyuiu.DanilovAS.Sprint7.Project.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            //FormAuthorization formAuthorization = new FormAuthorization();
            //formAuthorization.ShowDialog();
            openFileDialog_DAS.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            labelTime_DAS.Text = "Сегодняшняя дата:\n" + DateTime.Now.ToShortDateString();
        }

        DataService ds = new DataService();

        static int rows;
        static int columns;
        string filePath;
        public static int k;
        private void buttonHelp_DAS_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void buttonGoToTable_DAS_Click(object sender, EventArgs e)
        {
            tabControlMain_DAS.SelectedIndex = 1;
        }

        private void buttonGoToAddVars_DAS_Click(object sender, EventArgs e)
        {
            tabControlMain_DAS.SelectedIndex = 2;
        }

        private void buttonGoToChart_DAS_Click(object sender, EventArgs e)
        {
            tabControlMain_DAS.SelectedIndex = 3;
        }

        private void buttonOpenInstructions_DAS_Click(object sender, EventArgs e)
        {
            FormHelp formHelp = new FormHelp();
            formHelp.ShowDialog();
        }

        private void buttonMenu_DAS_Click(object sender, EventArgs e)
        {
            tabControlMain_DAS.SelectedIndex = 0;
        }

        private void buttonChoose_DAS_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog_DAS.ShowDialog();
                filePath = openFileDialog_DAS.FileName;

                string[,] arrayValues = new string[rows, columns];
                arrayValues = LoadFromFileData(filePath);
                dataGridViewTable_DAS.RowCount = rows;
                dataGridViewTable_DAS.ColumnCount = columns;

                dataGridViewTable_DAS.DefaultCellStyle.ForeColor = Color.Black;
                dataGridViewTable_DAS.DefaultCellStyle.BackColor = Color.White;
                dataGridViewAddVars_DAS.DefaultCellStyle.ForeColor = Color.Black;
                dataGridViewAddVars_DAS.DefaultCellStyle.BackColor = Color.White;
                dataGridViewTable_DAS.Font = new Font("Consolas", 12f, FontStyle.Regular);
                dataGridViewAddVars_DAS.Font = new Font("Consolas", 12f, FontStyle.Regular);

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewTable_DAS.Columns[i].Width = 115;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewTable_DAS.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                for (int i = 0; i < arrayValues.GetLength(0); i++)
                {
                    comboBoxVars_DAS.Items.Add(arrayValues[i, 0]);
                }
                dataGridViewTable_DAS.Refresh();
            }
            catch
            {
                MessageBox.Show("Ошибка", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public string[,] LoadFromFileData(string filePath)
        {
            string file = File.ReadAllText(filePath, Encoding.UTF8);
            file = file.Replace('\n', '\r');
            string[] lines = file.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            string[,] arrayValues = new string[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] line_mas = lines[i].Split(';');
                for (int j = 0; j < columns; j++)
                {
                    arrayValues[i, j] = Convert.ToString(line_mas[j]);
                }
            }
            return arrayValues;
        }
        private void buttonSaveTable_DAS_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog_DAS.Filter = "CSV файлы (*.csv)|*.csv";
                saveFileDialog_DAS.FileName = "OutPutData.csv";
                saveFileDialog_DAS.InitialDirectory = Directory.GetCurrentDirectory();
                saveFileDialog_DAS.ShowDialog();

                string path = saveFileDialog_DAS.FileName;

                FileInfo fileInfo = new FileInfo(path);
                bool fileExists = fileInfo.Exists;

                if (fileExists)
                {
                    File.Delete(path);
                }

                int rows = dataGridViewTable_DAS.RowCount;
                int columns = dataGridViewTable_DAS.ColumnCount;
                string str = "";

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (j != columns - 1)
                        {
                            str += dataGridViewTable_DAS.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str += dataGridViewTable_DAS.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }

            }
            catch
            {
                MessageBox.Show("Ошибка!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelpTable_DAS_Click(object sender, EventArgs e)
        {
            FormHelpTable formHelpTable = new FormHelpTable();
            formHelpTable.ShowDialog();
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            //labelTime_DAS.Text = "Время: " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void buttonAdd_DAS_Click(object sender, EventArgs e)
        {
            try
            {
                string varA = textBoxVarA_DAS.Text;
                string varB = textBoxVarB_DAS.Text;
                string varC = textBoxVarC_DAS.Text;
                string varD = textBoxVarD_DAS.Text;
                string varE = textBoxVarE_DAS.Text;
                string varF = textBoxVarE_DAS.Text;

                if (string.IsNullOrEmpty(varA) || string.IsNullOrEmpty(varB) || string.IsNullOrEmpty(varC) || string.IsNullOrEmpty(varD) || string.IsNullOrEmpty(varE) || string.IsNullOrEmpty(varF))
                {
                    MessageBox.Show("Ошибка", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                buttonConfirm_DAS.Visible = true;

                dataGridViewAddVars_DAS.Rows.Clear();
                dataGridViewAddVars_DAS.Rows.Add(varA, varB, varC, varD, varE, varF);
            }

            catch
            {
                MessageBox.Show("Ошибка", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonConfirm_DAS_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Вы уверенны, что хотите добавить \nвыбранные элементы?", "Запись", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    int rowsCount = dataGridViewTable_DAS.Rows.Count - 1;
                    dataGridViewTable_DAS.Rows.Add(textBoxVarA_DAS.Text, textBoxVarB_DAS.Text, textBoxVarC_DAS.Text, textBoxVarD_DAS.Text, textBoxVarE_DAS.Text, textBoxVarF_DAS.Text);
                }
                catch
                {
                    MessageBox.Show("Неверно введены значения!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void textBoxVarA_DAS_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8) && (e.KeyChar != '-'))
                {
                    e.Handled = true;
                }
            }
            catch
            {
                MessageBox.Show("Только цифры!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarD_DAS_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8) && (e.KeyChar != '-'))
                {
                    e.Handled = true;
                }
            }
            catch
            {
                MessageBox.Show("Только цифры!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarE_DAS_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8) && (e.KeyChar != '-'))
                {
                    e.Handled = true;
                }
            }
            catch
            {
                MessageBox.Show("Только цифры!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonChartSpeed_DAS_Click(object sender, EventArgs e)
        {
            try
            {
                chartResult_DAS.Series[0].ChartType = SeriesChartType.Pie;
                chartResult_DAS.Series[0].Points.Clear();
                chartResult_DAS.Series[1].Points.Clear();
                chartResult_DAS.Series[2].Points.Clear();
                chartResult_DAS.Titles.Clear();
                chartResult_DAS.Titles.Add("Средняя скорость, км/ч");
                chartResult_DAS.ChartAreas[0].AxisX.Title = "Государственный номер";
                chartResult_DAS.ChartAreas[0].AxisY.Title = "км/ч";
                chartResult_DAS.ChartAreas[0].AxisX.Interval = 1;
                chartResult_DAS.ChartAreas[0].AxisY.Interval = 5;
                string max;
                string min;
                string[] array = new string[dataGridViewTable_DAS.RowCount];
                for (int i = 0; i < dataGridViewTable_DAS.RowCount-1; i++)
                {
                    array[i] = dataGridViewTable_DAS[4, i].Value.ToString();
                    chartResult_DAS.Series[0].Points.AddXY(dataGridViewTable_DAS.Rows[i].Cells[0].Value, dataGridViewTable_DAS.Rows[i].Cells[4].Value);
                }
                max = Convert.ToString(array.Max());
                min = Convert.ToString(array.Min());
                textBoxMax_DAS.Text = Convert.ToString(max);
                textBoxMin_DAS.Text = Convert.ToString(min);
                int IndexMaxVal = Array.IndexOf(array, max);
                int IndexMinVal = Array.IndexOf(array, min);

                textBoxMaxGos_DAS.Text = (string)dataGridViewTable_DAS.Rows[IndexMaxVal].Cells[0].Value;
                textBoxMinGos_DAS.Text = (string)dataGridViewTable_DAS.Rows[IndexMinVal].Cells[0].Value;
            }
            catch
            {
                MessageBox.Show("Невозможно прочитать таблицу!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSearch_DAS_Click(object sender, EventArgs e)
        {
            try
            {
                string search = textBoxSearch_DAS.Text.Trim();

                if (string.IsNullOrEmpty(search))
                {
                    dataGridViewTable_DAS.ClearSelection();
                    return;
                }
                dataGridViewTable_DAS.ClearSelection();

                foreach (DataGridViewRow row in dataGridViewTable_DAS.Rows)
                {
                    if (row.IsNewRow) continue;

                    var cellValue = row.Cells[0].Value?.ToString();
                    if (cellValue != null && cellValue.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        row.Selected = true;
                        dataGridViewTable_DAS.FirstDisplayedScrollingRowIndex = row.Index;
                        return;
                    }
                }
            }
            catch
            {
                MessageBox.Show("Совпадений не найдено.", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void textBoxVarF_DAS_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8) && (e.KeyChar != '-'))
                {
                    e.Handled = true;
                }
            }
            catch
            {
                MessageBox.Show("Только цифры!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonUpd_DAS_Click(object sender, EventArgs e)
        {
            comboBoxVars_DAS.Items.Clear();
            for (int i = 0; i < dataGridViewTable_DAS.RowCount; i++)
            {
                dataGridViewTable_DAS.Rows[i].Visible = true;
                comboBoxVars_DAS.Items.Add(dataGridViewTable_DAS.Rows[i].Cells[0].Value);
            }
        }

        private void buttonDeleteRow_DAS_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Вы уверенны, что хотите удалить \nвыбранные элементы?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
            if (dialogResult == DialogResult.Yes)
            {
                dataGridViewTable_DAS.Rows.RemoveAt(k);
            }
        }

        private void comboBoxVars_DAS_SelectedIndexChanged(object sender, EventArgs e)
        {
            {

                for (int i = 0; i < dataGridViewTable_DAS.RowCount; i++)
                {

                    dataGridViewTable_DAS.Rows[i].Selected = false;
                    dataGridViewTable_DAS.Rows[i].Visible = false;
                    for (int j = 0; j < dataGridViewTable_DAS.ColumnCount; j++)
                    {
                        if (dataGridViewTable_DAS.Rows[i].Cells[j].Value != null)
                        {
                            if (dataGridViewTable_DAS.Rows[i].Cells[j].Value.ToString().Contains(comboBoxVars_DAS.Text))
                            {
                                dataGridViewTable_DAS.Rows[i].Visible = true;
                                k = i;
                                dataGridViewTable_DAS.Rows[i].Selected = true;
                                break;
                            }
                        }
                    }
                }
            }
        }

        private void textBoxVarC_DAS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\b')
            {
                return;
            }

            if (!char.IsLetter(e.KeyChar) || e.KeyChar > 127)
            {
                e.Handled = true;
            }
        }

        private void textBoxVarB_DAS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\b')
            {
                return;
            }

            if (!char.IsLetter(e.KeyChar) || e.KeyChar > 127)
            {
                e.Handled = true;
            }
        }

        private void buttonBack_DAS_Click(object sender, EventArgs e)
        {
            tabControlMain_DAS.SelectedIndex = 0;
        }

        private void buttonEdit_DAS_Click(object sender, EventArgs e)
        {
            if (dataGridViewTable_DAS.ReadOnly)
            {
                dataGridViewTable_DAS.ReadOnly = false;
                dataGridViewTable_DAS.AllowUserToAddRows = false;
                buttonEdit_DAS.Text = "Режим редактирования: Вкл";
                MessageBox.Show("Режим редактирования включён!", "Редактор", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dataGridViewTable_DAS.ReadOnly = true;
                dataGridViewTable_DAS.AllowUserToAddRows = false;
                buttonEdit_DAS.Text = "Режим редактирования: Выкл";
                MessageBox.Show("Режим редактирования выключён!", "Редактор", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonChartWeight_DAS_Click(object sender, EventArgs e)
        {
            try
            {
                chartResult_DAS.Series[0].ChartType = SeriesChartType.Line;
                chartResult_DAS.Series[0].Points.Clear();
                chartResult_DAS.Series[1].Points.Clear();
                chartResult_DAS.Series[2].Points.Clear();
                chartResult_DAS.Titles.Clear();
                chartResult_DAS.Titles.Add("Грузоподъёмность, кг");
                chartResult_DAS.ChartAreas[0].AxisX.Title = "Государственный номер";
                chartResult_DAS.ChartAreas[0].AxisY.Title = "кг";
                chartResult_DAS.ChartAreas[0].AxisX.Interval = 1;
                chartResult_DAS.ChartAreas[0].AxisY.Interval = 200;
                string max;
                string min;
                string[] array = new string[dataGridViewTable_DAS.RowCount];

                for (int i = 0; i < dataGridViewTable_DAS.RowCount - 1; i++)
                {
                    array[i] = dataGridViewTable_DAS[3, i].Value.ToString();
                    chartResult_DAS.Series[1].Points.AddXY(dataGridViewTable_DAS.Rows[i].Cells[0].Value, dataGridViewTable_DAS.Rows[i].Cells[3].Value);
                }
                max = Convert.ToString(array.Max());
                min = Convert.ToString(array.Min());
                textBoxMax_DAS.Text = Convert.ToString(max);
                textBoxMin_DAS.Text = Convert.ToString(min);
                int IndexMaxVal = Array.IndexOf(array, max);
                int IndexMinVal = Array.IndexOf(array, min);

                textBoxMaxGos_DAS.Text = (string)dataGridViewTable_DAS.Rows[IndexMaxVal].Cells[0].Value;
                textBoxMinGos_DAS.Text = (string)dataGridViewTable_DAS.Rows[IndexMinVal].Cells[0].Value;
            }
            catch
            {
                MessageBox.Show("Невозможно прочитать таблицу!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonChartFuel_DAS_Click(object sender, EventArgs e)
        {
            buttonChartFuel_DAS_Click(sender, e, dataGridViewTable_DAS);
        }

        private void buttonChartFuel_DAS_Click(object sender, EventArgs e, DataGridView dataGridViewTable_DAS)
        {
            try
            {
                chartResult_DAS.Series[0].ChartType = SeriesChartType.Area;
                chartResult_DAS.Series[0].Points.Clear();
                chartResult_DAS.Series[1].Points.Clear();
                chartResult_DAS.Series[2].Points.Clear();
                chartResult_DAS.Titles.Clear();
                chartResult_DAS.Titles.Add("Потребление топлива на 100 км, л");
                chartResult_DAS.ChartAreas[0].AxisX.Title = "Государственный номер";
                chartResult_DAS.ChartAreas[0].AxisY.Title = "л";
                chartResult_DAS.ChartAreas[0].AxisY.Interval = 2;
                chartResult_DAS.ChartAreas[0].AxisX.Interval = 1;
                string max;
                string min;
                string[] array = new string[dataGridViewTable_DAS.RowCount];
                for (int i = 0; i < dataGridViewTable_DAS.RowCount - 1; i++)
                {
                    array[i] = dataGridViewTable_DAS[5, i].Value.ToString();
                    chartResult_DAS.Series[2].Points.AddXY(dataGridViewTable_DAS.Rows[i].Cells[0].Value, dataGridViewTable_DAS.Rows[i].Cells[5].Value);
                }
                max = Convert.ToString(array.Max());
                min = Convert.ToString(array.Min());
                textBoxMax_DAS.Text = Convert.ToString(max);
                textBoxMin_DAS.Text = Convert.ToString(min);
                int IndexMaxVal = Array.IndexOf(array, max);
                int IndexMinVal = Array.IndexOf(array, min);

                textBoxMaxGos_DAS.Text = (string)dataGridViewTable_DAS.Rows[IndexMaxVal].Cells[0].Value;
                textBoxMinGos_DAS.Text = (string)dataGridViewTable_DAS.Rows[IndexMinVal].Cells[0].Value;
            }
            catch
            {
                MessageBox.Show("Невозможно прочитать таблицу!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
