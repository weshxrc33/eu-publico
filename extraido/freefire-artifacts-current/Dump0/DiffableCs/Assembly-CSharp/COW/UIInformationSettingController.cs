// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIInformationSettingController : UISettingContentBase // TypeDefIndex: 22362
{

	// Fields
	private readonly List<int> m_Val10; // 0xC0
	private readonly List<int> m_Val01; // 0xC8
	private readonly List<string> m_Key; // 0xD0
	private UIInformationSettingView m_View; // 0xD8
	private Dictionary<int, UICommonSettingContentShortController> m_CtrlDict; // 0xE0
	private Dictionary<int, CommonSettingContentData> m_DataDict; // 0xE8

	// Methods

	// RVA: 0x3A5BCA8 Offset: 0x3A5BCA8 VA: 0x3A5BCA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A5BD54 Offset: 0x3A5BD54 VA: 0x3A5BD54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A5D63C Offset: 0x3A5D63C VA: 0x3A5D63C
	public void ShowDefaultCDN() { }

	// RVA: 0x3A5D7B4 Offset: 0x3A5D7B4 VA: 0x3A5D7B4 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x3A5D9FC Offset: 0x3A5D9FC VA: 0x3A5D9FC
	private void Start() { }

	// RVA: 0x3A5DA70 Offset: 0x3A5DA70 VA: 0x3A5DA70 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3A5DAD4 Offset: 0x3A5DAD4 VA: 0x3A5DAD4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3A5DB38 Offset: 0x3A5DB38 VA: 0x3A5DB38 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3A5DB9C Offset: 0x3A5DB9C VA: 0x3A5DB9C
	public void SetViewData() { }

	// RVA: 0x3A5D838 Offset: 0x3A5D838 VA: 0x3A5D838
	private void RefreshBtnsState() { }

	[IteratorStateMachine]
	// RVA: 0x3A5DC38 Offset: 0x3A5DC38 VA: 0x3A5DC38
	private IEnumerator RefreshScroll() { }

	// RVA: 0x3A5CA8C Offset: 0x3A5CA8C VA: 0x3A5CA8C
	private CommonSettingContentData CreateNotificationBlockData() { }

	// RVA: 0x3A5F6BC Offset: 0x3A5F6BC VA: 0x3A5F6BC
	private void ResetNotifactionToDefault() { }

	// RVA: 0x3A5DCEC Offset: 0x3A5DCEC VA: 0x3A5DCEC
	private InGameSettingItemDataToggleBtns CreateSafezoneModeData() { }

	// RVA: 0x3A5F908 Offset: 0x3A5F908 VA: 0x3A5F908
	private void OnSafeZoneModeClick(int value) { }

	// RVA: 0x3A5FB44 Offset: 0x3A5FB44 VA: 0x3A5FB44
	private int GetSafeZoneModeSelectBtn() { }

	// RVA: 0x3A5E1E0 Offset: 0x3A5E1E0 VA: 0x3A5E1E0
	private InGameSettingItemDataToggleBtns CreateEnemyFireData() { }

	// RVA: 0x3A5FBE8 Offset: 0x3A5FBE8 VA: 0x3A5FBE8
	private int GetEnemyFireSelectBtn() { }

	// RVA: 0x3A5EB30 Offset: 0x3A5EB30 VA: 0x3A5EB30
	private InGameSettingItemDataToggleBtns CreateAutoQuickMessage() { }

	// RVA: 0x3A5E64C Offset: 0x3A5E64C VA: 0x3A5E64C
	private CommonSettingItemDataBase CreateItemFinderModeData() { }

	// RVA: 0x3A5FCA0 Offset: 0x3A5FCA0 VA: 0x3A5FCA0
	private int GetItemFindModeSelectBtn() { }

	// RVA: 0x3A5FD4C Offset: 0x3A5FD4C VA: 0x3A5FD4C
	private void OnItemFinderModeClick(int value) { }

	// RVA: 0x3A5EFEC Offset: 0x3A5EFEC VA: 0x3A5EFEC
	private InGameSettingItemDataToggleBtns CreateIngameEmojiData() { }

	// RVA: 0x3A5FE14 Offset: 0x3A5FE14 VA: 0x3A5FE14
	private void OnEmojiRecieveOn() { }

	// RVA: 0x3A5FEC4 Offset: 0x3A5FEC4 VA: 0x3A5FEC4
	private void OnEmojiRecieveOff() { }

	// RVA: 0x3A5FF74 Offset: 0x3A5FF74 VA: 0x3A5FF74
	private int GetEmojiRecieveBtn() { }

	// RVA: 0x3A5F354 Offset: 0x3A5F354 VA: 0x3A5F354
	private InGameSettingItemDataToggleBtns CreateDebuffIconDisplayData() { }

	// RVA: 0x3A60018 Offset: 0x3A60018 VA: 0x3A60018
	private void OnDebuffIconDisplayClick(int value) { }

	// RVA: 0x3A600D0 Offset: 0x3A600D0 VA: 0x3A600D0
	private int GetDebuffIconDisplaySelectBtn() { }

	// RVA: 0x3A5FA18 Offset: 0x3A5FA18 VA: 0x3A5FA18
	private void DispatchDebuffIconDisplayChange() { }

	// RVA: 0x3A5C978 Offset: 0x3A5C978 VA: 0x3A5C978
	private CommonSettingContentData CreateScoreBlockData() { }

	// RVA: 0x3A605E8 Offset: 0x3A605E8 VA: 0x3A605E8
	private void ResetScoreBlockToDefault() { }

	// RVA: 0x3A60188 Offset: 0x3A60188 VA: 0x3A60188
	private InGameSettingItemDataToggleBtns CreateBrScoreBoardOpenModeData() { }

	// RVA: 0x3A606C0 Offset: 0x3A606C0 VA: 0x3A606C0
	private void OnBrScoreBoardSettingClick(bool value) { }

	// RVA: 0x3A60788 Offset: 0x3A60788 VA: 0x3A60788
	private void OnBrScoreBoardOpenModeClick(bool value) { }

	// RVA: 0x3A60850 Offset: 0x3A60850 VA: 0x3A60850
	private int GetBrScoreBoardOpenModeBtn() { }

	// RVA: 0x3A5C3B4 Offset: 0x3A5C3B4 VA: 0x3A5C3B4
	private CommonSettingContentData CreateVisualBlockData() { }

	// RVA: 0x3A62E68 Offset: 0x3A62E68 VA: 0x3A62E68
	private void ResetVisualBlockToDefault() { }

	// RVA: 0x3A63080 Offset: 0x3A63080 VA: 0x3A63080
	private void ResetBotAgentToDefault() { }

	// RVA: 0x3A633F8 Offset: 0x3A633F8 VA: 0x3A633F8
	private void ResetBotAgentCSToDefault() { }

	// RVA: 0x3A60924 Offset: 0x3A60924 VA: 0x3A60924
	private InGameSettingItemDataToggleBtns CreateCrossHairModeData() { }

	// RVA: 0x3A5D704 Offset: 0x3A5D704 VA: 0x3A5D704
	private int GetCrossHairModeSelectBtn() { }

	// RVA: 0x3A636EC Offset: 0x3A636EC VA: 0x3A636EC
	private void OnCrossHairModeClick(int value) { }

	// RVA: 0x3A60C8C Offset: 0x3A60C8C VA: 0x3A60C8C
	private InGameSettingItemDataToggleBtns CreateDamageSettingData() { }

	// RVA: 0x3A637B4 Offset: 0x3A637B4 VA: 0x3A637B4
	private void OnDamageSettingClick(int value) { }

	// RVA: 0x3A6387C Offset: 0x3A6387C VA: 0x3A6387C
	private int GetDamageSettingSelectBtn() { }

	// RVA: 0x3A60FF0 Offset: 0x3A60FF0 VA: 0x3A60FF0
	private InGameSettingItemDataToggleBtns CreateDamageLabelTotalData() { }

	// RVA: 0x3A63920 Offset: 0x3A63920 VA: 0x3A63920
	private void OnDamageLabelTotalClick(bool open) { }

	// RVA: 0x3A639E8 Offset: 0x3A639E8 VA: 0x3A639E8
	private int GetDamageLabelTotalSelectBtn() { }

	// RVA: 0x3A61358 Offset: 0x3A61358 VA: 0x3A61358
	private InGameSettingItemDataToggleBtns CreateBloodModeData() { }

	// RVA: 0x3A63AA0 Offset: 0x3A63AA0 VA: 0x3A63AA0
	private void OnBloodModeClick(BloodType value) { }

	// RVA: 0x3A63B68 Offset: 0x3A63B68 VA: 0x3A63B68
	private int GetBloodModeSelectBtn() { }

	// RVA: 0x3A61814 Offset: 0x3A61814 VA: 0x3A61814
	private InGameSettingItemDataToggleBtns CreateHitHintData() { }

	// RVA: 0x3A63C14 Offset: 0x3A63C14 VA: 0x3A63C14
	private void OnHitHintClassicClick(bool value) { }

	// RVA: 0x3A63CDC Offset: 0x3A63CDC VA: 0x3A63CDC
	private int GetHitHintSelectBtn() { }

	// RVA: 0x3A61B7C Offset: 0x3A61B7C VA: 0x3A61B7C
	private InGameSettingItemDataToggleBtns CreateAutoQuickChatV2SettingData() { }

	// RVA: 0x3A63D8C Offset: 0x3A63D8C VA: 0x3A63D8C
	private int GetAutoQuickChatV2SelectBtn() { }

	// RVA: 0x3A63E44 Offset: 0x3A63E44 VA: 0x3A63E44
	private InGameSettingItemDataToggleBtns CreateToggleATKContainerData() { }

	// RVA: 0x3A641AC Offset: 0x3A641AC VA: 0x3A641AC
	private void OnToggleATKContainerClick(bool value) { }

	// RVA: 0x3A64274 Offset: 0x3A64274 VA: 0x3A64274
	private int GetToggleATKContainerSelectBtn() { }

	// RVA: 0x3A6432C Offset: 0x3A6432C VA: 0x3A6432C
	private InGameSettingItemDataToggleBtns CreateToggleZoneContainerData() { }

	// RVA: 0x3A64694 Offset: 0x3A64694 VA: 0x3A64694
	private void OnToggleZoneContainerClick(bool value) { }

	// RVA: 0x3A6475C Offset: 0x3A6475C VA: 0x3A6475C
	private int GetToggleZoneContainerSelectBtn() { }

	// RVA: 0x3A61FE8 Offset: 0x3A61FE8 VA: 0x3A61FE8
	private InGameSettingItemDataToggleBtns CreatePlayerOutlineData() { }

	// RVA: 0x3A64814 Offset: 0x3A64814 VA: 0x3A64814
	private void OnShowPlayerOutlineClick(int value) { }

	// RVA: 0x3A648E0 Offset: 0x3A648E0 VA: 0x3A648E0
	private int GetShowPlayerOutlineSelectBtn() { }

	// RVA: 0x3A62388 Offset: 0x3A62388 VA: 0x3A62388
	private InGameSettingItemDataToggleBtns CreateTeamOutlineData() { }

	// RVA: 0x3A649A4 Offset: 0x3A649A4 VA: 0x3A649A4
	private void OnShowTeamOutlineClick(int value) { }

	// RVA: 0x3A64A70 Offset: 0x3A64A70 VA: 0x3A64A70
	private int GetShowTeamOutlineSelectBtn() { }

	// RVA: 0x3A62728 Offset: 0x3A62728 VA: 0x3A62728
	private InGameSettingItemDataToggleBtns CreatePlayerStatsShowSPData() { }

	// RVA: 0x3A64B34 Offset: 0x3A64B34 VA: 0x3A64B34
	private void OnPlayerStatsShowSPClick(int value) { }

	// RVA: 0x3A64BE8 Offset: 0x3A64BE8 VA: 0x3A64BE8
	private int GetPlayerStatsShowSPSelectBtn() { }

	// RVA: 0x3A62AC8 Offset: 0x3A62AC8 VA: 0x3A62AC8
	private InGameSettingItemDataToggleBtns CreateHint3DData() { }

	// RVA: 0x3A64CA0 Offset: 0x3A64CA0 VA: 0x3A64CA0
	private void OnShowHint3DClick(int value) { }

	// RVA: 0x3A64D6C Offset: 0x3A64D6C VA: 0x3A64D6C
	private int GetShowHint3DSelectBtn() { }

	// RVA: 0x3A5CF38 Offset: 0x3A5CF38 VA: 0x3A5CF38
	private CommonSettingContentData CreateBotAgentBlockData() { }

	// RVA: 0x3A64E30 Offset: 0x3A64E30 VA: 0x3A64E30
	private InGameSettingItemDataToggleBtns CreateBotAgentSwitchData() { }

	// RVA: 0x3A68A40 Offset: 0x3A68A40 VA: 0x3A68A40
	private void OnBotAgentSwitchClick(bool show) { }

	// RVA: 0x3A65214 Offset: 0x3A65214 VA: 0x3A65214
	private InGameSettingItemDataSlider CreateBotAgentVoiceVolumeData() { }

	// RVA: 0x3A65AE4 Offset: 0x3A65AE4 VA: 0x3A65AE4
	private InGameSettingItemDataToggleBtns CreateBotAgentCatLootData() { }

	// RVA: 0x3A65FD0 Offset: 0x3A65FD0 VA: 0x3A65FD0
	private InGameSettingItemDataToggleBtns CreateBotAgentCatOperationData() { }

	// RVA: 0x3A655F8 Offset: 0x3A655F8 VA: 0x3A655F8
	private InGameSettingItemDataToggleBtns CreateBotAgentCatFeedbackData() { }

	// RVA: 0x3A664BC Offset: 0x3A664BC VA: 0x3A664BC
	private InGameSettingItemDataToggleBtns CreateBotAgentCatGunHelperData() { }

	// RVA: 0x3A669A8 Offset: 0x3A669A8 VA: 0x3A669A8
	private InGameSettingItemDataToggleBtns CreateBotAgentCatSurviveTipData() { }

	// RVA: 0x3A66E94 Offset: 0x3A66E94 VA: 0x3A66E94
	private InGameSettingItemDataToggleBtns CreateBotAgentCSSwitchData() { }

	// RVA: 0x3A68C48 Offset: 0x3A68C48 VA: 0x3A68C48
	private void OnBotAgentCSSwitchClick(bool show) { }

	// RVA: 0x3A67278 Offset: 0x3A67278 VA: 0x3A67278
	private InGameSettingItemDataSlider CreateBotAgentCSVoiceVolumeData() { }

	// RVA: 0x3A67660 Offset: 0x3A67660 VA: 0x3A67660
	private InGameSettingItemDataToggleBtns CreateBotAgentCSRuleData() { }

	// RVA: 0x3A67B58 Offset: 0x3A67B58 VA: 0x3A67B58
	private InGameSettingItemDataToggleBtns CreateBotAgentCSShopData() { }

	// RVA: 0x3A68050 Offset: 0x3A68050 VA: 0x3A68050
	private InGameSettingItemDataToggleBtns CreateBotAgentCSBattleData() { }

	// RVA: 0x3A68548 Offset: 0x3A68548 VA: 0x3A68548
	private InGameSettingItemDataToggleBtns CreateBotAgentCSMapData() { }

	// RVA: 0x3A5D3F8 Offset: 0x3A5D3F8 VA: 0x3A5D3F8
	private CommonSettingContentData CreateAIChatBlockData() { }

	// RVA: 0x3A68E20 Offset: 0x3A68E20 VA: 0x3A68E20
	private InGameSettingItemDataToggleBtns CreateAIChatInGameSwitchData() { }

	// RVA: 0x3A6932C Offset: 0x3A6932C VA: 0x3A6932C
	private InGameSettingItemDataToggleBtns CreateAIChatInUGCSwitchData() { }

	// RVA: 0x3A5E054 Offset: 0x3A5E054 VA: 0x3A5E054
	private InGameSettingItemDataToggleBtns CreateCommonSettingToggleData(string CommonPrefKey, string leftLabelKey, List<int> valList, List<string> togglesKeyList, int defalutValue = 0, Action tipBtnClickCallBack, string newLabelPrefKey, Action OnCommonToggleChanged, uint subType = 0) { }

	// RVA: 0x3A69820 Offset: 0x3A69820 VA: 0x3A69820
	private void ShowSettingTips(string contentStr) { }

	// RVA: 0x3A69B90 Offset: 0x3A69B90 VA: 0x3A69B90 Slot: 60
	public override void ResetToDefault() { }

	// RVA: 0x3A5D530 Offset: 0x3A5D530 VA: 0x3A5D530
	private void ResetScrollViewWidth() { }

	// RVA: 0x3A69C24 Offset: 0x3A69C24 VA: 0x3A69C24
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3A6A0B8 Offset: 0x3A6A0B8 VA: 0x3A6A0B8
	private void <CreateSafezoneModeData>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A0C0 Offset: 0x3A6A0C0 VA: 0x3A6A0C0
	private void <CreateSafezoneModeData>b__21_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A0C8 Offset: 0x3A6A0C8 VA: 0x3A6A0C8
	private void <CreateItemFinderModeData>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A0D0 Offset: 0x3A6A0D0 VA: 0x3A6A0D0
	private void <CreateItemFinderModeData>b__27_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A0D8 Offset: 0x3A6A0D8 VA: 0x3A6A0D8
	private void <CreateItemFinderModeData>b__27_2() { }

	[CompilerGenerated]
	// RVA: 0x3A6A0E0 Offset: 0x3A6A0E0 VA: 0x3A6A0E0
	private void <CreateDebuffIconDisplayData>b__34_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A0E8 Offset: 0x3A6A0E8 VA: 0x3A6A0E8
	private void <CreateDebuffIconDisplayData>b__34_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A0F0 Offset: 0x3A6A0F0 VA: 0x3A6A0F0
	private void <CreateBrScoreBoardOpenModeData>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A11C Offset: 0x3A6A11C VA: 0x3A6A11C
	private void <CreateBrScoreBoardOpenModeData>b__40_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A148 Offset: 0x3A6A148 VA: 0x3A6A148
	private void <CreateBrScoreBoardOpenModeData>b__40_2() { }

	[CompilerGenerated]
	// RVA: 0x3A6A150 Offset: 0x3A6A150 VA: 0x3A6A150
	private void <CreateCrossHairModeData>b__48_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A158 Offset: 0x3A6A158 VA: 0x3A6A158
	private void <CreateCrossHairModeData>b__48_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A160 Offset: 0x3A6A160 VA: 0x3A6A160
	private void <CreateDamageSettingData>b__51_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A168 Offset: 0x3A6A168 VA: 0x3A6A168
	private void <CreateDamageSettingData>b__51_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A170 Offset: 0x3A6A170 VA: 0x3A6A170
	private void <CreateDamageLabelTotalData>b__54_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A178 Offset: 0x3A6A178 VA: 0x3A6A178
	private void <CreateDamageLabelTotalData>b__54_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A180 Offset: 0x3A6A180 VA: 0x3A6A180
	private void <CreateBloodModeData>b__57_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A188 Offset: 0x3A6A188 VA: 0x3A6A188
	private void <CreateBloodModeData>b__57_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A190 Offset: 0x3A6A190 VA: 0x3A6A190
	private void <CreateBloodModeData>b__57_2() { }

	[CompilerGenerated]
	// RVA: 0x3A6A198 Offset: 0x3A6A198 VA: 0x3A6A198
	private void <CreateHitHintData>b__60_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1A0 Offset: 0x3A6A1A0 VA: 0x3A6A1A0
	private void <CreateHitHintData>b__60_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1A8 Offset: 0x3A6A1A8 VA: 0x3A6A1A8
	private void <CreateToggleATKContainerData>b__65_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1B0 Offset: 0x3A6A1B0 VA: 0x3A6A1B0
	private void <CreateToggleATKContainerData>b__65_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1B8 Offset: 0x3A6A1B8 VA: 0x3A6A1B8
	private void <CreateToggleZoneContainerData>b__68_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1C0 Offset: 0x3A6A1C0 VA: 0x3A6A1C0
	private void <CreateToggleZoneContainerData>b__68_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1C8 Offset: 0x3A6A1C8 VA: 0x3A6A1C8
	private void <CreatePlayerOutlineData>b__71_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1D0 Offset: 0x3A6A1D0 VA: 0x3A6A1D0
	private void <CreatePlayerOutlineData>b__71_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1D8 Offset: 0x3A6A1D8 VA: 0x3A6A1D8
	private void <CreateTeamOutlineData>b__74_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1E0 Offset: 0x3A6A1E0 VA: 0x3A6A1E0
	private void <CreateTeamOutlineData>b__74_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1E8 Offset: 0x3A6A1E8 VA: 0x3A6A1E8
	private void <CreatePlayerStatsShowSPData>b__77_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1F0 Offset: 0x3A6A1F0 VA: 0x3A6A1F0
	private void <CreatePlayerStatsShowSPData>b__77_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A1F8 Offset: 0x3A6A1F8 VA: 0x3A6A1F8
	private void <CreateHint3DData>b__80_0() { }

	[CompilerGenerated]
	// RVA: 0x3A6A200 Offset: 0x3A6A200 VA: 0x3A6A200
	private void <CreateHint3DData>b__80_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A208 Offset: 0x3A6A208 VA: 0x3A6A208
	private void <CreateBotAgentSwitchData>b__84_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A2D0 Offset: 0x3A6A2D0 VA: 0x3A6A2D0
	private void <CreateBotAgentSwitchData>b__84_2() { }

	[CompilerGenerated]
	// RVA: 0x3A6A398 Offset: 0x3A6A398 VA: 0x3A6A398
	private void <CreateBotAgentCSSwitchData>b__92_1() { }

	[CompilerGenerated]
	// RVA: 0x3A6A460 Offset: 0x3A6A460 VA: 0x3A6A460
	private void <CreateBotAgentCSSwitchData>b__92_2() { }

	// RVA: 0x3A6A528 Offset: 0x3A6A528 VA: 0x3A6A528
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A6A530 Offset: 0x3A6A530 VA: 0x3A6A530
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x3A6A538 Offset: 0x3A6A538 VA: 0x3A6A538
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3A6A540 Offset: 0x3A6A540 VA: 0x3A6A540
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3A6A548 Offset: 0x3A6A548 VA: 0x3A6A548
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3A6A550 Offset: 0x3A6A550 VA: 0x3A6A550
	public void <>iFixBaseProxy_ResetToDefault() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SettingBlock // TypeDefIndex: 22358
{

	// Fields
	public int value__; // 0x0
	public const UIInformationSettingController.SettingBlock Visual = 0;
	public const UIInformationSettingController.SettingBlock Score = 1;
	public const UIInformationSettingController.SettingBlock Notification = 2;
	public const UIInformationSettingController.SettingBlock BotAgent = 3;
	public const UIInformationSettingController.SettingBlock AIChat = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum InformationSettingKey // TypeDefIndex: 22359
{

	// Fields
	public int value__; // 0x0
	public const UIInformationSettingController.InformationSettingKey CrossHairMode = 0;
	public const UIInformationSettingController.InformationSettingKey DamageSetting = 1;
	public const UIInformationSettingController.InformationSettingKey BloodMode = 2;
	public const UIInformationSettingController.InformationSettingKey HitHint = 3;
	public const UIInformationSettingController.InformationSettingKey AutoQuickChatV2 = 4;
	public const UIInformationSettingController.InformationSettingKey NameAlphaGroup = 5;
	public const UIInformationSettingController.InformationSettingKey HitArmorHint = 6;
	public const UIInformationSettingController.InformationSettingKey ToggleATKContainer = 7;
	public const UIInformationSettingController.InformationSettingKey ToggleZoneContainer = 8;
	public const UIInformationSettingController.InformationSettingKey HideTeammateName = 9;
	public const UIInformationSettingController.InformationSettingKey ShowPlayerOutline = 10;
	public const UIInformationSettingController.InformationSettingKey PlayerStatsShowSP = 11;
	public const UIInformationSettingController.InformationSettingKey ShowHint3D = 12;
	public const UIInformationSettingController.InformationSettingKey BrScoreBoardOpenMode = 13;
	public const UIInformationSettingController.InformationSettingKey SafezoneMode = 14;
	public const UIInformationSettingController.InformationSettingKey StackedKillMode = 15;
	public const UIInformationSettingController.InformationSettingKey GunshotsAlert = 16;
	public const UIInformationSettingController.InformationSettingKey AutoQuickMessage = 17;
	public const UIInformationSettingController.InformationSettingKey ItemFinderMode = 18;
	public const UIInformationSettingController.InformationSettingKey InGameEmoji = 19;
	public const UIInformationSettingController.InformationSettingKey ShowTeamOutline = 20;
	public const UIInformationSettingController.InformationSettingKey BotAgentSwitch = 21;
	public const UIInformationSettingController.InformationSettingKey BotAgentVoiceVolume = 22;
	public const UIInformationSettingController.InformationSettingKey BotAgentCatFeedback = 23;
	public const UIInformationSettingController.InformationSettingKey BotAgentCatLoot = 24;
	public const UIInformationSettingController.InformationSettingKey BotAgentCatOperation = 25;
	public const UIInformationSettingController.InformationSettingKey BotAgentCatGunHelper = 26;
	public const UIInformationSettingController.InformationSettingKey BotAgentCatSurviveTip = 27;
	public const UIInformationSettingController.InformationSettingKey BotAgentCatCooperation = 28;
	public const UIInformationSettingController.InformationSettingKey AIChatInGameSwitch = 29;
	public const UIInformationSettingController.InformationSettingKey AIChatInUGCSwitch = 30;
	public const UIInformationSettingController.InformationSettingKey DamageLabelTotal = 31;
	public const UIInformationSettingController.InformationSettingKey BotAgentCSSwitch = 32;
	public const UIInformationSettingController.InformationSettingKey BotAgentCSVoiceVolume = 33;
	public const UIInformationSettingController.InformationSettingKey BotAgentCSRule = 34;
	public const UIInformationSettingController.InformationSettingKey BotAgentCSShop = 35;
	public const UIInformationSettingController.InformationSettingKey BotAgentCSBattle = 36;
	public const UIInformationSettingController.InformationSettingKey BotAgentCSMap = 37;
	public const UIInformationSettingController.InformationSettingKey DebuffIconDisplay = 38;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22360
{

	// Fields
	public static readonly UIInformationSettingController.<>c <>9; // 0x0
	public static Action <>9__24_0; // 0x8
	public static Action <>9__24_1; // 0x10
	public static Func<int> <>9__26_0; // 0x18
	public static Action <>9__26_1; // 0x20
	public static Action <>9__26_2; // 0x28
	public static Action <>9__63_0; // 0x30
	public static Action <>9__63_1; // 0x38
	public static Func<int> <>9__84_0; // 0x40
	public static Func<float> <>9__86_0; // 0x48
	public static Action<float> <>9__86_1; // 0x50
	public static Func<float> <>9__86_2; // 0x58
	public static Func<float> <>9__86_3; // 0x60
	public static Action <>9__87_1; // 0x68
	public static Action <>9__87_2; // 0x70
	public static Func<int> <>9__87_0; // 0x78
	public static Action <>9__88_1; // 0x80
	public static Action <>9__88_2; // 0x88
	public static Func<int> <>9__88_0; // 0x90
	public static Action <>9__89_1; // 0x98
	public static Action <>9__89_2; // 0xA0
	public static Func<int> <>9__89_0; // 0xA8
	public static Action <>9__90_1; // 0xB0
	public static Action <>9__90_2; // 0xB8
	public static Func<int> <>9__90_0; // 0xC0
	public static Action <>9__91_1; // 0xC8
	public static Action <>9__91_2; // 0xD0
	public static Func<int> <>9__91_0; // 0xD8
	public static Func<int> <>9__92_0; // 0xE0
	public static Func<float> <>9__94_0; // 0xE8
	public static Action<float> <>9__94_1; // 0xF0
	public static Func<float> <>9__94_2; // 0xF8
	public static Func<float> <>9__94_3; // 0x100
	public static Action <>9__95_1; // 0x108
	public static Action <>9__95_2; // 0x110
	public static Func<int> <>9__95_0; // 0x118
	public static Action <>9__96_1; // 0x120
	public static Action <>9__96_2; // 0x128
	public static Func<int> <>9__96_0; // 0x130
	public static Action <>9__97_1; // 0x138
	public static Action <>9__97_2; // 0x140
	public static Func<int> <>9__97_0; // 0x148
	public static Action <>9__98_1; // 0x150
	public static Action <>9__98_2; // 0x158
	public static Func<int> <>9__98_0; // 0x160
	public static Action <>9__100_1; // 0x168
	public static Action <>9__100_2; // 0x170
	public static Func<int> <>9__100_0; // 0x178
	public static Action <>9__101_1; // 0x180
	public static Action <>9__101_2; // 0x188
	public static Func<int> <>9__101_0; // 0x190

	// Methods

	// RVA: 0x3A6A558 Offset: 0x3A6A558 VA: 0x3A6A558
	private static void .cctor() { }

	// RVA: 0x3A6A5BC Offset: 0x3A6A5BC VA: 0x3A6A5BC
	public void .ctor() { }

	// RVA: 0x3A6A5C4 Offset: 0x3A6A5C4 VA: 0x3A6A5C4
	internal void <CreateEnemyFireData>b__24_0() { }

	// RVA: 0x3A6A6E0 Offset: 0x3A6A6E0 VA: 0x3A6A6E0
	internal void <CreateEnemyFireData>b__24_1() { }

	// RVA: 0x3A6A7FC Offset: 0x3A6A7FC VA: 0x3A6A7FC
	internal int <CreateAutoQuickMessage>b__26_0() { }

	// RVA: 0x3A6A86C Offset: 0x3A6A86C VA: 0x3A6A86C
	internal void <CreateAutoQuickMessage>b__26_1() { }

	// RVA: 0x3A6A8E4 Offset: 0x3A6A8E4 VA: 0x3A6A8E4
	internal void <CreateAutoQuickMessage>b__26_2() { }

	// RVA: 0x3A6A95C Offset: 0x3A6A95C VA: 0x3A6A95C
	internal void <CreateAutoQuickChatV2SettingData>b__63_0() { }

	// RVA: 0x3A6A9D4 Offset: 0x3A6A9D4 VA: 0x3A6A9D4
	internal void <CreateAutoQuickChatV2SettingData>b__63_1() { }

	// RVA: 0x3A6AA4C Offset: 0x3A6AA4C VA: 0x3A6AA4C
	internal int <CreateBotAgentSwitchData>b__84_0() { }

	// RVA: 0x3A6AACC Offset: 0x3A6AACC VA: 0x3A6AACC
	internal float <CreateBotAgentVoiceVolumeData>b__86_0() { }

	// RVA: 0x3A6AB74 Offset: 0x3A6AB74 VA: 0x3A6AB74
	internal void <CreateBotAgentVoiceVolumeData>b__86_1(float value) { }

	// RVA: 0x3A6AC50 Offset: 0x3A6AC50 VA: 0x3A6AC50
	internal float <CreateBotAgentVoiceVolumeData>b__86_2() { }

	// RVA: 0x3A6AC58 Offset: 0x3A6AC58 VA: 0x3A6AC58
	internal float <CreateBotAgentVoiceVolumeData>b__86_3() { }

	// RVA: 0x3A6AC60 Offset: 0x3A6AC60 VA: 0x3A6AC60
	internal void <CreateBotAgentCatLootData>b__87_1() { }

	// RVA: 0x3A6AD30 Offset: 0x3A6AD30 VA: 0x3A6AD30
	internal void <CreateBotAgentCatLootData>b__87_2() { }

	// RVA: 0x3A6AE00 Offset: 0x3A6AE00 VA: 0x3A6AE00
	internal int <CreateBotAgentCatLootData>b__87_0() { }

	// RVA: 0x3A6AE78 Offset: 0x3A6AE78 VA: 0x3A6AE78
	internal void <CreateBotAgentCatOperationData>b__88_1() { }

	// RVA: 0x3A6AF48 Offset: 0x3A6AF48 VA: 0x3A6AF48
	internal void <CreateBotAgentCatOperationData>b__88_2() { }

	// RVA: 0x3A6B018 Offset: 0x3A6B018 VA: 0x3A6B018
	internal int <CreateBotAgentCatOperationData>b__88_0() { }

	// RVA: 0x3A6B090 Offset: 0x3A6B090 VA: 0x3A6B090
	internal void <CreateBotAgentCatFeedbackData>b__89_1() { }

	// RVA: 0x3A6B160 Offset: 0x3A6B160 VA: 0x3A6B160
	internal void <CreateBotAgentCatFeedbackData>b__89_2() { }

	// RVA: 0x3A6B230 Offset: 0x3A6B230 VA: 0x3A6B230
	internal int <CreateBotAgentCatFeedbackData>b__89_0() { }

	// RVA: 0x3A6B2A8 Offset: 0x3A6B2A8 VA: 0x3A6B2A8
	internal void <CreateBotAgentCatGunHelperData>b__90_1() { }

	// RVA: 0x3A6B378 Offset: 0x3A6B378 VA: 0x3A6B378
	internal void <CreateBotAgentCatGunHelperData>b__90_2() { }

	// RVA: 0x3A6B448 Offset: 0x3A6B448 VA: 0x3A6B448
	internal int <CreateBotAgentCatGunHelperData>b__90_0() { }

	// RVA: 0x3A6B4C0 Offset: 0x3A6B4C0 VA: 0x3A6B4C0
	internal void <CreateBotAgentCatSurviveTipData>b__91_1() { }

	// RVA: 0x3A6B590 Offset: 0x3A6B590 VA: 0x3A6B590
	internal void <CreateBotAgentCatSurviveTipData>b__91_2() { }

	// RVA: 0x3A6B660 Offset: 0x3A6B660 VA: 0x3A6B660
	internal int <CreateBotAgentCatSurviveTipData>b__91_0() { }

	// RVA: 0x3A6B6D8 Offset: 0x3A6B6D8 VA: 0x3A6B6D8
	internal int <CreateBotAgentCSSwitchData>b__92_0() { }

	// RVA: 0x3A6B758 Offset: 0x3A6B758 VA: 0x3A6B758
	internal float <CreateBotAgentCSVoiceVolumeData>b__94_0() { }

	// RVA: 0x3A6B800 Offset: 0x3A6B800 VA: 0x3A6B800
	internal void <CreateBotAgentCSVoiceVolumeData>b__94_1(float value) { }

	// RVA: 0x3A6B8DC Offset: 0x3A6B8DC VA: 0x3A6B8DC
	internal float <CreateBotAgentCSVoiceVolumeData>b__94_2() { }

	// RVA: 0x3A6B8E4 Offset: 0x3A6B8E4 VA: 0x3A6B8E4
	internal float <CreateBotAgentCSVoiceVolumeData>b__94_3() { }

	// RVA: 0x3A6B8EC Offset: 0x3A6B8EC VA: 0x3A6B8EC
	internal void <CreateBotAgentCSRuleData>b__95_1() { }

	// RVA: 0x3A6B9BC Offset: 0x3A6B9BC VA: 0x3A6B9BC
	internal void <CreateBotAgentCSRuleData>b__95_2() { }

	// RVA: 0x3A6BA8C Offset: 0x3A6BA8C VA: 0x3A6BA8C
	internal int <CreateBotAgentCSRuleData>b__95_0() { }

	// RVA: 0x3A6BB04 Offset: 0x3A6BB04 VA: 0x3A6BB04
	internal void <CreateBotAgentCSShopData>b__96_1() { }

	// RVA: 0x3A6BBD4 Offset: 0x3A6BBD4 VA: 0x3A6BBD4
	internal void <CreateBotAgentCSShopData>b__96_2() { }

	// RVA: 0x3A6BCA4 Offset: 0x3A6BCA4 VA: 0x3A6BCA4
	internal int <CreateBotAgentCSShopData>b__96_0() { }

	// RVA: 0x3A6BD1C Offset: 0x3A6BD1C VA: 0x3A6BD1C
	internal void <CreateBotAgentCSBattleData>b__97_1() { }

	// RVA: 0x3A6BDEC Offset: 0x3A6BDEC VA: 0x3A6BDEC
	internal void <CreateBotAgentCSBattleData>b__97_2() { }

	// RVA: 0x3A6BEBC Offset: 0x3A6BEBC VA: 0x3A6BEBC
	internal int <CreateBotAgentCSBattleData>b__97_0() { }

	// RVA: 0x3A6BF34 Offset: 0x3A6BF34 VA: 0x3A6BF34
	internal void <CreateBotAgentCSMapData>b__98_1() { }

	// RVA: 0x3A6C004 Offset: 0x3A6C004 VA: 0x3A6C004
	internal void <CreateBotAgentCSMapData>b__98_2() { }

	// RVA: 0x3A6C0D4 Offset: 0x3A6C0D4 VA: 0x3A6C0D4
	internal int <CreateBotAgentCSMapData>b__98_0() { }

	// RVA: 0x3A6C14C Offset: 0x3A6C14C VA: 0x3A6C14C
	internal void <CreateAIChatInGameSwitchData>b__100_1() { }

	// RVA: 0x3A6C238 Offset: 0x3A6C238 VA: 0x3A6C238
	internal void <CreateAIChatInGameSwitchData>b__100_2() { }

	// RVA: 0x3A6C324 Offset: 0x3A6C324 VA: 0x3A6C324
	internal int <CreateAIChatInGameSwitchData>b__100_0() { }

	// RVA: 0x3A6C3A4 Offset: 0x3A6C3A4 VA: 0x3A6C3A4
	internal void <CreateAIChatInUGCSwitchData>b__101_1() { }

	// RVA: 0x3A6C41C Offset: 0x3A6C41C VA: 0x3A6C41C
	internal void <CreateAIChatInUGCSwitchData>b__101_2() { }

	// RVA: 0x3A6C494 Offset: 0x3A6C494 VA: 0x3A6C494
	internal int <CreateAIChatInUGCSwitchData>b__101_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshScroll>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22361
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInformationSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A6C514 Offset: 0x3A6C514 VA: 0x3A6C514
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A6C540 Offset: 0x3A6C540 VA: 0x3A6C540 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A6C544 Offset: 0x3A6C544 VA: 0x3A6C544 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A6C618 Offset: 0x3A6C618 VA: 0x3A6C618 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A6C620 Offset: 0x3A6C620 VA: 0x3A6C620 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A6C660 Offset: 0x3A6C660 VA: 0x3A6C660 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
