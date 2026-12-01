using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Provides COM marshaling utilities for interacting with COM objects.
/// </summary>
public static class Marshal
{
    internal const string OLEAUT32 = "oleaut32.dll";
    internal const string OLE32 = "ole32.dll";

    /// <summary>
    /// Retrieves a running COM object from the Running Object Table by its ProgID.
    /// </summary>
    /// <param name="progID">The programmatic identifier of the COM object.</param>
    /// <returns>The active COM object instance.</returns>
    [SecurityCritical]  // auto-generated_required
    public static object GetActiveObject(string progID)
    {
        object obj = null;
        Guid clsid;

        // Call CLSIDFromProgIDEx first then fall back on CLSIDFromProgID if
        // CLSIDFromProgIDEx doesn't exist.
        try
        {
            CLSIDFromProgIDEx(progID, out clsid);
        }
        catch (Exception)
        {
            CLSIDFromProgID(progID, out clsid);
        }

        GetActiveObject(ref clsid, IntPtr.Zero, out obj);
        return obj;
    }

    [DllImport(OLE32, PreserveSig = false)]
    [ResourceExposure(ResourceScope.None)]
    [SuppressUnmanagedCodeSecurity]
    [SecurityCritical]  // auto-generated
    private static extern void CLSIDFromProgIDEx([MarshalAs(UnmanagedType.LPWStr)] string progId, out Guid clsid);

    [DllImport(OLE32, PreserveSig = false)]
    [ResourceExposure(ResourceScope.None)]
    [SuppressUnmanagedCodeSecurity]
    [SecurityCritical]  // auto-generated
    private static extern void CLSIDFromProgID([MarshalAs(UnmanagedType.LPWStr)] string progId, out Guid clsid);

    [DllImport(OLEAUT32, PreserveSig = false)]
    [ResourceExposure(ResourceScope.None)]
    [SuppressUnmanagedCodeSecurity]
    [SecurityCritical]  // auto-generated
    private static extern void GetActiveObject(ref Guid rclsid, IntPtr reserved, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

    /// <summary>
    /// Returns the size of an unmanaged structure.
    /// </summary>
    /// <param name="structure">The structure to measure.</param>
    /// <returns>The size in bytes.</returns>
    [DllImport(OLEAUT32, PreserveSig = false)]
    [ResourceExposure(ResourceScope.None)]
    [SuppressUnmanagedCodeSecurity]
    [SecurityCritical]  // auto-generated
    public static extern int SizeOf(object structure);

}
