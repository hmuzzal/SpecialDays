using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SpecialDays.Models;
using SpecialDays.Services;
using System.Collections.ObjectModel;

namespace SpecialDays.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private ObservableCollection<SpecialDay> _days = new();

    public MainViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    [RelayCommand]
    public async Task LoadDaysAsync()
    {
        var days = await _databaseService.GetDaysAsync();
        Days.Clear();
        foreach (var day in days.OrderBy(d => d.EventDate))
        {
            Days.Add(day);
        }
    }

    [RelayCommand]
    public async Task AddDayAsync()
    {
        await Shell.Current.GoToAsync("EditDayPage");
    }

    [RelayCommand]
    public async Task EditDayAsync(SpecialDay day)
    {
        if (day == null) return;
        await Shell.Current.GoToAsync($"EditDayPage?DayId={day.Id}");
    }
}
