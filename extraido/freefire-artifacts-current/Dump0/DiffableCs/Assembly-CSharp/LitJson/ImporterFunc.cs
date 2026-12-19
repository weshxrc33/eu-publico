// Dll : Assembly-CSharp.dll
// Namespace: LitJson
internal sealed class ImporterFunc : MulticastDelegate // TypeDefIndex: 1319
{

	// Methods

	// RVA: 0x1EB700C Offset: 0x1EB700C VA: 0x1EB700C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1EB7130 Offset: 0x1EB7130 VA: 0x1EB7130 Slot: 13
	public virtual object Invoke(object input);

	// RVA: 0x1EB7144 Offset: 0x1EB7144 VA: 0x1EB7144 Slot: 14
	public virtual IAsyncResult BeginInvoke(object input, AsyncCallback callback, object object);

	// RVA: 0x1EB7194 Offset: 0x1EB7194 VA: 0x1EB7194 Slot: 15
	public virtual object EndInvoke(IAsyncResult result);
}
