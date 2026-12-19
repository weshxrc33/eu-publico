// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal sealed class OnAddTagDelegate : MulticastDelegate // TypeDefIndex: 21989
{

	// Methods

	// RVA: 0x38B7AE8 Offset: 0x38B7AE8 VA: 0x38B7AE8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x38B7C0C Offset: 0x38B7C0C VA: 0x38B7C0C Slot: 13
	public virtual void Invoke(SceneEditTagData tag);

	// RVA: 0x38B7C20 Offset: 0x38B7C20 VA: 0x38B7C20 Slot: 14
	public virtual IAsyncResult BeginInvoke(SceneEditTagData tag, AsyncCallback callback, object object);

	// RVA: 0x38B7C70 Offset: 0x38B7C70 VA: 0x38B7C70 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
