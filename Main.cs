namespace AnthonyKerbageProject
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();

        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void SignUpButton_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.ShowDialog();

        }

        private void SignInButton_Click(object sender, EventArgs e)
        {
            SignInForm loginForm = new SignInForm();
            loginForm.ShowDialog();

        }

        private void QuitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
