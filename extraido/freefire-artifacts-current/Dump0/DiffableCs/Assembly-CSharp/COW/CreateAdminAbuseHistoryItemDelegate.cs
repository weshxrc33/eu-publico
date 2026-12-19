// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class CreateAdminAbuseHistoryItemDelegate : MulticastDelegate // TypeDefIndex: 15660
{

	// Methods

	// RVA: 0x1A3BFE4 Offset: 0x1A3BFE4 VA: 0x1A3BFE4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1A3C0F8 Offset: 0x1A3C0F8 VA: 0x1A3C0F8 Slot: 13
	public virtual UIBaseScene.AsyncUICreationRequest Invoke(Transform parent, Func<bool> valid, Action<UIAdminAbuseChatHistoryItemController> completed);

	// RVA: 0x1A3C10C Offset: 0x1A3C10C VA: 0x1A3C10C Slot: 14
	public virtual IAsyncResult BeginInvoke(Transform parent, Func<bool> valid, Action<UIAdminAbuseChatHistoryItemController> completed, AsyncCallback callback, object object);

	// RVA: 0x1A3C168 Offset: 0x1A3C168 VA: 0x1A3C168 Slot: 15
	public virtual UIBaseScene.AsyncUICreationRequest EndInvoke(IAsyncResult result);
}
