using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace NhanVienRealtime.Components;

public abstract class HubPage : ComponentBase, IAsyncDisposable
{
    [Inject] protected NavigationManager Nav { get; set; } = default!;
    protected HubConnection Hub { get; private set; } = default!;
    protected bool Ready => Hub?.State == HubConnectionState.Connected;
    protected string? Error { get; set; }
    protected bool Busy { get; private set; }
    private bool disposed;
    protected abstract void Subscribe();
    protected virtual Task Reload() => Task.CompletedTask;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;
        Hub = new HubConnectionBuilder().WithUrl(Nav.ToAbsoluteUri("/nhanvien-hub"))
            .WithAutomaticReconnect().Build();
        Subscribe();
        Hub.Reconnecting += _ => Render(() => Error = "Đang kết nối lại…");
        Hub.Closed += _ => Render(() => Error = "Mất kết nối. Tải lại trang để kết nối.");
        Hub.Reconnected += _ => InvokeAsync(async () =>
        {
            if (disposed) return;
            Error = null;
            await Run(Reload);
        });
        await Run(async () => { await Hub.StartAsync(); await Reload(); });
    }

    protected Task Render(Action update) => InvokeAsync(() =>
    {
        if (disposed) return;
        update();
        StateHasChanged();
    });

    protected async Task Run(Func<Task> action)
    {
        Error = null;
        try { await action(); }
        catch (Exception ex) { Error = "Không hoàn tất thao tác. " + ex.Message; }
        if (!disposed) await InvokeAsync(StateHasChanged);
    }

    protected async Task Submit(Func<Task> action)
    {
        if (!Ready || Busy) return;
        Busy = true;
        try { await Run(action); }
        finally { Busy = false; }
    }

    public async ValueTask DisposeAsync()
    {
        disposed = true;
        if (Hub is not null) await Hub.DisposeAsync();
    }
}
