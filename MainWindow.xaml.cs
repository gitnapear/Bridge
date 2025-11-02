using SNL;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using TextBox = System.Windows.Controls.TextBox;
using Window = System.Windows.Window;
using FontFamily = System.Windows.Media.FontFamily;


namespace Bridge
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
#if DEBUG
        public bool bDebug = true;
#else
		public bool bDebug = false;
#endif
        public SNL.CSN_Asm Info = null;
        public SNL.CSN_Security security = null;
        public int RenderTier = 0;
        public string sDir;
        public CDeck deck = new CDeck();
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public MainWindow()
        {
            InitializeComponent();
        }
        //================================================================
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Info = new CSN_Asm(Assembly.GetExecutingAssembly());
            security = new CSN_Security();
            sDir = security.sExeDirectory;
            //           MessageBox.Show("After Info and security");
            bool b = security.isAdministrator; string st;
            RenderTier = (RenderCapability.Tier >> 16);

            this.FontWeight = FontWeights.Bold;
            this.FontStyle = FontStyles.Italic;

            st = Info.sTitle + " ver " + Info.sVersion + ", for " + security.sUser +
                ", Render Tier " + RenderTier.ToString("D")
                + ", " + (Info.Is64 ? "64" : "32") + "-bit "
                + (bDebug ? " -Debug-" : "-Release-");
            Title = st;

            double wd = SBR.RenderSize.Width;
            int ix, nc = SBR.Items.Count;
            for (ix = 0; ix < nc; ix++)
            {
                TextBox t = (TextBox)SBR.Items[ix];
                if (t is null) continue;
                t.Width = wd / nc;
                t.TextAlignment = TextAlignment.Left;
                t.FontFamily = new FontFamily("Times New Roman");
                t.FontWeight = FontWeights.Bold;
            }
        }
        //================================================================
        private void OnShuffle(object sender, RoutedEventArgs e)
        {

        }
        //================================================================
        private void OnQuit(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}