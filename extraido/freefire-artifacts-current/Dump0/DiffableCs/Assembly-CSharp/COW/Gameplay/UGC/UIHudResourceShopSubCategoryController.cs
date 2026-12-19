// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UIHudResourceShopSubCategoryController : IEasyList // TypeDefIndex: 33513
{

	// Fields
	private UIHudResourceShopController m_MainController; // 0x10
	private UIEasyList m_EasyList; // 0x18
	private UIScrollView m_ScrollView; // 0x20

	// Methods

	// RVA: 0x59A23A0 Offset: 0x59A23A0 VA: 0x59A23A0
	public void .ctor(UIHudResourceShopController mainController, UIHudResourceShopView mainView) { }

	// RVA: 0x59A3854 Offset: 0x59A3854 VA: 0x59A3854
	public void RefreshItems(List<ResourceShopSubCategoryItem> dataList) { }

	// RVA: 0x59A3944 Offset: 0x59A3944 VA: 0x59A3944
	public void SelectAll() { }

	// RVA: 0x59A704C Offset: 0x59A704C VA: 0x59A704C Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x59A71B4 Offset: 0x59A71B4 VA: 0x59A71B4 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}
