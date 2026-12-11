using System.Collections.Concurrent;
using System.Threading.Channels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AIAttentionDashboard;

/// <summary>Serves the dashboard HTML and tells open pages to reload on request.</summary>
internal sealed class DashboardServer : IAsyncDisposable
{
    private readonly WebApplication app;
    private readonly ConcurrentDictionary<Channel<string>, byte> listeners = new();
    private volatile PageSize? pageSize;
    private static readonly TimeSpan ReconnectWait = TimeSpan.FromSeconds(3);
    private long reloadingUntil;

    private DashboardServer(WebApplication app, int port)
    {
        this.app = app;
        Port = port;
    }

    public int Port { get; }

    public static async Task<DashboardServer> StartAsync(DashboardFiles files)
    {
        // Watching config files for changes is slow to set up on macOS, and the dashboard has no config to reload.
        var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions { Args = ["--hostBuilder:reloadConfigOnChange=false"] });
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        var app = builder.Build();

        DashboardServer? server = null;
        MapRoutes(app, files, () => server!);

        // Open event streams never end on their own, so end them, or shutdown waits for its drain timeout.
        app.Lifetime.ApplicationStopping.Register(() => server?.EndAllStreams());

        await app.StartAsync();
        var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        server = new DashboardServer(app, new Uri(address).Port);
        return server;
    }

    private static void MapRoutes(WebApplication app, DashboardFiles files, Func<DashboardServer> server)
    {
        app.MapGet("/", async context =>
        {
            files.EnsureHtmlExists();
            context.Response.ContentType = "text/html; charset=utf-8";
            await context.Response.WriteAsync(HtmlInjector.Inject(await File.ReadAllTextAsync(files.HtmlPath)));
        });
        app.MapGet("/ping", () => "pong");
        app.MapGet("/events", context => server().StreamEventsAsync(context));
        app.MapPost("/refresh", () => Results.Ok(server().Broadcast()));
        app.MapGet("/pages", () => Results.Ok(server().listeners.Count));
        MapSizeRoutes(app, server);
        app.MapPost("/stop", () =>
        {
            app.Lifetime.StopApplication();
            return Results.Ok();
        });
    }

    private static void MapSizeRoutes(WebApplication app, Func<DashboardServer> server)
    {
        app.MapPost("/size", (PageSize size) => server().pageSize = size);
        app.MapGet("/size", async () =>
        {
            await server().WaitForReloadingPagesAsync();
            return server().listeners.IsEmpty || server().pageSize is null
                ? Results.NotFound()
                : Results.Ok(server().pageSize);
        });
    }

    public Task WaitForShutdownAsync() => app.WaitForShutdownAsync();

    /// <returns>How many open pages were told to reload.</returns>
    private int Broadcast()
    {
        var count = 0;
        foreach (var listener in listeners.Keys)
        {
            if (listener.Writer.TryWrite("refresh"))
            {
                count++;
            }
        }
        if (count > 0)
        {
            Interlocked.Exchange(ref reloadingUntil, Environment.TickCount64 + (long)ReconnectWait.TotalMilliseconds);
        }
        return count;
    }

    /// <summary>Reloading pages briefly drop their event stream, so give them a moment to reconnect.</summary>
    private async Task WaitForReloadingPagesAsync()
    {
        while (listeners.IsEmpty && Environment.TickCount64 < Interlocked.Read(ref reloadingUntil))
        {
            await Task.Delay(25);
        }
    }

    private void EndAllStreams()
    {
        foreach (var listener in listeners.Keys)
        {
            listener.Writer.TryComplete();
        }
    }

    private async Task StreamEventsAsync(HttpContext context)
    {
        context.Response.ContentType = "text/event-stream";
        context.Response.Headers.CacheControl = "no-cache";
        var channel = Channel.CreateUnbounded<string>();
        listeners[channel] = 0;
        try
        {
            await context.Response.WriteAsync(": connected\n\n");
            await context.Response.Body.FlushAsync();
            await foreach (var name in channel.Reader.ReadAllAsync(context.RequestAborted))
            {
                await context.Response.WriteAsync($"event: {name}\ndata: {name}\n\n");
                await context.Response.Body.FlushAsync();
            }
        }
        catch (OperationCanceledException)
        {
            // The page closed its event stream; that is the normal way a listener leaves.
        }
        finally
        {
            listeners.TryRemove(channel, out _);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await app.StopAsync();
        await app.DisposeAsync();
    }
}
