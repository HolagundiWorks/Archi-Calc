using Microsoft.UI.Xaml;

namespace ArchiCalc;

public partial class App : Microsoft.UI.Xaml.Application
{
    private CalculatorWindow? calculator;

    public App() => InitializeComponent();

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        calculator = new CalculatorWindow();
        calculator.Closed += (_, _) => Exit();
        calculator.Activate();
    }
}
