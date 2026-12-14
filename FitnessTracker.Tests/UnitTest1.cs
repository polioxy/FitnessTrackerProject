using System;
using System.Collections.Generic;
using Moq;
using NUnit.Framework;
using tp_FitnessTrackerProject;

namespace FitnessTracker.Tests
{
    [TestFixture]
    public class FitnessTrackerTests
    {
        private Mock<IStatisticsService> _mockStatsService = null!;
        private Mock<IHistoryExporter> _mockHistoryExporter = null!;

        [SetUp]
        public void SetUp()
        {
            _mockStatsService = new Mock<IStatisticsService>();
            _mockHistoryExporter = new Mock<IHistoryExporter>();
        }

        //Тест расчета ИМТ и  нормы калорий
        [Test]
        public void Test1()
        {

            var user = new UserProfile
            {
                Gender = "М",
                BirthDate = DateTime.Today.AddYears(-25),
                HeightCm = 180,
                CurrentWeight = 80,
                Goal = "Похудение",
                WorkoutsPerWeek = 3
            };

            double bmi = user.CalculateBmi();
            string category = user.GetBmiCategory();
            int calories = user.CalculateCalories();

            Assert.That(bmi, Is.EqualTo(24.7));
            Assert.That(category, Is.EqualTo("Норма"));
            Assert.That(calories, Is.EqualTo(2378));
        }

        //Тест создания упражнений, выбора единиц измерения и расчёта объёма нагрузки
        [Test]
        public void Test2()
        {

            Exercise benchPress = ExerciseCreator.CreateFromDb(1, "Жим штанги лежа", "Силовое", "Вес");
            Exercise running = ExerciseCreator.CreateFromDb(2, "Бег на улице", "Кардио", "Дистанция");

            Assert.That(benchPress, Is.InstanceOf<StrengthExercise>());
            Assert.That(benchPress.LoadType.UnitLabel, Is.EqualTo("Вес (кг):"));
            Assert.That(benchPress.LoadType.CalculateVolume(10, 60), Is.EqualTo(600));

            Assert.That(running, Is.InstanceOf<CardioExercise>());
            Assert.That(running.LoadType.UnitLabel, Is.EqualTo("Дистанция (км):"));
            Assert.That(running.LoadType.CalculateVolume(1, 5.5), Is.EqualTo(5.5));
        }

        //Тест сборки объекта тренировки
        [Test]
        public void Test3()
        {
            var builder = new WorkoutBuilder();
            var exercise = ExerciseCreator.CreateFromDb(1, "Приседания со штангой", "Силовое", "Вес");
            builder.SetUser(1);
            builder.SetDate(DateTime.Today);
            builder.SetDuration(60);
            builder.SetFeeling("Отличное");
            builder.AddSet(new WorkoutSet(exercise, 12, 80));

            Workout workout = builder.Build();

            Assert.That(workout.DurationMinutes, Is.EqualTo(60));
            Assert.That(workout.FeelingRating, Is.EqualTo("Отличное"));
            Assert.That(workout.Sets.Count, Is.EqualTo(1));
            Assert.That(builder.CurrentSets.Count, Is.EqualTo(1));
            builder.Reset();
            Assert.That(builder.CurrentSets.Count, Is.EqualTo(0));
        }

        //Тест-проверка исключения
        [Test]
        public void Test4()
        {
            var builder = new WorkoutBuilder();
            builder.SetUser(1);
            builder.SetDate(DateTime.Today);
            builder.SetDuration(45);
            builder.SetFeeling("Нормальное");

            var ex = Assert.Throws<InvalidOperationException>(() => builder.Build());
            Assert.That(ex!.Message, Is.EqualTo("Добавьте хотя бы одно упражнение в тренировку!"));
        }

