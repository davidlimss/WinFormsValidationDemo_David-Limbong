namespace WinFormsValidationDemo
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // PENTING: Start dengan FormLogin
            Application.Run(new FormLogin());
        }
    }
}