using System;
using System.IO;

namespace singbox.Core.Utilities;

public static class PathHelper
{
    public const string PortableMarkerFileName = ".singbox_portable_data";

    public static string GetRoamingAppDataPath()
        => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SingBox");

    public static string GetAppDataPath()
    {
        var exeDirectory = AppDomain.CurrentDomain.BaseDirectory;
        var markerPath = Path.Combine(exeDirectory, PortableMarkerFileName);

        if (File.Exists(markerPath))
        {
            return exeDirectory;
        }

        return GetRoamingAppDataPath();
    }
}
