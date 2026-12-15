using System.Text.Json.Serialization;
using sing-box.GUI.Services;

namespace sing-box.GUI.Serialization;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
    GenerationMode = JsonSourceGenerationMode.Metadata | JsonSourceGenerationMode.Serialization)]
[JsonSerializable(typeof(MainWindowState))]
[JsonSerializable(typeof(SingBoxDashboardServersState))]
[JsonSerializable(typeof(SingBoxDashboardServer))]
internal partial class Sing-boxGuiJsonContext : JsonSerializerContext;
