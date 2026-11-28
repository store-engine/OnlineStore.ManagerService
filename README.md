# OnlineStore.ManagerService

To create https support into the docker container follow this steps:

dotnet dev-certs https --clean
dotnet dev-certs https -ep "$env:USERPROFILE\.aspnet\https\aspnetapp.pfx"  -p $CREDENTIAL_PLACEHOLDER$
dotnet dev-certs https --trust


In the preceding commands, replace $CREDENTIAL_PLACEHOLDER$ with a password.

This password is used to protect the certificate�s private key. The preceding commands create a self-signed certificate and trust it on the local machine. The certificate is stored in the user profile folder. The certificate is used by the Kestrel web server to enable HTTPS. The certificate is trusted on the local machine to avoid certificate warnings in the browser.
original articles - https://docs.microsoft.com/en-us/aspnet/core/security/enforcing-ssl?view=aspnetcore-5.0&tabs=visual-studio
 - https://learn.microsoft.com/en-us/aspnet/core/security/docker-compose-https?view=aspnetcore-9.0&form=MG0AV3

## NuGet Authentication

This project uses private NuGet packages from GitHub Packages (`OnlineStore.CommonComponent*`). 

### Local Development (Visual Studio / Visual Studio Code)

For Visual Studio or local development, you need to configure credentials for the `onlinestore-github` package source:

1. Create a GitHub Personal Access Token (PAT) with `read:packages` scope at https://github.com/settings/tokens/new

2. **Option A: Using Visual Studio NuGet Package Manager**
   - Go to Tools → Options → NuGet Package Manager → Package Sources
   - Select `onlinestore-github` source
   - Click the "..." button next to it
   - Enter your GitHub username and PAT as the password
   - Click OK to save

3. **Option B: Using NuGet CLI**
   ```powershell
   dotnet nuget update source onlinestore-github --username YOUR_GITHUB_USERNAME --password YOUR_GITHUB_PAT --store-password-in-clear-text
   ```

4. **Option C: Using GitHub CLI (recommended)**
   ```powershell
   dotnet nuget update source onlinestore-github --username YOUR_GITHUB_USERNAME --password $(gh auth token) --store-password-in-clear-text
   ```

### CI/CD

CI workflows (GitHub Actions) automatically configure NuGet credentials before building using `dotnet nuget update source` with the built-in `GITHUB_TOKEN` and workflow `packages: read` permission. The `NuGet.config` file in the repository is intentionally kept clean (no hardcoded credentials) and credentials are injected at build time in CI only.

## Tests

From repository root:

```powershell
dotnet restore OnlineStore.ManagerService/OnlineStore.ManagerService.sln
dotnet test OnlineStore.ManagerService/OnlineStore.ManagerService.sln
```

Run only unit tests:

```powershell
dotnet test OnlineStore.ManagerService/tests/OnlineStore.ManagerService.UnitTests/OnlineStore.ManagerService.UnitTests.csproj
```

Run only integration tests (starts PostgreSQL Testcontainer automatically):

```powershell
dotnet test OnlineStore.ManagerService/tests/OnlineStore.ManagerService.IntegrationTests/OnlineStore.ManagerService.IntegrationTests.csproj
```