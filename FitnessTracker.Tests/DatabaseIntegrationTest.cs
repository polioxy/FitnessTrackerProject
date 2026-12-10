using System;
using System.Linq;
using NUnit.Framework;
using tp_FitnessTrackerProject;

namespace FitnessTracker.Tests
{
    [TestFixture]
    [Category("Integration")]
    public class DatabaseIntegrationTest
    {
        private const string TestConnection =
            @"Server=.;Database=FitnessTrackerDb_Test;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

        [SetUp]
        public void SetUp()
        {
            using var db = new FitnessDbContext(TestConnection);
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            using var db = new FitnessDbContext(TestConnection);
            db.Database.EnsureDeleted();
        }

   
        [Test]
        public void RegisterUser_SaveWorkout_ReadItBack()
        {
            var repo = new DatabaseRepository(TestConnection);
            var (user, isNew, _) = repo.LoginOrRegister("anna", "123");
            var exercises = repo.GetAllExercises();
            var bench = exercises.First(e => e.Name == "Жим штанги лежа");

            var builder = new WorkoutBuilder();
            builder.SetUser(user!.Id);
            builder.SetDate(DateTime.Today);
            builder.SetDuration(60);
            builder.SetFeeling("Отличное");
            builder.AddSet(new WorkoutSet(bench, 10, 60));
            builder.AddSet(new WorkoutSet(bench, 8, 70));
            builder.AddSet(new WorkoutSet(bench, 6, 80));
            repo.SaveWorkout(builder.Build());

            var workouts = repo.GetUserWorkouts(user.Id, exercises);

            Assert.That(isNew, Is.True);
            Assert.That(workouts.Count, Is.EqualTo(1));
            Assert.That(workouts[0].Sets.Select(s => s.LoadValue),
                        Is.EquivalentTo(new[] { 60.0, 70.0, 80.0 }));
        }
    }
}
