using Avalonia.Controls;
using System.Linq;
using velosipediki.Context;

namespace velosipediki
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void login_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            VelosipedContext context = new VelosipedContext();

            if (loginBox.Text != null && passwordBox.Text != null)
            
            {
                var user = context.Users.FirstOrDefault(x => x.Login ==  loginBox.Text && x.Password == passwordBox.Text);

                if (user != null) 
                {
                    SaveUser._user = user;

                    Glavnoe glavnoe = new Glavnoe();
                    glavnoe.Show();
                    this.Close();

                }
                durak.IsVisible = true;


            }
            durak.IsVisible = true;


        }
    }
}