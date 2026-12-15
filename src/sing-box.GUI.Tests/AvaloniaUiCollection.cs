using Xunit;

namespace singbox.GUI.Tests;

// Avalonia initialization owns process-global URI parsers and render services.
[CollectionDefinition("Avalonia UI", DisableParallelization = true)]
public sealed class AvaloniaUiCollection;
