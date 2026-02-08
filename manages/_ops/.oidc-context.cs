#!/usr/bin/env -S dotnet run --file
#:package Lestaly.General@0.151.0
using System.Text.Json.Serialization;
using Lestaly;

public partial class OidcClientContext(FileInfo file)
{
    public record OidcData(Uri Discover, Uri Authority, string ClientId, string ClientSecret);

    public async ValueTask SaveAsync(OidcData data, CancellationToken cancelToken = default)
    {
        var scrambler = file.CreateScrambler(context: file.FullName);
        await scrambler.ScrambleObjectAsync(data, OidcGenerationContext.Default.OidcData, cancelToken: cancelToken);
    }

    public async ValueTask<OidcData> LoadAsync(CancellationToken cancelToken = default)
    {
        var scrambler = file.CreateScrambler(context: file.FullName);
        var data = await scrambler.DescrambleObjectAsync(OidcGenerationContext.Default.OidcData, cancelToken: cancelToken);
        return data ?? throw new InvalidDataException("Cannot load oidc data");
    }

    [JsonSerializable(typeof(OidcData))]
    private partial class OidcGenerationContext : JsonSerializerContext;
}
