// Dll : Firebase.App.dll
// Namespace: Firebase
internal class FutureBase : IDisposable // TypeDefIndex: 44187
{

	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Methods

	// RVA: 0x7820240 Offset: 0x7820240 VA: 0x7820240
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x78202AC Offset: 0x78202AC VA: 0x78202AC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x7820358 Offset: 0x7820358 VA: 0x7820358 Slot: 4
	public void Dispose() { }

	// RVA: 0x78203F0 Offset: 0x78203F0 VA: 0x78203F0 Slot: 5
	public virtual void Dispose(bool disposing) { }

	// RVA: 0x78205C8 Offset: 0x78205C8 VA: 0x78205C8
	public FutureStatus status() { }

	// RVA: 0x78209D8 Offset: 0x78209D8 VA: 0x78209D8
	public int error() { }

	// RVA: 0x7820B60 Offset: 0x7820B60 VA: 0x7820B60
	public string error_message() { }
}
