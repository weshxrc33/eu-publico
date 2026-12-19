// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal sealed class OnUpdateTagsDelegate : MulticastDelegate // TypeDefIndex: 18716
{

	// Methods

	// RVA: 0x28895B8 Offset: 0x28895B8 VA: 0x28895B8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x28896DC Offset: 0x28896DC VA: 0x28896DC Slot: 13
	public virtual void Invoke(List<string> tags);

	// RVA: 0x28896F0 Offset: 0x28896F0 VA: 0x28896F0 Slot: 14
	public virtual IAsyncResult BeginInvoke(List<string> tags, AsyncCallback callback, object object);

	// RVA: 0x2889740 Offset: 0x2889740 VA: 0x2889740 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
