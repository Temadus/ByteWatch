using System.Collections.ObjectModel;
using ByteWatch.App.Models.Progress;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Controls.Common.Popup;

public partial class ProgressionPopupMenu : ContentView
{
    #region Constructor
    public ProgressionPopupMenu()
    {
        InitializeComponent();

        Loaded += (_, _) =>
        {
            UpdateLimits();
        };
    }
    #endregion

    #region Initialization
    public void Initialize()
    {
        SetProgress(CurrentProgress);
    }
    #endregion

    #region Status
    public IList<WatchStatus> StatusOptions { get; } = Enum.GetValues<WatchStatus>();
    #endregion

    #region Picker Collections
    public ObservableCollection<int> HoursOptions { get; } = new();

    public ObservableCollection<int> MinutesOptions { get; } = new();

    public ObservableCollection<int> SecondsOptions { get; } = new();
    #endregion

    #region Bindable Properties
    // CurrentStatus
    public static readonly BindableProperty CurrentStatusProperty =
        BindableProperty.Create(
            nameof(CurrentStatus),
            typeof(WatchStatus),
            typeof(ProgressionPopupMenu),
            WatchStatus.None,
            BindingMode.TwoWay,
            propertyChanged: OnStatusChanged);
    public WatchStatus CurrentStatus
    {
        get => (WatchStatus)GetValue(CurrentStatusProperty);
        set => SetValue(CurrentStatusProperty, value);
    }

    // CurrentProgress
    public static readonly BindableProperty CurrentProgressProperty =
        BindableProperty.Create(
            nameof(CurrentProgress),
            typeof(double),
            typeof(ProgressionPopupMenu),
            0d,
            BindingMode.TwoWay);
    public double CurrentProgress
    {
        get => (double)GetValue(CurrentProgressProperty);
        set => SetValue(CurrentProgressProperty, value);
    }

    // Hours
    public static readonly BindableProperty HoursProperty =
        BindableProperty.Create(
            nameof(Hours),
            typeof(int),
            typeof(ProgressionPopupMenu),
            0,
            BindingMode.TwoWay,
            propertyChanged: OnHoursChanged);
    public int Hours
    {
        get => (int)GetValue(HoursProperty);
        set => SetValue(HoursProperty, value);
    }

    // Minutes
    public static readonly BindableProperty MinutesProperty =
        BindableProperty.Create(
            nameof(Minutes),
            typeof(int),
            typeof(ProgressionPopupMenu),
            0,
            BindingMode.TwoWay,
            propertyChanged: OnMinutesChanged);
    public int Minutes
    {
        get => (int)GetValue(MinutesProperty);
        set => SetValue(MinutesProperty, value);
    }

    // Seconds
    public static readonly BindableProperty SecondsProperty =
        BindableProperty.Create(
            nameof(Seconds),
            typeof(int),
            typeof(ProgressionPopupMenu),
            0,
            BindingMode.TwoWay,
            propertyChanged: OnSecondsChanged);
    public int Seconds
    {
        get => (int)GetValue(SecondsProperty);
        set => SetValue(SecondsProperty,value);
    }
    
    // MaximumProgressSeconds
    public static readonly BindableProperty MaximumProgressSecondsProperty =
        BindableProperty.Create(
            nameof(MaximumProgressSeconds),
            typeof(double),
            typeof(ProgressionPopupMenu),
            0d,
            BindingMode.OneWay,
            propertyChanged: OnMaximumProgressChanged);
    public double MaximumProgressSeconds
    {
        get => (double)GetValue(MaximumProgressSecondsProperty);
        set => SetValue(MaximumProgressSecondsProperty, value);
    }
    #endregion

    #region Bindable Property Callbacks
    private static void OnMaximumProgressChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (ProgressionPopupMenu)bindable;
        control.UpdateLimits();
    }

    private static void OnHoursChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (ProgressionPopupMenu)bindable;
        control.UpdateMinuteOptions();
        control.UpdateSecondOptions();
        control.CheckCompleted();
    }
    private static void OnMinutesChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (ProgressionPopupMenu)bindable;
        control.UpdateSecondOptions();
        control.CheckCompleted();
    }   
    private static void OnSecondsChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (ProgressionPopupMenu)bindable;
        control.CheckCompleted();
    }
    #endregion

    #region Picker Limit Updates
    private void UpdateLimits()
    {
        int totalSeconds = (int)MaximumProgressSeconds;
        int maxHours = totalSeconds / 3600;

        HoursOptions.Clear();
        for (int i = 0; i <= maxHours; i++)
        {
            HoursOptions.Add(i);
        }

        if (Hours > maxHours)
            Hours = maxHours;

        UpdateMinuteOptions();
        UpdateSecondOptions();
    }

    private void UpdateMinuteOptions()
    {
        int totalSeconds = (int)MaximumProgressSeconds;
        int maxMinutes = 59;

        if (Hours == totalSeconds / 3600)
        {
            maxMinutes = (totalSeconds % 3600) / 60;
        }

        MinutesOptions.Clear();
        for (int i = 0; i <= maxMinutes; i++)
        {
            MinutesOptions.Add(i);
        }

        if (Minutes > maxMinutes)
            Minutes = maxMinutes;
    }
    private void UpdateSecondOptions()
    {
        int totalSeconds = (int)MaximumProgressSeconds;
        int maxSeconds = 59;

        if (Hours == totalSeconds / 3600 &&
            Minutes == (totalSeconds % 3600) / 60)
        {
            maxSeconds = totalSeconds % 60;
        }

        SecondsOptions.Clear();
        for (int i = 0; i <= maxSeconds; i++)
        {
            SecondsOptions.Add(i);
        }

        if (Seconds > maxSeconds)
            Seconds = maxSeconds;
    }
    #endregion

    #region Progress Data
    public ProgressUpdateData GetData()
    {
        var totalSeconds =
            Hours * 3600 +
            Minutes * 60 +
            Seconds;
        
        return new ProgressUpdateData
        {
            Status = CurrentStatus,
            Current = totalSeconds
        };
    }
    
    private void SetProgress(double seconds)
    {
        int totalSeconds = (int)seconds;
        
        Hours = totalSeconds / 3600;
        Minutes = (totalSeconds % 3600) / 60;
        Seconds = totalSeconds % 60;
    }
    #endregion    

    #region Progress Status connection
    private static void OnStatusChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (ProgressionPopupMenu)bindable;
        if ((WatchStatus)newValue == WatchStatus.Completed)
        {
            control.SetProgress(control.MaximumProgressSeconds);
        }
    }
    
    private void CheckCompleted()
    {
        var currentSeconds =
            Hours * 3600 +
            Minutes * 60 +
            Seconds;
        if (currentSeconds >= MaximumProgressSeconds)
        {
            CurrentStatus = WatchStatus.Completed;
        }
    }
    #endregion
}