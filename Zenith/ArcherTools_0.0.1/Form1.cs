using ArcherTools_0._0._1.forms.user_controls;
using ArcherTools_0._0._1.utilities.handlers;

namespace ArcherTools_0._0._1
{
    public partial class MainArcherWindow : Form
    {


        public MainArcherWindow()
        {
            InitializeComponent();
            PageHandler pagehandler = PageHandler.GetInstance(mainPanel);
            pagehandler.LoadUserControl(new AuthenticationUC());
        }

    }
}
