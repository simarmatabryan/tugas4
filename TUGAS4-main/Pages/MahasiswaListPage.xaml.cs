using tugas4pvl.PageModels;
using tugas4pvl.Models;

namespace tugas4pvl.Pages;

public partial class MahasiswaListPage : ContentPage
{
    private readonly MahasiswaListPageModel _viewModel;

    public MahasiswaListPage(MahasiswaListPageModel viewModel)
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
        if (sender is Button button && button.CommandParameter is Mahasiswa mahasiswa)
        {
            await _viewModel.EditMahasiswaCommand.ExecuteAsync(mahasiswa);
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Mahasiswa mahasiswa)
        {
            await _viewModel.DeleteMahasiswaCommand.ExecuteAsync(mahasiswa);
        }
    }
}
