using CalculatorAvalonia.Models;
using ReactiveUI; 
using System;
using System.Reactive;
using ReactiveUI.Avalonia;
using System.Runtime.InteropServices;
namespace CalculatorAvalonia.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private double _firstNumber;
    private double _secondNumber;
    private Operation _operation = Operation.Add;

    public double ShowResult
    {
        get => _secondNumber;
        set => this.RaiseAndSetIfChanged(ref _secondNumber, value);
    }

    public ReactiveCommand<int, Unit> AddNumberCommand { get; }
    public ReactiveCommand<Unit, Unit> RemoveLastNumberCommand { get; }
    public ReactiveCommand<Operation, Unit> ExecuteOperationCommand { get; }

    public MainWindowViewModel()
    {
        AddNumberCommand = ReactiveCommand.Create<int>(AddNumber, outputScheduler: AvaloniaScheduler.Instance);
        ExecuteOperationCommand = ReactiveCommand.Create<Operation>(ExecuteOperation, outputScheduler: AvaloniaScheduler.Instance);
        RemoveLastNumberCommand = ReactiveCommand.Create(RemoveLastNumber, outputScheduler: AvaloniaScheduler.Instance);
    }
    private void AddNumber(int value)
    {
           
        ShowResult = ShowResult * 10 + value;
    }

    public void Exit()
    {
        Environment.Exit(0);
    }

    public void Clear()
    {
        ShowResult = 0;
        _operation = Operation.Add;
        _firstNumber = 0;
    }

    public void RemoveLastNumber()
    {
        ShowResult /= 10;
    }
    private void ExecuteOperation(Operation operation)
    {
        switch (_operation)
        {
            case Operation.Add:
            {
                _firstNumber += _secondNumber;
                ShowResult = 0;
                break;
            }
            case Operation.Subtract:
            {
                _firstNumber -= _secondNumber;
                ShowResult = 0;
                break;
            }
            case Operation.Multiply:
            {
                _firstNumber *= _secondNumber;
                ShowResult = 0;
                break;
            }
            case Operation.Divide:
            {
                _firstNumber /= _secondNumber;
                ShowResult = 0;
                break;
            }
        }

        if (operation == Operation.Result)
        {
            ShowResult = _firstNumber;
            _operation = Operation.Add;
            _firstNumber = 0;
        }
        else
        {
            _operation = operation;
        }
    }
}