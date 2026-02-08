#!/usr/bin/env -S dotnet run --file
#:package Lestaly.General@0.151.0
#:include .oidc-context.cs
using Lestaly;

public static partial class VaultwardenContext
{
    public static FileInfo OidcAuthFile { get; } = ThisSource.RelativeFile(".vaultwarden-oidc.bin");

    public static ValueTask SaveOidcClientAsync(OidcClientContext.OidcData data, CancellationToken cancelToken = default)
        => new OidcClientContext(OidcAuthFile).SaveAsync(data, cancelToken);

    public static ValueTask<OidcClientContext.OidcData> LoadOidcClientAsync(CancellationToken cancelToken = default)
        => new OidcClientContext(OidcAuthFile).LoadAsync(cancelToken);

}
