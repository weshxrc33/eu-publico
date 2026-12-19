// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
internal sealed class ImporterFunc : MulticastDelegate // TypeDefIndex: 1395
{

	// Methods

	// RVA: 0x1ED7AF0 Offset: 0x1ED7AF0 VA: 0x1ED7AF0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED7C14 Offset: 0x1ED7C14 VA: 0x1ED7C14 Slot: 13
	public virtual object Invoke(object input);

	// RVA: 0x1ED7C28 Offset: 0x1ED7C28 VA: 0x1ED7C28 Slot: 14
	public virtual IAsyncResult BeginInvoke(object input, AsyncCallback callback, object object);

	// RVA: 0x1ED7C78 Offset: 0x1ED7C78 VA: 0x1ED7C78 Slot: 15
	public virtual object EndInvoke(IAsyncResult result);
}
