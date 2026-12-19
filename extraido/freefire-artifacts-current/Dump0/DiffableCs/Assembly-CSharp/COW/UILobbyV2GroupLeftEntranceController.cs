// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2GroupLeftEntranceController : UIBaseController // TypeDefIndex: 17511
{

	// Fields
	private UILobbyV2GroupLeftEntranceView m_View; // 0xB0
	private UILobbyV2Controller m_ParentCtrl; // 0xB8
	private UIModelUser m_ModelUser; // 0xC0
	private string m_EventsIconDefaultName; // 0xC8
	private UITipsNormalController m_TeamBPTipsCtrl; // 0xD0
	private UITipsNormalController m_TeamStoreTipsCtrl; // 0xD8
	private UITipsNormalController m_TeamGachaTipsCtrl; // 0xE0
	private UITipsNormalController m_TeamMissionTipsCtrl; // 0xE8
	private UITipsNormalController m_TeamEventTipsCtrl; // 0xF0
	private UITipsNormalController m_TeamDrawShopTipsCtrl; // 0xF8

	// Methods

	// RVA: 0x22E5980 Offset: 0x22E5980 VA: 0x22E5980
	public static ResourceID GetResourceID() { }

	// RVA: 0x22E5A98 Offset: 0x22E5A98 VA: 0x22E5A98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22E5E2C Offset: 0x22E5E2C VA: 0x22E5E2C
	private void InjectComponentsFromView() { }

	// RVA: 0x22E62B8 Offset: 0x22E62B8 VA: 0x22E62B8 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x22E647C Offset: 0x22E647C VA: 0x22E647C
	public void RefreshStoreView() { }

	// RVA: 0x22E64FC Offset: 0x22E64FC VA: 0x22E64FC
	public void RefreshGachaView() { }

	// RVA: 0x22E657C Offset: 0x22E657C VA: 0x22E657C
	public void RefreshDrawShopView() { }

	// RVA: 0x22E65FC Offset: 0x22E65FC VA: 0x22E65FC
	public void RefreshBooyahPassView() { }

	// RVA: 0x22E67A8 Offset: 0x22E67A8 VA: 0x22E67A8
	public void RefreshEventsView(string iconStr, bool needShowVeteranIcon) { }

	// RVA: 0x22E6728 Offset: 0x22E6728 VA: 0x22E6728
	public void RefreshMissionView() { }

	// RVA: 0x22E690C Offset: 0x22E690C VA: 0x22E690C
	private void UpdateLevelEntrance(uint entranceType) { }

	// RVA: 0x22E6C28 Offset: 0x22E6C28 VA: 0x22E6C28
	public void InitTeamTipsCtrl(ETipsType type, int num) { }

	// RVA: 0x22E7138 Offset: 0x22E7138 VA: 0x22E7138
	public void RefreshLobbyBPRedTips() { }

	// RVA: 0x22E6FB4 Offset: 0x22E6FB4 VA: 0x22E6FB4
	private void InitTipsCtrl(ref UITipsNormalController ctrl, Transform trans, TipsIconType iconType, ETipsType eTipsType = 0) { }

	// RVA: 0x22E7378 Offset: 0x22E7378 VA: 0x22E7378
	private void OnStoreBtnClick() { }

	// RVA: 0x22E7588 Offset: 0x22E7588 VA: 0x22E7588
	private void OnGachaBtnClick() { }

	// RVA: 0x22E7650 Offset: 0x22E7650 VA: 0x22E7650
	private void OnDrawShopBtnClick() { }

	// RVA: 0x22E773C Offset: 0x22E773C VA: 0x22E773C
	private void OnEventsBtnClick() { }

	// RVA: 0x22E7B50 Offset: 0x22E7B50 VA: 0x22E7B50
	private void OnMissionBtnClick() { }

	// RVA: 0x22E7D14 Offset: 0x22E7D14 VA: 0x22E7D14
	private void OnBooyahPassBtnClick() { }

	// RVA: 0x22E7490 Offset: 0x22E7490 VA: 0x22E7490
	private void OnBtnClickLog(string log) { }

	// RVA: 0x22E7FC8 Offset: 0x22E7FC8 VA: 0x22E7FC8
	private void OnLeftBtnAndEntranceRepositon() { }

	// RVA: 0x22E81C0 Offset: 0x22E81C0 VA: 0x22E81C0
	public void RefreshUnlockVFXEntrance(List<LevelEntranceData> list) { }

	// RVA: 0x22E8700 Offset: 0x22E8700 VA: 0x22E8700
	public void .ctor() { }

	// RVA: 0x22E8788 Offset: 0x22E8788 VA: 0x22E8788
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22E8790 Offset: 0x22E8790 VA: 0x22E8790
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
