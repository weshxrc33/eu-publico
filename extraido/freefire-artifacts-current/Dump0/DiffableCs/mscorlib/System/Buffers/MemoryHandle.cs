// Dll : mscorlib.dll
// Namespace: System.Buffers
public struct MemoryHandle : IDisposable // TypeDefIndex: 41415
{

	// Fields
	private void* _pointer; // 0x0
	private GCHandle _handle; // 0x8
	private IPinnable _pinnable; // 0x10

	// Properties
	[CLSCompliant(false)]
	public void* Pointer { get; }

	// Methods

	[CLSCompliant(false)]
	// RVA: 0x8B365B8 Offset: 0x8B365B8 VA: 0x8B365B8
	public void .ctor(void* pointer, GCHandle handle, IPinnable pinnable) { }

	// RVA: 0x8B365D8 Offset: 0x8B365D8 VA: 0x8B365D8
	public void* get_Pointer() { }

	// RVA: 0x8B365E8 Offset: 0x8B365E8 VA: 0x8B365E8 Slot: 4
	public void Dispose() { }
}
