using System;
using System.IO;

namespace singsbox.Core.Utilities;

public static class PathHelper
{
    public const string PortableMarkerFileName = ".singsbox_portable_data";

    public static string GetRoamingAppDataPath()
        => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SingSBox");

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
