using System.Net.Http.Headers;
using Microsoft.Extensions.Options;

namespace simple_api_bridge.Services;

/// <summary>BookStack から取得した情報</summary>
/// <param name="Books">ブック数</param>
/// <param name="Pages">ページ数</param>
public record BookStackBridgeInfo(long? Books, long? Pages);

/// <summary>BookStack からのデータ取得サービス</summary>
public interface IBookStackApiBridge
{
    /// <summary>情報取得する</summary>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>BookStack から取得したデータ</returns>
    public Task<BookStackBridgeInfo?> GetInfoAsync(CancellationToken cancelToken);
}

/// <summary>BookStack からのデータ取得サービス 実装</summary>
/// <param name="config">構成</param>
/// <param name="httpFactory">HTTPクライアントファクトリ</param>
public class BookStackApiBridge(IOptions<AppConfig> config, IHttpClientFactory httpFactory) : IBookStackApiBridge
{
    /// <inheritdoc />
    public async Task<BookStackBridgeInfo?> GetInfoAsync(CancellationToken cancelToken)
    {
        // クライアント生成
        using var http = httpFactory.CreateClient();
        http.DefaultRequestHeaders.Authorization = this.authHeader;

        // ブック数取得
        var bookCount = default(long?);
        var rspBooks = await http.GetAsync(this.booksEp, cancelToken);
        if (rspBooks.IsSuccessStatusCode)
        {
            var list = await rspBooks.Content.ReadFromJsonAsync<ListResponse>(cancelToken);
            bookCount = list?.total;
        }

        // ページ数取得
        var pageCount = default(long?);
        var rspPages = await http.GetAsync(this.pagesEp, cancelToken);
        if (rspPages.IsSuccessStatusCode)
        {
            var list = await rspPages.Content.ReadFromJsonAsync<ListResponse>(cancelToken);
            pageCount = list?.total;
        }

        // 仲介したデータを返却
        var info = new BookStackBridgeInfo(bookCount, pageCount);
        return info;
    }

    /// <summary>リスト取得応答データの必要な部分を表すデータ型</summary>
    /// <param name="total">総数</param>
    private record ListResponse(long total);

    /// <summary>認証ヘッダ情報</summary>
    private readonly AuthenticationHeaderValue authHeader = new("Token", $"{config.Value.BookStack.TokenId}:{config.Value.BookStack.TokenSecret}");

    /// <summary>ブック一覧取得APIエンドポイント</summary>
    private readonly Uri booksEp = makeApiEndpoint(config.Value.Forgejo.Url, "/books?count=1");

    /// <summary>ページ一覧取得APIエンドポイント</summary>
    private readonly Uri pagesEp = makeApiEndpoint(config.Value.Forgejo.Url, "/pages?count=1");

    /// <summary>APIエンドポイントURLを作成する</summary>
    /// <param name="serviceUrl">サービスURL</param>
    /// <param name="apiPath">APIパス</param>
    /// <returns>APIエンドポイントURL</returns>
    private static Uri makeApiEndpoint(Uri serviceUrl, string apiPath)
    {
        // APIベースパス
        const string ApiBasePath = "/api";

        // APIベースパスなければ補完してURLを作る
        var baseUrl = serviceUrl.AbsoluteUri.AsSpan().TrimEnd('/');
        var relPath = apiPath.TrimStart('/');
        var epUrl = baseUrl.EndsWith(ApiBasePath) ? new Uri($"{baseUrl}/{relPath}") : new Uri($"{baseUrl}{ApiBasePath}/{relPath}");
        return epUrl;
    }
}
