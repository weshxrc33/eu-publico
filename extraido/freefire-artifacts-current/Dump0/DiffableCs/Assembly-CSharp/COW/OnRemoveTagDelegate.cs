// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class OnRemoveTagDelegate : MulticastDelegate // TypeDefIndex: 21990
{

	// Methods

	// RVA: 0x38B7EF4 Offset: 0x38B7EF4 VA: 0x38B7EF4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x38B8018 Offset: 0x38B8018 VA: 0x38B8018 Slot: 13
	public virtual void Invoke(SceneEditTagData tag);

	// RVA: 0x38B802C Offset: 0x38B802C VA: 0x38B802C Slot: 14
	public virtual IAsyncResult BeginInvoke(SceneEditTagData tag, AsyncCallback callback, object object);

	// RVA: 0x38B807C Offset: 0x38B807C VA: 0x38B807C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
