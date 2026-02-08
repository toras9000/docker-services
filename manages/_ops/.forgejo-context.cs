#!/usr/bin/env -S dotnet run --file
#:package Lestaly.General@0.151.0
#:include .oidc-context.cs
using System.Text.Json.Serialization;
using Lestaly;

public static partial class ForgejoContext
{
    public record ApiAccess(string Token);

    public static FileInfo OidcAuthFile { get; } = ThisSource.RelativeFile(".forgejo-oidc.bin");

    public static FileInfo AdminApiTokenFile { get; } = ThisSource.RelativeFile(".forgejo-token.bin");

    public static ValueTask SaveOidcClientAsync(OidcClientContext.OidcData data, CancellationToken cancelToken = default)
        => new OidcClientContext(OidcAuthFile).SaveAsync(data, cancelToken);

    public static ValueTask<OidcClientContext.OidcData> LoadOidcClientAsync(CancellationToken cancelToken = default)
        => new OidcClientContext(OidcAuthFile).LoadAsync(cancelToken);

    public static async ValueTask SaveAdminTokenAsync(ApiAccess data, CancellationToken cancelToken = default)
    {
        var scrambler = AdminApiTokenFile.CreateScrambler(context: AdminApiTokenFile.FullName);
        await scrambler.ScrambleObjectAsync(data, ForgejoGenerationContext.Default.ApiAccess, cancelToken: cancelToken);
    }

    public static async ValueTask<ApiAccess> LoadAdminTokenAsync(CancellationToken cancelToken = default)
    {
        var scrambler = AdminApiTokenFile.CreateScrambler(context: AdminApiTokenFile.FullName);
        var data = await scrambler.DescrambleObjectAsync(ForgejoGenerationContext.Default.ApiAccess, cancelToken: cancelToken);
        return data ?? throw new InvalidDataException("Cannot load token data");
    }

    [JsonSerializable(typeof(ApiAccess))]
    private partial class ForgejoGenerationContext : JsonSerializerContext { }
}
