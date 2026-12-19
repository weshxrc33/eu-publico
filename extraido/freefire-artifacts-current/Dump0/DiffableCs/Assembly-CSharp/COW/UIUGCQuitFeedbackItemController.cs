// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCQuitFeedbackItemController : UIBaseController // TypeDefIndex: 18927
{

	// Fields
	public UIUGCQuitFeedbackItemController.Del ClickItemDel; // 0xB0
	private UIUGCQuitFeedbackItemView m_View; // 0xB8
	private uint m_Id; // 0xC0
	private bool m_Selected; // 0xC4

	// Methods

	// RVA: 0x29588BC Offset: 0x29588BC VA: 0x29588BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2958968 Offset: 0x2958968 VA: 0x2958968 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2958B9C Offset: 0x2958B9C VA: 0x2958B9C
	private void OnClickItem() { }

	[IDTag(1)]
	// RVA: 0x29582C0 Offset: 0x29582C0 VA: 0x29582C0
	public void SetViewData(int index) { }

	[IDTag(0)]
	// RVA: 0x2958160 Offset: 0x2958160 VA: 0x2958160
	public void SetViewData(int index, string content) { }

	// RVA: 0x2958C4C Offset: 0x2958C4C VA: 0x2958C4C
	public void .ctor() { }

	// RVA: 0x2958CD4 Offset: 0x2958CD4 VA: 0x2958CD4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class Del : MulticastDelegate // TypeDefIndex: 18926
{

	// Methods

	// RVA: 0x295821C Offset: 0x295821C VA: 0x295821C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2958D5C Offset: 0x2958D5C VA: 0x2958D5C Slot: 13
	public virtual void Invoke(uint index, bool selected);

	// RVA: 0x2958D70 Offset: 0x2958D70 VA: 0x2958D70 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint index, bool selected, AsyncCallback callback, object object);

	// RVA: 0x2958E54 Offset: 0x2958E54 VA: 0x2958E54 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
