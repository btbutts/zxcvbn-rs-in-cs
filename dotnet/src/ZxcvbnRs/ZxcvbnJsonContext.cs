using System.Text.Json.Serialization;

namespace ZxcvbnRsCs;

[JsonSerializable(typeof(ZxcvbnResult))]
internal sealed partial class ZxcvbnJsonContext : JsonSerializerContext;
