# HSuite.MusicPlayerH.Protocol.V1

Developer preview 2.0.0-preview.1 of the Windows-only **legacy v1 local command protocol** used by the standalone Music Player H 2.0.0. This is a reusable .NET library, not the player or an installer. It contains the existing H.Core library only, no VLC runtime or user files.

Use from a .NET 10 Windows project only when integrating with the standalone v1 service. The newer integrated H Suite 2.2.0 uses a different protocol and must not be assumed compatible.

```csharp
using H.Core;
bool permitted = Bus.Valid(music: true, (byte)ActionCode.Toggle);
```

The Bus reads the current user's companion preference and validates fixed command bytes. Communication is opt-in and same-user only, not a remote control API. Do not send untrusted or arbitrary commands. No media metadata or file paths are part of this protocol.

Registry package access is subject to the repository owner's configured GitHub Packages permissions. The package does not add any new license terms; consult the existing repository documentation and the owner for rights or redistribution questions.
