namespace simple_api_bridge;

/// <summary>Forgejo 連携設定</summary>
/// <param name="Url">Forgejo サービスURL</param>
/// <param name="Token">APIトークン</param>
public record ForgejoConfig(Uri Url, string Token);

/// <summary>BookStack 連携設定</summary>
/// <param name="Url">BookStack サービスURL</param>
/// <param name="Token">APIトークン(トークンIDとシークレットを:で連結したもの)</param>
public record BookStackConfig(Uri Url, string TokenId, string TokenSecret);

/// <summary>アプリケーション設定</summary>
/// <param name="Forgejo">Forgejo 連携設定</param>
/// <param name="BookStack">BookStack 連携設定</param>
public record AppConfig(ForgejoConfig Forgejo, BookStackConfig BookStack);
