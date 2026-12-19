// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIEvoGunKillCountController : UIBaseController // TypeDefIndex: 16637
{

	// Fields
	private UIEvoGunKillCountView m_View; // 0xB0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xB8
	private ResourceID m_VFXResId; // 0xC0
	private ResourceID m_KillCountVFXResId; // 0xC4
	private GameObject m_VFXObj; // 0xC8
	private GameObject m_KillCountVFX; // 0xD0
	private WeaponSetData m_WeaponSetData; // 0xD8
	private string m_TipsKey; // 0xE0
	private UIDetailTipsController m_TipsCtrl; // 0xE8
	private EKillCountDisplayType m_DisplayType; // 0xF0

	// Methods

	// RVA: 0x1E75074 Offset: 0x1E75074 VA: 0x1E75074
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E75120 Offset: 0x1E75120 VA: 0x1E75120 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E75400 Offset: 0x1E75400 VA: 0x1E75400 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E7572C Offset: 0x1E7572C VA: 0x1E7572C
	private void ChangeLayer(Transform trans, string targetLayer) { }

	// RVA: 0x1E75A94 Offset: 0x1E75A94 VA: 0x1E75A94
	private void OnTipBtnClick() { }

	[IDTag(0)]
	// RVA: 0x1E76028 Offset: 0x1E76028 VA: 0x1E76028
	public void SetKillCountView(uint weaponSkinID, uint killCount, SkinOwnAndOpenInfo skinOwnAndOpenInfo) { }

	[IDTag(1)]
	// RVA: 0x1E767F8 Offset: 0x1E767F8 VA: 0x1E767F8
	public void SetKillCountView(uint weaponSkinID, uint killCount, bool hasKillCountRight) { }

	// RVA: 0x1E761E8 Offset: 0x1E761E8 VA: 0x1E761E8
	private void UpdateKillCountView(EKillCountDisplayType displayType, uint killCount) { }

	// RVA: 0x1E76BD8 Offset: 0x1E76BD8 VA: 0x1E76BD8
	public void SetKillCountDepth(int depth) { }

	// RVA: 0x1E76918 Offset: 0x1E76918 VA: 0x1E76918
	private void InstantVFXObj() { }

	// RVA: 0x1E75474 Offset: 0x1E75474 VA: 0x1E75474
	private void DestroyVFXObj() { }

	// RVA: 0x1E76C54 Offset: 0x1E76C54 VA: 0x1E76C54
	public void SetKillCounfVFX() { }

	// RVA: 0x1E76EF0 Offset: 0x1E76EF0 VA: 0x1E76EF0
	private void ProcessKillCountVFX(ResourceID curKillCountVFXResID) { }

	// RVA: 0x1E755A0 Offset: 0x1E755A0 VA: 0x1E755A0
	private void DestroyKillCountVFX() { }

	// RVA: 0x1E77190 Offset: 0x1E77190 VA: 0x1E77190
	public void .ctor() { }

	// RVA: 0x1E7726C Offset: 0x1E7726C VA: 0x1E7726C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E77274 Offset: 0x1E77274 VA: 0x1E77274
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
