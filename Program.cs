using GymManagementSystem.Forms;

namespace GymManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                using var loginForm = new LoginForm();
                if (loginForm.ShowDialog() != DialogResult.OK || loginForm.LoggedInUser == null)
                {
                    break;
                }

                using var dashboardForm = new DashboardForm(loginForm.LoggedInUser);
                DialogResult result = dashboardForm.ShowDialog();

                if (result != DialogResult.Retry)
                {
                    break;
                }
            }
        }
    }
}