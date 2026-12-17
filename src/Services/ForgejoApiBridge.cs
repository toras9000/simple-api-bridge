using System.Net.Http.Headers;
using Microsoft.Extensions.Options;

namespace simple_api_bridge.Services;

/// <summary>Forgejo から取得した情報</summary>
/// <param name="PublicRepos">公開リポジトリ数</param>
public record FoegejoBridgeInfo(long? PublicRepos);

/// <summary>Forgejo からのデータ取得サービス</summary>
public interface IForgejoApiBridge
{
    /// <summary>情報取得する</summary>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>Forgejo から取得したデータ</returns>
    public Task<FoegejoBridgeInfo?> GetInfoAsync(CancellationToken cancelToken);
}

/// <summary>Forgejo からのデータ取得サービス 実装</summary>
/// <param name="config">構成</param>
/// <param name="httpFactory">HTTPクライアントファクトリ</param>
public class ForgejoApiBridge(IOptions<AppConfig> config, IHttpClientFactory httpFactory) : IForgejoApiBridge
{
    /// <inheritdoc />
    public async Task<FoegejoBridgeInfo?> GetInfoAsync(CancellationToken cancelToken)
    {
        // クライアント生成
        using var http = httpFactory.CreateClient();
        http.DefaultRequestHeaders.Authorization = this.authHeader;

        // APIを呼び出して情報を取得
        var response = await http.GetAsync(this.searchRepoEp, cancelToken);

        // 応答ヘッダに総数が含まれるため、取り出しを試みる
        var totalCount = default(long?);
        if (response.IsSuccessStatusCode)
        {
            if (response.Headers.TryGetValues("x-total-count", out var values))
            {
                foreach (var value in values)
                {
                    if (long.TryParse(value, out var count))
                    {
                        totalCount = count;
                        break;
                    }
                }
            }
        }

        // 仲介したデータを返却
        var info = new FoegejoBridgeInfo(totalCount);
        return info;
    }

    /// <summary>認証ヘッダ情報</summary>
    private readonly AuthenticationHeaderValue authHeader = new("token", config.Value.Forgejo.Token);

    /// <summary>リポジトリ検索APIエンドポイント</summary>
    private readonly Uri searchRepoEp = makeApiEndpoint(config.Value.Forgejo.Url, "/repos/search?limit=1&private=false");

    /// <summary>APIエンドポイントURLを作成する</summary>
    /// <param name="serviceUrl">サービスURL</param>
    /// <param name="apiPath">APIパス</param>
    /// <returns>APIエンドポイントURL</returns>
    private static Uri makeApiEndpoint(Uri serviceUrl, string apiPath)
    {
        // APIベースパス
        const string ApiBasePath = "/api/v1";

        // APIベースパスなければ補完してURLを作る
        var baseUrl = serviceUrl.AbsoluteUri.AsSpan().TrimEnd('/');
        var relPath = apiPath.TrimStart('/');
        var epUrl = baseUrl.EndsWith(ApiBasePath) ? new Uri($"{baseUrl}/{relPath}") : new Uri($"{baseUrl}{ApiBasePath}/{relPath}");

        return epUrl;
    }
}
