// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIWishListBtnController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23896
{

	// Fields
	private UIWishListBtnView m_View; // 0xB0
	private UIModelWishList m_ModelWishList; // 0xB8
	private uint m_ItemId; // 0xC0
	private string m_Source; // 0xC8
	private ItemStateInWishList m_WishListNodeState; // 0xD0
	private bool IsWishNumShow; // 0xD4
	private bool NeedSimplify; // 0xD5
	private bool CurrentShowState; // 0xD6

	// Methods

	// RVA: 0x4190810 Offset: 0x4190810 VA: 0x4190810
	public static ResourceID GetResourceID() { }

	// RVA: 0x41908BC Offset: 0x41908BC VA: 0x41908BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4190C48 Offset: 0x4190C48 VA: 0x4190C48
	public void SetItemIdAndSource(uint itemId, string source, bool needSimplify = true, bool useBigBtn = false) { }

	// RVA: 0x4190D98 Offset: 0x4190D98 VA: 0x4190D98
	private void RefreshWishNumUI() { }

	// RVA: 0x4190EB4 Offset: 0x4190EB4 VA: 0x4190EB4
	private GameObject GetCurrentWishHot() { }

	// RVA: 0x4190F34 Offset: 0x4190F34 VA: 0x4190F34
	private void OnWishListNodeClick() { }

	// RVA: 0x4191544 Offset: 0x4191544 VA: 0x4191544
	public void SetWishListNodeActive(bool v) { }

	// RVA: 0x4191798 Offset: 0x4191798 VA: 0x4191798 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4191C08 Offset: 0x4191C08 VA: 0x4191C08 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4191C94 Offset: 0x4191C94 VA: 0x4191C94 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x4191D08 Offset: 0x4191D08 VA: 0x4191D08
	public void .ctor() { }

	// RVA: 0x4191DA0 Offset: 0x4191DA0 VA: 0x4191DA0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4191DA8 Offset: 0x4191DA8 VA: 0x4191DA8
	public void <>iFixBaseProxy_OnDestroy() { }
}
