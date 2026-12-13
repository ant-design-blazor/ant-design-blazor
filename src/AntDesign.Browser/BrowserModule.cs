using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace AntDesign.Browser;

/// <summary>Own one module per interactive component, and release its callbacks on disposal.</summary>
public sealed class BrowserModule : IAsyncDisposable
{
    private readonly IJSObjectReference module;
    private DotNetObjectReference<BrowserModule>? callbacks;
    private Func<int,Task>? resize;
    private Func<string,string,long,string,Task<bool>>? begin;
    private Func<string,string,double,string?,string?,Task>? report;
    private BrowserModule(IJSObjectReference module) => this.module=module;

    private static async ValueTask<BrowserModule?> Load(IServiceProvider services,string name)
    {
        try
        {
            var js=services.GetRequiredService<IJSRuntime>();
            var instance=await js.InvokeAsync<IJSObjectReference>("import","./_content/AntDesign.Browser/"+name+".js");
            return instance is null ? null : new(instance);
        }
        catch(JSDisconnectedException){return null;}
    }
    public static ValueTask<BrowserModule?> Forms(IServiceProvider services)=>Load(services,"form");
    public static ValueTask<BrowserModule?> Layout(IServiceProvider services)=>Load(services,"layout");
    public static ValueTask<BrowserModule?> Editor(IServiceProvider services)=>Load(services,"chat");
    public static ValueTask<BrowserModule?> Uploads(IServiceProvider services)=>Load(services,"attachments");
    public static async ValueTask CopyAsync(IServiceProvider services,string text)
    {
        try { await services.GetRequiredService<IJSRuntime>().InvokeVoidAsync("navigator.clipboard.writeText",text); }
        catch(JSDisconnectedException e){throw new JSException("Clipboard unavailable",e);}
    }
    public static async ValueTask<bool> RemoveUploadAsync(IServiceProvider services,string endpoint,string id,string token)
    {
        await using var api=await Uploads(services);
        if(api is null)return false;
        try { return await api.module.InvokeAsync<bool>("removeUpload",endpoint,id,token); }
        catch(JSDisconnectedException){return false;}
    }
    private async ValueTask Call(string name,params object?[] args)
    {
        try { await module.InvokeVoidAsync(name,args); }
        catch(JSDisconnectedException){}
    }
    public ValueTask FocusField(ElementReference form,string? path)=>Call("focusField",form,path);
    public ValueTask SetPanel(ElementReference panel,bool open,ElementReference? trigger,bool maskClosable)=>Call("setPanel",panel,open,trigger,maskClosable);
    public ValueTask Watch(string id,Func<int,Task> handler)
    {
        resize=handler;
        return Call("watch",id,callbacks??=DotNetObjectReference.Create(this));
    }
    [JSInvokable] public Task Resize(int size)=>resize?.Invoke(size)??Task.CompletedTask;
    public ValueTask Stop(string id)=>Call("stop",id);
    public ValueTask Attach(ElementReference input,long revision)=>Call("attach",input,revision);
    public ValueTask Sync(ElementReference input,long revision,string text)=>Call("sync",input,revision,text);
    public ValueTask Track(ElementReference list)=>Call("track",list);
    public ValueTask Scroll(ElementReference list,string? key,string behavior)=>Call("scroll",list,key,behavior);
    public ValueTask AttachUploads(ElementReference root,Func<string,string,long,string,Task<bool>> onBegin,
        Func<string,string,double,string?,string?,Task> onReport)
    {
        begin=onBegin;
        report=onReport;
        return Call("attach",root,callbacks??=DotNetObjectReference.Create(this));
    }
    [JSInvokable] public Task<bool> BeginUpload(string id,string name,long size,string type)=>
        begin?.Invoke(id,name,size,type)??Task.FromResult(false);
    [JSInvokable] public Task ReportUpload(string id,string status,double percent,string? response,string? url)=>
        report?.Invoke(id,status,percent,response,url)??Task.CompletedTask;
    public ValueTask Release(ElementReference root,string id)=>Call("release",root,id);
    public ValueTask Select(ElementReference root,string? accept,bool? multiple)=>Call("select",root,accept,multiple);
    public ValueTask Retry(ElementReference root,string id)=>Call("retry",root,id);
    public ValueTask Detach(ElementReference root)=>Call("detach",root);
    public async ValueTask<string?> Read(ElementReference root,string id)
    {
        try {return await module.InvokeAsync<string?>("read",root,id);}
        catch(JSDisconnectedException){return null;}
    }
    public async ValueTask DisposeAsync()
    {
        callbacks?.Dispose();
        try {await module.DisposeAsync();}
        catch(JSDisconnectedException){}
    }
}
