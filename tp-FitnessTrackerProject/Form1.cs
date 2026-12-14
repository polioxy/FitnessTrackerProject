using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace tp_FitnessTrackerProject
{
    public partial class FitnessTracker : Form
    {
        public bool ShowPopups { get; set; } = true;
        private readonly IFitnessRepository _db;
        private readonly WorkoutBuilder _workoutBuilder = new WorkoutBuilder();
        private readonly IStatisticsService _statisticsProxy = new StatisticsProxy();
        private readonly IHistoryExporter _historyExporter = new TxtHistoryAdapter(AppConfig.GetInstance().ExportFilePath);

        private UserProfile? _currentUser;
        private List<Exercise> _allExercises = new List<Exercise>();
        private WorkoutNotificationHandler _notificationChain = null!;

        public FitnessTracker(IFitnessRepository repository)
        {
            _db = repository;
            InitializeComponent();
            InitializeUiDefaults();
            BindEvents();
            BuildNotificationChain();
        }
        //Заполнение дефолтными значениями и значениями
        private void InitializeUiDefaults()
        {
            groupBox2.Enabled = false;
            groupBox3.Enabled = false;
            groupBox4.Enabled = false;

            if (cmbType.Items.Count == 0)
                cmbType.Items.AddRange(new object[] { "Все", "Силовое", "Кардио" });
            cmbType.SelectedIndex = 0;

            if (cmbProgressStrategy.Items.Count == 0)
            {
                cmbProgressStrategy.Items.AddRange(new object[]
                {
                    "Прогресс в упражнениях",
                    "Динамика веса и достижение цели",
                    "Регулярность тренировок и самочувствие"
                });
            }
            cmbProgressStrategy.SelectedIndex = 0;

            ToggleTargetWeight();
            UpdateAge();
        }

        //Привязка всех событий
        private void BindEvents()
        {
            btnLogin.Click += BtnLogin_Click;
            dtpBirthDate.ValueChanged += (s, e) => UpdateAge();
            cmbGoal.SelectedIndexChanged += (s, e) => ToggleTargetWeight();
            btnSaveProfile.Click += BtnSaveProfile_Click;

            cmbType.SelectedIndexChanged += (s, e) => FilterExercises();
            cmbExercise.SelectedIndexChanged += (s, e) => UpdateLoadLabel();
            btnAddSet.Click += BtnAddSet_Click;
            btnRemoveSet.Click += BtnRemoveSet_Click;
            btnSaveWorkout.Click += BtnSaveWorkout_Click;

            btnCalculateProgress.Click += BtnCalculateProgress_Click;
            btnOpenHistoryTxt.Click += BtnOpenHistoryTxt_Click;
            btnClearForm.Click += BtnClearForm_Click;
            btnResetDb.Click += BtnResetDb_Click;
        }

        //Сборка цепочки обработчиков для паттерна цепочки обязанностей
        private void BuildNotificationChain()
        {
            var overtraining = new OvertrainingHandler();
            var record = new PersonalRecordHandler();
            var goalAdvice = new GoalAdviceHandler();
            var praise = new DefaultPraiseHandler();

            overtraining.SetNext(record).SetNext(goalAdvice).SetNext(praise);
            _notificationChain = overtraining;
        }

        //Кнопка Войти
        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var (user, isNew, error) = _db.LoginOrRegister(login, password);
                if (user == null)
                {
                    MessageBox.Show(error, "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _currentUser = user;
                _allExercises = _db.GetAllExercises();
                FilterExercises();

                groupBox2.Enabled = true;
                groupBox3.Enabled = true;
                groupBox4.Enabled = true;

                txtLogin.Enabled = false;
                txtPassword.Enabled = false;
                btnLogin.Enabled = false;

                if (isNew)
                {
                    if (ShowPopups)
                        MessageBox.Show($"Создан новый аккаунт '{login}'! Заполните все поля профиля.", "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    LoadProfile(user);
                    if (ShowPopups)
                        MessageBox.Show($"С возвращением, {login}!", "Вход выполнен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message, "Ошибка SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Заполнение профиля пользователя
        private void LoadProfile(UserProfile user)
        {
            txtUserName.Text = user.FullName ?? string.Empty;

            if (!string.IsNullOrEmpty(user.Gender) && cmbGender.Items.Contains(user.Gender))
                cmbGender.SelectedItem = user.Gender;

            if (user.BirthDate.HasValue && user.BirthDate.Value >= dtpBirthDate.MinDate && user.BirthDate.Value <= dtpBirthDate.MaxDate)
                dtpBirthDate.Value = user.BirthDate.Value;

            if (user.HeightCm.HasValue && user.HeightCm.Value >= numHeight.Minimum && user.HeightCm.Value <= numHeight.Maximum)
                numHeight.Value = user.HeightCm.Value;

            if (user.CurrentWeight.HasValue && user.CurrentWeight.Value >= numCurrWeight.Minimum && user.CurrentWeight.Value <= numCurrWeight.Maximum)
                numCurrWeight.Value = user.CurrentWeight.Value;

            if (!string.IsNullOrEmpty(user.Goal) && cmbGoal.Items.Contains(user.Goal))
                cmbGoal.SelectedItem = user.Goal;

            if (user.TargetWeight.HasValue && user.TargetWeight.Value >= numTargetWeight.Minimum && user.TargetWeight.Value <= numTargetWeight.Maximum)
                numTargetWeight.Value = user.TargetWeight.Value;

            if (user.WorkoutsPerWeek.HasValue && user.WorkoutsPerWeek.Value >= numWorkoutsPerWeek.Minimum && user.WorkoutsPerWeek.Value <= numWorkoutsPerWeek.Maximum)
                numWorkoutsPerWeek.Value = user.WorkoutsPerWeek.Value;

            UpdateAge();
            if (user.HeightCm.HasValue && user.CurrentWeight.HasValue)
            {
                txtBmiResult.Text = $"{user.CalculateBmi()} ({user.GetBmiCategory()})";
                txtCalories.Text = $"{user.CalculateCalories()} ккал";
            }
        }

        //Расчет возраста по дате рождения
        private void UpdateAge()
        {
            DateTime today = DateTime.Today;
            int age = today.Year - dtpBirthDate.Value.Year;
            if (dtpBirthDate.Value.Date > today.AddYears(-age))
                age--;
            txtAge.Text = Math.Max(0, age).ToString();
        }

        //Доступ к изменению поля желаемый вес
        private void ToggleTargetWeight()
        {
            string? goal = cmbGoal.SelectedItem?.ToString();
            numTargetWeight.Enabled = (goal == "Похудение" || goal == "Набор мышечной массы");
        }

        //Кнопка Сохранить
        private void BtnSaveProfile_Click(object? sender, EventArgs e)
        {
            if (_currentUser == null) return;

            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("Введите ваше имя!", "Не заполнены данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbGender.SelectedItem == null)
            {
                MessageBox.Show("Выберите пол!", "Не заполнены данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpBirthDate.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("Укажите корректную дату рождения!", "Не заполнены данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbGoal.SelectedItem == null)
            {
                MessageBox.Show("Выберите цель тренировок!", "Не заполнены данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedGoal = cmbGoal.SelectedItem.ToString()!;
            if (numTargetWeight.Enabled)
            {
                if (selectedGoal == "Похудение" && numTargetWeight.Value >= numCurrWeight.Value)
                {
                    MessageBox.Show("При цели «Похудение» желаемый вес должен быть меньше текущего!", "Ошибка в данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (selectedGoal == "Набор мышечной массы" && numTargetWeight.Value <= numCurrWeight.Value)
                {
                    MessageBox.Show("При цели «Набор мышечной массы» желаемый вес должен быть больше текущего!", "Ошибка в данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            _currentUser.FullName = txtUserName.Text.Trim();
            _currentUser.Gender = cmbGender.SelectedItem.ToString()!;
            _currentUser.BirthDate = dtpBirthDate.Value.Date;
            _currentUser.HeightCm = (int)numHeight.Value;
            _currentUser.CurrentWeight = (int)numCurrWeight.Value;
            _currentUser.Goal = selectedGoal;
            _currentUser.TargetWeight = numTargetWeight.Enabled ? (int)numTargetWeight.Value : null;
            _currentUser.WorkoutsPerWeek = (int)numWorkoutsPerWeek.Value;

            try
            {
                _db.SaveUserProfile(_currentUser);
                _statisticsProxy.InvalidateCache();

                txtBmiResult.Text = $"{_currentUser.CalculateBmi()} ({_currentUser.GetBmiCategory()})";
                txtCalories.Text = $"{_currentUser.CalculateCalories()} ккал";

                MessageBox.Show("Профиль сохранен, показатели рассчитаны!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении профиля:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Фильрация упражнений
        private void FilterExercises()
        {
            string selectedType = cmbType.SelectedItem?.ToString() ?? "Все";
            var filtered = selectedType == "Все"
                ? _allExercises
                : _allExercises.Where(ex => ex.CategoryName == selectedType).ToList();

            cmbExercise.DataSource = null;
            cmbExercise.DataSource = filtered;
        }

        //Обновление лейбла в зависимости от единиц измерения нагрузки
        private void UpdateLoadLabel()
        {
            if (cmbExercise.SelectedItem is Exercise selectedEx)
            {
                lblLoadUnit.Text = selectedEx.LoadType.UnitLabel;

                bool isStrength = selectedEx is StrengthExercise;
                numSetsCount.Enabled = isStrength;
                if (!isStrength) numSetsCount.Value = 1;
            }
        }

        //Кнопка Добавить запись
        private void BtnAddSet_Click(object? sender, EventArgs e)
        {
            if (cmbExercise.SelectedItem is not Exercise selectedEx)
            {
                MessageBox.Show("Выберите упражнение из списка!", "Не выбрано упражнение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            WorkoutSet workoutSet = new WorkoutSet(selectedEx, (int)numSetsCount.Value, (double)numLoadValue.Value);
            _workoutBuilder.AddSet(workoutSet);
            RefreshSetsList();
        }

        //Кнопка Удалить подход
        private void BtnRemoveSet_Click(object? sender, EventArgs e)
        {
            if (lstCurrentSets.SelectedIndex >= 0)
            {
                _workoutBuilder.RemoveSetAt(lstCurrentSets.SelectedIndex);
                RefreshSetsList();
            }
        }

        //
        private void RefreshSetsList()
        {
            lstCurrentSets.Items.Clear();
            int index = 1;
            foreach (var set in _workoutBuilder.CurrentSets)
            {
                lstCurrentSets.Items.Add($"{index++}. {set}");
            }
        }

        //Кнопка Сохранить тренировку
        private void BtnSaveWorkout_Click(object? sender, EventArgs e)
        {
            if (_currentUser == null) return;

            if (cmbFeeling.SelectedItem == null)
            {
                MessageBox.Show("Выберите ваше состояние на тренировке!", "Не заполнены данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var pastWorkouts = _db.GetUserWorkouts(_currentUser.Id, _allExercises);

                _workoutBuilder.SetUser(_currentUser.Id);
                _workoutBuilder.SetDate(dtpWorkoutDate.Value.Date);
                _workoutBuilder.SetDuration((int)numDuration.Value);
                _workoutBuilder.SetFeeling(cmbFeeling.SelectedItem.ToString()!);
                Workout newWorkout = _workoutBuilder.Build();

                _db.SaveWorkout(newWorkout);
                _workoutBuilder.Reset();
                _statisticsProxy.InvalidateCache();
                RefreshSetsList();

                dtpWorkoutDate.Value = DateTime.Today;
                numDuration.Value = numDuration.Minimum;
                cmbFeeling.SelectedIndex = -1;
                cmbType.SelectedIndex = 0;
                numSetsCount.Value = numSetsCount.Minimum;
                numLoadValue.Value = numLoadValue.Minimum;

                string advice = _notificationChain.Handle(newWorkout, _currentUser, pastWorkouts);
                txtNotifications.Text = advice;

                MessageBox.Show("Тренировка успешно сохранена в базу данных!", "Сохранено", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Не удалось сохранить тренировку", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Кнопна Показать прогресс
        private void BtnCalculateProgress_Click(object? sender, EventArgs e)
        {
            if (_currentUser == null) return;

            if (cmbProgressStrategy.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите режим анализа прогресса!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var workouts = _db.GetUserWorkouts(_currentUser.Id, _allExercises);
                var weightHistory = _db.GetWeightHistory(_currentUser.Id);
                int strategyIdx = cmbProgressStrategy.SelectedIndex;

                string report = _statisticsProxy.GetReport(strategyIdx, _currentUser, workouts, weightHistory);
                rtbProgressReport.Text = report;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при расчете прогресса:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Кнопка Посмотреть историю тренировок
        private void BtnOpenHistoryTxt_Click(object? sender, EventArgs e)
        {
            if (_currentUser == null) return;

            try
            {
                var workouts = _db.GetUserWorkouts(_currentUser.Id, _allExercises);
                _historyExporter.Export(workouts, _currentUser);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка экспорта истории:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Кнопка очистки формы
        private void BtnClearForm_Click(object? sender, EventArgs e)
        {
            txtUserName.Clear();
            cmbGender.SelectedIndex = -1;
            dtpBirthDate.Value = DateTime.Today;
            numHeight.Value = numHeight.Minimum;
            numCurrWeight.Value = numCurrWeight.Minimum;
            cmbGoal.SelectedIndex = -1;
            numTargetWeight.Value = numTargetWeight.Minimum;
            numWorkoutsPerWeek.Value = numWorkoutsPerWeek.Minimum;
            txtBmiResult.Clear();
            txtCalories.Clear();

            cmbFeeling.SelectedIndex = -1;
            _workoutBuilder.ClearSets();
            RefreshSetsList();
            txtNotifications.Clear();
            rtbProgressReport.Clear();
        }

        //Кнопки очистки БД
        private void BtnResetDb_Click(object? sender, EventArgs e)
        {
            if (_currentUser == null) return;

            var confirm = MessageBox.Show(
                "Вы уверены, что хотите удалить всю историю тренировок, замеров веса и анкету из базы данных?",
                "Подтверждение очистки БД",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _db.ResetUserData(_currentUser.Id);
                    _statisticsProxy.InvalidateCache();
                    BtnClearForm_Click(sender, e);
                    MessageBox.Show("Все данные аккаунта в БД успешно очищены!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при очистке БД:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    //Паттерн Singleton
    //Единая конфигурация приложения
    public class AppConfig
    {
        private static AppConfig? _instance;

        private AppConfig() { }

        public static AppConfig GetInstance()
        {
            if (_instance == null)
            {
                _instance = new AppConfig();
            }
            return _instance;
        }

        public string ConnectionString { get; } =
            @"Server=.;Database=FitnessTrackerDb;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

        public string ExportFilePath { get; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WorkoutHistory.txt");

        private readonly Dictionary<int, double> _activityCoefficients = new Dictionary<int, double>
        {
            { 1, 1.375 },
            { 2, 1.375 },
            { 3, 1.55 },
            { 4, 1.55 },
            { 5, 1.725 },
            { 6, 1.725 },
            { 7, 1.9 }
        };

        public double GetActivityCoefficient(int workoutsPerWeek)
        {
            if (_activityCoefficients.TryGetValue(workoutsPerWeek, out double coefficient))
            {
                return coefficient;
            }
            return 1.2;
        }
    }

    //Профиль пользователя
    public class UserProfile
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? HeightCm { get; set; }
        public int? CurrentWeight { get; set; }
        public int? TargetWeight { get; set; }
        public string? Goal { get; set; }
        public int? WorkoutsPerWeek { get; set; }

        //Получить возраст для дальнейших рассчетов
        public int GetAge()
        {
            if (!BirthDate.HasValue) return 0;

            DateTime today = DateTime.Today;
            int age = today.Year - BirthDate.Value.Year;
            if (BirthDate.Value.Date > today.AddYears(-age))
            {
                age--;
            }
            return Math.Max(0, age);
        }

        //Расчет индекса массы тела
        public double CalculateBmi()
        {
            if (!HeightCm.HasValue || !CurrentWeight.HasValue || HeightCm <= 0) return 0;

            double heightM = HeightCm.Value / 100.0;
            return Math.Round(CurrentWeight.Value / (heightM * heightM), 1);
        }

        //Определение категории имт
        public string GetBmiCategory()
        {
            double bmi = CalculateBmi();
            if (bmi < 18.5)
                return "Дефицит массы";
            if (bmi >= 18.5 && bmi < 25.0)
                return "Норма";
            if (bmi >= 25.0 && bmi < 30.0)
                return "Избыточный вес";
            return "Ожирение";
        }

        //РАсчет нормы калорий
        public int CalculateCalories()
        {
            if (!HeightCm.HasValue || !CurrentWeight.HasValue) return 0;

            double bmr = (10 * CurrentWeight.Value) + (6.25 * HeightCm.Value) - (5 * GetAge());
            bmr += (Gender == "М") ? 5 : -161;

            int wpw = WorkoutsPerWeek ?? 1;
            double activityCoefficient = AppConfig.GetInstance().GetActivityCoefficient(wpw);
            double tdee = bmr * activityCoefficient;

            double goalCoefficient = 1.0;
            if (Goal == "Похудение")
                goalCoefficient = 0.85;
            else if (Goal == "Поддержание формы")
                goalCoefficient = 1.0;
            else if (Goal == "Набор мышечной массы")
                goalCoefficient = 1.15;

            return (int)Math.Round(tdee * goalCoefficient);
        }
    }

    //Изменения веса 
    public class WeightRecord
    {
        public DateTime Date { get; set; }
        public int Weight { get; set; }
    }

    //Паттерн Мост
    //Независимая иерархия способов измерения нагрузки
    public interface ILoadType
    {
        string CodeName { get; }
        string UnitLabel { get; }
        string ShortUnit { get; } 
        double CalculateVolume(int sets, double value);
    }

    public class WeightLoad : ILoadType
    {
        public string CodeName => "Вес";
        public string UnitLabel => "Вес (кг):";
        public string ShortUnit => "кг";
        public double CalculateVolume(int sets, double value) => sets * value;
    }

    public class RepsLoad : ILoadType
    {
        public string CodeName => "Повторения";
        public string UnitLabel => "Повторения (раз):";
        public string ShortUnit => "повт.";
        public double CalculateVolume(int sets, double value) => sets * value;
    }

    public class TimeLoad : ILoadType
    {
        public string CodeName => "Время";
        public string UnitLabel => "Время (мин):";
        public string ShortUnit => "мин";
        public double CalculateVolume(int sets, double value) => sets * value;
    }

    public class DistanceLoad : ILoadType
    {
        public string CodeName => "Дистанция";
        public string UnitLabel => "Дистанция (км):";
        public string ShortUnit => "км";
        public double CalculateVolume(int sets, double value) => value;
    }

    public abstract class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ILoadType LoadType { get; protected set; } //Мост к нагрузке
        public abstract string CategoryName { get; }

        protected Exercise(int id, string name, ILoadType loadType)
        {
            Id = id;
            Name = name;
            LoadType = loadType;
        }

        public override string ToString() => Name;
    }

    public class StrengthExercise : Exercise
    {
        public override string CategoryName => "Силовое";
        public StrengthExercise(int id, string name, ILoadType loadType) : base(id, name, loadType) { }
    }

    public class CardioExercise : Exercise
    {
        public override string CategoryName => "Кардио";
        public CardioExercise(int id, string name, ILoadType loadType) : base(id, name, loadType) { }
    }


    //Паттерн Фабрика
    //Создание объектов упражнений
    public abstract class ExerciseCreator
    {
        public abstract Exercise CreateExercise(int id, string name, ILoadType loadType);

        //Вспомогательный метод для сборки объекта при чтении строки из БД
        public static Exercise CreateFromDb(int id, string name, string typeStr, string loadStr)
        {
            ILoadType load = loadStr switch
            {
                "Вес" => new WeightLoad(),
                "Повторения" => new RepsLoad(),
                "Время" => new TimeLoad(),
                "Дистанция" => new DistanceLoad(),
                _ => new WeightLoad()
            };

            ExerciseCreator creator = typeStr == "Кардио"
                ? new CardioExerciseCreator()
                : new StrengthExerciseCreator();

            return creator.CreateExercise(id, name, load);
        }
    }

    public class StrengthExerciseCreator : ExerciseCreator
    {
        public override Exercise CreateExercise(int id, string name, ILoadType loadType)
            => new StrengthExercise(id, name, loadType);
    }

    public class CardioExerciseCreator : ExerciseCreator
    {
        public override Exercise CreateExercise(int id, string name, ILoadType loadType)
            => new CardioExercise(id, name, loadType);
    }

    //Тренировки и подходы
    public class WorkoutSet
    {
        public Exercise Exercise { get; set; }
        public int SetsCount { get; set; }
        public double LoadValue { get; set; }
        public DateTime WorkoutDate { get; set; }

        public WorkoutSet(Exercise exercise, int setsCount, double loadValue)
        {
            Exercise = exercise;
            SetsCount = setsCount;
            LoadValue = loadValue;
        }

        public override string ToString()
        {
            if (Exercise is CardioExercise)
                return $"{Exercise.Name} - {LoadValue} {Exercise.LoadType.ShortUnit}";
            return $"{Exercise.Name} - {SetsCount} повт. * {LoadValue} {Exercise.LoadType.ShortUnit}";
        }
    }

    public class Workout
    {
        public int Id { get; internal set; }
        public int UserId { get; internal set; }
        public DateTime Date { get; internal set; }
        public int DurationMinutes { get; internal set; }
        public string FeelingRating { get; internal set; } = string.Empty;
        public List<WorkoutSet> Sets { get; internal set; } = new List<WorkoutSet>();

        internal Workout() { }
    }


    //Паттерн Строитель
    //Сборка объекта тренировки
    public class WorkoutBuilder
    {
        private readonly Workout _workout = new Workout();

        public void SetUser(int userId)
        {
            _workout.UserId = userId;
        }

        public void SetDate(DateTime date)
        {
            _workout.Date = date;
        }

        public void SetDuration(int minutes)
        {
            _workout.DurationMinutes = minutes;
        }

        public void SetFeeling(string feeling)
        {
            _workout.FeelingRating = feeling;
        }

        public void AddSet(WorkoutSet set)
        {
            set.WorkoutDate = _workout.Date;
            _workout.Sets.Add(set);
        }

        public void RemoveSetAt(int index)
        {
            if (index >= 0 && index < _workout.Sets.Count)
            {
                _workout.Sets.RemoveAt(index);
            }
        }

        public void ClearSets()
        {
            _workout.Sets.Clear();
        }

        public IReadOnlyList<WorkoutSet> CurrentSets
        {
            get { return _workout.Sets.AsReadOnly(); }
        }

        public Workout Build()
        {
            if (_workout.UserId <= 0)
                throw new InvalidOperationException("Пользователь не авторизован.");
            if (_workout.Date.Date > DateTime.Today)
                throw new InvalidOperationException("Нельзя сохранить тренировку на будущую дату.");
            if (_workout.DurationMinutes <= 0)
                throw new InvalidOperationException("Длительность тренировки должна быть больше 0.");
            if (string.IsNullOrWhiteSpace(_workout.FeelingRating))
                throw new InvalidOperationException("Выберите оценку состояния на тренировке!");
            if (_workout.Sets.Count == 0)
                throw new InvalidOperationException("Добавьте хотя бы одно упражнение в тренировку!");

            foreach (var set in _workout.Sets)
            {
                set.WorkoutDate = _workout.Date;
            }

            Workout result = new Workout
            {
                UserId = _workout.UserId,
                Date = _workout.Date,
                DurationMinutes = _workout.DurationMinutes,
                FeelingRating = _workout.FeelingRating,
                Sets = new List<WorkoutSet>(_workout.Sets)
            };

            return result;
        }
        public void Reset()
        {
            _workout.Sets.Clear();
            _workout.FeelingRating = string.Empty;
        }
    }


    //Паттерн Адаптер
    //Адаптирует список объектов тренировок в текстовые строки для сохранения в текстовый фйл
    public interface IHistoryExporter
    {
        void Export(List<Workout> workouts, UserProfile user);
    }

    public class TxtHistoryAdapter : IHistoryExporter
    {
        private readonly string _filePath;

        public TxtHistoryAdapter(string filePath)
        {
            _filePath = filePath;
        }

        public void Export(List<Workout> workouts, UserProfile user)
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false, Encoding.UTF8))
            {
                string displayName = string.IsNullOrWhiteSpace(user.FullName) ? user.Login : $"{user.FullName} ({user.Login})";
                writer.WriteLine($"История тренировок пользователя: {displayName}");
                writer.WriteLine($"Дата выгрузки: {DateTime.Now:dd.MM.yyyy HH:mm}");
                writer.WriteLine();

                if (workouts.Count == 0)
                {
                    writer.WriteLine("История тренировок пока пуста.");
                }
                else
                {
                    foreach (var w in workouts.OrderBy(x => x.Date).ThenBy(x => x.Id))
                    {
                        writer.WriteLine($"Дата: {w.Date:dd.MM.yyyy} | Длительность: {w.DurationMinutes} мин | Состояние: {w.FeelingRating}");
                        foreach (var set in w.Sets)
                        {
                            writer.WriteLine($"  • {set}");
                        }
                        writer.WriteLine("------------------------------------------------------");
                    }
                }
            }

            Process.Start(new ProcessStartInfo { FileName = _filePath, UseShellExecute = true });
        }
    }

    //Паттерн Итератор
    //Для последовательного обхода подходов заданного упражнения из общего списка тренировок
    public class ExerciseHistoryCollection : IEnumerable<WorkoutSet>
    {
        private readonly List<Workout> _workouts;
        private readonly string _exerciseName;

        public ExerciseHistoryCollection(List<Workout> workouts, string exerciseName)
        {
            _workouts = workouts;
            _exerciseName = exerciseName;
        }

        public IEnumerator<WorkoutSet> GetEnumerator() => new ExerciseSetsIterator(_workouts, _exerciseName);
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public class ExerciseSetsIterator : IEnumerator<WorkoutSet>
    {
        private readonly List<Workout> _workouts;
        private readonly string _targetExerciseName;
        private int _workoutIndex = 0;
        private int _setIndex = -1;
        private WorkoutSet? _currentSet;

        public ExerciseSetsIterator(List<Workout> workouts, string targetExerciseName)
        {
            _workouts = workouts.OrderBy(w => w.Date).ToList();
            _targetExerciseName = targetExerciseName;
        }

        public WorkoutSet Current => _currentSet ?? throw new InvalidOperationException("Итератор находится вне границ коллекции.");
        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            while (_workoutIndex < _workouts.Count)
            {
                var currentSets = _workouts[_workoutIndex].Sets;
                _setIndex++;

                if (_setIndex < currentSets.Count)
                {
                    if (currentSets[_setIndex].Exercise.Name == _targetExerciseName)
                    {
                        _currentSet = currentSets[_setIndex];
                        return true;
                    }
                }
                else
                {
                    _workoutIndex++;
                    _setIndex = -1;
                }
            }

            _currentSet = null;
            return false;
        }

        public void Reset()
        {
            _workoutIndex = 0;
            _setIndex = -1;
            _currentSet = null;
        }

        public void Dispose() { }
    }


    //Паттерн Стратегия
    //Семейство алгоритмов анализа прогресса
    public interface IProgressStrategy
    {
        string Analyze(UserProfile user, List<Workout> workouts, List<WeightRecord> weightHistory);
    }

    //Стратегия 1: Прогресс в упражнениях
    public class ExerciseProgressStrategy : IProgressStrategy
    {
        public string Analyze(UserProfile user, List<Workout> workouts, List<WeightRecord> weightHistory)
        {
            if (workouts.Count == 0)
                return "Пока нет сохраненных тренировок для анализа упражнений.";

            var sb = new StringBuilder();
            sb.AppendLine("Анализ прогресса по упражнениям");
            sb.AppendLine("------------------------------------------------------");

            var uniqueExercises = workouts
                .SelectMany(w => w.Sets)
                .Select(s => s.Exercise)
                .GroupBy(e => e.Name)
                .Select(g => g.First())
                .ToList();

            foreach (var ex in uniqueExercises)
            {
                var setsCollection = new ExerciseHistoryCollection(workouts, ex.Name);
                var setsList = new List<WorkoutSet>();
                double totalVolume = 0;

                foreach (var set in setsCollection)
                {
                    setsList.Add(set);
                    totalVolume += set.Exercise.LoadType.CalculateVolume(set.SetsCount, set.LoadValue);
                }

                if (setsList.Count == 0) continue;

                double firstVal = setsList.First().LoadValue;
                double lastVal = setsList.Last().LoadValue;
                double diff = lastVal - firstVal;

                string trend = diff > 0 ? $"[+] Прогресс (+{diff:0.#} {ex.LoadType.ShortUnit})"
                             : diff < 0 ? $"[-] Регресс ({diff:0.#} {ex.LoadType.ShortUnit})"
                             : "[=] Без изменений";

                sb.AppendLine($"• {ex.Name} ({ex.CategoryName}):");
                sb.AppendLine($"  Старт: {firstVal} {ex.LoadType.ShortUnit} -> Сейчас: {lastVal} {ex.LoadType.ShortUnit} | {trend}");
                sb.AppendLine($"  Суммарный объем за всё время: {totalVolume:0.#} {ex.LoadType.ShortUnit}");
                sb.AppendLine();
            }

            return sb.ToString();
        }
    }

    //Стратегия 2: Динамика веса и достижение цели
    public class WeightGoalStrategy : IProgressStrategy
    {
        public string Analyze(UserProfile user, List<Workout> workouts, List<WeightRecord> weightHistory)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Динамика веса и достижение цели");
            sb.AppendLine("------------------------------------------------------");

            if (!user.CurrentWeight.HasValue || user.CurrentWeight.Value <= 0)
                return "Заполните и сохраните профиль пользователя для анализа веса.";

            int currWeight = user.CurrentWeight.Value;
            sb.AppendLine($"Текущая цель: {user.Goal}");
            sb.AppendLine($"Текущий вес: {currWeight} кг (ИМТ: {user.CalculateBmi()} — {user.GetBmiCategory()})");

            if (weightHistory.Count > 1)
            {
                int startWeight = weightHistory.First().Weight;
                int diff = currWeight - startWeight;
                string sign = diff > 0 ? "+" : "";
                sb.AppendLine($"Изменение с первого замера ({startWeight} кг): {sign}{diff} кг");
            }

            sb.AppendLine();
            if (user.Goal == "Поддержание формы")
            {
                sb.AppendLine("Режим поддержания формы: старайтесь удерживать вес в пределах +-1.5 кг от текущего.");
            }
            else if (user.TargetWeight.HasValue)
            {
                int target = user.TargetWeight.Value;
                int remaining = target - currWeight;
                sb.AppendLine($"Желаемый вес: {target} кг");

                if (remaining == 0)
                    sb.AppendLine("Поздравляем! Вы достигли желаемого веса!");
                else if (user.Goal == "Похудение" && remaining < 0)
                    sb.AppendLine($"До цели осталось сбросить: {Math.Abs(remaining)} кг.");
                else if (user.Goal == "Набор мышечной массы" && remaining > 0)
                    sb.AppendLine($"До цели осталось набрать: {remaining} кг.");
                else
                    sb.AppendLine("Внимание: желаемый вес не соответствует выбранной цели (проверьте настройки профиля).");
            }

            return sb.ToString();
        }
    }

    //Стратегия 3: Регулярность тренировок и самочувствие
    public class RegularityFeelingStrategy : IProgressStrategy
    {
        public string Analyze(UserProfile user, List<Workout> workouts, List<WeightRecord> weightHistory)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Регулярность тренировок и самочувствие");
            sb.AppendLine("------------------------------------------------------");

            if (workouts.Count == 0)
                return "Нет данных о тренировках.";

            var last30Days = workouts.Where(w => w.Date >= DateTime.Today.AddDays(-30)).ToList();
            int wpw = user.WorkoutsPerWeek ?? 3;
            int plannedPerMonth = wpw * 4;

            sb.AppendLine($"Всего проведено тренировок: {workouts.Count}");
            sb.AppendLine($"За последние 30 дней: {last30Days.Count} (план по профилю: ~{plannedPerMonth} в месяц)");

            if (plannedPerMonth > 0)
            {
                double percent = Math.Round((double)last30Days.Count / plannedPerMonth * 100, 0);
                sb.AppendLine($"Выполнение плана: {percent}%");
            }

            sb.AppendLine();
            sb.AppendLine("Распределение оценок состояния на тренировках:");
            int good = workouts.Count(w => w.FeelingRating == "Отличное");
            int norm = workouts.Count(w => w.FeelingRating == "Нормальное");
            int bad = workouts.Count(w => w.FeelingRating == "Плохое");

            sb.AppendLine($"  Отличное: {good}");
            sb.AppendLine($"  Нормальное: {norm}");
            sb.AppendLine($"  Плохое: {bad}");

            if (bad > good && workouts.Count >= 3)
                sb.AppendLine("\nВнимание: преобладает плохое самочувствие. Рекомендуется пересмотреть режим сна и восстановления.");
            else
                sb.AppendLine("\nОбщий фон восстановления положительный!");

            return sb.ToString();
        }
    }

    //Контекст
    public class ProgressAnalyzer
    {
        private IProgressStrategy _strategy;
        public ProgressAnalyzer(IProgressStrategy strategy) => _strategy = strategy;
        public void SetStrategy(IProgressStrategy strategy) => _strategy = strategy;
        public string ExecuteAnalysis(UserProfile user, List<Workout> workouts, List<WeightRecord> weightHistory)
            => _strategy.Analyze(user, workouts, weightHistory);
    }


    //Паттерн Прокси
    //Заместитель с кешированием результатов статистики
    public interface IStatisticsService
    {
        string GetReport(int strategyIndex, UserProfile user, List<Workout> workouts, List<WeightRecord> weightHistory);
        void InvalidateCache();
    }

    public class RealStatisticsService : IStatisticsService
    {
        private readonly ProgressAnalyzer _analyzer = new ProgressAnalyzer(new ExerciseProgressStrategy());

        public string GetReport(int strategyIndex, UserProfile user, List<Workout> workouts, List<WeightRecord> weightHistory)
        {
            IProgressStrategy strategy = strategyIndex switch
            {
                0 => new ExerciseProgressStrategy(),
                1 => new WeightGoalStrategy(),
                2 => new RegularityFeelingStrategy(),
                _ => new ExerciseProgressStrategy()
            };

            _analyzer.SetStrategy(strategy);
            return _analyzer.ExecuteAnalysis(user, workouts, weightHistory);
        }

        public void InvalidateCache() { }
    }

    public class StatisticsProxy : IStatisticsService
    {
        private readonly IStatisticsService _realService;
        private readonly Dictionary<int, string> _cache = new Dictionary<int, string>();
        public StatisticsProxy() : this(new RealStatisticsService()) { }
        public StatisticsProxy(IStatisticsService realService) { _realService = realService; }
        public string GetReport(int strategyIndex, UserProfile user, List<Workout> workouts, List<WeightRecord> weightHistory)
        {
            if (_cache.TryGetValue(strategyIndex, out string? cachedResult))
                return cachedResult + "\n[Загружено из кеша StatisticsProxy]";

            string freshResult = _realService.GetReport(strategyIndex, user, workouts, weightHistory);
            _cache[strategyIndex] = freshResult;
            return freshResult + "\n[Рассчитано заново и сохранено в кеш]";
        }

        public void InvalidateCache() => _cache.Clear();
    }


    //Паттерн Цепочка обязанностей
    //Цепочка обработчиков для оповещений и рекомендаций 
    public abstract class WorkoutNotificationHandler
    {
        protected WorkoutNotificationHandler? _next;

        public WorkoutNotificationHandler SetNext(WorkoutNotificationHandler next)
        {
            _next = next;
            return next;
        }

        public abstract string Handle(Workout newWorkout, UserProfile user, List<Workout> previousWorkouts);
    }

    public class OvertrainingHandler : WorkoutNotificationHandler
    {
        public override string Handle(Workout newWorkout, UserProfile user, List<Workout> previousWorkouts)
        {
            if (newWorkout.FeelingRating == "Плохое" && newWorkout.DurationMinutes >= 60)
            {
                return "Внимание: долгая тренировка при плохом самочувствии. Обязательно устройте день отдыха и восстановитесь.";
            }
            return _next?.Handle(newWorkout, user, previousWorkouts) ?? string.Empty;
        }
    }

    public class PersonalRecordHandler : WorkoutNotificationHandler
    {
        public override string Handle(Workout newWorkout, UserProfile user, List<Workout> previousWorkouts)
        {
            foreach (var newSet in newWorkout.Sets)
            {
                var pastSets = previousWorkouts
                    .SelectMany(w => w.Sets)
                    .Where(s => s.Exercise.Name == newSet.Exercise.Name)
                    .ToList();

                if (pastSets.Count > 0)
                {
                    double maxPast = pastSets.Max(s => s.LoadValue);
                    if (newSet.LoadValue > maxPast)
                    {
                        return $"Новый личный рекорд! В упражнении «{newSet.Exercise.Name}» вы превзошли прошлый максимум ({maxPast} -> {newSet.LoadValue} {newSet.Exercise.LoadType.ShortUnit}).";
                    }
                }
            }
            return _next?.Handle(newWorkout, user, previousWorkouts) ?? string.Empty;
        }
    }

    public class GoalAdviceHandler : WorkoutNotificationHandler
    {
        public override string Handle(Workout newWorkout, UserProfile user, List<Workout> previousWorkouts)
        {
            bool hasCardio = newWorkout.Sets.Any(s => s.Exercise is CardioExercise);
            bool hasStrength = newWorkout.Sets.Any(s => s.Exercise is StrengthExercise);

            if (user.Goal == "Похудение" && !hasCardio)
            {
                return "Совет по цели: в этой тренировке не было кардио. Для ускорения жиросжигания добавляйте 15–20 минут кардионагрузки в конце занятия.";
            }
            if (user.Goal == "Набор мышечной массы" && !hasStrength)
            {
                return "Совет по цели: Кардио полезно, но не забывайте про базовые силовые упражнения с прогрессией весов для роста мышц.";
            }

            return _next?.Handle(newWorkout, user, previousWorkouts) ?? string.Empty;
        }
    }

    public class DefaultPraiseHandler : WorkoutNotificationHandler
    {
        public override string Handle(Workout newWorkout, UserProfile user, List<Workout> previousWorkouts)
        {
            return $"Отличная работа! Тренировка ({newWorkout.DurationMinutes} мин, упр: {newWorkout.Sets.Count}) успешно сохранена. Продолжайте в том же духе!";
        }
    }


    //Сущности ORM
    public class UserEntity
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? HeightCm { get; set; }
        public int? CurrentWeight { get; set; }
        public int? TargetWeight { get; set; }
        public string? Goal { get; set; }
        public int? WorkoutsPerWeek { get; set; }
    }

    public class WeightHistoryEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime RecordDate { get; set; }
        public int WeightValue { get; set; }
    }

    public class ExerciseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ExerciseType { get; set; } = string.Empty;
        public string LoadType { get; set; } = string.Empty;
    }

    public class WorkoutEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime WorkoutDate { get; set; }
        public int DurationMinutes { get; set; }
        public string FeelingRating { get; set; } = string.Empty;
        public List<WorkoutSetEntity> Sets { get; set; } = new List<WorkoutSetEntity>();
    }

    public class WorkoutSetEntity
    {
        public int Id { get; set; }
        public int WorkoutId { get; set; }
        public int ExerciseId { get; set; }
        public int SetsCount { get; set; }
        public decimal LoadValue { get; set; }
        public WorkoutEntity? Workout { get; set; }
    }

    //Контекст БД
    public class FitnessDbContext : DbContext
    {
        private readonly string _connectionString;
        public FitnessDbContext() : this(AppConfig.GetInstance().ConnectionString) { }
        public FitnessDbContext(string connectionString) { _connectionString = connectionString; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<WeightHistoryEntity> WeightHistory { get; set; }
        public DbSet<ExerciseEntity> Exercises { get; set; }
        public DbSet<WorkoutEntity> Workouts { get; set; }
        public DbSet<WorkoutSetEntity> WorkoutSets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkoutSetEntity>()
                .HasOne(ws => ws.Workout)
                .WithMany(w => w.Sets)
                .HasForeignKey(ws => ws.WorkoutId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ExerciseEntity>().HasData(
                new ExerciseEntity { Id = 1, Name = "Жим штанги лежа", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 2, Name = "Жим гантелей на наклонной скамье", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 3, Name = "Тяга верхнего блока", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 4, Name = "Тяга штанги в наклоне", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 5, Name = "Становая тяга", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 6, Name = "Жим гантелей сидя", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 7, Name = "Махи гантелями в стороны", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 8, Name = "Подъем штанги на бицепс", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 9, Name = "Французский жим на трицепс", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 10, Name = "Приседания со штангой", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 11, Name = "Жим ногами в тренажере", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 12, Name = "Выпады с гантелями", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 13, Name = "Ягодичный мостик", ExerciseType = "Силовое", LoadType = "Вес" },
                new ExerciseEntity { Id = 14, Name = "Отжимания от пола", ExerciseType = "Силовое", LoadType = "Повторения" },
                new ExerciseEntity { Id = 15, Name = "Подтягивания на турнике", ExerciseType = "Силовое", LoadType = "Повторения" },
                new ExerciseEntity { Id = 16, Name = "Отжимания на брусьях", ExerciseType = "Силовое", LoadType = "Повторения" },
                new ExerciseEntity { Id = 17, Name = "Скручивания на пресс", ExerciseType = "Силовое", LoadType = "Повторения" },
                new ExerciseEntity { Id = 18, Name = "Планка", ExerciseType = "Силовое", LoadType = "Время" },
                new ExerciseEntity { Id = 19, Name = "Беговая дорожка", ExerciseType = "Кардио", LoadType = "Дистанция" },
                new ExerciseEntity { Id = 20, Name = "Бег на улице", ExerciseType = "Кардио", LoadType = "Дистанция" },
                new ExerciseEntity { Id = 21, Name = "Велосипед", ExerciseType = "Кардио", LoadType = "Дистанция" },
                new ExerciseEntity { Id = 22, Name = "Плавание в бассейне", ExerciseType = "Кардио", LoadType = "Дистанция" },
                new ExerciseEntity { Id = 23, Name = "Эллиптический тренажер", ExerciseType = "Кардио", LoadType = "Время" },
                new ExerciseEntity { Id = 24, Name = "Прыжки на скакалке", ExerciseType = "Кардио", LoadType = "Время" },
                new ExerciseEntity { Id = 25, Name = "Гребной тренажер", ExerciseType = "Кардио", LoadType = "Время" }
            );
        }
    }

    public enum PasswordCheckResult { Invalid, Valid, ValidLegacy }
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string password, string stored)
        {
            var parts = stored.Split('.');
            if (parts.Length != 2) return false;
            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] expected = Convert.FromBase64String(parts[1]);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }
        private static bool IsHashed(string stored)
        {
            var parts = stored.Split('.');
            if (parts.Length != 2) return false;
            try
            {
                return Convert.FromBase64String(parts[0]).Length == SaltSize
                    && Convert.FromBase64String(parts[1]).Length == HashSize;
            }
            catch (FormatException)
            {
                return false;
            }
        }
        public static PasswordCheckResult Check(string password, string stored)
        {
            if (IsHashed(stored))
                return Verify(password, stored) ? PasswordCheckResult.Valid : PasswordCheckResult.Invalid;

            bool same = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(password), Encoding.UTF8.GetBytes(stored));
            return same ? PasswordCheckResult.ValidLegacy : PasswordCheckResult.Invalid;
        }
    }

    //
    public interface IFitnessRepository
    {
        (UserProfile? User, bool IsNewUser, string ErrorMessage) LoginOrRegister(string login, string password);
        void SaveUserProfile(UserProfile user);
        List<Exercise> GetAllExercises();
        void SaveWorkout(Workout workout);
        List<Workout> GetUserWorkouts(int userId, List<Exercise> allExercises);
        List<WeightRecord> GetWeightHistory(int userId);
        void ResetUserData(int userId);
    }

    //Репозиторий базы данных 
    public class DatabaseRepository : IFitnessRepository
    {
        private readonly string _connectionString;
        public DatabaseRepository() : this(AppConfig.GetInstance().ConnectionString) { }
        public DatabaseRepository(string connectionString) { _connectionString = connectionString; }
        public (UserProfile? User, bool IsNewUser, string ErrorMessage) LoginOrRegister(string login, string password)
        {
            using (var db = new FitnessDbContext(_connectionString))
            {
                db.Database.EnsureCreated();
                var entity = db.Users.FirstOrDefault(u => u.Login == login);
                if (entity != null)
                {
                    var check = PasswordHasher.Check(password, entity.Password);
                    if (check == PasswordCheckResult.Invalid)
                        return (null, false, "Неверный пароль для этого пользователя!");
                    if (check == PasswordCheckResult.ValidLegacy)
                    {
                        entity.Password = PasswordHasher.Hash(password);
                        db.SaveChanges();
                    }

                    var profile = new UserProfile
                    {
                        Id = entity.Id,
                        Login = entity.Login,
                        FullName = entity.FullName,
                        Gender = entity.Gender,
                        BirthDate = entity.BirthDate,
                        HeightCm = entity.HeightCm,
                        CurrentWeight = entity.CurrentWeight,
                        TargetWeight = entity.TargetWeight,
                        Goal = entity.Goal,
                        WorkoutsPerWeek = entity.WorkoutsPerWeek
                    };
                    return (profile, false, string.Empty);
                }

                var newUser = new UserEntity { Login = login, Password = PasswordHasher.Hash(password) };
                db.Users.Add(newUser);
                db.SaveChanges();

                return (new UserProfile { Id = newUser.Id, Login = login }, true, string.Empty);
            }
        }

        public void SaveUserProfile(UserProfile user)
        {
            using (var db = new FitnessDbContext(_connectionString))
            {
                var entity = db.Users.FirstOrDefault(u => u.Id == user.Id);
                if (entity != null)
                {
                    entity.FullName = user.FullName;
                    entity.Gender = user.Gender;
                    entity.BirthDate = user.BirthDate;
                    entity.HeightCm = user.HeightCm;
                    entity.CurrentWeight = user.CurrentWeight;
                    entity.TargetWeight = user.TargetWeight;
                    entity.Goal = user.Goal;
                    entity.WorkoutsPerWeek = user.WorkoutsPerWeek;

                    if (user.CurrentWeight.HasValue)
                    {
                        db.WeightHistory.Add(new WeightHistoryEntity
                        {
                            UserId = user.Id,
                            RecordDate = DateTime.Now,
                            WeightValue = user.CurrentWeight.Value
                        });
                    }

                    db.SaveChanges();
                }
            }
        }

        public List<Exercise> GetAllExercises()
        {
            using (var db = new FitnessDbContext(_connectionString))
            {
                return db.Exercises
                    .OrderBy(e => e.Id)
                    .AsEnumerable()
                    .Select(e => ExerciseCreator.CreateFromDb(e.Id, e.Name, e.ExerciseType, e.LoadType))
                    .ToList();
            }
        }

        public void SaveWorkout(Workout workout)
        {
            using (var db = new FitnessDbContext(_connectionString))
            {
                var workoutEntity = new WorkoutEntity
                {
                    UserId = workout.UserId,
                    WorkoutDate = workout.Date.Date,
                    DurationMinutes = workout.DurationMinutes,
                    FeelingRating = workout.FeelingRating,
                    Sets = workout.Sets.Select(s => new WorkoutSetEntity
                    {
                        ExerciseId = s.Exercise.Id,
                        SetsCount = s.SetsCount,
                        LoadValue = (decimal)s.LoadValue
                    }).ToList()
                };

                db.Workouts.Add(workoutEntity);
                db.SaveChanges();
            }
        }

        public List<Workout> GetUserWorkouts(int userId, List<Exercise> allExercises)
        {
            using (var db = new FitnessDbContext(_connectionString))
            {
                var entities = db.Workouts
                    .Include(w => w.Sets)
                    .Where(w => w.UserId == userId)
                    .OrderBy(w => w.WorkoutDate)
                    .ThenBy(w => w.Id)
                    .ToList();

                var result = new List<Workout>();
                foreach (var w in entities)
                {
                    var domainWorkout = new Workout
                    {
                        Id = w.Id,
                        UserId = w.UserId,
                        Date = w.WorkoutDate,
                        DurationMinutes = w.DurationMinutes,
                        FeelingRating = w.FeelingRating
                    };

                    foreach (var s in w.Sets)
                    {
                        var ex = allExercises.Find(e => e.Id == s.ExerciseId);
                        if (ex != null)
                        {
                            domainWorkout.Sets.Add(new WorkoutSet(ex, s.SetsCount, (double)s.LoadValue)
                            {
                                WorkoutDate = w.WorkoutDate
                            });
                        }
                    }
                    result.Add(domainWorkout);
                }
                return result;
            }
        }

        public List<WeightRecord> GetWeightHistory(int userId)
        {
            using (var db = new FitnessDbContext(_connectionString))
            {
                return db.WeightHistory
                    .Where(wh => wh.UserId == userId)
                    .OrderBy(wh => wh.RecordDate)
                    .Select(wh => new WeightRecord { Date = wh.RecordDate, Weight = wh.WeightValue })
                    .ToList();
            }
        }

        public void ResetUserData(int userId)
        {
            using (var db = new FitnessDbContext(_connectionString))
            {
                var userWorkouts = db.Workouts.Where(w => w.UserId == userId);
                db.Workouts.RemoveRange(userWorkouts);

                var userWeights = db.WeightHistory.Where(wh => wh.UserId == userId);
                db.WeightHistory.RemoveRange(userWeights);

                var user = db.Users.FirstOrDefault(u => u.Id == userId);
                if (user != null)
                {
                    user.FullName = null;
                    user.Gender = null;
                    user.BirthDate = null;
                    user.HeightCm = null;
                    user.CurrentWeight = null;
                    user.TargetWeight = null;
                    user.Goal = null;
                    user.WorkoutsPerWeek = null;
                }

                db.SaveChanges();
            }
        }
    }
}
