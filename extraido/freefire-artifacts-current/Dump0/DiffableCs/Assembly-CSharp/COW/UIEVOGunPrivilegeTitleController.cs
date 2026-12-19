// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEVOGunPrivilegeTitleController : UIBaseController // TypeDefIndex: 16665
{

	// Fields
	private UIEVOGunPrivilegeTitleView m_View; // 0xB0
	private WeaponSkinUpgradeInfoData m_FeatureInfo; // 0xB8
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xC0
	private SkinOwnAndOpenInfo m_SkinOwnAndOpenInfo; // 0xC8
	private int m_Index; // 0xD0
	private WeaponSkinFeature m_Feature; // 0xD4
	private IEvoGunPrivilegeInteractionHost m_InteractionHost; // 0xD8

	// Methods

	// RVA: 0x1EA4594 Offset: 0x1EA4594 VA: 0x1EA4594
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EA4640 Offset: 0x1EA4640 VA: 0x1EA4640 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EA4934 Offset: 0x1EA4934 VA: 0x1EA4934
	private void InitState() { }

	// RVA: 0x1EA49E4 Offset: 0x1EA49E4 VA: 0x1EA49E4
	public void SetData(WeaponSkinFeature feature, SkinOwnAndOpenInfo skinOwnAndOpenInfo, int index) { }

	// RVA: 0x1EA4CF8 Offset: 0x1EA4CF8 VA: 0x1EA4CF8
	private void OnTitleBtnClick() { }

	// RVA: 0x1EA4EA4 Offset: 0x1EA4EA4 VA: 0x1EA4EA4
	private void OnTipsBtnClick() { }

	// RVA: 0x1EA5100 Offset: 0x1EA5100 VA: 0x1EA5100 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1EA5164 Offset: 0x1EA5164 VA: 0x1EA5164
	public void OnSelectNotify() { }

	// RVA: 0x1EA51C4 Offset: 0x1EA51C4 VA: 0x1EA51C4
	public void SetInteractionHost(IEvoGunPrivilegeInteractionHost interactionHost) { }

	// RVA: 0x1EA5234 Offset: 0x1EA5234 VA: 0x1EA5234
	public void OnSelect() { }

	// RVA: 0x1EA5310 Offset: 0x1EA5310 VA: 0x1EA5310
	public void OnCancelSelect() { }

	// RVA: 0x1EA53EC Offset: 0x1EA53EC VA: 0x1EA53EC
	public void .ctor() { }

	// RVA: 0x1EA5474 Offset: 0x1EA5474 VA: 0x1EA5474
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EA547C Offset: 0x1EA547C VA: 0x1EA547C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
