using System.Text.Json.Serialization;
using singsbox.GUI.Services;

namespace singsbox.GUI.Serialization;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
    GenerationMode = JsonSourceGenerationMode.Metadata | JsonSourceGenerationMode.Serialization)]
[JsonSerializable(typeof(MainWindowState))]
[JsonSerializable(typeof(SingBoxDashboardServersState))]
[JsonSerializable(typeof(SingBoxDashboardServer))]
internal partial class SingSBoxGuiJsonContext : JsonSerializerContext;
