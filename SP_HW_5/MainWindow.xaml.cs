using System.Windows;

namespace Lesson5.Desktop;

public partial class MainWindow : Window
{
    private CancellationTokenSource? _cancellationTokenSource;
    private CancellationTokenSource? _differenceCancellationTokenSource;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void SumButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ulong.TryParse(Number.Text, out ulong number))
        {
            MessageBox.Show("введите корректное число");
            return;
        }

        _cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = _cancellationTokenSource.Token;

        ChangeStatusControlElements();
        ThreadPool.QueueUserWorkItem(_ => CalculateSum(number, cancellationToken));
    }

    private void DifferenceButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ulong.TryParse(Number.Text, out ulong number1))
        {
            MessageBox.Show("введите корректное первое число");
            return;
        }

        if (!ulong.TryParse(Number2.Text, out ulong number2))
        {
            MessageBox.Show("введите корректное второе число");
            return;
        }

        _differenceCancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = _differenceCancellationTokenSource.Token;

        ChangeStatusControlElements();
        ThreadPool.QueueUserWorkItem(_ => CalculateDifference(number1, number2, cancellationToken));
    }

    private void CalculateSum(ulong number, CancellationToken cancellationToken)
    {
        try
        {
            ulong sum = 0;
            for (ulong i = 1; i <= number; i++)
            {
                sum += i;
                cancellationToken.ThrowIfCancellationRequested();
            }

            Application.Current.Dispatcher.Invoke(() =>
            {
                Result.Text = sum.ToString();
            });
        }
        catch (OperationCanceledException)
        {
            MessageBox.Show("Операция суммы успешно отменена");
        }
        finally
        {
            Application.Current.Dispatcher.Invoke(ChangeStatusControlElements);
        }

        SomeAction(new SomeClass1());
        SomeAction(new SomeClass2());
    }

    private void CalculateDifference(ulong number1, ulong number2, CancellationToken cancellationToken)
    {
        try
        {
            long difference;

            var task1 = Task.Run(() => {
                Thread.Sleep(100);
                return number1;
            }, cancellationToken);

            var task2 = Task.Run(() => {
                Thread.Sleep(100);
                return number2;
            }, cancellationToken);

            Task.WaitAll([task1, task2], cancellationToken);

            difference = (long)task1.Result - (long)task2.Result;

            Application.Current.Dispatcher.Invoke(() =>
            {
                DifferenceResult.Text = difference.ToString();
            });

            cancellationToken.ThrowIfCancellationRequested();
        }
        catch (OperationCanceledException)
        {
            MessageBox.Show("Операция разности успешно отменена");
        }
        catch (AggregateException ex)
        {
            if (ex.InnerException is OperationCanceledException)
            {
                MessageBox.Show("Операция разности успешно отменена");
            }
            else
            {
                MessageBox.Show($"Ошибка при вычислении разности: {ex.Message}");
            }
        }
        finally
        {
            Application.Current.Dispatcher.Invoke(ChangeStatusControlElements);
        }
    }

    private void SomeAction(AbstractSomeClass abstractSomeClass)
    {
        abstractSomeClass.Foo();
    }

    abstract class AbstractSomeClass
    {
        public abstract void Foo();
    }

    class SomeClass1 : AbstractSomeClass
    {
        public override void Foo()
        {
        }
    }

    class SomeClass2 : AbstractSomeClass
    {
        public override void Foo()
        {
        }
    }

    private void ChangeStatusControlElements()
    {
        Number.IsEnabled = !Number.IsEnabled;
        Number2.IsEnabled = !Number2.IsEnabled;
        SumButton.IsEnabled = !SumButton.IsEnabled;
        DifferenceButton.IsEnabled = !DifferenceButton.IsEnabled;
        CancellationSumButton.IsEnabled = !CancellationSumButton.IsEnabled;
    }

    private void CancellationSumButton_Click(object sender, RoutedEventArgs e)
    {
        _cancellationTokenSource?.Cancel();
        _differenceCancellationTokenSource?.Cancel();
    }
}