// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2GroupLeftBottomEntranceController : UIBaseController // TypeDefIndex: 17510
{

	// Fields
	private UILobbyV2GroupLeftBottomEntranceView m_View; // 0xB0
	private UIModelUser m_ModelUser; // 0xB8
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xC0
	private string m_BuildIcon; // 0xC8
	private UITipsNormalController m_TeamWeaponSkinTipsCtrl; // 0xD0
	private UITipsNormalController m_TeamLabEntranceCtrl; // 0xD8
	private UITipsNormalController m_TeamBuildSystemTipsCtrl; // 0xE0

	// Methods

	// RVA: 0x22E3A24 Offset: 0x22E3A24 VA: 0x22E3A24
	public static ResourceID GetResourceID() { }

	// RVA: 0x22E3B3C Offset: 0x22E3B3C VA: 0x22E3B3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22E3DD8 Offset: 0x22E3DD8 VA: 0x22E3DD8
	private void InjectComponentsFromView() { }

	// RVA: 0x22E41BC Offset: 0x22E41BC VA: 0x22E41BC Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x22E4350 Offset: 0x22E4350 VA: 0x22E4350
	public void RefreshVaultView() { }

	// RVA: 0x22E43C4 Offset: 0x22E43C4 VA: 0x22E43C4
	public void RefreshWeaponSkinView() { }

	// RVA: 0x22E4428 Offset: 0x22E4428 VA: 0x22E4428
	public void RefreshBuildView() { }

	// RVA: 0x22E470C Offset: 0x22E470C VA: 0x22E470C
	private void UpdateLevelEntrance(uint entranceType) { }

	// RVA: 0x22E44F0 Offset: 0x22E44F0 VA: 0x22E44F0
	public void RefreshBuildIcon() { }

	// RVA: 0x22E448C Offset: 0x22E448C VA: 0x22E448C
	public void RefreshLabEntranceView() { }

	// RVA: 0x22E48B0 Offset: 0x22E48B0 VA: 0x22E48B0
	private void OnVaultBtnClick() { }

	// RVA: 0x22E4A94 Offset: 0x22E4A94 VA: 0x22E4A94
	private void OnWeaponSkinBtnClick() { }

	// RVA: 0x22E4BCC Offset: 0x22E4BCC VA: 0x22E4BCC
	private void OnBuildBtnClick() { }

	// RVA: 0x22E4D24 Offset: 0x22E4D24 VA: 0x22E4D24
	private void OnLabEntranceBtnClick() { }

	// RVA: 0x22E499C Offset: 0x22E499C VA: 0x22E499C
	private void OnBtnClickLog(string log) { }

	// RVA: 0x22E4E10 Offset: 0x22E4E10 VA: 0x22E4E10
	public void InitTeamTipsCtrl(ETipsType type, int num) { }

	// RVA: 0x22E4F5C Offset: 0x22E4F5C VA: 0x22E4F5C
	private void InitTipsCtrl(ref UITipsNormalController ctrl, Transform trans, TipsIconType iconType, ETipsType eTipsType = 0) { }

	// RVA: 0x22E50EC Offset: 0x22E50EC VA: 0x22E50EC
	public void RefreshUnlockVFXEntrance(List<LevelEntranceData> list) { }

	// RVA: 0x22E5460 Offset: 0x22E5460 VA: 0x22E5460
	public uint GetLeftButtonGroupActiveEntranceNumber() { }

	// RVA: 0x22E5534 Offset: 0x22E5534 VA: 0x22E5534
	private bool IsVaultEntranceVisible() { }

	// RVA: 0x22E5594 Offset: 0x22E5594 VA: 0x22E5594
	private bool IsWeaponEntranceVisible() { }

	// RVA: 0x22E5660 Offset: 0x22E5660 VA: 0x22E5660
	private bool IsBuildEntranceVisible() { }

	// RVA: 0x22E5758 Offset: 0x22E5758 VA: 0x22E5758
	private bool IsLabEntranceVisible() { }

	// RVA: 0x22E5824 Offset: 0x22E5824 VA: 0x22E5824
	public void SetBgScale(uint number) { }

	// RVA: 0x22E46A0 Offset: 0x22E46A0 VA: 0x22E46A0
	private void RefreshLeftBottomBtnSize() { }

	// RVA: 0x22E58D0 Offset: 0x22E58D0 VA: 0x22E58D0
	public void .ctor() { }

	// RVA: 0x22E5970 Offset: 0x22E5970 VA: 0x22E5970
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22E5978 Offset: 0x22E5978 VA: 0x22E5978
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
