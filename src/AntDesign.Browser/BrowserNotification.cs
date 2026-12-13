using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using System.Collections.Concurrent;

namespace AntDesign.Browser;

public sealed record BrowserNotificationOpenArgs(string Title,string? Body=null,string? Tag=null,double? Duration=null,
    Func<Func<Task>,Task>? OnClick=null,Func<Task>? OnClose=null,Func<Task>? OnError=null,Func<Task>? OnShow=null,
    string? Icon=null,string? Lang=null,string? Dir=null,bool? Silent=null,bool? RequireInteraction=null);

/// <summary>Own one instance per interactive page or circuit. Permission is requested only by RequestPermissionAsync.</summary>
public sealed class BrowserNotification(IServiceProvider services):IAsyncDisposable
{
    private readonly IJSRuntime js=services.GetRequiredService<IJSRuntime>();
    private readonly string owner=Guid.NewGuid().ToString("N");
    private readonly ConcurrentDictionary<string,BrowserNotificationOpenArgs> pending=new();
    private Task<IJSObjectReference>? import;
    private DotNetObjectReference<BrowserNotification>? reference;
    private bool disposed;
    public string Permission {get;private set;}="denied";
    private async Task<IJSObjectReference> Module()
    {
        ObjectDisposedException.ThrowIf(disposed,this);
        try { return await (import??=js.InvokeAsync<IJSObjectReference>("import","./_content/AntDesign.Browser/notification.js").AsTask()); }
        catch { import=null; throw; }
    }
    private async Task<string> CheckPermission(string method)
    {
        try { return Permission=await (await Module()).InvokeAsync<string>(method); }
        catch(JSDisconnectedException) { return Permission="denied"; }
    }
    public Task<string> GetPermissionAsync()=>CheckPermission("permission");
    public Task<string> RequestPermissionAsync()=>CheckPermission("requestPermission");
    public async Task<(string Permission,BrowserNotification Api)> UseNotificationAsync()=>(await GetPermissionAsync(),this);
    public async Task<bool> OpenAsync(BrowserNotificationOpenArgs args)
    {
        if(await GetPermissionAsync()!="granted"||disposed)return false;
        var module=await Module();
        string id=Guid.NewGuid().ToString("N");
        pending[id]=args;
        reference??=DotNetObjectReference.Create(this);
        try
        {
            if(await module.InvokeAsync<bool>("open",owner,id,reference,args.Title,args.Body,args.Tag,args.Duration,
                args.Icon,args.Lang,args.Dir,args.Silent,args.RequireInteraction))return true;
        }
        catch(JSException)
        {
            if(pending.TryRemove(id,out _)&&args.OnError!=null)await args.OnError();
            return false;
        }
        pending.TryRemove(id,out _);
        return false;
    }
    public async Task CloseAsync(string[]? tags=null)
    {
        try { if(import!=null&&!disposed)await (await import).InvokeVoidAsync("close",owner,tags); }
        catch(JSDisconnectedException){pending.Clear();}
    }
    private async Task CloseOne(string id)
    {
        try { if(!disposed&&pending.ContainsKey(id))await (await Module()).InvokeVoidAsync("closeOne",owner,id); }
        catch(JSDisconnectedException){pending.Clear();}
    }
    [JSInvokable]
    public Task Dispatch(string id,string kind)
    {
        if(disposed||!pending.TryGetValue(id,out var args))return Task.CompletedTask;
        if((kind is "error" or "close")&&!pending.TryRemove(id,out _))return Task.CompletedTask;
        return (kind switch{
            "show"=>args.OnShow?.Invoke(),"click"=>args.OnClick?.Invoke(()=>CloseOne(id)),
            "close"=>args.OnClose?.Invoke(),"error"=>args.OnError?.Invoke(),_=>null
        })??Task.CompletedTask;
    }
    public async ValueTask DisposeAsync()
    {
        if(disposed)return;
        disposed=true;
        pending.Clear();
        try
        {
            if(import!=null&&reference!=null)await (await import).InvokeVoidAsync("dispose",owner);
            if(import!=null)await (await import).DisposeAsync();
        }
        catch(JSDisconnectedException){}
        finally{reference?.Dispose();}
    }
}
