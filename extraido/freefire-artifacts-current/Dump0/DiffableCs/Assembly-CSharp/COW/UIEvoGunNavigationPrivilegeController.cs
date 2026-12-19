// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEvoGunNavigationPrivilegeController : UIBaseController // TypeDefIndex: 16652
{

	// Fields
	private List<WeaponSkinUpgradeInfoData> m_ListPrivilegeData; // 0xB0
	private SkinOwnAndOpenInfo m_WeaponSkinOpenInfoData; // 0xB8
	private Action<WeaponSkinUpgradeInfoData> m_AnalysePrivilegeInfoCallBack; // 0xC0
	private UIModelWeaponSkinUpgrader m_modelWeaponSkinUpgrader; // 0xC8
	private List<UIEvoGunNavigationPrivilegeItemController> m_ListPrivilegeItemCtrls; // 0xD0
	private List<UIEvoGunNavigationPrivilegeSubItemController> m_ListPrivilegeSubItemCtrls; // 0xD8
	private UIEvoGunNavigationPrivilegeView m_View; // 0xE0
	private UIEvoGunNavigationComponentController m_NaviController; // 0xE8
	private string ItemNameFormat; // 0xF0
	private int m_LastSelectIndex; // 0xF8
	private UIScopeSelectController m_UIScopeSelectCtrl; // 0x100
	private uint m_SelectedScopeId; // 0x108

	// Properties
	public int LastSelectIndex { get; set; }
	public UIEvoGunNavigationComponentController NaviPageController { get; }

	// Methods

	// RVA: 0x1E92F44 Offset: 0x1E92F44 VA: 0x1E92F44
	public int get_LastSelectIndex() { }

	// RVA: 0x1E92FA4 Offset: 0x1E92FA4 VA: 0x1E92FA4
	private void set_LastSelectIndex(int value) { }

	// RVA: 0x1E9300C Offset: 0x1E9300C VA: 0x1E9300C
	public UIEvoGunNavigationComponentController get_NaviPageController() { }

	// RVA: 0x1E93244 Offset: 0x1E93244 VA: 0x1E93244
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E932F0 Offset: 0x1E932F0 VA: 0x1E932F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E8F174 Offset: 0x1E8F174 VA: 0x1E8F174
	public void SetPrivilegeData(SkinOwnAndOpenInfo infoData) { }

	// RVA: 0x1E9352C Offset: 0x1E9352C VA: 0x1E9352C
	private void InitPrivilegeItem() { }

	// RVA: 0x1E93DDC Offset: 0x1E93DDC VA: 0x1E93DDC
	private void AnalysePrivilegeInfoCallBackFunc(WeaponSkinUpgradeInfoData privilegeItem) { }

	// RVA: 0x1E93734 Offset: 0x1E93734 VA: 0x1E93734
	private void RefreshPrivilegeView() { }

	// RVA: 0x1E94558 Offset: 0x1E94558 VA: 0x1E94558
	private void RefreshTitle() { }

	// RVA: 0x1E947FC Offset: 0x1E947FC VA: 0x1E947FC
	public void SelectItemByIndex(int index) { }

	// RVA: 0x1E93CB0 Offset: 0x1E93CB0 VA: 0x1E93CB0
	private void ClickItemByItem(int index) { }

	// RVA: 0x1E93F34 Offset: 0x1E93F34 VA: 0x1E93F34
	private void ResetItems() { }

	// RVA: 0x1E94DE4 Offset: 0x1E94DE4 VA: 0x1E94DE4
	private void RefreshScopeSelectorByCurrentItem() { }

	// RVA: 0x1E952BC Offset: 0x1E952BC VA: 0x1E952BC
	private void ShowScopeSelector(uint weaponSkinId) { }

	// RVA: 0x1E951D0 Offset: 0x1E951D0 VA: 0x1E951D0
	private void HideScopeSelector() { }

	// RVA: 0x1E956B8 Offset: 0x1E956B8 VA: 0x1E956B8
	private void OnScopeTypeSelected(uint scopeAttachmentId) { }

	// RVA: 0x1E9552C Offset: 0x1E9552C VA: 0x1E9552C
	private static List<uint> BuildScopeListForSightReskin(uint weaponSkinId) { }

	// RVA: 0x1E957D0 Offset: 0x1E957D0 VA: 0x1E957D0
	public void .ctor() { }

	// RVA: 0x1E95960 Offset: 0x1E95960 VA: 0x1E95960
	public void <>iFixBaseProxy_OnUIInit() { }
}
