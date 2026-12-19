// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIUGCBridgingGameScene // TypeDefIndex: 27749
{

	// Fields
	private Dictionary<string, IUIHUDBaseController> m_InternalHudControllers; // 0x10
	private Dictionary<string, UIHUDUGC_CustomHudController> m_CustomHudControllers; // 0x18
	private Dictionary<string, IUIHUDBaseController> m_HudWidgetControllers; // 0x20
	private UGC_CommonHudSwitchController m_CommonHudSwitchController; // 0x28
	private Dictionary<uint, string> m_SpecialInternalHudConfigs; // 0x30
	private List<UGCHud3DContainerDepth> m_Hud3DContainer; // 0x38
	private UGCHud3DRenderTargetTextureManager m_RenderTargetTextureManager; // 0x40
	private bool m_IsInitialized; // 0x48
	private Dictionary<string, List<string>> m_CachedChildrenWidgetID; // 0x50
	private UIHUDUGC_IconFlyController m_UIHUDUGC_IconFlyController; // 0x58
	private UIHUDUGC_AvatarVaultController m_UIHUDUGC_AvatarVaultController; // 0x60
	private UIInGameChatParentController m_InGameChatParentController; // 0x68
	private bool m_IsOpeningChatWindow; // 0x70
	private bool m_IsInGameWardrobeOpen; // 0x71
	private UGCBindEffectManager m_BindEffectManager; // 0x78
	private UGCGraphicsManager m_GraphicsManager; // 0x80
	private Light m_DLight; // 0x88
	private UIInGameScene m_Owner; // 0x90
	private UGCPersonaModule llmModule; // 0x98

	// Properties
	private UGCPersonaModule LLMModule { get; }
	public Transform UiHudPanelStatic { get; }
	public Transform UiHudPanelDynamic { get; }
	public UGCHud3DRenderTargetTextureManager RenderTargetTextureManager { get; }
	public bool IsChatWindowOpened { get; }

	// Methods

	// RVA: 0x4F3B5D8 Offset: 0x4F3B5D8 VA: 0x4F3B5D8
	private UGCPersonaModule get_LLMModule() { }

	// RVA: 0x4F3B768 Offset: 0x4F3B768 VA: 0x4F3B768
	public void .ctor(UIInGameScene scene) { }

	// RVA: 0x4F3B974 Offset: 0x4F3B974 VA: 0x4F3B974
	public Transform get_UiHudPanelStatic() { }

	// RVA: 0x4F3B9DC Offset: 0x4F3B9DC VA: 0x4F3B9DC
	public Transform get_UiHudPanelDynamic() { }

	// RVA: 0x4F3BA44 Offset: 0x4F3BA44 VA: 0x4F3BA44
	public UGCHud3DRenderTargetTextureManager get_RenderTargetTextureManager() { }

	// RVA: 0x4F3BC20 Offset: 0x4F3BC20 VA: 0x4F3BC20
	public void Init() { }

	// RVA: 0x4F3DEE8 Offset: 0x4F3DEE8 VA: 0x4F3DEE8
	public void UnInit() { }

	// RVA: 0x4F3FDAC Offset: 0x4F3FDAC VA: 0x4F3FDAC
	public void OnGameVoiceHudCreated() { }

	// RVA: 0x4F3FE30 Offset: 0x4F3FE30 VA: 0x4F3FE30
	private void OnAddCountdownHud(string entityID) { }

	// RVA: 0x4F3FFC8 Offset: 0x4F3FFC8 VA: 0x4F3FFC8
	private void OnAddOpeningBannerHud(string entityID) { }

	// RVA: 0x4F4019C Offset: 0x4F4019C VA: 0x4F4019C
	private void OnAddTwoTeamRoundStartBannerHud(string entityID) { }

	// RVA: 0x4F40370 Offset: 0x4F40370 VA: 0x4F40370
	private void OnAddNormalRoundStartBannerHud(string entityID) { }

	// RVA: 0x4F40544 Offset: 0x4F40544 VA: 0x4F40544
	private void OnAddTeamRoundScoreBannerHud(string entityID) { }

	// RVA: 0x4F40718 Offset: 0x4F40718 VA: 0x4F40718
	private void OnAddCheckPointMgrHud(string entityID) { }

	// RVA: 0x4F408E0 Offset: 0x4F408E0 VA: 0x4F408E0
	private void OnAddRoundResultShowTimeHud(string entityID) { }

	// RVA: 0x4F40AB4 Offset: 0x4F40AB4 VA: 0x4F40AB4
	private void OnAddRoundNumHud(string entityID) { }

	// RVA: 0x4F40C4C Offset: 0x4F40C4C VA: 0x4F40C4C
	private void OnAddPhaseCountDownHud(string entityID) { }

	// RVA: 0x4F40E20 Offset: 0x4F40E20 VA: 0x4F40E20
	private void OnAddMatchInfoSubTitleHud(string entityID) { }

	// RVA: 0x4F40FF4 Offset: 0x4F40FF4 VA: 0x4F40FF4
	private void OnAddTwoTeamMatchInfoHud(string entityID) { }

	// RVA: 0x4F411C8 Offset: 0x4F411C8 VA: 0x4F411C8
	private void OnAddTeamMatchInfoHud(string entityID) { }

	// RVA: 0x4F4139C Offset: 0x4F4139C VA: 0x4F4139C
	private void OnAddTwoTeamFactionHud(string entityID) { }

	// RVA: 0x4F41570 Offset: 0x4F41570 VA: 0x4F41570
	private void OnAddTwoTeamRoundScoreBannerHud(string entityID) { }

	// RVA: 0x4F41744 Offset: 0x4F41744 VA: 0x4F41744
	private void OnAddResultBannerHud(string entityID) { }

	// RVA: 0x4F41918 Offset: 0x4F41918 VA: 0x4F41918
	private void OnAddTwoTeamLeaderboardHud(string entityID) { }

	// RVA: 0x4F41AEC Offset: 0x4F41AEC VA: 0x4F41AEC
	private void OnAddMoreTeamLeaderboardHud(string entityID) { }

	// RVA: 0x4F41CC0 Offset: 0x4F41CC0 VA: 0x4F41CC0
	private void OnAddTwoTeamLeaderboardHudV2(string entityID) { }

	// RVA: 0x4F41E94 Offset: 0x4F41E94 VA: 0x4F41E94
	private void OnAddMoreTeamLeaderboardHudV2(string entityID) { }

	// RVA: 0x4F42068 Offset: 0x4F42068 VA: 0x4F42068
	private void OnAddTwoTeamMatchInfoSimpleNewHud(string entityID) { }

	// RVA: 0x4F4223C Offset: 0x4F4223C VA: 0x4F4223C
	private void OnAddLeaderboardButtonHud(string entityID) { }

	// RVA: 0x4F423D4 Offset: 0x4F423D4 VA: 0x4F423D4
	private void OnAddCustomHud(string entityID) { }

	// RVA: 0x4F42AA0 Offset: 0x4F42AA0 VA: 0x4F42AA0
	private void OnAddCustomHudWidget(DCJIINBALOC entityType, string entityID) { }

	// RVA: 0x4F42DAC Offset: 0x4F42DAC VA: 0x4F42DAC
	private void OnAddHudEmptyWidget(string entityID) { }

	// RVA: 0x4F42E1C Offset: 0x4F42E1C VA: 0x4F42E1C
	private void OnAddHudImageWidget(string entityID) { }

	// RVA: 0x4F42E8C Offset: 0x4F42E8C VA: 0x4F42E8C
	private void OnAddHudLabelWidget(string entityID) { }

	// RVA: 0x4F42EFC Offset: 0x4F42EFC VA: 0x4F42EFC
	private void OnAddHudButtonWidget(string entityID) { }

	// RVA: 0x4F42F6C Offset: 0x4F42F6C VA: 0x4F42F6C
	private void OnAddHudInputWidget(string entityID) { }

	// RVA: 0x4F42FDC Offset: 0x4F42FDC VA: 0x4F42FDC
	private void OnAddHudEmptyPanel(string entityID) { }

	// RVA: 0x4F4304C Offset: 0x4F4304C VA: 0x4F4304C
	private void OnAddHudScrollView(string entityID) { }

	// RVA: 0x4F4318C Offset: 0x4F4318C VA: 0x4F4318C
	private void OnAddHudEasyList(string entityID) { }

	// RVA: 0x4F431FC Offset: 0x4F431FC VA: 0x4F431FC
	private void OnAddUIWidgetEasyCell(string entityID) { }

	// RVA: 0x4F4326C Offset: 0x4F4326C VA: 0x4F4326C
	private void OnAddHudGrid(string entityID) { }

	// RVA: 0x4F432DC Offset: 0x4F432DC VA: 0x4F432DC
	private void OnAddHudLayout(string entityID) { }

	// RVA: 0x4F4334C Offset: 0x4F4334C VA: 0x4F4334C
	private void OnAddHud3DContainer(string entityID) { }

	// RVA: 0x4F433BC Offset: 0x4F433BC VA: 0x4F433BC
	private void OnAddHudTexture(string entityID) { }

	// RVA: 0x4F4342C Offset: 0x4F4342C VA: 0x4F4342C
	private void OnAddHud3DRenderTargetTexture(string entityID) { }

	// RVA: 0x4F4349C Offset: 0x4F4349C VA: 0x4F4349C
	private void OnAddHudProfileInfo(string entityID) { }

	// RVA: 0x4F4350C Offset: 0x4F4350C VA: 0x4F4350C
	private void OnAddHudToggle(string entityID) { }

	// RVA: 0x4F4357C Offset: 0x4F4357C VA: 0x4F4357C
	private void OnAddHudTouchPad(string entityID) { }

	// RVA: 0x4F435EC Offset: 0x4F435EC VA: 0x4F435EC
	private void OnAddHudJoystick(string entityID) { }

	// RVA: 0x4F4365C Offset: 0x4F4365C VA: 0x4F4365C
	private void OnAddHudSocialButtonWidget(string entityID) { }

	// RVA: 0x4F436CC Offset: 0x4F436CC VA: 0x4F436CC
	private void OnAddFactionInfoHud(string entityID) { }

	// RVA: 0x4F438A0 Offset: 0x4F438A0 VA: 0x4F438A0
	private void OnAddIconNotificationHud(string entityID) { }

	// RVA: 0x4F43A74 Offset: 0x4F43A74 VA: 0x4F43A74
	private void OnAddTwoTeamMatchInfoSimpleHud(string entityID) { }

	// RVA: 0x4F43C48 Offset: 0x4F43C48 VA: 0x4F43C48
	private void OnAddCountdownReminderHud(string entityID) { }

	// RVA: 0x4F43E1C Offset: 0x4F43E1C VA: 0x4F43E1C
	private void OnAddTweenTipsHud(string entityID) { }

	// RVA: 0x4F43FF0 Offset: 0x4F43FF0 VA: 0x4F43FF0
	private void OnAddRoundTransitionHud(string entityID) { }

	// RVA: 0x4F441C4 Offset: 0x4F441C4 VA: 0x4F441C4
	private void OnAddSingleLeaderboardHud(string entityID) { }

	// RVA: 0x4F44398 Offset: 0x4F44398 VA: 0x4F44398
	private void OnAddZombieLevelHud(string entityID) { }

	// RVA: 0x4F44534 Offset: 0x4F44534 VA: 0x4F44534
	private void OnAddAddScoreVFXHud(string entityID) { }

	// RVA: 0x4F446CC Offset: 0x4F446CC VA: 0x4F446CC
	private void OnAddZombieVFXHud(string entityID) { }

	// RVA: 0x4F44864 Offset: 0x4F44864 VA: 0x4F44864
	private void OnAddTimeTweenTipsHud(string entityID) { }

	// RVA: 0x4F44A00 Offset: 0x4F44A00 VA: 0x4F44A00
	private void OnAddUGCPlayerHeadHud(string entityID) { }

	// RVA: 0x4F44BC8 Offset: 0x4F44BC8 VA: 0x4F44BC8
	private void OnAddUGCAniTriggerHud(string entityID) { }

	// RVA: 0x4F44D6C Offset: 0x4F44D6C VA: 0x4F44D6C
	private void OnAddUGCShopHud(string entityID) { }

	// RVA: 0x4F44F04 Offset: 0x4F44F04 VA: 0x4F44F04
	private void OnAddActionHud(string entityID) { }

	// RVA: 0x4F450A4 Offset: 0x4F450A4 VA: 0x4F450A4
	private void OnAddWalletHud(string entityID) { }

	// RVA: 0x4F4523C Offset: 0x4F4523C VA: 0x4F4523C
	private void OnAddChooseCardHud(string entityID) { }

	// RVA: 0x4F45410 Offset: 0x4F45410 VA: 0x4F45410
	private void OnAddIdentityNotifyHud(string entityID) { }

	// RVA: 0x4F455E4 Offset: 0x4F455E4 VA: 0x4F455E4
	private void OnAddTitleBannerHud(string entityID) { }

	// RVA: 0x4F457B8 Offset: 0x4F457B8 VA: 0x4F457B8
	private void OnAddFiveSecondCountDownHud(string entityID) { }

	// RVA: 0x4F4598C Offset: 0x4F4598C VA: 0x4F4598C
	private void OnAddCommonHudSwitchHud(string entityId) { }

	// RVA: 0x4F45E78 Offset: 0x4F45E78 VA: 0x4F45E78
	private void OnAddSkillButtonHud(string entityId) { }

	// RVA: 0x4F4604C Offset: 0x4F4604C VA: 0x4F4604C
	private void OnAddProgressbarHud(string entityId) { }

	// RVA: 0x4F46214 Offset: 0x4F46214 VA: 0x4F46214
	private void OnAddHPbarHud(string entityId) { }

	// RVA: 0x4F463E8 Offset: 0x4F463E8 VA: 0x4F463E8
	private void OnAddHeartbeatEffectHud(string entityId) { }

	// RVA: 0x4F465BC Offset: 0x4F465BC VA: 0x4F465BC
	private void OnAddTextTipsHud(string entityId) { }

	// RVA: 0x4F46790 Offset: 0x4F46790 VA: 0x4F46790
	private void OnAddTwoTeamResultHud(string entityId) { }

	// RVA: 0x4F469E4 Offset: 0x4F469E4 VA: 0x4F469E4
	private void OnAddMultiTeamResultHud(string entityId) { }

	// RVA: 0x4F46C38 Offset: 0x4F46C38 VA: 0x4F46C38
	private void OnAddCameraRayCastHud(string entityId) { }

	// RVA: 0x4F46E0C Offset: 0x4F46E0C VA: 0x4F46E0C
	private void OnAddProgressCircleHud(string entityId) { }

	// RVA: 0x4F46FE0 Offset: 0x4F46FE0 VA: 0x4F46FE0
	private void OnAddScoreBarHud(string entityID) { }

	// RVA: 0x4F471B4 Offset: 0x4F471B4 VA: 0x4F471B4
	private void OnAddSprayResultHud(string entityID) { }

	// RVA: 0x4F47388 Offset: 0x4F47388 VA: 0x4F47388
	private void OnAddHintButtonHud(string entityID) { }

	// RVA: 0x4F4755C Offset: 0x4F4755C VA: 0x4F4755C
	private void OnAddTipHud(string entityID) { }

	// RVA: 0x4F47730 Offset: 0x4F47730 VA: 0x4F47730
	private void OnAddProgressSkillButtonHud(string entityID) { }

	// RVA: 0x4F47904 Offset: 0x4F47904 VA: 0x4F47904
	private void OnAddCSRoundInfoHud(string entityID) { }

	// RVA: 0x4F47AD8 Offset: 0x4F47AD8 VA: 0x4F47AD8
	private void OnAddCSRoundResultHud(string entityID) { }

	// RVA: 0x4F47CAC Offset: 0x4F47CAC VA: 0x4F47CAC
	private void OnAddDirectionRulerHud(string entityID) { }

	// RVA: 0x4F47E48 Offset: 0x4F47E48 VA: 0x4F47E48
	public bool OpenInGameWardrobeHud() { }

	// RVA: 0x4F48254 Offset: 0x4F48254 VA: 0x4F48254
	public void CloseInGameWardrobeHud() { }

	// RVA: 0x4F48374 Offset: 0x4F48374 VA: 0x4F48374
	private void DispatchInGameWardrobeClosedEvent() { }

	// RVA: 0x4F484D8 Offset: 0x4F484D8 VA: 0x4F484D8
	public void RefreshInGameWardrobeAdditionalOutfit(UIHUDUGC_AvatarVaultAdditionalOutfitData additionalOutfitData) { }

	// RVA: 0x4F485CC Offset: 0x4F485CC VA: 0x4F485CC
	private void OnRemoveInternalHud(string entityID) { }

	// RVA: 0x4F48760 Offset: 0x4F48760 VA: 0x4F48760
	private void OnRemoveCustomHud(string entityID) { }

	// RVA: 0x4F4885C Offset: 0x4F4885C VA: 0x4F4885C
	private void OnRemoveCustomHudWidget(string entityID) { }

	// RVA: 0x4F489D8 Offset: 0x4F489D8 VA: 0x4F489D8
	private void OnAddChatChannel(string entityID) { }

	// RVA: 0x4F48B28 Offset: 0x4F48B28 VA: 0x4F48B28
	private void OnAddCommonHudSwitchController(string entityID) { }

	// RVA: 0x4F49794 Offset: 0x4F49794 VA: 0x4F49794
	private void SpeakerBtnHUDCommonHudSwitch(UGC_CommonHudSwitchController.ESwitchValue switchValue) { }

	// RVA: 0x4F49944 Offset: 0x4F49944 VA: 0x4F49944
	private void MicroPhoneBtnHUDCommonHudSwitch(UGC_CommonHudSwitchController.ESwitchValue switchValue) { }

	// RVA: 0x4F49AF4 Offset: 0x4F49AF4 VA: 0x4F49AF4
	private void OnRemoveCommonHudSwitchController(string entityID) { }

	// RVA: 0x4F49B64 Offset: 0x4F49B64 VA: 0x4F49B64
	private void OnAddLLMChatHud(string entityID) { }

	// RVA: 0x4F49DF8 Offset: 0x4F49DF8 VA: 0x4F49DF8
	private void OnAddMidGameExitConfig(string entityID) { }

	// RVA: 0x4F49EA4 Offset: 0x4F49EA4 VA: 0x4F49EA4
	public bool get_IsChatWindowOpened() { }

	// RVA: 0x4F49F8C Offset: 0x4F49F8C VA: 0x4F49F8C
	public UIInGameChatParentController OpenChatWindow() { }

	// RVA: 0x4F4A2E8 Offset: 0x4F4A2E8 VA: 0x4F4A2E8
	public void CloseChatWindow() { }

	// RVA: 0x4F4A368 Offset: 0x4F4A368 VA: 0x4F4A368
	public void OnChatWindowClosing(UIInGameChatParentController chatController) { }

	// RVA: 0x4F3DDEC Offset: 0x4F3DDEC VA: 0x4F3DDEC
	public UIHUDUGC_IconFlyController GetIconFlyController() { }

	// RVA: 0x4F4A458 Offset: 0x4F4A458 VA: 0x4F4A458
	public void AddHud3DContainer(UGCHud3DContainerDepth container) { }

	// RVA: 0x4F4A690 Offset: 0x4F4A690 VA: 0x4F4A690
	public void RemoveHud3DContainer(string entityID) { }

	// RVA: 0x4F4A804 Offset: 0x4F4A804 VA: 0x4F4A804
	public void SortHud3DContainer() { }

	// RVA: 0x4F4AAEC Offset: 0x4F4AAEC VA: 0x4F4AAEC
	public void AddCachedChildrenWidgetID(string parentID, string childID) { }

	// RVA: 0x4F4AD70 Offset: 0x4F4AD70 VA: 0x4F4AD70
	public void GetCachedChildrenWidgetID(string parentID, out List<string> childrenID) { }

	// RVA: 0x4F4AE24 Offset: 0x4F4AE24 VA: 0x4F4AE24
	public void RemoveCachedParentWidgetID(string parentID) { }

	// RVA: 0x4F4AF84 Offset: 0x4F4AF84 VA: 0x4F4AF84
	public void RemoveCachedChildrenWidgetID(string parentID, string childID) { }

	// RVA: 0x4F4B148 Offset: 0x4F4B148 VA: 0x4F4B148
	public string GetHudConfig(DCJIINBALOC type) { }

	// RVA: 0x4F4B214 Offset: 0x4F4B214 VA: 0x4F4B214
	public IUIHUDBaseController FindInternalHudByType(Type type) { }

	// RVA: 0x4F4B448 Offset: 0x4F4B448 VA: 0x4F4B448
	public IUIHUDBaseController FindWidgetByID(string widgetID) { }

	// RVA: 0x4F4B528 Offset: 0x4F4B528 VA: 0x4F4B528
	public UIHUDUGC_CustomHudController GetCustomHud(string entityId) { }

	// RVA: 0x4F4B5E4 Offset: 0x4F4B5E4 VA: 0x4F4B5E4
	public UGCCommonHudData GetCommonHudData(int target) { }

	// RVA: 0x4F4BCD4 Offset: 0x4F4BCD4 VA: 0x4F4BCD4
	public HudConfigItem GetLockedPlayerHudConfig(string configName) { }

	// RVA: 0x4F4BF34 Offset: 0x4F4BF34 VA: 0x4F4BF34
	public void ClearAllCustomHud() { }

	// RVA: 0x4F4C128 Offset: 0x4F4C128 VA: 0x4F4C128
	public void SetAllCustomHudVisibility(bool isVisible) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27745
{

	// Fields
	public static readonly UIUGCBridgingGameScene.<>c <>9; // 0x0
	public static Comparison<UGCHud3DContainerDepth> <>9__133_0; // 0x8

	// Methods

	// RVA: 0x4F4C30C Offset: 0x4F4C30C VA: 0x4F4C30C
	private static void .cctor() { }

	// RVA: 0x4F4C370 Offset: 0x4F4C370 VA: 0x4F4C370
	public void .ctor() { }

	// RVA: 0x4F4C378 Offset: 0x4F4C378 VA: 0x4F4C378
	internal int <SortHud3DContainer>b__133_0(UGCHud3DContainerDepth a, UGCHud3DContainerDepth b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass131_0 // TypeDefIndex: 27746
{

	// Fields
	public UGCHud3DContainerDepth container; // 0x10

	// Methods

	// RVA: 0x4F4A688 Offset: 0x4F4A688 VA: 0x4F4A688
	public void .ctor() { }

	// RVA: 0x4F4C3E4 Offset: 0x4F4C3E4 VA: 0x4F4C3E4
	internal bool <AddHud3DContainer>b__0(UGCHud3DContainerDepth e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass132_0 // TypeDefIndex: 27747
{

	// Fields
	public string entityID; // 0x10

	// Methods

	// RVA: 0x4F4A7FC Offset: 0x4F4A7FC VA: 0x4F4A7FC
	public void .ctor() { }

	// RVA: 0x4F4C410 Offset: 0x4F4C410 VA: 0x4F4C410
	internal bool <RemoveHud3DContainer>b__0(UGCHud3DContainerDepth e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass137_0 // TypeDefIndex: 27748
{

	// Fields
	public string childID; // 0x10

	// Methods

	// RVA: 0x4F4B140 Offset: 0x4F4B140 VA: 0x4F4B140
	public void .ctor() { }

	// RVA: 0x4F4C434 Offset: 0x4F4C434 VA: 0x4F4C434
	internal bool <RemoveCachedChildrenWidgetID>b__0(string e) { }
}
