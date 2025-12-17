using tugas4pvl.PageModels;

namespace tugas4pvl.Pages;

public partial class KelasDetailPage : ContentPage
{
    public KelasDetailPage(KelasDetailPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
