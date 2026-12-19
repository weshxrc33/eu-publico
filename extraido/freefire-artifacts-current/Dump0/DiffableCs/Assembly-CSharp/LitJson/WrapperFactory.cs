// Dll : Assembly-CSharp.dll
// Namespace: LitJson
public sealed class WrapperFactory : MulticastDelegate // TypeDefIndex: 1321
{

	// Methods

	// RVA: 0x1EB7200 Offset: 0x1EB7200 VA: 0x1EB7200
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1EB72A0 Offset: 0x1EB72A0 VA: 0x1EB72A0 Slot: 13
	public virtual IJsonWrapper Invoke();

	// RVA: 0x1EB72B4 Offset: 0x1EB72B4 VA: 0x1EB72B4 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1EB730C Offset: 0x1EB730C VA: 0x1EB730C Slot: 15
	public virtual IJsonWrapper EndInvoke(IAsyncResult result);
}
