using System.Text.Json.Serialization;
using singbox.GUI.Services;

namespace singbox.GUI.Serialization;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
    GenerationMode = JsonSourceGenerationMode.Metadata | JsonSourceGenerationMode.Serialization)]
[JsonSerializable(typeof(MainWindowState))]
[JsonSerializable(typeof(SingBoxDashboardServersState))]
[JsonSerializable(typeof(SingBoxDashboardServer))]
internal partial class Sing-boxGuiJsonContext : JsonSerializerContext;
