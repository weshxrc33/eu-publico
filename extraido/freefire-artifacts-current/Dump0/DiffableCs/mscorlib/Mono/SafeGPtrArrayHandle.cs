// Dll : mscorlib.dll
// Namespace: Mono
[DefaultMember("Item")]
internal struct SafeGPtrArrayHandle : IDisposable // TypeDefIndex: 39854
{

	// Fields
	private RuntimeGPtrArrayHandle handle; // 0x0

	// Properties
	internal int Length { get; }
	internal IntPtr Item { get; }

	// Methods

	// RVA: 0x897D1B8 Offset: 0x897D1B8 VA: 0x897D1B8
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0x897D210 Offset: 0x897D210 VA: 0x897D210 Slot: 4
	public void Dispose() { }

	// RVA: 0x897D260 Offset: 0x897D260 VA: 0x897D260
	internal int get_Length() { }

	// RVA: 0x897D298 Offset: 0x897D298 VA: 0x897D298
	internal IntPtr get_Item(int i) { }
}
