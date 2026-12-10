using System.ComponentModel;
using System.Windows.Forms;

namespace WinFormsApp2
{
    // Top bar shared by the booking / passenger / payment / summary / dashboard pages
    // (logo on the left, title in the middle, Logout + Back button on the right).
    // Drop it on a page and set Title, BackText and BackGlyph in the Properties window.
    public partial class TopBar : UserControl
    {
        public TopBar()
        {
            InitializeComponent();
        }

        [Category("Appearance"), Description("Text in the middle of the bar.")]
        public string Title
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value; }
        }

        [Category("Appearance"), Description("Text of the button on the right (Back / Home).")]
        public string BackText
        {
            get { return btnBack.Text; }
            set { btnBack.Text = value; }
        }

        [Category("Appearance"), Description("Icon of the button on the right.")]
        public string BackGlyph
        {
            get { return btnBack.Glyph; }
            set { btnBack.Glyph = value; btnBack.Invalidate(); }
        }
    }
}
