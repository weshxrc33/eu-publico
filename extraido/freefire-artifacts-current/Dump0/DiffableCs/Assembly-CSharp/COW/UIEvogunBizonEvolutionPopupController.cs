// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvogunBizonEvolutionPopupController : UIPopupWindowController // TypeDefIndex: 16619
{

	// Fields
	private UIEvogunBizonEvolutionPopupView m_View; // 0xF0
	private Action m_CloseAction; // 0xF8
	private UIModelCollection m_ModelCollection; // 0x100
	private WeaponSkinData m_WeaponSkinData; // 0x108
	private bool m_IsEquipSelected; // 0x110
	private GameObject m_Level1Model; // 0x118
	private GameObject m_LevelMaxModel; // 0x120

	// Methods

	// RVA: 0x1E5E0A8 Offset: 0x1E5E0A8 VA: 0x1E5E0A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E5E15C Offset: 0x1E5E15C VA: 0x1E5E15C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E5E444 Offset: 0x1E5E444 VA: 0x1E5E444 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E5E4DC Offset: 0x1E5E4DC VA: 0x1E5E4DC
	public void SetCloseAction(Action closeAction) { }

	// RVA: 0x1E5E544 Offset: 0x1E5E544 VA: 0x1E5E544
	public void SetWeaponSkinData(WeaponSkinData weaponSkinData) { }

	// RVA: 0x1E5E898 Offset: 0x1E5E898 VA: 0x1E5E898
	private void RefreshWeaponModels() { }

	// RVA: 0x1E5EEC4 Offset: 0x1E5EEC4 VA: 0x1E5EEC4
	private GameObject CreateWeaponModel(uint skinId, Transform parent, bool skipEntrance) { }

	// RVA: 0x1E5F274 Offset: 0x1E5F274 VA: 0x1E5F274
	private void OnEquipBtnClick() { }

	// RVA: 0x1E5F2E0 Offset: 0x1E5F2E0 VA: 0x1E5F2E0
	private void OnUpgradeBtnClick() { }

	// RVA: 0x1E5E7BC Offset: 0x1E5E7BC VA: 0x1E5E7BC
	private void RefreshEquipState() { }

	// RVA: 0x1E5F5C8 Offset: 0x1E5F5C8 VA: 0x1E5F5C8
	public void .ctor() { }

	// RVA: 0x1E5F5D0 Offset: 0x1E5F5D0 VA: 0x1E5F5D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E5F5D8 Offset: 0x1E5F5D8 VA: 0x1E5F5D8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
