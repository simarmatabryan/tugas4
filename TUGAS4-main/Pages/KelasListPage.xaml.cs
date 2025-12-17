using tugas4pvl.PageModels;
using tugas4pvl.Models;

namespace tugas4pvl.Pages;

public partial class KelasListPage : ContentPage
{
    private readonly KelasListPageModel _viewModel;

    public KelasListPage(KelasListPageModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Kelas kelas)
        {
            await _viewModel.EditKelasCommand.ExecuteAsync(kelas);
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Kelas kelas)
        {
            await _viewModel.DeleteKelasCommand.ExecuteAsync(kelas);
        }
    }
}
