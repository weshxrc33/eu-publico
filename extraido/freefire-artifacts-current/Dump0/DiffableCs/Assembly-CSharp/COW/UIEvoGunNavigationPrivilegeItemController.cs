// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEvoGunNavigationPrivilegeItemController : UIBaseController // TypeDefIndex: 16653
{

	// Fields
	private UIEvoGunNavigationPrivilegeItemView m_View; // 0xB0
	private WeaponSkinUpgradeInfoData m_UpgeadeInfoData; // 0xB8
	private SkinOwnAndOpenInfo m_WeaponSkinOpenInfoData; // 0xC0
	private UIEvoGunNavigationPrivilegeSubItemController m_SubItemCtrl; // 0xC8
	private bool m_HasSubItem; // 0xD0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xD8
	[CompilerGenerated]
	private int <Index>k__BackingField; // 0xE0

	// Properties
	public int Index { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1E95968 Offset: 0x1E95968 VA: 0x1E95968
	public int get_Index() { }

	[CompilerGenerated]
	// RVA: 0x1E95970 Offset: 0x1E95970 VA: 0x1E95970
	private void set_Index(int value) { }

	// RVA: 0x1E95978 Offset: 0x1E95978 VA: 0x1E95978
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E95A24 Offset: 0x1E95A24 VA: 0x1E95A24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E95CB4 Offset: 0x1E95CB4 VA: 0x1E95CB4
	private void InitView() { }

	// RVA: 0x1E940C4 Offset: 0x1E940C4 VA: 0x1E940C4
	public void SetPrivilegeData(WeaponSkinUpgradeInfoData upgradeInfoData, SkinOwnAndOpenInfo skinOpenInfo, int index) { }

	// RVA: 0x1E944E0 Offset: 0x1E944E0 VA: 0x1E944E0
	public void SetSubItemReference(UIEvoGunNavigationPrivilegeSubItemController subItem) { }

	// RVA: 0x1E94F8C Offset: 0x1E94F8C VA: 0x1E94F8C
	public void OnItemClick() { }

	// RVA: 0x1E94C9C Offset: 0x1E94C9C VA: 0x1E94C9C
	public void OnItemSelect() { }

	// RVA: 0x1E94AB4 Offset: 0x1E94AB4 VA: 0x1E94AB4
	public void OnItemUnselect() { }

	// RVA: 0x1E95F6C Offset: 0x1E95F6C VA: 0x1E95F6C
	public void .ctor() { }

	// RVA: 0x1E95FF4 Offset: 0x1E95FF4 VA: 0x1E95FF4
	public void <>iFixBaseProxy_OnUIInit() { }
}
