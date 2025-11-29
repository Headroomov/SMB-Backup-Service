using System;
using System.Collections.Generic;
using System.Text;

namespace SMBBackupService.ApplicationLayer.Models.Scheduling.Entities;

public sealed class Job
{
    private readonly Action _action;
    private readonly CancellationTokenSource _cancellationTokenSource;

    public Job(Action action)
    {
        _action = action;

        _cancellationTokenSource = new CancellationTokenSource();
    }

    public void Run(TimeSpan delay) => Task.Run(() => ExecuteAsync(delay));

    public async Task ExecuteAsync(TimeSpan delay)
    {
        await Task.Delay(delay, _cancellationTokenSource.Token);

        _action.Invoke();
    }
    
    public void Cancel() => _cancellationTokenSource.Cancel();
}
