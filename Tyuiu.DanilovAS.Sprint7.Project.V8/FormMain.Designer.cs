namespace Tyuiu.DanilovAS.Sprint7.Project.V8
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            openFileDialog_DAS = new OpenFileDialog();
            toolTip_DAS = new ToolTip(components);
            buttonHelp_DAS = new Button();
            buttonDeleteRow_DAS = new Button();
            buttonUpd_DAS = new Button();
            buttonConfirm_DAS = new Button();
            buttonAdd_DAS = new Button();
            buttonEdit_DAS = new Button();
            saveFileDialog_DAS = new SaveFileDialog();
            tabControlMain_DAS = new TabControl();
            tabPageMenu_DAS = new TabPage();
            groupBoxMenu_DAS = new GroupBox();
            labelMenu_DAS = new Label();
            buttonGoToTable_DAS = new Button();
            buttonGoToAddVars_DAS = new Button();
            buttonGoToChart_DAS = new Button();
            labelInfoMenu_DAS = new Label();
            buttonOpenInstructions_DAS = new Button();
            tabPageTable_DAS = new TabPage();
            groupBoxRows_DAS = new GroupBox();
            comboBoxVars_DAS = new ComboBox();
            groupBoxSearch_DAS = new GroupBox();
            labelSearch_DAS = new Label();
            textBoxSearch_DAS = new TextBox();
            buttonSearch_DAS = new Button();
            dataGridViewTable_DAS = new DataGridView();
            НомерТС = new DataGridViewTextBoxColumn();
            МаркаТС = new DataGridViewTextBoxColumn();
            СостояниеТС = new DataGridViewTextBoxColumn();
            ВесТС = new DataGridViewTextBoxColumn();
            MaxSpeedТС = new DataGridViewTextBoxColumn();
            РасходТопливаТС = new DataGridViewTextBoxColumn();
            buttonHelpTable_DAS = new Button();
            buttonSaveTable_DAS = new Button();
            buttonChoose_DAS = new Button();
            tabPageAddNewVars_DAS = new TabPage();
            groupBoxLabelAddVars_DAS = new GroupBox();
            labelAddNewVars_DAS = new Label();
            panelAddVars_DAS = new Panel();
            labelAddVars_DAS = new Label();
            labelA_DAS = new Label();
            textBoxVarF_DAS = new TextBox();
            labelB_DAS = new Label();
            textBoxVarE_DAS = new TextBox();
            labelC_DAS = new Label();
            textBoxVarD_DAS = new TextBox();
            labelD_DAS = new Label();
            textBoxVarC_DAS = new TextBox();
            labelE_DAS = new Label();
            textBoxVarB_DAS = new TextBox();
            labelF_DAS = new Label();
            textBoxVarA_DAS = new TextBox();
            dataGridViewAddVars_DAS = new DataGridView();
            Номер = new DataGridViewTextBoxColumn();
            Марка = new DataGridViewTextBoxColumn();
            СостояниеМашины = new DataGridViewTextBoxColumn();
            Вес = new DataGridViewTextBoxColumn();
            МаксимальнаяСкорость = new DataGridViewTextBoxColumn();
            РасходТоплива = new DataGridViewTextBoxColumn();
            tabPageChart_DAS = new TabPage();
            chartResult_DAS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxChart_DAS = new GroupBox();
            buttonChartSpeed_DAS = new Button();
            buttonChartWeight_DAS = new Button();
            buttonChartFuel_DAS = new Button();
            textBoxMaxGos_DAS = new TextBox();
            textBoxMinGos_DAS = new TextBox();
            labelMax_DAS = new Label();
            labelMin_DAS = new Label();
            textBoxMax_DAS = new TextBox();
            textBoxMin_DAS = new TextBox();
            labelHeading_DAS = new Label();
            labelTime_DAS = new Label();
            panelUp_DAS = new Panel();
            buttonBack_DAS = new Button();
            tabControlMain_DAS.SuspendLayout();
            tabPageMenu_DAS.SuspendLayout();
            groupBoxMenu_DAS.SuspendLayout();
            tabPageTable_DAS.SuspendLayout();
            groupBoxRows_DAS.SuspendLayout();
            groupBoxSearch_DAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTable_DAS).BeginInit();
            tabPageAddNewVars_DAS.SuspendLayout();
            groupBoxLabelAddVars_DAS.SuspendLayout();
            panelAddVars_DAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAddVars_DAS).BeginInit();
            tabPageChart_DAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult_DAS).BeginInit();
            groupBoxChart_DAS.SuspendLayout();
            panelUp_DAS.SuspendLayout();
            SuspendLayout();
            // 
            // openFileDialog_DAS
            // 
            openFileDialog_DAS.FileName = "openFileDialog1";
            // 
            // toolTip_DAS
            // 
            toolTip_DAS.ToolTipIcon = ToolTipIcon.Info;
            toolTip_DAS.ToolTipTitle = "Подсказка";
            // 
            // buttonHelp_DAS
            // 
            buttonHelp_DAS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_DAS.Image = (Image)resources.GetObject("buttonHelp_DAS.Image");
            buttonHelp_DAS.Location = new Point(980, 6);
            buttonHelp_DAS.Name = "buttonHelp_DAS";
            buttonHelp_DAS.Size = new Size(57, 49);
            buttonHelp_DAS.TabIndex = 2;
            toolTip_DAS.SetToolTip(buttonHelp_DAS, "Информация о разработчике");
            buttonHelp_DAS.UseVisualStyleBackColor = true;
            buttonHelp_DAS.Click += buttonHelp_DAS_Click;
            // 
            // buttonDeleteRow_DAS
            // 
            buttonDeleteRow_DAS.BackColor = Color.DarkOrchid;
            buttonDeleteRow_DAS.ForeColor = Color.White;
            buttonDeleteRow_DAS.Location = new Point(4, 61);
            buttonDeleteRow_DAS.Name = "buttonDeleteRow_DAS";
            buttonDeleteRow_DAS.Size = new Size(171, 30);
            buttonDeleteRow_DAS.TabIndex = 9;
            buttonDeleteRow_DAS.Text = "Удалить строку";
            toolTip_DAS.SetToolTip(buttonDeleteRow_DAS, "Удаляет выбранную вами строчку из файла");
            buttonDeleteRow_DAS.UseVisualStyleBackColor = false;
            buttonDeleteRow_DAS.Click += buttonDeleteRow_DAS_Click;
            // 
            // buttonUpd_DAS
            // 
            buttonUpd_DAS.BackColor = SystemColors.Menu;
            buttonUpd_DAS.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonUpd_DAS.Image = (Image)resources.GetObject("buttonUpd_DAS.Image");
            buttonUpd_DAS.ImageAlign = ContentAlignment.TopCenter;
            buttonUpd_DAS.Location = new Point(186, 23);
            buttonUpd_DAS.Name = "buttonUpd_DAS";
            buttonUpd_DAS.Size = new Size(83, 64);
            buttonUpd_DAS.TabIndex = 8;
            buttonUpd_DAS.Text = "Обновить\r\nтаблицу\r\n";
            buttonUpd_DAS.TextAlign = ContentAlignment.BottomCenter;
            toolTip_DAS.SetToolTip(buttonUpd_DAS, "Обновите при добавлении/удалении строк");
            buttonUpd_DAS.UseVisualStyleBackColor = false;
            buttonUpd_DAS.Click += buttonUpd_DAS_Click;
            // 
            // buttonConfirm_DAS
            // 
            buttonConfirm_DAS.BackColor = Color.DarkOrchid;
            buttonConfirm_DAS.ForeColor = Color.White;
            buttonConfirm_DAS.Location = new Point(918, 398);
            buttonConfirm_DAS.Name = "buttonConfirm_DAS";
            buttonConfirm_DAS.Size = new Size(117, 49);
            buttonConfirm_DAS.TabIndex = 19;
            buttonConfirm_DAS.Text = "Подтвердить";
            toolTip_DAS.SetToolTip(buttonConfirm_DAS, "Подтвердите для сохранения в таблицу");
            buttonConfirm_DAS.UseVisualStyleBackColor = false;
            buttonConfirm_DAS.Visible = false;
            buttonConfirm_DAS.Click += buttonConfirm_DAS_Click;
            // 
            // buttonAdd_DAS
            // 
            buttonAdd_DAS.BackColor = Color.DarkOrchid;
            buttonAdd_DAS.ForeColor = Color.White;
            buttonAdd_DAS.Location = new Point(795, 398);
            buttonAdd_DAS.Name = "buttonAdd_DAS";
            buttonAdd_DAS.Size = new Size(117, 49);
            buttonAdd_DAS.TabIndex = 18;
            buttonAdd_DAS.Text = "Добавить";
            toolTip_DAS.SetToolTip(buttonAdd_DAS, "Добавляет ваши значения в врвеменную таблицу.\r\nДля того, чтобы добавить в таблицу окончательно\r\n- нажмите кнопку справа \"Подтвердить\"");
            buttonAdd_DAS.UseVisualStyleBackColor = false;
            buttonAdd_DAS.Click += buttonAdd_DAS_Click;
            // 
            // buttonEdit_DAS
            // 
            buttonEdit_DAS.BackColor = Color.DarkOrchid;
            buttonEdit_DAS.Location = new Point(726, 318);
            buttonEdit_DAS.Name = "buttonEdit_DAS";
            buttonEdit_DAS.Size = new Size(311, 46);
            buttonEdit_DAS.TabIndex = 11;
            buttonEdit_DAS.Text = "Режим редактирования: Выкл";
            toolTip_DAS.SetToolTip(buttonEdit_DAS, "Режим редактирования");
            buttonEdit_DAS.UseVisualStyleBackColor = false;
            buttonEdit_DAS.Click += buttonEdit_DAS_Click;
            // 
            // tabControlMain_DAS
            // 
            tabControlMain_DAS.Controls.Add(tabPageMenu_DAS);
            tabControlMain_DAS.Controls.Add(tabPageTable_DAS);
            tabControlMain_DAS.Controls.Add(tabPageAddNewVars_DAS);
            tabControlMain_DAS.Controls.Add(tabPageChart_DAS);
            tabControlMain_DAS.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            tabControlMain_DAS.Location = new Point(0, 67);
            tabControlMain_DAS.Name = "tabControlMain_DAS";
            tabControlMain_DAS.SelectedIndex = 0;
            tabControlMain_DAS.Size = new Size(1051, 546);
            tabControlMain_DAS.TabIndex = 0;
            // 
            // tabPageMenu_DAS
            // 
            tabPageMenu_DAS.Controls.Add(groupBoxMenu_DAS);
            tabPageMenu_DAS.Controls.Add(labelInfoMenu_DAS);
            tabPageMenu_DAS.Controls.Add(buttonHelp_DAS);
            tabPageMenu_DAS.Controls.Add(buttonOpenInstructions_DAS);
            tabPageMenu_DAS.Location = new Point(4, 29);
            tabPageMenu_DAS.Name = "tabPageMenu_DAS";
            tabPageMenu_DAS.Padding = new Padding(3);
            tabPageMenu_DAS.Size = new Size(1043, 513);
            tabPageMenu_DAS.TabIndex = 0;
            tabPageMenu_DAS.Text = "Главное меню";
            tabPageMenu_DAS.UseVisualStyleBackColor = true;
            // 
            // groupBoxMenu_DAS
            // 
            groupBoxMenu_DAS.Controls.Add(labelMenu_DAS);
            groupBoxMenu_DAS.Controls.Add(buttonGoToTable_DAS);
            groupBoxMenu_DAS.Controls.Add(buttonGoToAddVars_DAS);
            groupBoxMenu_DAS.Controls.Add(buttonGoToChart_DAS);
            groupBoxMenu_DAS.Location = new Point(829, 75);
            groupBoxMenu_DAS.Name = "groupBoxMenu_DAS";
            groupBoxMenu_DAS.Size = new Size(206, 254);
            groupBoxMenu_DAS.TabIndex = 7;
            groupBoxMenu_DAS.TabStop = false;
            groupBoxMenu_DAS.Text = "Меню приложения:";
            // 
            // labelMenu_DAS
            // 
            labelMenu_DAS.AutoSize = true;
            labelMenu_DAS.Font = new Font("Arial Rounded MT Bold", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMenu_DAS.ForeColor = Color.Black;
            labelMenu_DAS.Location = new Point(52, 23);
            labelMenu_DAS.Name = "labelMenu_DAS";
            labelMenu_DAS.Size = new Size(93, 33);
            labelMenu_DAS.TabIndex = 6;
            labelMenu_DAS.Text = "Меню";
            // 
            // buttonGoToTable_DAS
            // 
            buttonGoToTable_DAS.BackColor = Color.DarkOrchid;
            buttonGoToTable_DAS.Location = new Point(4, 59);
            buttonGoToTable_DAS.Name = "buttonGoToTable_DAS";
            buttonGoToTable_DAS.Size = new Size(196, 57);
            buttonGoToTable_DAS.TabIndex = 2;
            buttonGoToTable_DAS.Text = "Таблица";
            buttonGoToTable_DAS.UseVisualStyleBackColor = false;
            buttonGoToTable_DAS.Click += buttonGoToTable_DAS_Click;
            // 
            // buttonGoToAddVars_DAS
            // 
            buttonGoToAddVars_DAS.BackColor = Color.DarkOrchid;
            buttonGoToAddVars_DAS.Location = new Point(4, 122);
            buttonGoToAddVars_DAS.Name = "buttonGoToAddVars_DAS";
            buttonGoToAddVars_DAS.Size = new Size(196, 57);
            buttonGoToAddVars_DAS.TabIndex = 3;
            buttonGoToAddVars_DAS.Text = "Добавить новые значения";
            buttonGoToAddVars_DAS.UseVisualStyleBackColor = false;
            buttonGoToAddVars_DAS.Click += buttonGoToAddVars_DAS_Click;
            // 
            // buttonGoToChart_DAS
            // 
            buttonGoToChart_DAS.BackColor = Color.DarkOrchid;
            buttonGoToChart_DAS.Location = new Point(4, 185);
            buttonGoToChart_DAS.Name = "buttonGoToChart_DAS";
            buttonGoToChart_DAS.Size = new Size(196, 57);
            buttonGoToChart_DAS.TabIndex = 4;
            buttonGoToChart_DAS.Text = "График";
            buttonGoToChart_DAS.UseVisualStyleBackColor = false;
            buttonGoToChart_DAS.Click += buttonGoToChart_DAS_Click;
            // 
            // labelInfoMenu_DAS
            // 
            labelInfoMenu_DAS.Font = new Font("Segoe UI Semilight", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 204);
            labelInfoMenu_DAS.ForeColor = Color.Black;
            labelInfoMenu_DAS.Location = new Point(8, 9);
            labelInfoMenu_DAS.Name = "labelInfoMenu_DAS";
            labelInfoMenu_DAS.Size = new Size(825, 441);
            labelInfoMenu_DAS.TabIndex = 5;
            labelInfoMenu_DAS.Text = resources.GetString("labelInfoMenu_DAS.Text");
            // 
            // buttonOpenInstructions_DAS
            // 
            buttonOpenInstructions_DAS.BackColor = Color.DarkOrchid;
            buttonOpenInstructions_DAS.Location = new Point(833, 390);
            buttonOpenInstructions_DAS.Name = "buttonOpenInstructions_DAS";
            buttonOpenInstructions_DAS.Size = new Size(196, 57);
            buttonOpenInstructions_DAS.TabIndex = 1;
            buttonOpenInstructions_DAS.Text = "Инструкция";
            buttonOpenInstructions_DAS.UseVisualStyleBackColor = false;
            buttonOpenInstructions_DAS.Click += buttonOpenInstructions_DAS_Click;
            // 
            // tabPageTable_DAS
            // 
            tabPageTable_DAS.Controls.Add(buttonEdit_DAS);
            tabPageTable_DAS.Controls.Add(groupBoxRows_DAS);
            tabPageTable_DAS.Controls.Add(groupBoxSearch_DAS);
            tabPageTable_DAS.Controls.Add(dataGridViewTable_DAS);
            tabPageTable_DAS.Controls.Add(buttonHelpTable_DAS);
            tabPageTable_DAS.Controls.Add(buttonSaveTable_DAS);
            tabPageTable_DAS.Controls.Add(buttonChoose_DAS);
            tabPageTable_DAS.Location = new Point(4, 29);
            tabPageTable_DAS.Name = "tabPageTable_DAS";
            tabPageTable_DAS.Padding = new Padding(3);
            tabPageTable_DAS.Size = new Size(1043, 513);
            tabPageTable_DAS.TabIndex = 1;
            tabPageTable_DAS.Text = "Таблица";
            tabPageTable_DAS.UseVisualStyleBackColor = true;
            // 
            // groupBoxRows_DAS
            // 
            groupBoxRows_DAS.Controls.Add(comboBoxVars_DAS);
            groupBoxRows_DAS.Controls.Add(buttonUpd_DAS);
            groupBoxRows_DAS.Controls.Add(buttonDeleteRow_DAS);
            groupBoxRows_DAS.ForeColor = Color.Black;
            groupBoxRows_DAS.Location = new Point(718, 152);
            groupBoxRows_DAS.Name = "groupBoxRows_DAS";
            groupBoxRows_DAS.Size = new Size(278, 97);
            groupBoxRows_DAS.TabIndex = 10;
            groupBoxRows_DAS.TabStop = false;
            groupBoxRows_DAS.Text = "Выбор строки:";
            // 
            // comboBoxVars_DAS
            // 
            comboBoxVars_DAS.FormattingEnabled = true;
            comboBoxVars_DAS.Location = new Point(9, 26);
            comboBoxVars_DAS.Name = "comboBoxVars_DAS";
            comboBoxVars_DAS.Size = new Size(121, 28);
            comboBoxVars_DAS.TabIndex = 4;
            comboBoxVars_DAS.SelectedIndexChanged += comboBoxVars_DAS_SelectedIndexChanged;
            // 
            // groupBoxSearch_DAS
            // 
            groupBoxSearch_DAS.Controls.Add(labelSearch_DAS);
            groupBoxSearch_DAS.Controls.Add(textBoxSearch_DAS);
            groupBoxSearch_DAS.Controls.Add(buttonSearch_DAS);
            groupBoxSearch_DAS.Location = new Point(718, 55);
            groupBoxSearch_DAS.Name = "groupBoxSearch_DAS";
            groupBoxSearch_DAS.Size = new Size(254, 91);
            groupBoxSearch_DAS.TabIndex = 7;
            groupBoxSearch_DAS.TabStop = false;
            groupBoxSearch_DAS.Text = "Поиск";
            // 
            // labelSearch_DAS
            // 
            labelSearch_DAS.AutoSize = true;
            labelSearch_DAS.ForeColor = Color.Black;
            labelSearch_DAS.Location = new Point(4, 35);
            labelSearch_DAS.Name = "labelSearch_DAS";
            labelSearch_DAS.Size = new Size(115, 20);
            labelSearch_DAS.TabIndex = 2;
            labelSearch_DAS.Text = "по Гос.Номеру:";
            // 
            // textBoxSearch_DAS
            // 
            textBoxSearch_DAS.Location = new Point(3, 58);
            textBoxSearch_DAS.Name = "textBoxSearch_DAS";
            textBoxSearch_DAS.Size = new Size(159, 27);
            textBoxSearch_DAS.TabIndex = 1;
            // 
            // buttonSearch_DAS
            // 
            buttonSearch_DAS.BackColor = SystemColors.Menu;
            buttonSearch_DAS.ForeColor = Color.White;
            buttonSearch_DAS.Image = (Image)resources.GetObject("buttonSearch_DAS.Image");
            buttonSearch_DAS.Location = new Point(168, 23);
            buttonSearch_DAS.Name = "buttonSearch_DAS";
            buttonSearch_DAS.Size = new Size(80, 62);
            buttonSearch_DAS.TabIndex = 0;
            buttonSearch_DAS.UseVisualStyleBackColor = false;
            buttonSearch_DAS.Click += buttonSearch_DAS_Click;
            // 
            // dataGridViewTable_DAS
            // 
            dataGridViewTable_DAS.AllowUserToAddRows = false;
            dataGridViewTable_DAS.AllowUserToDeleteRows = false;
            dataGridViewTable_DAS.AllowUserToResizeColumns = false;
            dataGridViewTable_DAS.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewTable_DAS.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewTable_DAS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dataGridViewTable_DAS.BackgroundColor = SystemColors.AppWorkspace;
            dataGridViewTable_DAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTable_DAS.Columns.AddRange(new DataGridViewColumn[] { НомерТС, МаркаТС, СостояниеТС, ВесТС, MaxSpeedТС, РасходТопливаТС });
            dataGridViewTable_DAS.Location = new Point(9, 16);
            dataGridViewTable_DAS.Name = "dataGridViewTable_DAS";
            dataGridViewTable_DAS.RowHeadersVisible = false;
            dataGridViewTable_DAS.Size = new Size(694, 431);
            dataGridViewTable_DAS.TabIndex = 0;
            // 
            // НомерТС
            // 
            НомерТС.HeaderText = "Гос. Номер";
            НомерТС.Name = "НомерТС";
            НомерТС.Width = 115;
            // 
            // МаркаТС
            // 
            МаркаТС.HeaderText = "Марка";
            МаркаТС.Name = "МаркаТС";
            МаркаТС.Width = 115;
            // 
            // СостояниеТС
            // 
            СостояниеТС.HeaderText = "Состояние";
            СостояниеТС.Name = "СостояниеТС";
            СостояниеТС.Width = 115;
            // 
            // ВесТС
            // 
            ВесТС.HeaderText = "Вес(кг)";
            ВесТС.Name = "ВесТС";
            ВесТС.Width = 115;
            // 
            // MaxSpeedТС
            // 
            MaxSpeedТС.HeaderText = "Max.V(км/ч)";
            MaxSpeedТС.Name = "MaxSpeedТС";
            MaxSpeedТС.Width = 115;
            // 
            // РасходТопливаТС
            // 
            РасходТопливаТС.HeaderText = "Расход Топлива(л/100км)";
            РасходТопливаТС.Name = "РасходТопливаТС";
            РасходТопливаТС.Width = 115;
            // 
            // buttonHelpTable_DAS
            // 
            buttonHelpTable_DAS.BackColor = Color.DarkOrchid;
            buttonHelpTable_DAS.Location = new Point(932, 6);
            buttonHelpTable_DAS.Name = "buttonHelpTable_DAS";
            buttonHelpTable_DAS.Size = new Size(108, 43);
            buttonHelpTable_DAS.TabIndex = 6;
            buttonHelpTable_DAS.Text = "Помощь";
            buttonHelpTable_DAS.UseVisualStyleBackColor = false;
            buttonHelpTable_DAS.Click += buttonHelpTable_DAS_Click;
            // 
            // buttonSaveTable_DAS
            // 
            buttonSaveTable_DAS.BackColor = Color.DarkOrchid;
            buttonSaveTable_DAS.Location = new Point(883, 370);
            buttonSaveTable_DAS.Name = "buttonSaveTable_DAS";
            buttonSaveTable_DAS.Size = new Size(164, 77);
            buttonSaveTable_DAS.TabIndex = 2;
            buttonSaveTable_DAS.Text = "Сохранить";
            buttonSaveTable_DAS.UseVisualStyleBackColor = false;
            buttonSaveTable_DAS.Click += buttonSaveTable_DAS_Click;
            // 
            // buttonChoose_DAS
            // 
            buttonChoose_DAS.BackColor = Color.DarkOrchid;
            buttonChoose_DAS.Location = new Point(718, 370);
            buttonChoose_DAS.Name = "buttonChoose_DAS";
            buttonChoose_DAS.Size = new Size(164, 77);
            buttonChoose_DAS.TabIndex = 1;
            buttonChoose_DAS.Text = "Выбрать CSV файл";
            buttonChoose_DAS.UseVisualStyleBackColor = false;
            buttonChoose_DAS.Click += buttonChoose_DAS_Click;
            // 
            // tabPageAddNewVars_DAS
            // 
            tabPageAddNewVars_DAS.Controls.Add(groupBoxLabelAddVars_DAS);
            tabPageAddNewVars_DAS.Controls.Add(panelAddVars_DAS);
            tabPageAddNewVars_DAS.Controls.Add(buttonConfirm_DAS);
            tabPageAddNewVars_DAS.Controls.Add(buttonAdd_DAS);
            tabPageAddNewVars_DAS.Controls.Add(dataGridViewAddVars_DAS);
            tabPageAddNewVars_DAS.Location = new Point(4, 29);
            tabPageAddNewVars_DAS.Name = "tabPageAddNewVars_DAS";
            tabPageAddNewVars_DAS.Size = new Size(1043, 513);
            tabPageAddNewVars_DAS.TabIndex = 2;
            tabPageAddNewVars_DAS.Text = "Добавить новые значения";
            tabPageAddNewVars_DAS.UseVisualStyleBackColor = true;
            // 
            // groupBoxLabelAddVars_DAS
            // 
            groupBoxLabelAddVars_DAS.Controls.Add(labelAddNewVars_DAS);
            groupBoxLabelAddVars_DAS.Location = new Point(8, 5);
            groupBoxLabelAddVars_DAS.Name = "groupBoxLabelAddVars_DAS";
            groupBoxLabelAddVars_DAS.Size = new Size(328, 442);
            groupBoxLabelAddVars_DAS.TabIndex = 27;
            groupBoxLabelAddVars_DAS.TabStop = false;
            groupBoxLabelAddVars_DAS.Text = "Информация";
            // 
            // labelAddNewVars_DAS
            // 
            labelAddNewVars_DAS.AutoSize = true;
            labelAddNewVars_DAS.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelAddNewVars_DAS.ForeColor = Color.Black;
            labelAddNewVars_DAS.Location = new Point(0, 23);
            labelAddNewVars_DAS.Name = "labelAddNewVars_DAS";
            labelAddNewVars_DAS.Size = new Size(323, 400);
            labelAddNewVars_DAS.TabIndex = 1;
            labelAddNewVars_DAS.Text = resources.GetString("labelAddNewVars_DAS.Text");
            // 
            // panelAddVars_DAS
            // 
            panelAddVars_DAS.BackColor = Color.DarkGray;
            panelAddVars_DAS.Controls.Add(labelAddVars_DAS);
            panelAddVars_DAS.Controls.Add(labelA_DAS);
            panelAddVars_DAS.Controls.Add(textBoxVarF_DAS);
            panelAddVars_DAS.Controls.Add(labelB_DAS);
            panelAddVars_DAS.Controls.Add(textBoxVarE_DAS);
            panelAddVars_DAS.Controls.Add(labelC_DAS);
            panelAddVars_DAS.Controls.Add(textBoxVarD_DAS);
            panelAddVars_DAS.Controls.Add(labelD_DAS);
            panelAddVars_DAS.Controls.Add(textBoxVarC_DAS);
            panelAddVars_DAS.Controls.Add(labelE_DAS);
            panelAddVars_DAS.Controls.Add(textBoxVarB_DAS);
            panelAddVars_DAS.Controls.Add(labelF_DAS);
            panelAddVars_DAS.Controls.Add(textBoxVarA_DAS);
            panelAddVars_DAS.Location = new Point(342, 263);
            panelAddVars_DAS.Name = "panelAddVars_DAS";
            panelAddVars_DAS.Size = new Size(693, 104);
            panelAddVars_DAS.TabIndex = 26;
            // 
            // labelAddVars_DAS
            // 
            labelAddVars_DAS.AutoSize = true;
            labelAddVars_DAS.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelAddVars_DAS.Location = new Point(0, 0);
            labelAddVars_DAS.Name = "labelAddVars_DAS";
            labelAddVars_DAS.Size = new Size(285, 37);
            labelAddVars_DAS.TabIndex = 26;
            labelAddVars_DAS.Text = "Добавить значения:";
            // 
            // labelA_DAS
            // 
            labelA_DAS.AutoSize = true;
            labelA_DAS.ForeColor = Color.Black;
            labelA_DAS.Location = new Point(10, 44);
            labelA_DAS.Name = "labelA_DAS";
            labelA_DAS.Size = new Size(60, 20);
            labelA_DAS.TabIndex = 8;
            labelA_DAS.Text = "Номер:";
            // 
            // textBoxVarF_DAS
            // 
            textBoxVarF_DAS.Location = new Point(523, 69);
            textBoxVarF_DAS.Name = "textBoxVarF_DAS";
            textBoxVarF_DAS.Size = new Size(113, 27);
            textBoxVarF_DAS.TabIndex = 25;
            textBoxVarF_DAS.KeyPress += textBoxVarF_DAS_KeyPress;
            // 
            // labelB_DAS
            // 
            labelB_DAS.AutoSize = true;
            labelB_DAS.ForeColor = Color.Black;
            labelB_DAS.Location = new Point(104, 44);
            labelB_DAS.Name = "labelB_DAS";
            labelB_DAS.Size = new Size(94, 20);
            labelB_DAS.TabIndex = 9;
            labelB_DAS.Text = "Марка Авто:";
            // 
            // textBoxVarE_DAS
            // 
            textBoxVarE_DAS.Location = new Point(404, 69);
            textBoxVarE_DAS.Name = "textBoxVarE_DAS";
            textBoxVarE_DAS.Size = new Size(113, 27);
            textBoxVarE_DAS.TabIndex = 24;
            textBoxVarE_DAS.KeyPress += textBoxVarE_DAS_KeyPress;
            // 
            // labelC_DAS
            // 
            labelC_DAS.AutoSize = true;
            labelC_DAS.ForeColor = Color.Black;
            labelC_DAS.Location = new Point(204, 44);
            labelC_DAS.Name = "labelC_DAS";
            labelC_DAS.Size = new Size(104, 20);
            labelC_DAS.TabIndex = 11;
            labelC_DAS.Text = "Состояние ТС";
            // 
            // textBoxVarD_DAS
            // 
            textBoxVarD_DAS.Location = new Point(323, 67);
            textBoxVarD_DAS.Name = "textBoxVarD_DAS";
            textBoxVarD_DAS.Size = new Size(75, 27);
            textBoxVarD_DAS.TabIndex = 23;
            textBoxVarD_DAS.KeyPress += textBoxVarD_DAS_KeyPress;
            // 
            // labelD_DAS
            // 
            labelD_DAS.AutoSize = true;
            labelD_DAS.ForeColor = Color.Black;
            labelD_DAS.Location = new Point(323, 44);
            labelD_DAS.Name = "labelD_DAS";
            labelD_DAS.Size = new Size(33, 20);
            labelD_DAS.TabIndex = 14;
            labelD_DAS.Text = "Вес";
            // 
            // textBoxVarC_DAS
            // 
            textBoxVarC_DAS.Location = new Point(204, 67);
            textBoxVarC_DAS.Name = "textBoxVarC_DAS";
            textBoxVarC_DAS.Size = new Size(113, 27);
            textBoxVarC_DAS.TabIndex = 22;
            textBoxVarC_DAS.KeyPress += textBoxVarC_DAS_KeyPress;
            // 
            // labelE_DAS
            // 
            labelE_DAS.AutoSize = true;
            labelE_DAS.ForeColor = Color.Black;
            labelE_DAS.Location = new Point(404, 44);
            labelE_DAS.Name = "labelE_DAS";
            labelE_DAS.Size = new Size(91, 20);
            labelE_DAS.TabIndex = 15;
            labelE_DAS.Text = "Max.V(км/ч)";
            // 
            // textBoxVarB_DAS
            // 
            textBoxVarB_DAS.Location = new Point(104, 67);
            textBoxVarB_DAS.Name = "textBoxVarB_DAS";
            textBoxVarB_DAS.Size = new Size(94, 27);
            textBoxVarB_DAS.TabIndex = 21;
            textBoxVarB_DAS.KeyPress += textBoxVarB_DAS_KeyPress;
            // 
            // labelF_DAS
            // 
            labelF_DAS.AutoSize = true;
            labelF_DAS.ForeColor = Color.Black;
            labelF_DAS.Location = new Point(523, 46);
            labelF_DAS.Name = "labelF_DAS";
            labelF_DAS.Size = new Size(117, 20);
            labelF_DAS.TabIndex = 17;
            labelF_DAS.Text = "Расход топлива";
            // 
            // textBoxVarA_DAS
            // 
            textBoxVarA_DAS.Location = new Point(10, 67);
            textBoxVarA_DAS.Name = "textBoxVarA_DAS";
            textBoxVarA_DAS.Size = new Size(87, 27);
            textBoxVarA_DAS.TabIndex = 20;
            textBoxVarA_DAS.KeyPress += textBoxVarA_DAS_KeyPress;
            // 
            // dataGridViewAddVars_DAS
            // 
            dataGridViewAddVars_DAS.AllowUserToAddRows = false;
            dataGridViewAddVars_DAS.AllowUserToDeleteRows = false;
            dataGridViewAddVars_DAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAddVars_DAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAddVars_DAS.Columns.AddRange(new DataGridViewColumn[] { Номер, Марка, СостояниеМашины, Вес, МаксимальнаяСкорость, РасходТоплива });
            dataGridViewAddVars_DAS.Location = new Point(342, 15);
            dataGridViewAddVars_DAS.Name = "dataGridViewAddVars_DAS";
            dataGridViewAddVars_DAS.RowHeadersVisible = false;
            dataGridViewAddVars_DAS.Size = new Size(693, 242);
            dataGridViewAddVars_DAS.TabIndex = 0;
            // 
            // Номер
            // 
            Номер.HeaderText = "Гос. Номер";
            Номер.Name = "Номер";
            // 
            // Марка
            // 
            Марка.HeaderText = "Марка Авто";
            Марка.Name = "Марка";
            Марка.ReadOnly = true;
            // 
            // СостояниеМашины
            // 
            СостояниеМашины.HeaderText = "Состояние Машины";
            СостояниеМашины.Name = "СостояниеМашины";
            СостояниеМашины.ReadOnly = true;
            // 
            // Вес
            // 
            Вес.HeaderText = "Вес(кг)";
            Вес.Name = "Вес";
            Вес.ReadOnly = true;
            // 
            // МаксимальнаяСкорость
            // 
            МаксимальнаяСкорость.HeaderText = "Max.V(км/ч)";
            МаксимальнаяСкорость.Name = "МаксимальнаяСкорость";
            МаксимальнаяСкорость.ReadOnly = true;
            // 
            // РасходТоплива
            // 
            РасходТоплива.HeaderText = "Расход Топлива(л/100км)";
            РасходТоплива.Name = "РасходТоплива";
            РасходТоплива.ReadOnly = true;
            // 
            // tabPageChart_DAS
            // 
            tabPageChart_DAS.Controls.Add(chartResult_DAS);
            tabPageChart_DAS.Controls.Add(groupBoxChart_DAS);
            tabPageChart_DAS.Controls.Add(textBoxMaxGos_DAS);
            tabPageChart_DAS.Controls.Add(textBoxMinGos_DAS);
            tabPageChart_DAS.Controls.Add(labelMax_DAS);
            tabPageChart_DAS.Controls.Add(labelMin_DAS);
            tabPageChart_DAS.Controls.Add(textBoxMax_DAS);
            tabPageChart_DAS.Controls.Add(textBoxMin_DAS);
            tabPageChart_DAS.Location = new Point(4, 29);
            tabPageChart_DAS.Name = "tabPageChart_DAS";
            tabPageChart_DAS.Size = new Size(1043, 513);
            tabPageChart_DAS.TabIndex = 3;
            tabPageChart_DAS.Text = "График";
            tabPageChart_DAS.UseVisualStyleBackColor = true;
            // 
            // chartResult_DAS
            // 
            chartResult_DAS.BackColor = Color.Transparent;
            chartArea1.Name = "ChartArea1";
            chartResult_DAS.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartResult_DAS.Legends.Add(legend1);
            chartResult_DAS.Location = new Point(10, 16);
            chartResult_DAS.Name = "chartResult_DAS";
            series1.BorderWidth = 4;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Max.V(км/ч)";
            series2.BorderWidth = 4;
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Вес(кг)";
            series3.BorderWidth = 4;
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Расход Топлива(л/100км)";
            chartResult_DAS.Series.Add(series1);
            chartResult_DAS.Series.Add(series2);
            chartResult_DAS.Series.Add(series3);
            chartResult_DAS.Size = new Size(1001, 327);
            chartResult_DAS.SuppressExceptions = true;
            chartResult_DAS.TabIndex = 0;
            chartResult_DAS.Text = "График";
            // 
            // groupBoxChart_DAS
            // 
            groupBoxChart_DAS.Controls.Add(buttonChartSpeed_DAS);
            groupBoxChart_DAS.Controls.Add(buttonChartWeight_DAS);
            groupBoxChart_DAS.Controls.Add(buttonChartFuel_DAS);
            groupBoxChart_DAS.Location = new Point(0, 350);
            groupBoxChart_DAS.Name = "groupBoxChart_DAS";
            groupBoxChart_DAS.Size = new Size(796, 101);
            groupBoxChart_DAS.TabIndex = 11;
            groupBoxChart_DAS.TabStop = false;
            groupBoxChart_DAS.Text = "Построить графики по:";
            // 
            // buttonChartSpeed_DAS
            // 
            buttonChartSpeed_DAS.BackColor = Color.DarkOrchid;
            buttonChartSpeed_DAS.Location = new Point(11, 41);
            buttonChartSpeed_DAS.Name = "buttonChartSpeed_DAS";
            buttonChartSpeed_DAS.Size = new Size(129, 48);
            buttonChartSpeed_DAS.TabIndex = 1;
            buttonChartSpeed_DAS.Text = "Максимальной скорости";
            buttonChartSpeed_DAS.UseVisualStyleBackColor = false;
            buttonChartSpeed_DAS.Click += buttonChartSpeed_DAS_Click;
            // 
            // buttonChartWeight_DAS
            // 
            buttonChartWeight_DAS.BackColor = Color.DarkOrchid;
            buttonChartWeight_DAS.Location = new Point(164, 41);
            buttonChartWeight_DAS.Name = "buttonChartWeight_DAS";
            buttonChartWeight_DAS.Size = new Size(129, 48);
            buttonChartWeight_DAS.TabIndex = 2;
            buttonChartWeight_DAS.Text = "Весу";
            buttonChartWeight_DAS.UseVisualStyleBackColor = false;
            buttonChartWeight_DAS.Click += buttonChartWeight_DAS_Click;
            // 
            // buttonChartFuel_DAS
            // 
            buttonChartFuel_DAS.BackColor = Color.DarkOrchid;
            buttonChartFuel_DAS.Location = new Point(318, 41);
            buttonChartFuel_DAS.Name = "buttonChartFuel_DAS";
            buttonChartFuel_DAS.Size = new Size(129, 48);
            buttonChartFuel_DAS.TabIndex = 3;
            buttonChartFuel_DAS.Text = "Расходу топлива";
            buttonChartFuel_DAS.UseVisualStyleBackColor = false;
            buttonChartFuel_DAS.Click += buttonChartFuel_DAS_Click;
            // 
            // textBoxMaxGos_DAS
            // 
            textBoxMaxGos_DAS.Location = new Point(911, 424);
            textBoxMaxGos_DAS.Name = "textBoxMaxGos_DAS";
            textBoxMaxGos_DAS.ReadOnly = true;
            textBoxMaxGos_DAS.Size = new Size(100, 27);
            textBoxMaxGos_DAS.TabIndex = 10;
            // 
            // textBoxMinGos_DAS
            // 
            textBoxMinGos_DAS.Location = new Point(911, 369);
            textBoxMinGos_DAS.Name = "textBoxMinGos_DAS";
            textBoxMinGos_DAS.ReadOnly = true;
            textBoxMinGos_DAS.Size = new Size(100, 27);
            textBoxMinGos_DAS.TabIndex = 9;
            // 
            // labelMax_DAS
            // 
            labelMax_DAS.AutoSize = true;
            labelMax_DAS.ForeColor = Color.Black;
            labelMax_DAS.Location = new Point(805, 401);
            labelMax_DAS.Name = "labelMax_DAS";
            labelMax_DAS.Size = new Size(40, 20);
            labelMax_DAS.TabIndex = 8;
            labelMax_DAS.Text = "Max:";
            // 
            // labelMin_DAS
            // 
            labelMin_DAS.AutoSize = true;
            labelMin_DAS.ForeColor = Color.Black;
            labelMin_DAS.Location = new Point(805, 346);
            labelMin_DAS.Name = "labelMin_DAS";
            labelMin_DAS.Size = new Size(37, 20);
            labelMin_DAS.TabIndex = 7;
            labelMin_DAS.Text = "Min:";
            // 
            // textBoxMax_DAS
            // 
            textBoxMax_DAS.Location = new Point(805, 424);
            textBoxMax_DAS.Name = "textBoxMax_DAS";
            textBoxMax_DAS.ReadOnly = true;
            textBoxMax_DAS.Size = new Size(100, 27);
            textBoxMax_DAS.TabIndex = 6;
            // 
            // textBoxMin_DAS
            // 
            textBoxMin_DAS.Location = new Point(805, 369);
            textBoxMin_DAS.Name = "textBoxMin_DAS";
            textBoxMin_DAS.ReadOnly = true;
            textBoxMin_DAS.Size = new Size(100, 27);
            textBoxMin_DAS.TabIndex = 5;
            // 
            // labelHeading_DAS
            // 
            labelHeading_DAS.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelHeading_DAS.Location = new Point(6, 4);
            labelHeading_DAS.Name = "labelHeading_DAS";
            labelHeading_DAS.Size = new Size(1042, 45);
            labelHeading_DAS.TabIndex = 1;
            labelHeading_DAS.Text = "Автотранспортное предприятие";
            labelHeading_DAS.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelTime_DAS
            // 
            labelTime_DAS.AutoSize = true;
            labelTime_DAS.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelTime_DAS.Location = new Point(4, 4);
            labelTime_DAS.Name = "labelTime_DAS";
            labelTime_DAS.Size = new Size(64, 30);
            labelTime_DAS.TabIndex = 3;
            labelTime_DAS.Text = "Дата:";
            // 
            // panelUp_DAS
            // 
            panelUp_DAS.BackColor = Color.DarkOrchid;
            panelUp_DAS.Controls.Add(buttonBack_DAS);
            panelUp_DAS.Controls.Add(labelTime_DAS);
            panelUp_DAS.Controls.Add(labelHeading_DAS);
            panelUp_DAS.Controls.Add(tabControlMain_DAS);
            panelUp_DAS.Dock = DockStyle.Top;
            panelUp_DAS.ForeColor = Color.White;
            panelUp_DAS.Location = new Point(0, 0);
            panelUp_DAS.Name = "panelUp_DAS";
            panelUp_DAS.Size = new Size(1051, 557);
            panelUp_DAS.TabIndex = 0;
            // 
            // buttonBack_DAS
            // 
            buttonBack_DAS.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonBack_DAS.ForeColor = Color.Black;
            buttonBack_DAS.Location = new Point(875, 8);
            buttonBack_DAS.Name = "buttonBack_DAS";
            buttonBack_DAS.Size = new Size(172, 53);
            buttonBack_DAS.TabIndex = 11;
            buttonBack_DAS.Text = "Вернуться в главное меню";
            buttonBack_DAS.UseVisualStyleBackColor = true;
            buttonBack_DAS.Click += buttonBack_DAS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1051, 555);
            Controls.Add(panelUp_DAS);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #7 | Project | Вариант 8 | Данилов А.С.";
            Load += FormMain_Load;
            tabControlMain_DAS.ResumeLayout(false);
            tabPageMenu_DAS.ResumeLayout(false);
            groupBoxMenu_DAS.ResumeLayout(false);
            groupBoxMenu_DAS.PerformLayout();
            tabPageTable_DAS.ResumeLayout(false);
            groupBoxRows_DAS.ResumeLayout(false);
            groupBoxSearch_DAS.ResumeLayout(false);
            groupBoxSearch_DAS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTable_DAS).EndInit();
            tabPageAddNewVars_DAS.ResumeLayout(false);
            groupBoxLabelAddVars_DAS.ResumeLayout(false);
            groupBoxLabelAddVars_DAS.PerformLayout();
            panelAddVars_DAS.ResumeLayout(false);
            panelAddVars_DAS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAddVars_DAS).EndInit();
            tabPageChart_DAS.ResumeLayout(false);
            tabPageChart_DAS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult_DAS).EndInit();
            groupBoxChart_DAS.ResumeLayout(false);
            panelUp_DAS.ResumeLayout(false);
            panelUp_DAS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private OpenFileDialog openFileDialog_DAS;
        private ToolTip toolTip_DAS;
        private SaveFileDialog saveFileDialog_DAS;
        private TabControl tabControlMain_DAS;
        private TabPage tabPageMenu_DAS;
        private TabPage tabPageTable_DAS;
        private TabPage tabPageAddNewVars_DAS;
        private TabPage tabPageChart_DAS;
        private Label labelHeading_DAS;
        private Button buttonHelp_DAS;
        private Label labelTime_DAS;
        private Panel panelUp_DAS;
        private Button buttonChoose_DAS;
        private Button buttonSaveTable_DAS;
        private ComboBox comboBoxVars_DAS;
        private Label labelAddNewVars_DAS;
        private DataGridView dataGridViewAddVars_DAS;
        private Button buttonOpenInstructions_DAS;
        private Button buttonGoToAddVars_DAS;
        private Button buttonGoToTable_DAS;
        private Button buttonGoToChart_DAS;
        private Button buttonChartFuel_DAS;
        private Button buttonChartWeight_DAS;
        private Button buttonChartSpeed_DAS;
        private Label labelA_DAS;
        private Label labelB_DAS;
        private Label labelC_DAS;
        private Label labelF_DAS;
        private Label labelE_DAS;
        private Label labelD_DAS;
        private Button buttonAdd_DAS;
        private Button buttonConfirm_DAS;
        private Button buttonHelpTable_DAS;
        private Label labelInfoMenu_DAS;
        private TextBox textBoxVarF_DAS;
        private TextBox textBoxVarE_DAS;
        private TextBox textBoxVarD_DAS;
        private TextBox textBoxVarC_DAS;
        private TextBox textBoxVarB_DAS;
        private TextBox textBoxVarA_DAS;
        public DataGridView dataGridViewTable_DAS;
        private Label labelMenu_DAS;
        private Panel panelAddVars_DAS;
        private Label labelAddVars_DAS;
        private DataGridViewTextBoxColumn НомерТС;
        private DataGridViewTextBoxColumn МаркаТС;
        private DataGridViewTextBoxColumn СостояниеТС;
        private DataGridViewTextBoxColumn ВесТС;
        private DataGridViewTextBoxColumn MaxSpeedТС;
        private DataGridViewTextBoxColumn РасходТопливаТС;
        private GroupBox groupBoxSearch_DAS;
        private Button buttonSearch_DAS;
        private TextBox textBoxSearch_DAS;
        private Label labelSearch_DAS;
        private DataGridViewTextBoxColumn Номер;
        private DataGridViewTextBoxColumn Марка;
        private DataGridViewTextBoxColumn СостояниеМашины;
        private DataGridViewTextBoxColumn Вес;
        private DataGridViewTextBoxColumn МаксимальнаяСкорость;
        private DataGridViewTextBoxColumn РасходТоплива;
        private GroupBox groupBoxLabelAddVars_DAS;
        private TextBox textBoxMax_DAS;
        private TextBox textBoxMin_DAS;
        private Label labelMin_DAS;
        private Label labelMax_DAS;
        private TextBox textBoxMaxGos_DAS;
        private TextBox textBoxMinGos_DAS;
        private Button buttonUpd_DAS;
        private Button buttonDeleteRow_DAS;
        private GroupBox groupBoxRows_DAS;
        private GroupBox groupBoxMenu_DAS;
        private Button buttonBack_DAS;
        private Button buttonEdit_DAS;
        private GroupBox groupBoxChart_DAS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_DAS;
    }
}
