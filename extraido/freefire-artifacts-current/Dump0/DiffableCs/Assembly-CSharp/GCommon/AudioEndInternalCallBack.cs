// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public sealed class AudioEndInternalCallBack : MulticastDelegate // TypeDefIndex: 38646
{

	// Methods

	// RVA: 0x710643C Offset: 0x710643C VA: 0x710643C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7106560 Offset: 0x7106560 VA: 0x7106560 Slot: 13
	public virtual void Invoke(AudioResWithCallBackBase audioResource);

	// RVA: 0x7106574 Offset: 0x7106574 VA: 0x7106574 Slot: 14
	public virtual IAsyncResult BeginInvoke(AudioResWithCallBackBase audioResource, AsyncCallback callback, object object);

	// RVA: 0x71065C4 Offset: 0x71065C4 VA: 0x71065C4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
