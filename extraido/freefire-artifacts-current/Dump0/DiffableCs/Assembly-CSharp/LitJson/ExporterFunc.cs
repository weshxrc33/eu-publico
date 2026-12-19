// Dll : Assembly-CSharp.dll
// Namespace: LitJson
internal sealed class ExporterFunc : MulticastDelegate // TypeDefIndex: 1317
{

	// Methods

	// RVA: 0x1EB6BF0 Offset: 0x1EB6BF0 VA: 0x1EB6BF0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1EB6D04 Offset: 0x1EB6D04 VA: 0x1EB6D04 Slot: 13
	public virtual void Invoke(object obj, JsonWriter writer);

	// RVA: 0x1EB6D18 Offset: 0x1EB6D18 VA: 0x1EB6D18 Slot: 14
	public virtual IAsyncResult BeginInvoke(object obj, JsonWriter writer, AsyncCallback callback, object object);

	// RVA: 0x1EB6D74 Offset: 0x1EB6D74 VA: 0x1EB6D74 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
