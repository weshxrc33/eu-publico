// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public sealed class WrapperFactory : MulticastDelegate // TypeDefIndex: 1397
{

	// Methods

	// RVA: 0x1ED7CE4 Offset: 0x1ED7CE4 VA: 0x1ED7CE4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED7D84 Offset: 0x1ED7D84 VA: 0x1ED7D84 Slot: 13
	public virtual IJsonWrapper Invoke();

	// RVA: 0x1ED7D98 Offset: 0x1ED7D98 VA: 0x1ED7D98 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1ED7DF0 Offset: 0x1ED7DF0 VA: 0x1ED7DF0 Slot: 15
	public virtual IJsonWrapper EndInvoke(IAsyncResult result);
}
