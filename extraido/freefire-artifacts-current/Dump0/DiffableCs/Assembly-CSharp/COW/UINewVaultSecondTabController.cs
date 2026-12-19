// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewVaultSecondTabController : UIBaseController, IEasyList // TypeDefIndex: 22871
{

	// Fields
	private UINewVaultSecondTabView m_View; // 0xB0
	private Func<UIModelNewVault.eSecondTab, uint> m_GetUGCInGameEquippedFashionItemID; // 0xB8
	private int count; // 0xC0

	// Methods

	// RVA: 0x3CFDAC0 Offset: 0x3CFDAC0 VA: 0x3CFDAC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CFDB6C Offset: 0x3CFDB6C VA: 0x3CFDB6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CFDD5C Offset: 0x3CFDD5C VA: 0x3CFDD5C
	public void RefreshEasyListNoClear(List<UINewVaultSecondTabItemViewData> dataList) { }

	// RVA: 0x3CFDE4C Offset: 0x3CFDE4C VA: 0x3CFDE4C
	public void SetUGCInGameDataSource(Func<UIModelNewVault.eSecondTab, uint> getEquippedFashionItemID) { }

	// RVA: 0x3CFDEBC Offset: 0x3CFDEBC VA: 0x3CFDEBC Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3CFE068 Offset: 0x3CFE068 VA: 0x3CFE068 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3CFE0D8 Offset: 0x3CFE0D8 VA: 0x3CFE0D8
	public UIEasyListItemController[] GetAllTabItemCtrl() { }

	// RVA: 0x3CF1070 Offset: 0x3CF1070 VA: 0x3CF1070
	public void SelectTabItemByIndex(int index) { }

	// RVA: 0x3CFE148 Offset: 0x3CFE148 VA: 0x3CFE148
	public void .ctor() { }

	// RVA: 0x3CFE1D0 Offset: 0x3CFE1D0 VA: 0x3CFE1D0
	public void <>iFixBaseProxy_OnUIInit() { }
}
