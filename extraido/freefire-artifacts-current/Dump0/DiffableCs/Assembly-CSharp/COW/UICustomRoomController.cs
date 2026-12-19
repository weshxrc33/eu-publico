// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICustomRoomController : UIRoomBaseController, IEasyList // TypeDefIndex: 20331
{

	// Fields
	private bool m_AutoShowOBListOnlyOnce; // 0x215
	private bool m_HostActiveState; // 0x216
	private UIHostInactivePromptController m_HostInactivePromptController; // 0x218
	private readonly List<UIRoomGameSettingItemController> m_SectionSettingItems; // 0x220
	private readonly List<UIRoomRuleTagPreviewItemController> m_RoomTagItems; // 0x228
	private bool m_RoomTagLayoutInitialized; // 0x230
	private RoomRuleTagScroller m_RoomTagScroller; // 0x238
	private float m_InfoPanelOpenButtonOffsetY; // 0x240

	// Methods

	// RVA: 0x3037F50 Offset: 0x3037F50 VA: 0x3037F50
	public static ResourceID GetResourceID() { }

	// RVA: 0x3037FFC Offset: 0x3037FFC VA: 0x3037FFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30387F4 Offset: 0x30387F4 VA: 0x30387F4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3038A88 Offset: 0x3038A88 VA: 0x3038A88
	private void Update() { }

	// RVA: 0x3038988 Offset: 0x3038988 VA: 0x3038988
	private void RefreshOwnerInfo() { }

	// RVA: 0x3038F5C Offset: 0x3038F5C VA: 0x3038F5C Slot: 87
	protected override bool IsShowInviteBtn() { }

	// RVA: 0x3038FC4 Offset: 0x3038FC4 VA: 0x3038FC4 Slot: 88
	protected override bool IsShowOB() { }

	// RVA: 0x3039030 Offset: 0x3039030 VA: 0x3039030 Slot: 89
	protected override bool IsShowToggleDisplayTypeBtn() { }

	// RVA: 0x30390A0 Offset: 0x30390A0 VA: 0x30390A0 Slot: 90
	protected override bool IsShowInfoPanelOpenBtn() { }

	// RVA: 0x3039100 Offset: 0x3039100 VA: 0x3039100 Slot: 91
	protected override bool IsShowLoadOut() { }

	// RVA: 0x3039160 Offset: 0x3039160 VA: 0x3039160 Slot: 93
	public override bool IsFreeToStartRoom() { }

	// RVA: 0x3039200 Offset: 0x3039200 VA: 0x3039200 Slot: 92
	protected override EInventory.ItemSubType RoomCardType() { }

	// RVA: 0x303925C Offset: 0x303925C VA: 0x303925C Slot: 97
	protected override void OnBtnGameStartCallBack() { }

	// RVA: 0x3039390 Offset: 0x3039390 VA: 0x3039390 Slot: 96
	protected override string GetCurrentGameStartInfo() { }

	// RVA: 0x30396AC Offset: 0x30396AC VA: 0x30396AC Slot: 99
	protected override void OnBtnCustomize() { }

	// RVA: 0x3039840 Offset: 0x3039840 VA: 0x3039840 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3039ACC Offset: 0x3039ACC VA: 0x3039ACC Slot: 83
	protected override List<UIRoomBaseController.RoomGameSettingData> PrepareGameSettingData() { }

	// RVA: 0x3039B7C Offset: 0x3039B7C VA: 0x3039B7C Slot: 84
	protected override void UpdateGameSetting(List<UIRoomBaseController.RoomGameSettingData> settings) { }

	// RVA: 0x3039FAC Offset: 0x3039FAC VA: 0x3039FAC
	private Transform GetSettingSectionGrid(UIModelCustomRoom.ECustomRoomGameSetting setting) { }

	// RVA: 0x303A0D4 Offset: 0x303A0D4 VA: 0x303A0D4
	private void RepositionSettingSections() { }

	// RVA: 0x303ABB8 Offset: 0x303ABB8 VA: 0x303ABB8
	private void RefreshRoomTags() { }

	// RVA: 0x303B118 Offset: 0x303B118 VA: 0x303B118 Slot: 100
	protected override void OnInfoPanelOpenClick() { }

	// RVA: 0x303B1F0 Offset: 0x303B1F0 VA: 0x303B1F0 Slot: 101
	protected override void OnInfoPanelCloseClick() { }

	// RVA: 0x303B2F0 Offset: 0x303B2F0 VA: 0x303B2F0 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x303B3E4 Offset: 0x303B3E4 VA: 0x303B3E4 Slot: 82
	protected override void RefreshUIData(bool mapModeChanged) { }

	// RVA: 0x303B5E4 Offset: 0x303B5E4 VA: 0x303B5E4
	private void OnRestrictionBannerClick() { }

	// RVA: 0x303B644 Offset: 0x303B644 VA: 0x303B644
	private void OpenSkillRestrictionWindow() { }

	// RVA: 0x303858C Offset: 0x303858C VA: 0x303858C
	private void RefreshHonorChallengeMapTexture() { }

	// RVA: 0x303B7C4 Offset: 0x303B7C4 VA: 0x303B7C4
	private void OnUICameraCustomInput() { }

	// RVA: 0x303B9E4 Offset: 0x303B9E4 VA: 0x303B9E4
	private void OnSendRecruitSuccess() { }

	// RVA: 0x3038BAC Offset: 0x3038BAC VA: 0x3038BAC
	public void RefreshHostActivityStatusUI(bool isHostActive) { }

	// RVA: 0x303BB9C Offset: 0x303BB9C VA: 0x303BB9C
	public void .ctor() { }

	// RVA: 0x303BC88 Offset: 0x303BC88 VA: 0x303BC88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x303BC90 Offset: 0x303BC90 VA: 0x303BC90
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x303BC98 Offset: 0x303BC98 VA: 0x303BC98
	public bool <>iFixBaseProxy_IsFreeToStartRoom() { }

	// RVA: 0x303BCA0 Offset: 0x303BCA0 VA: 0x303BCA0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x303BCA8 Offset: 0x303BCA8 VA: 0x303BCA8
	public List<UIRoomBaseController.RoomGameSettingData> <>iFixBaseProxy_PrepareGameSettingData() { }

	// RVA: 0x303BCB0 Offset: 0x303BCB0 VA: 0x303BCB0
	public void <>iFixBaseProxy_UpdateGameSetting(List<UIRoomBaseController.RoomGameSettingData> P0) { }

	// RVA: 0x303BCB8 Offset: 0x303BCB8 VA: 0x303BCB8
	public void <>iFixBaseProxy_OnInfoPanelOpenClick() { }

	// RVA: 0x303BCC0 Offset: 0x303BCC0 VA: 0x303BCC0
	public void <>iFixBaseProxy_OnInfoPanelCloseClick() { }

	// RVA: 0x303BCC8 Offset: 0x303BCC8 VA: 0x303BCC8
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x303BCD0 Offset: 0x303BCD0 VA: 0x303BCD0
	public void <>iFixBaseProxy_RefreshUIData(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 20330
{

	// Fields
	public UIModelRoomPreset presetModel; // 0x10
	public UIModelCustomRoom.ERoomSettingType[] types; // 0x18

	// Methods

	// RVA: 0x303ABB0 Offset: 0x303ABB0 VA: 0x303ABB0
	public void .ctor() { }

	// RVA: 0x303BCD8 Offset: 0x303BCD8 VA: 0x303BCD8
	internal int <RepositionSettingSections>b__0(int left, int right) { }
}
