using CommunityToolkit.Mvvm.Input;
using tugas4pvl.Models;

namespace tugas4pvl.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}