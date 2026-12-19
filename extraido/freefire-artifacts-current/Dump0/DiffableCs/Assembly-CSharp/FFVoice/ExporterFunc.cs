// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
internal sealed class ExporterFunc : MulticastDelegate // TypeDefIndex: 1393
{

	// Methods

	// RVA: 0x1ED76D4 Offset: 0x1ED76D4 VA: 0x1ED76D4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED77E8 Offset: 0x1ED77E8 VA: 0x1ED77E8 Slot: 13
	public virtual void Invoke(object obj, JsonWriter writer);

	// RVA: 0x1ED77FC Offset: 0x1ED77FC VA: 0x1ED77FC Slot: 14
	public virtual IAsyncResult BeginInvoke(object obj, JsonWriter writer, AsyncCallback callback, object object);

	// RVA: 0x1ED7858 Offset: 0x1ED7858 VA: 0x1ED7858 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
