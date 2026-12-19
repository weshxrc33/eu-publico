// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[IsReadOnly]
public struct HandleRef // TypeDefIndex: 40829
{

	// Fields
	private readonly object _wrapper; // 0x0
	private readonly IntPtr _handle; // 0x8

	// Properties
	public IntPtr Handle { get; }

	// Methods

	// RVA: 0x8A581F8 Offset: 0x8A581F8 VA: 0x8A581F8
	public void .ctor(object wrapper, IntPtr handle) { }

	// RVA: 0x8A58254 Offset: 0x8A58254 VA: 0x8A58254
	public IntPtr get_Handle() { }

	// RVA: 0x8A58264 Offset: 0x8A58264 VA: 0x8A58264
	public static IntPtr op_Explicit(HandleRef value) { }
}
