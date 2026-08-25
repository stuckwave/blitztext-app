namespace SpeakITWindows.Services;

public sealed class SingleInstanceService : IDisposable
{
    private readonly Mutex _mutex;
    private readonly EventWaitHandle _activationEvent;
    private readonly RegisteredWaitHandle? _activationWait;

    public SingleInstanceService(Action activationRequested, string instanceId = "central-ai.speak-IT")
    {
        _activationEvent = new EventWaitHandle(false, EventResetMode.AutoReset, $@"Local\{instanceId}.Activate");
        _mutex = new Mutex(true, $@"Local\{instanceId}.SingleInstance", out var createdNew);
        IsPrimary = createdNew;
        if (IsPrimary)
        {
            _activationWait = ThreadPool.RegisterWaitForSingleObject(
                _activationEvent,
                (_, timedOut) => { if (!timedOut) activationRequested(); },
                null,
                Timeout.Infinite,
                executeOnlyOnce: false);
        }
    }

    public bool IsPrimary { get; }

    public void NotifyPrimaryInstance() => _activationEvent.Set();

    public void Dispose()
    {
        _activationWait?.Unregister(null);
        _activationEvent.Dispose();
        if (IsPrimary)
        {
            try { _mutex.ReleaseMutex(); }
            catch (ApplicationException) { }
        }
        _mutex.Dispose();
    }
}
