// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("")]
public abstract class UIEasyListItemController : UIBaseController // TypeDefIndex: 39362
{

	// Fields
	protected int m_Index; // 0xAC
	private bool m_IsSelected; // 0xB0
	public UIEasyListItemController.ItemClickCallBack m_SelectCallBack; // 0xB8
	public UIEasyListItemController.ItemClickCallBack m_ClickCallBack; // 0xC0

	// Properties
	public int Index { get; }

	// Methods

	// RVA: 0x72E6DA0 Offset: 0x72E6DA0 VA: 0x72E6DA0
	public int get_Index() { }

	//  Slot: 56
	public abstract void SetViewData(object data, int data_index);

	// RVA: 0x72E35EC Offset: 0x72E35EC VA: 0x72E35EC
	public static GameObject CreateFakeItem(Transform parent, int width, int height) { }

	// RVA: 0x72E6DA8 Offset: 0x72E6DA8 VA: 0x72E6DA8
	public void SetItemSelectCallBack(UIEasyListItemController.ItemClickCallBack item_SelectCallBack) { }

	// RVA: 0x72E6DB0 Offset: 0x72E6DB0 VA: 0x72E6DB0
	public void SetItemClickCallBack(UIEasyListItemController.ItemClickCallBack item_ClickCallBack) { }

	// RVA: 0x72E5F1C Offset: 0x72E5F1C VA: 0x72E5F1C
	public void EasyListSelectItem() { }

	// RVA: 0x72E6DB8 Offset: 0x72E6DB8 VA: 0x72E6DB8
	public void EasyListClickItem() { }

	// RVA: 0x72E6DD8 Offset: 0x72E6DD8 VA: 0x72E6DD8
	public bool GetSelectState() { }

	// RVA: 0x72E6DE0 Offset: 0x72E6DE0 VA: 0x72E6DE0 Slot: 57
	public virtual void OnItemBtnClick() { }

	// RVA: 0x72E6DE4 Offset: 0x72E6DE4 VA: 0x72E6DE4 Slot: 58
	public virtual void OnItemBtnClick2() { }

	// RVA: 0x72E6DE8 Offset: 0x72E6DE8 VA: 0x72E6DE8 Slot: 59
	public virtual void OnItemBtnSelect() { }

	// RVA: 0x72E6DF4 Offset: 0x72E6DF4 VA: 0x72E6DF4 Slot: 60
	public virtual void OnItemBtnUnSelect() { }

	// RVA: 0x72E6DFC Offset: 0x72E6DFC VA: 0x72E6DFC Slot: 61
	public virtual void OnItemBtnCancelSelect() { }

	// RVA: 0x72E6E00 Offset: 0x72E6E00 VA: 0x72E6E00 Slot: 62
	protected virtual void AfterSelectItem() { }

	// RVA: 0x72E6E04 Offset: 0x72E6E04 VA: 0x72E6E04 Slot: 63
	public virtual void SetEasyListData(int wrapIndex, int realIndex) { }

	// RVA: 0x72E6EF4 Offset: 0x72E6EF4 VA: 0x72E6EF4
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ItemClickCallBack : MulticastDelegate // TypeDefIndex: 39361
{

	// Methods

	// RVA: 0x72E2468 Offset: 0x72E2468 VA: 0x72E2468
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72E6FFC Offset: 0x72E6FFC VA: 0x72E6FFC Slot: 13
	public virtual void Invoke(int data_index);

	// RVA: 0x72E7010 Offset: 0x72E7010 VA: 0x72E7010 Slot: 14
	public virtual IAsyncResult BeginInvoke(int data_index, AsyncCallback callback, object object);

	// RVA: 0x72E70CC Offset: 0x72E70CC VA: 0x72E70CC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
