using System;
using System.IO;

namespace sing-box.Core.Utilities;

public static class PathHelper
{
    public const string PortableMarkerFileName = ".sing-box_portable_data";

    public static string GetRoamingAppDataPath()
        => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Sing-box");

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
