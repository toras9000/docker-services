#!/usr/bin/env -S dotnet run --file
#:package Schick.Keycloak.RestApiClient@26.8.2
using FS.Keycloak.RestApiClient.Authentication.Flow;

public class KeycloakService
{
    public PasswordGrantFlow Credential { get; } = new PasswordGrantFlow
    {
        KeycloakUrl = "https://keycloak.myserver.home",
        UserName = "keycloak-admin",
        Password = "admin-password"
    };
}
