using tugas4pvl.PageModels;

namespace tugas4pvl.Pages;

public partial class MahasiswaDetailPage : ContentPage
{
    public MahasiswaDetailPage(MahasiswaDetailPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
