// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UpdateParamsDelegate : MulticastDelegate // TypeDefIndex: 283
{

	// Methods

	// RVA: 0x1FD7378 Offset: 0x1FD7378 VA: 0x1FD7378
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1FD773C Offset: 0x1FD773C VA: 0x1FD773C Slot: 13
	public virtual void Invoke(float weight, PostEffectManager crtManager);

	// RVA: 0x1FD7750 Offset: 0x1FD7750 VA: 0x1FD7750 Slot: 14
	public virtual IAsyncResult BeginInvoke(float weight, PostEffectManager crtManager, AsyncCallback callback, object object);

	// RVA: 0x1FD7810 Offset: 0x1FD7810 VA: 0x1FD7810 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
