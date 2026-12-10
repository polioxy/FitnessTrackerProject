using System.Linq;
using System.Threading;
using System.Windows.Forms;
using NUnit.Framework;
using tp_FitnessTrackerProject;

namespace FitnessTracker.Tests
{
    [TestFixture]
    [Category("UI")]
    [Apartment(ApartmentState.STA)]
    public class UITest
    {
        private const string UiTestConnection =
            @"Server=.;Database=FitnessTrackerDb_UiTest;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

        [SetUp]
        public void SetUp()
        {
            using var db = new FitnessDbContext(UiTestConnection);
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            using var db = new FitnessDbContext(UiTestConnection);
            db.Database.EnsureDeleted();
        }

        [Test]
        public void Login_NewUser_UnlocksProfileForm()
        {
            var repo = new DatabaseRepository(UiTestConnection);
            using var form = new tp_FitnessTrackerProject.FitnessTracker(repo) { ShowPopups = false };
            form.Show();

            var txtLogin = (TextBox)form.Controls.Find("txtLogin", true).First();
            var txtPassword = (TextBox)form.Controls.Find("txtPassword", true).First();
            var btnLogin = (Button)form.Controls.Find("btnLogin", true).First();
            var btnSaveProfile = (Button)form.Controls.Find("btnSaveProfile", true).First();

            txtLogin.Text = "user";
            txtPassword.Text = "123";
            btnLogin.PerformClick();

            Assert.That(btnLogin.Enabled, Is.False);
            Assert.That(btnSaveProfile.Enabled, Is.True);

            form.Close();
        }
    }
}
