namespace Lab2OOP
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override bool OnBackButtonPressed()
        {
            // Вимога 2: Підтвердження при виході
            Device.BeginInvokeOnMainThread(async () =>
            {
                bool result = await DisplayAlert("Підтвердження", "Чи дійсно ви хочете завершити роботу з програмою?", "Так", "Ні");
                if (result)
                {
                    // Завершення роботи (специфічно для платформи)
                    Application.Current.Quit();
                }
            });
            return true; // Перехоплюємо стандартну поведінку
        }
    }

}
