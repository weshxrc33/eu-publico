// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnEffectEndDelegate : MulticastDelegate // TypeDefIndex: 284
{

	// Methods

	// RVA: 0x1FD741C Offset: 0x1FD741C VA: 0x1FD741C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1FD78A0 Offset: 0x1FD78A0 VA: 0x1FD78A0 Slot: 13
	public virtual void Invoke(PostEffectManager crtManager);

	// RVA: 0x1FD78B4 Offset: 0x1FD78B4 VA: 0x1FD78B4 Slot: 14
	public virtual IAsyncResult BeginInvoke(PostEffectManager crtManager, AsyncCallback callback, object object);

	// RVA: 0x1FD7904 Offset: 0x1FD7904 VA: 0x1FD7904 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
