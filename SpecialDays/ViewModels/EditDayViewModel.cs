using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;
using SpecialDays.Models;
using SpecialDays.Services;

namespace SpecialDays.ViewModels;

[QueryProperty(nameof(DayId), "DayId")]
public partial class EditDayViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditing))]
    [NotifyPropertyChangedFor(nameof(IsNotEditing))]
    private int _dayId;

    public bool IsEditing => DayId > 0;
    public bool IsNotEditing => DayId == 0;

    [ObservableProperty]
    private SpecialDay _currentDay;

    [ObservableProperty]
    private string _dayTitle;

    [ObservableProperty]
    private string _dayDescription;

    [ObservableProperty]
    private DateTime _eventDate = DateTime.Today;

    public EditDayViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    async partial void OnDayIdChanged(int value)
    {
        if (value > 0)
        {
            CurrentDay = await _databaseService.GetDayAsync(value);
            if (CurrentDay != null)
            {
                DayTitle = CurrentDay.Title;
                DayDescription = CurrentDay.Description;
                EventDate = CurrentDay.EventDate;
            }
        }
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(DayTitle))
        {
            await Shell.Current.DisplayAlert("Error", "Title is required.", "OK");
            return;
        }

        if (CurrentDay == null)
        {
            CurrentDay = new SpecialDay();
        }

        CurrentDay.Title = DayTitle;
        CurrentDay.Description = DayDescription;
        CurrentDay.EventDate = EventDate.Date; // Just the date part

        await _databaseService.SaveDayAsync(CurrentDay);

        // Schedule Notification
        ScheduleNotification(CurrentDay);

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    public async Task DeleteAsync()
    {
        if (CurrentDay != null && CurrentDay.Id > 0)
        {
            await _databaseService.DeleteDayAsync(CurrentDay);
            LocalNotificationCenter.Current.Cancel(CurrentDay.Id);
        }
        await Shell.Current.GoToAsync("..");
    }

    private void ScheduleNotification(SpecialDay day)
    {
        // Notification should fire at 12:00am, but on the same day as EventDate? 
        // 12:00am is the start of the day.
        var notifyTime = day.EventDate.Date;
        
        // Ensure it's scheduled in the future, if it's today but already passed 12:00am, it will fire immediately.
        
        var request = new NotificationRequest
        {
            NotificationId = day.Id,
            Title = $"Reminder: {day.Title}",
            Description = day.Description ?? "Today is the day!",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = notifyTime
            }
        };

        LocalNotificationCenter.Current.Show(request);
    }
}
