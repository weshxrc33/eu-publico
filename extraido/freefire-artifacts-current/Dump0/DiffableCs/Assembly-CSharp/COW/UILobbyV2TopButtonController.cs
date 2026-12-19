// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2TopButtonController : UIBaseController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 17592
{

	// Fields
	private UILobbyV2TopButtonView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private UIModelUser m_ModelUser; // 0xC0
	private UIModelInventory m_ModelInventory; // 0xC8
	private UIModelLobbyPing m_ModelLobbyPing; // 0xD0
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xD8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0xE0
	private UIModelSetting m_ModelSetting; // 0xE8
	private UIModelOTP m_ModelOTP; // 0xF0
	private UIModelLogin m_ModelLogin; // 0xF8
	private UIModelAntiAddiction m_ModelAntiAddiction; // 0x100
	private UIModelAgeCtrlByStore m_ModelAgeCtrlByStore; // 0x108
	private UICommonGuideController m_CommonGuideCtrl; // 0x110
	private UILobbyV2IPMusicController m_IPMusicCtrl; // 0x118
	private UIFFLogoController m_UIFFLogoCtrl; // 0x120
	private const string LOBBY_CLAN_KEY = "LOBBY_CLAN_KEY_{0}";
	private bool m_HasShowLoginExceptionRemind; // 0x128
	private Dictionary<uint, bool> m_CollaborateActivityIdSet; // 0x130
	private bool m_FinishCheckCollaborateActivity; // 0x138
	private Vector3 batteryLevelScale; // 0x13C
	private const float BATTERY_EMPTY_DISPLAY_SCALE = 0.1;
	private const float BATTERY_LEVEL_THRESHOLD_LOW_MEDIUM = 0.2;
	private const float BATTERY_LEVEL_THRESHOLD_MEDIUM_HIGH = 0.5;
	private readonly Color BATTERY_LEVEL_COLOR_LOW; // 0x148
	private readonly Color BATTERY_LEVEL_COLOR_MEDIUM; // 0x158
	private readonly Color BATTERY_LEVEL_COLOR_HIGH; // 0x168
	private readonly Color BATTERY_LEVEL_COLOR_CHARGING; // 0x178
	private UITipsNormalController m_MailTipsCtrl; // 0x188
	private UITipsNormalController m_FriendTipsCtrl; // 0x190
	private UITipsNormalController m_ClanTipsCtrl; // 0x198
	private UITipsNormalController m_SettingTipsCtrl; // 0x1A0

	// Methods

	// RVA: 0x236DA38 Offset: 0x236DA38 VA: 0x236DA38
	public static ResourceID GetResourceID() { }

	// RVA: 0x236DAE4 Offset: 0x236DAE4 VA: 0x236DAE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x236F320 Offset: 0x236F320 VA: 0x236F320 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x236F44C Offset: 0x236F44C VA: 0x236F44C Slot: 39
	public override void Show() { }

	// RVA: 0x236FF04 Offset: 0x236FF04 VA: 0x236FF04
	private void OnClanBtnClick() { }

	// RVA: 0x23701E4 Offset: 0x23701E4 VA: 0x23701E4
	private void OnFriendBtnClick() { }

	// RVA: 0x237035C Offset: 0x237035C VA: 0x237035C
	private void OnMailBtnClick() { }

	// RVA: 0x2370CD4 Offset: 0x2370CD4 VA: 0x2370CD4
	private void OnSettingBtnClick() { }

	// RVA: 0x2370E8C Offset: 0x2370E8C VA: 0x2370E8C
	private bool isShowSettingEntranceRedTip() { }

	// RVA: 0x2370F50 Offset: 0x2370F50 VA: 0x2370F50
	private bool IsShowAntiAddictionBRAgeVerifyTips() { }

	// RVA: 0x236E40C Offset: 0x236E40C VA: 0x236E40C
	private void ShowAgeLogo() { }

	// RVA: 0x236EC90 Offset: 0x236EC90 VA: 0x236EC90
	private void RefreshIPMusicBtnState() { }

	// RVA: 0x236F048 Offset: 0x236F048 VA: 0x236F048
	private void InitBatteryView() { }

	// RVA: 0x236EBCC Offset: 0x236EBCC VA: 0x236EBCC
	private void RefreshClanView() { }

	// RVA: 0x236E49C Offset: 0x236E49C VA: 0x236E49C
	private void RefreshLobbyLogo() { }

	// RVA: 0x2371080 Offset: 0x2371080 VA: 0x2371080
	public void RefreshGameVoiceBtnView() { }

	// RVA: 0x2371154 Offset: 0x2371154 VA: 0x2371154
	public void UpdateBattery(object[] parameters) { }

	// RVA: 0x237122C Offset: 0x237122C VA: 0x237122C
	private void UpdateNormalBattery(object[] parameters) { }

	// RVA: 0x237149C Offset: 0x237149C VA: 0x237149C
	private void UpdatePingBattery(object[] parameters) { }

	// RVA: 0x236F154 Offset: 0x236F154 VA: 0x236F154
	private void RefreshPing() { }

	// RVA: 0x2370498 Offset: 0x2370498 VA: 0x2370498
	private void CheckCollobrateActivity() { }

	// RVA: 0x237174C Offset: 0x237174C VA: 0x237174C
	public void RefreshClanIcon() { }

	// RVA: 0x236EA94 Offset: 0x236EA94 VA: 0x236EA94
	private void TryInitTips() { }

	// RVA: 0x236F53C Offset: 0x236F53C VA: 0x236F53C
	private void RefreshTips() { }

	// RVA: 0x237182C Offset: 0x237182C VA: 0x237182C Slot: 58
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x236E838 Offset: 0x236E838 VA: 0x236E838
	private void UpdateMailTips() { }

	// RVA: 0x2371AA8 Offset: 0x2371AA8 VA: 0x2371AA8
	private void UpdateLobbyMailBtnTips(bool flag) { }

	// RVA: 0x236F7AC Offset: 0x236F7AC VA: 0x236F7AC
	private void UpdateSettingBtnTips() { }

	// RVA: 0x2371C28 Offset: 0x2371C28 VA: 0x2371C28
	private void OnShowLobbyV2ClanGuide(string key) { }

	// RVA: 0x236FA90 Offset: 0x236FA90 VA: 0x236FA90
	private void CheckAndShowLobbyRightTips() { }

	// RVA: 0x2371EC4 Offset: 0x2371EC4 VA: 0x2371EC4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x23720E8 Offset: 0x23720E8 VA: 0x23720E8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2372264 Offset: 0x2372264 VA: 0x2372264
	public void .ctor() { }

	// RVA: 0x237238C Offset: 0x237238C VA: 0x237238C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2372394 Offset: 0x2372394 VA: 0x2372394
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x237239C Offset: 0x237239C VA: 0x237239C
	public void <>iFixBaseProxy_Show() { }
}
