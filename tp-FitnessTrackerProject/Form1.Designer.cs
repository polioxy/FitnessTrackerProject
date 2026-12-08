namespace tp_FitnessTrackerProject
{
    partial class FitnessTracker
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
            groupBox1 = new GroupBox();
            btnLogin = new Button();
            txtPassword = new TextBox();
            label2 = new Label();
            txtLogin = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txtCalories = new TextBox();
            label13 = new Label();
            txtBmiResult = new TextBox();
            label12 = new Label();
            btnSaveProfile = new Button();
            numWorkoutsPerWeek = new NumericUpDown();
            label11 = new Label();
            cmbGoal = new ComboBox();
            label10 = new Label();
            numTargetWeight = new NumericUpDown();
            label9 = new Label();
            numCurrWeight = new NumericUpDown();
            label8 = new Label();
            numHeight = new NumericUpDown();
            label7 = new Label();
            txtAge = new TextBox();
            label6 = new Label();
            dtpBirthDate = new DateTimePicker();
            label5 = new Label();
            cmbGender = new ComboBox();
            label4 = new Label();
            txtUserName = new TextBox();
            label3 = new Label();
            groupBox3 = new GroupBox();
            btnAddSet = new Button();
            txtNotifications = new TextBox();
            label24 = new Label();
            label23 = new Label();
            lstCurrentSets = new ListBox();
            btnRemoveSet = new Button();
            btnSaveWorkout = new Button();
            numLoadValue = new NumericUpDown();
            lblLoadUnit = new Label();
            numSetsCount = new NumericUpDown();
            label22 = new Label();
            label21 = new Label();
            cmbExercise = new ComboBox();
            label20 = new Label();
            cmbType = new ComboBox();
            label19 = new Label();
            label18 = new Label();
            cmbFeeling = new ComboBox();
            label17 = new Label();
            numDuration = new NumericUpDown();
            label16 = new Label();
            dtpWorkoutDate = new DateTimePicker();
            label15 = new Label();
            label14 = new Label();
            groupBox4 = new GroupBox();
            rtbProgressReport = new RichTextBox();
            btnResetDb = new Button();
            label28 = new Label();
            btnClearForm = new Button();
            label27 = new Label();
            btnCalculateProgress = new Button();
            btnOpenHistoryTxt = new Button();
            label26 = new Label();
            cmbProgressStrategy = new ComboBox();
            label25 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numWorkoutsPerWeek).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTargetWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCurrWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHeight).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLoadValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSetsCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Turquoise;
            groupBox1.Controls.Add(btnLogin);
            groupBox1.Controls.Add(txtPassword);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtLogin);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(40, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(258, 160);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Авторизация";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.LightSeaGreen;
            btnLogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnLogin.Location = new Point(26, 108);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(200, 29);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Войти";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(92, 72);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(134, 27);
            txtPassword.TabIndex = 3;
            txtPassword.Text = "12345";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 75);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 2;
            label2.Text = "Пароль:";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(93, 37);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(134, 27);
            txtLogin.TabIndex = 1;
            txtLogin.Text = "admin";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 40);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "Логин:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.PaleTurquoise;
            groupBox2.Controls.Add(txtCalories);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(txtBmiResult);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(btnSaveProfile);
            groupBox2.Controls.Add(numWorkoutsPerWeek);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(cmbGoal);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(numTargetWeight);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(numCurrWeight);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(numHeight);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtAge);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(dtpBirthDate);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(cmbGender);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtUserName);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(40, 190);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(258, 473);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Профиль пользователя";
            // 
            // txtCalories
            // 
            txtCalories.Location = new Point(131, 428);
            txtCalories.Name = "txtCalories";
            txtCalories.ReadOnly = true;
            txtCalories.Size = new Size(118, 27);
            txtCalories.TabIndex = 27;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label13.Location = new Point(142, 405);
            label13.Name = "label13";
            label13.Size = new Size(99, 20);
            label13.TabIndex = 26;
            label13.Text = "Норма ккал:";
            // 
            // txtBmiResult
            // 
            txtBmiResult.Location = new Point(6, 428);
            txtBmiResult.Name = "txtBmiResult";
            txtBmiResult.ReadOnly = true;
            txtBmiResult.Size = new Size(117, 27);
            txtBmiResult.TabIndex = 25;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label12.Location = new Point(46, 405);
            label12.Name = "label12";
            label12.Size = new Size(48, 20);
            label12.TabIndex = 24;
            label12.Text = "ИМТ:";
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.BackColor = Color.LightSeaGreen;
            btnSaveProfile.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSaveProfile.Location = new Point(46, 346);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(158, 33);
            btnSaveProfile.TabIndex = 23;
            btnSaveProfile.Text = "Сохранить";
            btnSaveProfile.UseVisualStyleBackColor = false;
            // 
            // numWorkoutsPerWeek
            // 
            numWorkoutsPerWeek.Location = new Point(174, 301);
            numWorkoutsPerWeek.Maximum = new decimal(new int[] { 7, 0, 0, 0 });
            numWorkoutsPerWeek.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numWorkoutsPerWeek.Name = "numWorkoutsPerWeek";
            numWorkoutsPerWeek.Size = new Size(49, 27);
            numWorkoutsPerWeek.TabIndex = 22;
            numWorkoutsPerWeek.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(8, 303);
            label11.Name = "label11";
            label11.Size = new Size(166, 20);
            label11.TabIndex = 21;
            label11.Text = "Тренировок в неделю:";
            // 
            // cmbGoal
            // 
            cmbGoal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGoal.FormattingEnabled = true;
            cmbGoal.Items.AddRange(new object[] { "Похудение", "Набор мышечной массы", "Поддержание формы" });
            cmbGoal.Location = new Point(61, 224);
            cmbGoal.Name = "cmbGoal";
            cmbGoal.Size = new Size(178, 28);
            cmbGoal.TabIndex = 20;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(8, 227);
            label10.Name = "label10";
            label10.Size = new Size(47, 20);
            label10.TabIndex = 19;
            label10.Text = "Цель:";
            // 
            // numTargetWeight
            // 
            numTargetWeight.Enabled = false;
            numTargetWeight.Location = new Point(129, 263);
            numTargetWeight.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
            numTargetWeight.Minimum = new decimal(new int[] { 40, 0, 0, 0 });
            numTargetWeight.Name = "numTargetWeight";
            numTargetWeight.Size = new Size(75, 27);
            numTargetWeight.TabIndex = 18;
            numTargetWeight.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(8, 263);
            label9.Name = "label9";
            label9.Size = new Size(115, 20);
            label9.TabIndex = 17;
            label9.Text = "Желаемый вес:";
            // 
            // numCurrWeight
            // 
            numCurrWeight.Location = new Point(174, 176);
            numCurrWeight.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
            numCurrWeight.Minimum = new decimal(new int[] { 40, 0, 0, 0 });
            numCurrWeight.Name = "numCurrWeight";
            numCurrWeight.Size = new Size(75, 27);
            numCurrWeight.TabIndex = 16;
            numCurrWeight.Value = new decimal(new int[] { 70, 0, 0, 0 });
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(136, 178);
            label8.Name = "label8";
            label8.Size = new Size(36, 20);
            label8.TabIndex = 15;
            label8.Text = "Вес:";
            // 
            // numHeight
            // 
            numHeight.Location = new Point(53, 176);
            numHeight.Maximum = new decimal(new int[] { 225, 0, 0, 0 });
            numHeight.Minimum = new decimal(new int[] { 130, 0, 0, 0 });
            numHeight.Name = "numHeight";
            numHeight.Size = new Size(75, 27);
            numHeight.TabIndex = 14;
            numHeight.Value = new decimal(new int[] { 130, 0, 0, 0 });
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(8, 178);
            label7.Name = "label7";
            label7.Size = new Size(42, 20);
            label7.TabIndex = 12;
            label7.Text = "Рост:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(80, 140);
            txtAge.Name = "txtAge";
            txtAge.ReadOnly = true;
            txtAge.Size = new Size(51, 27);
            txtAge.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(8, 143);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 10;
            label6.Text = "Возраст:";
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(131, 107);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(101, 27);
            dtpBirthDate.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 107);
            label5.Name = "label5";
            label5.Size = new Size(119, 20);
            label5.TabIndex = 8;
            label5.Text = "Дата рождения:";
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "М", "Ж" });
            cmbGender.Location = new Point(54, 71);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(57, 28);
            cmbGender.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 74);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 6;
            label4.Text = "Пол:";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(54, 38);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(134, 27);
            txtUserName.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 41);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 5;
            label3.Text = "Имя:";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Azure;
            groupBox3.Controls.Add(btnAddSet);
            groupBox3.Controls.Add(txtNotifications);
            groupBox3.Controls.Add(label24);
            groupBox3.Controls.Add(label23);
            groupBox3.Controls.Add(lstCurrentSets);
            groupBox3.Controls.Add(btnRemoveSet);
            groupBox3.Controls.Add(btnSaveWorkout);
            groupBox3.Controls.Add(numLoadValue);
            groupBox3.Controls.Add(lblLoadUnit);
            groupBox3.Controls.Add(numSetsCount);
            groupBox3.Controls.Add(label22);
            groupBox3.Controls.Add(label21);
            groupBox3.Controls.Add(cmbExercise);
            groupBox3.Controls.Add(label20);
            groupBox3.Controls.Add(cmbType);
            groupBox3.Controls.Add(label19);
            groupBox3.Controls.Add(label18);
            groupBox3.Controls.Add(cmbFeeling);
            groupBox3.Controls.Add(label17);
            groupBox3.Controls.Add(numDuration);
            groupBox3.Controls.Add(label16);
            groupBox3.Controls.Add(dtpWorkoutDate);
            groupBox3.Controls.Add(label15);
            groupBox3.Controls.Add(label14);
            groupBox3.Location = new Point(318, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1122, 324);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Запись тренировки";
            // 
            // btnAddSet
            // 
            btnAddSet.BackColor = Color.LightSeaGreen;
            btnAddSet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddSet.Location = new Point(289, 150);
            btnAddSet.Name = "btnAddSet";
            btnAddSet.Size = new Size(373, 30);
            btnAddSet.TabIndex = 45;
            btnAddSet.Text = "Добавить запись";
            btnAddSet.UseVisualStyleBackColor = false;
            // 
            // txtNotifications
            // 
            txtNotifications.Location = new Point(25, 207);
            txtNotifications.Multiline = true;
            txtNotifications.Name = "txtNotifications";
            txtNotifications.ReadOnly = true;
            txtNotifications.Size = new Size(644, 98);
            txtNotifications.TabIndex = 28;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label24.Location = new Point(23, 178);
            label24.Name = "label24";
            label24.Size = new Size(128, 23);
            label24.TabIndex = 44;
            label24.Text = "Уведомления:";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label23.Location = new Point(814, 24);
            label23.Name = "label23";
            label23.Size = new Size(174, 23);
            label23.TabIndex = 43;
            label23.Text = "Запись тренировки";
            // 
            // lstCurrentSets
            // 
            lstCurrentSets.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lstCurrentSets.FormattingEnabled = true;
            lstCurrentSets.ItemHeight = 17;
            lstCurrentSets.Location = new Point(697, 50);
            lstCurrentSets.Name = "lstCurrentSets";
            lstCurrentSets.ScrollAlwaysVisible = true;
            lstCurrentSets.Size = new Size(397, 174);
            lstCurrentSets.TabIndex = 42;
            // 
            // btnRemoveSet
            // 
            btnRemoveSet.BackColor = Color.LightCoral;
            btnRemoveSet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRemoveSet.Location = new Point(852, 244);
            btnRemoveSet.Name = "btnRemoveSet";
            btnRemoveSet.Size = new Size(136, 61);
            btnRemoveSet.TabIndex = 41;
            btnRemoveSet.Text = "Удалить подход";
            btnRemoveSet.UseVisualStyleBackColor = false;
            // 
            // btnSaveWorkout
            // 
            btnSaveWorkout.BackColor = Color.MediumSpringGreen;
            btnSaveWorkout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSaveWorkout.Location = new Point(697, 244);
            btnSaveWorkout.Name = "btnSaveWorkout";
            btnSaveWorkout.Size = new Size(136, 61);
            btnSaveWorkout.TabIndex = 40;
            btnSaveWorkout.Text = "Сохранить тренировку";
            btnSaveWorkout.UseVisualStyleBackColor = false;
            // 
            // numLoadValue
            // 
            numLoadValue.Location = new Point(517, 106);
            numLoadValue.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numLoadValue.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numLoadValue.Name = "numLoadValue";
            numLoadValue.Size = new Size(145, 27);
            numLoadValue.TabIndex = 39;
            numLoadValue.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblLoadUnit
            // 
            lblLoadUnit.AutoSize = true;
            lblLoadUnit.Location = new Point(535, 83);
            lblLoadUnit.Name = "lblLoadUnit";
            lblLoadUnit.Size = new Size(63, 20);
            lblLoadUnit.TabIndex = 38;
            lblLoadUnit.Text = "Вес (кг):";
            // 
            // numSetsCount
            // 
            numSetsCount.Location = new Point(615, 55);
            numSetsCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSetsCount.Name = "numSetsCount";
            numSetsCount.Size = new Size(47, 27);
            numSetsCount.TabIndex = 37;
            numSetsCount.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(517, 55);
            label22.Name = "label22";
            label22.Size = new Size(99, 20);
            label22.TabIndex = 36;
            label22.Text = "Повторений:";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label21.Location = new Point(544, 24);
            label21.Name = "label21";
            label21.Size = new Size(86, 23);
            label21.TabIndex = 35;
            label21.Text = "Нагрузка";
            // 
            // cmbExercise
            // 
            cmbExercise.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExercise.FormattingEnabled = true;
            cmbExercise.Location = new Point(289, 104);
            cmbExercise.Name = "cmbExercise";
            cmbExercise.Size = new Size(192, 28);
            cmbExercise.TabIndex = 34;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(334, 81);
            label20.Name = "label20";
            label20.Size = new Size(101, 20);
            label20.TabIndex = 33;
            label20.Text = "Упражнение:";
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "Все", "Силовое", "Кардио" });
            cmbType.Location = new Point(331, 50);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(148, 28);
            cmbType.TabIndex = 28;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(289, 53);
            label19.Name = "label19";
            label19.Size = new Size(38, 20);
            label19.TabIndex = 32;
            label19.Text = "Тип:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label18.Location = new Point(298, 23);
            label18.Name = "label18";
            label18.Size = new Size(174, 23);
            label18.TabIndex = 31;
            label18.Text = "Выбор упражнения";
            // 
            // cmbFeeling
            // 
            cmbFeeling.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFeeling.FormattingEnabled = true;
            cmbFeeling.Items.AddRange(new object[] { "Плохое", "Нормальное", "Отличное" });
            cmbFeeling.Location = new Point(160, 126);
            cmbFeeling.Name = "cmbFeeling";
            cmbFeeling.Size = new Size(95, 28);
            cmbFeeling.TabIndex = 28;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(23, 129);
            label17.Name = "label17";
            label17.Size = new Size(136, 20);
            label17.TabIndex = 30;
            label17.Text = "Общее состояние:";
            // 
            // numDuration
            // 
            numDuration.Location = new Point(180, 88);
            numDuration.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numDuration.Name = "numDuration";
            numDuration.Size = new Size(75, 27);
            numDuration.TabIndex = 28;
            numDuration.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(23, 88);
            label16.Name = "label16";
            label16.Size = new Size(151, 20);
            label16.TabIndex = 29;
            label16.Text = "Длительность (мин):";
            // 
            // dtpWorkoutDate
            // 
            dtpWorkoutDate.Location = new Point(73, 50);
            dtpWorkoutDate.Name = "dtpWorkoutDate";
            dtpWorkoutDate.Size = new Size(182, 27);
            dtpWorkoutDate.TabIndex = 28;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(23, 52);
            label15.Name = "label15";
            label15.Size = new Size(44, 20);
            label15.TabIndex = 28;
            label15.Text = "Дата:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label14.Location = new Point(58, 23);
            label14.Name = "label14";
            label14.Size = new Size(166, 23);
            label14.TabIndex = 0;
            label14.Text = "Новая тренировка";
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.Azure;
            groupBox4.Controls.Add(rtbProgressReport);
            groupBox4.Controls.Add(btnResetDb);
            groupBox4.Controls.Add(label28);
            groupBox4.Controls.Add(btnClearForm);
            groupBox4.Controls.Add(label27);
            groupBox4.Controls.Add(btnCalculateProgress);
            groupBox4.Controls.Add(btnOpenHistoryTxt);
            groupBox4.Controls.Add(label26);
            groupBox4.Controls.Add(cmbProgressStrategy);
            groupBox4.Controls.Add(label25);
            groupBox4.Location = new Point(318, 349);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1122, 314);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Прогресс и история";
            // 
            // rtbProgressReport
            // 
            rtbProgressReport.Location = new Point(24, 104);
            rtbProgressReport.Name = "rtbProgressReport";
            rtbProgressReport.ReadOnly = true;
            rtbProgressReport.Size = new Size(916, 192);
            rtbProgressReport.TabIndex = 53;
            rtbProgressReport.Text = "";
            // 
            // btnResetDb
            // 
            btnResetDb.BackColor = Color.LightCoral;
            btnResetDb.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnResetDb.Location = new Point(963, 255);
            btnResetDb.Name = "btnResetDb";
            btnResetDb.Size = new Size(136, 40);
            btnResetDb.TabIndex = 52;
            btnResetDb.Text = "Очистить";
            btnResetDb.UseVisualStyleBackColor = false;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(968, 234);
            label28.Name = "label28";
            label28.Size = new Size(125, 20);
            label28.TabIndex = 51;
            label28.Text = "Удалить данные:";
            // 
            // btnClearForm
            // 
            btnClearForm.BackColor = Color.LightCoral;
            btnClearForm.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnClearForm.Location = new Point(961, 166);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(136, 40);
            btnClearForm.TabIndex = 50;
            btnClearForm.Text = "Очистить";
            btnClearForm.UseVisualStyleBackColor = false;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(968, 143);
            label27.Name = "label27";
            label27.Size = new Size(126, 20);
            label27.TabIndex = 49;
            label27.Text = "Очистить форму:";
            // 
            // btnCalculateProgress
            // 
            btnCalculateProgress.BackColor = Color.LightSeaGreen;
            btnCalculateProgress.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCalculateProgress.Location = new Point(345, 32);
            btnCalculateProgress.Name = "btnCalculateProgress";
            btnCalculateProgress.Size = new Size(169, 56);
            btnCalculateProgress.TabIndex = 48;
            btnCalculateProgress.Text = "Показать прогресс";
            btnCalculateProgress.UseVisualStyleBackColor = false;
            // 
            // btnOpenHistoryTxt
            // 
            btnOpenHistoryTxt.BackColor = Color.LightSeaGreen;
            btnOpenHistoryTxt.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnOpenHistoryTxt.Location = new Point(961, 79);
            btnOpenHistoryTxt.Name = "btnOpenHistoryTxt";
            btnOpenHistoryTxt.Size = new Size(136, 40);
            btnOpenHistoryTxt.TabIndex = 46;
            btnOpenHistoryTxt.Text = "Посмотреть";
            btnOpenHistoryTxt.UseVisualStyleBackColor = false;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(963, 56);
            label26.Name = "label26";
            label26.Size = new Size(131, 20);
            label26.TabIndex = 47;
            label26.Text = "История занятий:";
            // 
            // cmbProgressStrategy
            // 
            cmbProgressStrategy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProgressStrategy.FormattingEnabled = true;
            cmbProgressStrategy.Location = new Point(23, 56);
            cmbProgressStrategy.Name = "cmbProgressStrategy";
            cmbProgressStrategy.Size = new Size(304, 28);
            cmbProgressStrategy.TabIndex = 46;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label25.Location = new Point(23, 32);
            label25.Name = "label25";
            label25.Size = new Size(230, 23);
            label25.TabIndex = 46;
            label25.Text = "Режим анализа прогресса:";
            // 
            // FitnessTracker
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1467, 675);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FitnessTracker";
            Text = "Fitness Tracker";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numWorkoutsPerWeek).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTargetWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCurrWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHeight).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numLoadValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSetsCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private TextBox txtLogin;
        private Label label1;
        private TextBox txtPassword;
        private Button btnLogin;
        private GroupBox groupBox2;
        private TextBox txtUserName;
        private Label label3;
        private ComboBox cmbGender;
        private Label label4;
        private Label label5;
        private DateTimePicker dtpBirthDate;
        private TextBox txtAge;
        private Label label6;
        private NumericUpDown numHeight;
        private Label label7;
        private NumericUpDown numCurrWeight;
        private Label label8;
        private NumericUpDown numTargetWeight;
        private Label label9;
        private ComboBox cmbGoal;
        private Label label10;
        private NumericUpDown numWorkoutsPerWeek;
        private Label label11;
        private TextBox txtBmiResult;
        private Label label12;
        private Button btnSaveProfile;
        private TextBox txtCalories;
        private Label label13;
        private GroupBox groupBox3;
        private NumericUpDown numDuration;
        private Label label16;
        private DateTimePicker dtpWorkoutDate;
        private Label label15;
        private Label label14;
        private ComboBox cmbFeeling;
        private Label label17;
        private Label label18;
        private ComboBox cmbType;
        private Label label19;
        private ComboBox cmbExercise;
        private Label label20;
        private NumericUpDown numSetsCount;
        private Label label22;
        private Label label21;
        private Label lblLoadUnit;
        private NumericUpDown numLoadValue;
        private Button btnRemoveSet;
        private Button btnSaveWorkout;
        private ListBox lstCurrentSets;
        private TextBox txtNotifications;
        private Label label24;
        private Label label23;
        private Button btnAddSet;
        private GroupBox groupBox4;
        private Label label25;
        private Button btnOpenHistoryTxt;
        private Label label26;
        private ComboBox cmbProgressStrategy;
        private Button btnCalculateProgress;
        private Button btnResetDb;
        private Label label28;
        private Button btnClearForm;
        private Label label27;
        private RichTextBox rtbProgressReport;
    }
}
