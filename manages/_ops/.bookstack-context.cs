#!/usr/bin/env -S dotnet run --file
#:package Lestaly.General@0.151.0
#:include .oidc-context.cs
using System.Text.Json.Serialization;
using Lestaly;

public static partial class BookStackContext
{
    public record ApiToken(string ID, string Secret);

    public static FileInfo OidcAuthFile { get; } = ThisSource.RelativeFile(".bookstack-oidc.bin");

    public static FileInfo AdminApiTokenFile { get; } = ThisSource.RelativeFile(".bookstack-token.bin");

    public static ValueTask SaveOidcClientAsync(OidcClientContext.OidcData data, CancellationToken cancelToken = default)
        => new OidcClientContext(OidcAuthFile).SaveAsync(data, cancelToken);

    public static ValueTask<OidcClientContext.OidcData> LoadOidcClientAsync(CancellationToken cancelToken = default)
        => new OidcClientContext(OidcAuthFile).LoadAsync(cancelToken);

    public static async ValueTask SaveAdminTokenAsync(ApiToken data, CancellationToken cancelToken = default)
    {
        var scrambler = AdminApiTokenFile.CreateScrambler(context: AdminApiTokenFile.FullName);
        await scrambler.ScrambleObjectAsync(data, BookStackGenerationContext.Default.ApiToken, cancelToken: cancelToken);
    }

    public static async ValueTask<ApiToken> LoadAdminTokenAsync(CancellationToken cancelToken = default)
    {
        var scrambler = AdminApiTokenFile.CreateScrambler(context: AdminApiTokenFile.FullName);
        var data = await scrambler.DescrambleObjectAsync(BookStackGenerationContext.Default.ApiToken, cancelToken: cancelToken);
        return data ?? throw new InvalidDataException("Cannot load token data");
    }

    [JsonSerializable(typeof(ApiToken))]
    private partial class BookStackGenerationContext : JsonSerializerContext { }

}
