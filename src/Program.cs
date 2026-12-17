using simple_api_bridge;
using simple_api_bridge.Services;

// アプリ構成
var builder = WebApplication.CreateBuilder(args);

// 構成登録
builder.Services.AddOptions<AppConfig>().Bind(builder.Configuration.GetSection("AppConfig")).ValidateOnStart();

// サービス登録
builder.Services.AddHttpClient();
builder.Services.AddSingleton<IForgejoApiBridge, ForgejoApiBridge>();
builder.Services.AddSingleton<IBookStackApiBridge, BookStackApiBridge>();


// アプリインスタンス構築
var app = builder.Build();

// エンドポイント定義

app.MapGet("/forgejo", async (IForgejoApiBridge forgejo, CancellationToken breaker) =>
{
    var info = await forgejo.GetInfoAsync(breaker);
    return Results.Ok(info);
});

app.MapGet("/bookstack", async (IBookStackApiBridge bookstack, CancellationToken breaker) =>
{
    var info = await bookstack.GetInfoAsync(breaker);
    return Results.Ok(info);
});

// 開始
await app.RunAsync();
