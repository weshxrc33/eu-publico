// Dll : mscorlib.dll
// Namespace: Microsoft.Win32.SafeHandles
public sealed class SafeWaitHandle : SafeHandleZeroOrMinusOneIsInvalid // TypeDefIndex: 39904
{

	// Methods

	[ReliabilityContract]
	// RVA: 0x89A26D4 Offset: 0x89A26D4 VA: 0x89A26D4
	public void .ctor(IntPtr existingHandle, bool ownsHandle) { }

	// RVA: 0x89A2704 Offset: 0x89A2704 VA: 0x89A2704 Slot: 7
	protected override bool ReleaseHandle() { }
}
