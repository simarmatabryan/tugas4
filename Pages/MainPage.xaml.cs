using tugas4pvl.Models;
using tugas4pvl.PageModels;

namespace tugas4pvl.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}