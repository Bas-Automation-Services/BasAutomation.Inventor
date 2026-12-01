using System.Runtime.InteropServices;

// ReSharper disable MemberInitializerValueIgnored
// ReSharper disable MemberCanBePrivate.Local
// ReSharper disable ConvertToStaticClass
// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming

#pragma warning disable CS0414
#pragma warning disable CS0649
#pragma warning disable CS0618


namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Provides methods to convert .NET icons and bitmaps to IPictureDisp for use in Inventor.
/// </summary>
public sealed class PictureDispConverter
{
    [DllImport("OleAut32.dll", EntryPoint = "OleCreatePictureIndirect",
        ExactSpelling = true, PreserveSig = false)]

    private static extern stdole.IPictureDisp
        OleCreatePictureIndirect([MarshalAs(UnmanagedType.AsAny)] object picdesc,
            ref Guid iid, [MarshalAs(UnmanagedType.Bool)] bool fOwn);

    private static Guid iPictureDispGuid = typeof(stdole.IPictureDisp).GUID;

    // ReSharper disable once ClassNeverInstantiated.Local
    private sealed class PICTDESC
    {
        private PICTDESC()
        {
        }

        // Picture Types
        public const short PICTYPE_BITMAP = 1;
        public const short PICTYPE_ICON = 3;

        [StructLayout(LayoutKind.Sequential)]
        public class Icon
        {
            internal int cbSizeOfStruct = System.Runtime.InteropServices.Marshal.SizeOf(typeof(PICTDESC.Icon));
            internal int picType = PICTDESC.PICTYPE_ICON;
            internal IntPtr hicon = IntPtr.Zero;
            internal int unused1;
            internal int unused2;

            internal Icon(System.Drawing.Icon icon)
            {
                this.hicon = icon.ToBitmap().GetHicon();
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        public class Bitmap
        {
            internal int cbSizeOfStruct = System.Runtime.InteropServices.Marshal.SizeOf(typeof(PICTDESC.Bitmap));
            internal int picType = PICTDESC.PICTYPE_BITMAP;
            internal IntPtr hbitmap = IntPtr.Zero;
            internal IntPtr hpal = IntPtr.Zero;
            internal int unused;

            internal Bitmap(System.Drawing.Bitmap bitmap)
            {
                this.hbitmap = bitmap.GetHbitmap();
            }
        }
    }

    /// <summary>
    /// Converts a .NET Icon to an IPictureDisp for use in Inventor.
    /// <para>
    /// A null icon yields a stand-in rather than throwing. Callers are ribbon registration
    /// paths where the icon is the least important part of the button: a command whose icon
    /// resource failed to resolve should still reach the ribbon looking wrong, not vanish
    /// from it. (It used to throw NullReferenceException out of the PICTDESC constructor,
    /// which aborted that command's registration entirely.)
    /// </para>
    /// </summary>
    /// <param name="icon">The icon to convert. Null falls back to a system icon.</param>
    /// <returns>An IPictureDisp representing the icon.</returns>
    public static stdole.IPictureDisp ToIPictureDisp(System.Drawing.Icon icon)
    {
        var pictIcon = new PICTDESC.Icon(icon ?? System.Drawing.SystemIcons.Application);
        return OleCreatePictureIndirect(pictIcon, ref iPictureDispGuid, true);
    }

    /// <summary>
    /// Converts a .NET Bitmap to an IPictureDisp for use in Inventor.
    /// </summary>
    /// <param name="bmp">The bitmap to convert. Null falls back to a system icon.</param>
    /// <returns>An IPictureDisp representing the bitmap.</returns>
    public static stdole.IPictureDisp ToIPictureDisp(System.Drawing.Bitmap bmp)
    {
        if (bmp is null) return ToIPictureDisp((System.Drawing.Icon)null!);

        var pictBmp = new PICTDESC.Bitmap(bmp);
        return OleCreatePictureIndirect(pictBmp, ref iPictureDispGuid, true);
    }
}
