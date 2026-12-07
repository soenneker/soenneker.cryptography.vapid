[![](https://img.shields.io/nuget/v/soenneker.cryptography.vapid.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.cryptography.vapid/)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/soenneker.cryptography.vapid/build-and-test.yml?style=for-the-badge)](https://github.com/soenneker/soenneker.cryptography.vapid/actions/workflows/build-and-test.yml)
[![](https://img.shields.io/nuget/dt/soenneker.cryptography.vapid.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.cryptography.vapid/)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/soenneker.cryptography.vapid/codeql.yml?style=for-the-badge)](https://github.com/soenneker/soenneker.cryptography.vapid/actions/workflows/codeql.yml)

# ![](https://user-images.githubusercontent.com/4441470/224455560-91ed3ee7-f510-4041-a8d2-3fc093025112.png) Soenneker.Cryptography.Vapid
### Generates P-256 VAPID key pairs for Web Push.

## Installation

```
dotnet add package Soenneker.Cryptography.Vapid
```

## Usage

```csharp
using Soenneker.Cryptography.Vapid;

VapidKeyPair keys = VapidKeyGenerator.Generate();
```

Generate the pair once and persist it. Use `keys.PublicKey` as the application server key for push subscriptions. Keep `keys.PrivateKey` on the server to sign VAPID tokens for those subscriptions.
