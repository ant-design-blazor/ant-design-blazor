using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace AntDesign.Browser;

public sealed class BrowserRenderer : IAsyncDisposable
{
    private readonly IJSObjectReference module;
    private BrowserRenderer(IJSObjectReference instance)=>module=instance;
    public static async Task<BrowserRenderer?> Load(IServiceProvider services)
    {
        try
        {
            var js=services.GetRequiredService<IJSRuntime>();
            var instance=await js.InvokeAsync<IJSObjectReference>("import","./_content/AntDesign.Browser.Rendering/markdown.js");
            return instance is null?null:new(instance);
        }
        catch(JSDisconnectedException){return null;}
    }
    public async ValueTask<bool> Highlight(ElementReference output,string source,string? lang,bool light)
    {
        try{return await module.InvokeAsync<bool>("highlight",output,source,lang,light);}
        catch(JSDisconnectedException){return false;}
    }
    public async ValueTask<bool> Diagram(ElementReference output,string source,string theme)
    {
        try{return await module.InvokeAsync<bool>("diagram",output,source,theme);}
        catch(JSDisconnectedException){return false;}
    }
    public async ValueTask Download(ElementReference output)
    {
        try{await module.InvokeVoidAsync("download",output);}catch(JSDisconnectedException){}
    }
    public async ValueTask Stop(ElementReference output)
    {
        try{await module.InvokeVoidAsync("stop",output);}catch(JSDisconnectedException){}
    }
    public async ValueTask DisposeAsync()
    {
        try{await module.DisposeAsync();}catch(JSDisconnectedException){}
    }
}
