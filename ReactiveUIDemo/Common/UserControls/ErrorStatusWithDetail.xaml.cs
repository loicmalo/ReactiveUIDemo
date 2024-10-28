using System.Windows;
using System.Windows.Controls.Primitives;
using ReactiveUIDemo.Common.Exceptions;
using ReactiveUIDemo.Common.Helpers;

namespace ReactiveUIDemo.Common.UserControls;

public partial class ErrorStatusWithDetails
{
    public static readonly DependencyProperty ErrorStatusMessageProperty = DependencyProperty.Register(
        nameof(ErrorStatusMessage), typeof(string),
        typeof(ErrorStatusWithDetails)
    );
    
    public string ErrorStatusMessage
    {
        get => (string)GetValue(ErrorStatusMessageProperty);
        set => SetValue(ErrorStatusMessageProperty, value);
    }
    
    public static readonly DependencyProperty ExceptionDetailsProperty = DependencyProperty.Register(
        nameof(ExceptionDetails), typeof(ExceptionWithTimeStampModel),
        typeof(ErrorStatusWithDetails)
    );
    
    public ExceptionWithTimeStampModel ExceptionDetails
    {
        get => (ExceptionWithTimeStampModel)GetValue(ExceptionDetailsProperty);
        set => SetValue(ExceptionDetailsProperty, value);
    }
    
    public ErrorStatusWithDetails()
    {
        InitializeComponent();
    }

    private void ExceptionDetailsLink_OnClick(object sender, RoutedEventArgs e)
    {
        new CalloutControlHelper()
            .ShowError(TryFindResource("ExceptionWithTimeStampCalloutTemplate") as DataTemplate,
                ExceptionDetailsText, ExceptionDetails, placementMode: 
                PlacementMode.Top,
                maxWidth:400, maxHeight:400);
    }
}