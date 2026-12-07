using CommunityToolkit.Mvvm.Input;
using LapusteaLaviniaLab7.Models;

namespace LapusteaLaviniaLab7.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}