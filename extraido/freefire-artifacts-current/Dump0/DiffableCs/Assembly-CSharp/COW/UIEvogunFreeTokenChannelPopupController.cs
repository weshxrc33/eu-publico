// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvogunFreeTokenChannelPopupController : UIPopupWindowController, IEasyList // TypeDefIndex: 16636
{

	// Fields
	private UIEvogunFreeTokenChannelPopupView m_View; // 0xF0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xF8
	private SkinOwnAndOpenInfo m_OwnedInfo; // 0x100
	private bool m_ShowUpgradeAction; // 0x108
	private Action m_GetFragmentHandler; // 0x110
	private Action m_UpgradeHandler; // 0x118

	// Methods

	// RVA: 0x1E741E8 Offset: 0x1E741E8 VA: 0x1E741E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E7429C Offset: 0x1E7429C VA: 0x1E7429C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E74604 Offset: 0x1E74604 VA: 0x1E74604
	public void RefreshData(SkinOwnAndOpenInfo ownedInfo, bool showUpgradeAction, Action getFragmentHandler, Action upgradeHandler) { }

	// RVA: 0x1E74CFC Offset: 0x1E74CFC VA: 0x1E74CFC
	private void RefreshChannelList() { }

	// RVA: 0x1E74B3C Offset: 0x1E74B3C VA: 0x1E74B3C
	private void RefreshBottomButtons() { }

	// RVA: 0x1E74D68 Offset: 0x1E74D68 VA: 0x1E74D68
	private void OnUpgradeBtnClick() { }

	// RVA: 0x1E74E10 Offset: 0x1E74E10 VA: 0x1E74E10
	private void OnGetFragmentBtnClick() { }

	// RVA: 0x1E74EA8 Offset: 0x1E74EA8 VA: 0x1E74EA8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1E74F18 Offset: 0x1E74F18 VA: 0x1E74F18 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1E74FF8 Offset: 0x1E74FF8 VA: 0x1E74FF8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E7505C Offset: 0x1E7505C VA: 0x1E7505C
	public void .ctor() { }

	// RVA: 0x1E75064 Offset: 0x1E75064 VA: 0x1E75064
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E7506C Offset: 0x1E7506C VA: 0x1E7506C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