        //Тест выборки подходов одного упражнения из разных тренировок
        [Test]
        public void Test5()
        {
            var bench = ExerciseCreator.CreateFromDb(1, "Жим штанги лежа", "Силовое", "Вес");
            var squat = ExerciseCreator.CreateFromDb(2, "Приседания со штангой", "Силовое", "Вес");

            var b1 = new WorkoutBuilder();
            b1.SetUser(1); b1.SetDate(DateTime.Today.AddDays(-2)); b1.SetDuration(50); b1.SetFeeling("Нормальное");
            b1.AddSet(new WorkoutSet(bench, 10, 50));
            b1.AddSet(new WorkoutSet(squat, 10, 70));

            var b2 = new WorkoutBuilder();
            b2.SetUser(1); b2.SetDate(DateTime.Today); b2.SetDuration(60); b2.SetFeeling("Отличное");
            b2.AddSet(new WorkoutSet(bench, 10, 65));

            var workouts = new List<Workout> { b1.Build(), b2.Build() };

            var collection = new ExerciseHistoryCollection(workouts, "Жим штанги лежа");
            var result = new List<WorkoutSet>();
            foreach (var set in collection)
            {
                result.Add(set);
            }

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0].LoadValue, Is.EqualTo(50));
            Assert.That(result[1].LoadValue, Is.EqualTo(65));
        }


        //Тест расчёта прогресса в упражнениях и выдачи предупреждения
        [Test]
        public void Test6()
        {
            var bench = ExerciseCreator.CreateFromDb(1, "Жим штанги лежа", "Силовое", "Вес");
            var b1 = new WorkoutBuilder();
            b1.SetUser(1); b1.SetDate(DateTime.Today.AddDays(-5)); b1.SetDuration(45); b1.SetFeeling("Нормальное");
            b1.AddSet(new WorkoutSet(bench, 8, 50));

            var b2 = new WorkoutBuilder();
            b2.SetUser(1); b2.SetDate(DateTime.Today); b2.SetDuration(75); b2.SetFeeling("Плохое");
            b2.AddSet(new WorkoutSet(bench, 8, 60));

            var w1 = b1.Build();
            var w2 = b2.Build();

            var strategy = new ExerciseProgressStrategy();
            var chain = new OvertrainingHandler();
            chain.SetNext(new PersonalRecordHandler()).SetNext(new DefaultPraiseHandler());

            string progressReport = strategy.Analyze(new UserProfile(), new List<Workout> { w1, w2 }, new List<WeightRecord>());
            string advice = chain.Handle(w2, new UserProfile(), new List<Workout> { w1 });

            Assert.That(progressReport, Does.Contain("Прогресс (+10 кг)"));
            Assert.That(advice, Does.Contain("долгая тренировка при плохом самочувствии"));
        }

        //Тест вызова отчёта статистики и экспорта истории с помощью мок-объектов
        [Test]
        public void Test7()
        {
            var user = new UserProfile { Id = 1, Login = "admin" };
            var workouts = new List<Workout>();
            var weights = new List<WeightRecord>();

            _mockStatsService
                .Setup(s => s.GetReport(0, user, workouts, weights))
                .Returns("Отчет о прогрессе (из мока)");
            var proxy = new StatisticsProxy(_mockStatsService.Object);
            string first = proxy.GetReport(0, user, workouts, weights);
            string second = proxy.GetReport(0, user, workouts, weights);

            Assert.That(first, Does.Contain("Рассчитано заново"));
            Assert.That(second, Does.Contain("Загружено из кеша"));
            _mockStatsService.Verify(s => s.GetReport(0, user, workouts, weights), Times.Once);

            proxy.InvalidateCache();
            proxy.GetReport(0, user, workouts, weights);
            _mockStatsService.Verify(s => s.GetReport(0, user, workouts, weights), Times.Exactly(2));
        }

        //Тест хеширования пароля
        [Test]
        public void Test8()
        {
            string hash1 = PasswordHasher.Hash("12345");
            string hash2 = PasswordHasher.Hash("12345");

            Assert.That(hash1, Is.Not.EqualTo("12345"));
            Assert.That(hash1, Is.Not.EqualTo(hash2));              
            Assert.That(PasswordHasher.Verify("12345", hash1), Is.True);
            Assert.That(PasswordHasher.Verify("54321", hash1), Is.False);
        }

        //Тест входа со старым форматом пароля
        [Test]
        public void Test9()
        {
            string stored = PasswordHasher.Hash("12345");
            Assert.That(PasswordHasher.Check("12345", stored), Is.EqualTo(PasswordCheckResult.Valid));
            Assert.That(PasswordHasher.Check("54321", stored), Is.EqualTo(PasswordCheckResult.Invalid));

            Assert.That(PasswordHasher.Check("12345", "12345"), Is.EqualTo(PasswordCheckResult.ValidLegacy));
            Assert.That(PasswordHasher.Check("54321", "12345"), Is.EqualTo(PasswordCheckResult.Invalid));
        }
    }
}
