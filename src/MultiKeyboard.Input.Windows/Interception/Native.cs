using System.Runtime.InteropServices;
namespace MultiKeyboard.Input.Windows.Interception;
internal static class Native
{
    // oblitum/Interception library/interception.h; Windows x64, cdecl.
    [StructLayout(LayoutKind.Sequential)] internal struct Stroke { public ushort Code, State; public uint Information; }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate int Predicate(int device);
    [DllImport("interception.dll", CallingConvention=CallingConvention.Cdecl)] internal static extern nint interception_create_context();
    [DllImport("interception.dll", CallingConvention=CallingConvention.Cdecl)] internal static extern void interception_destroy_context(nint context);
    [DllImport("interception.dll", CallingConvention=CallingConvention.Cdecl)] internal static extern void interception_set_filter(nint context, Predicate predicate, ushort filter);
    [DllImport("interception.dll", CallingConvention=CallingConvention.Cdecl)] internal static extern int interception_wait_with_timeout(nint context, uint milliseconds);
    [DllImport("interception.dll", CallingConvention=CallingConvention.Cdecl)] internal static extern int interception_receive(nint context, int device, out Stroke stroke, uint count);
    [DllImport("interception.dll", CallingConvention=CallingConvention.Cdecl)] internal static extern int interception_send(nint context, int device, ref Stroke stroke, uint count);
    [DllImport("interception.dll", CallingConvention=CallingConvention.Cdecl)] internal static extern uint interception_get_hardware_id(nint context, int device, [Out] byte[] buffer, uint size);
    [DllImport("user32.dll")] internal static extern uint MapVirtualKey(uint code, uint type);
}
