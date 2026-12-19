// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICreateRoomController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20295
{

	// Fields
	protected UICreateRoomView m_View; // 0xF0
	private Dictionary<uint, Transform> m_GameSettingRows; // 0xF8
	private Dictionary<uint, UIGrid> m_GameSettingSectionGrids; // 0x100
	private Dictionary<uint, GameObject> m_GameSettingSectionTitles; // 0x108
	protected RoomCreateRuleDataManager m_DataManager; // 0x110
	protected UIModelCustomRoom m_CustomRoomModel; // 0x118
	protected List<PopMenuData> m_DataList; // 0x120
	protected uint m_MapConfigId; // 0x128
	protected string m_Name; // 0x130
	protected string m_Code; // 0x138
	protected uint m_GroupMode; // 0x140
	protected uint m_MemberNum; // 0x144
	protected uint m_SpectatorNum; // 0x148
	protected uint m_LevelLimitNum; // 0x14C
	protected string m_Hp; // 0x150
	protected string m_Ep; // 0x158
	protected string m_Speed; // 0x160
	protected string m_JumpHeght; // 0x168
	protected uint m_ReviveSwitch; // 0x170
	protected string m_CSTotalRound; // 0x178
	protected uint m_CSInitEcoId; // 0x180
	protected string m_FightClubTotalRound; // 0x188
	protected bool m_OBEnabled; // 0x190
	protected int m_OBSwitchSeatEnabled; // 0x194
	protected bool m_IsAFKPunishOpen; // 0x198
	protected bool m_IsScoreBoardOpen; // 0x199
	protected uint m_CurMatchStartBuffKey; // 0x19C
	protected int m_CurAirDropTypeKey; // 0x1A0
	protected bool m_EmulatorCheck; // 0x1A4
	protected uint m_VisualStyle; // 0x1A8
	protected uint m_RoomSetting; // 0x1AC
	protected uint m_RoomSetting2; // 0x1B0
	protected uint m_RoomSetting3; // 0x1B4
	protected bool m_EnableLimitedEventGameplay; // 0x1B8
	protected bool m_EnableSkillBP; // 0x1B9
	protected RoomSkillRestriction m_SkillRestriction; // 0x1C0
	protected RoomPresetTabManager m_PresetTabManager; // 0x1C8
	private bool m_PresetSavePending; // 0x1D0
	private bool m_ApplyingPresetRules; // 0x1D1
	private bool m_PresetDirtyRefreshPending; // 0x1D2
	protected bool m_IsRoomPresetModified; // 0x1D3
	private RoomCreateReq m_RoomPresetBaselineRules; // 0x1D8
	private bool m_RoomPresetBaselineIsSystem; // 0x1E0
	private bool m_RoomPresetServerModified; // 0x1E1
	private bool m_RoomPresetBaselinePending; // 0x1E2
	private Coroutine m_RoomPresetModifiedRefreshCoroutine; // 0x1E8
	private bool m_RoomPresetReapplyPending; // 0x1F0
	private readonly List<RoomCreateReq> m_RoomPresetCleanRules; // 0x1F8
	protected RoomPresetFriendUsageInfo m_FriendUsageInfo; // 0x200
	private RoomPresetRecord m_CurrentRoomPreset; // 0x208
	private UIRoomPresetFriendUsagePopupController m_FriendUsagePopup; // 0x210
	private GameObject m_PresetCreateLabel; // 0x218
	private GameObject m_PresetSavedLabel; // 0x220
	private UILabel m_CustomPresetCountLabel; // 0x228
	private bool m_PresetHintReady; // 0x230
	protected int m_ScoreVisible; // 0x234
	protected bool m_RoleCheck; // 0x238
	protected string m_CDNLink; // 0x240
	protected bool m_SoloActiveSkill; // 0x248
	protected UIStandardTabController m_TabCtrl; // 0x250
	protected UIRoomToggleBtnTemplateController m_WeatherCtrl; // 0x258
	protected UIRoomToggleBtnTemplateController m_LimitedAmmoCtrl; // 0x260
	protected UIRoomToggleBtnTemplateController m_LimitedThrowablesCtrl; // 0x268
	protected UIRoomToggleBtnTemplateController m_FallDamageCtrl; // 0x270
	protected UIRoomToggleBtnTemplateController m_AutoRevivalCtrl; // 0x278
	protected UIRoomToggleBtnTemplateController m_LoadoutCtrl; // 0x280
	protected UIRoomToggleBtnTemplateController m_AirdropCtrl; // 0x288
	protected UIRoomToggleBtnTemplateController m_SaveZoneSpeedCtrl; // 0x290
	protected UIRoomToggleBtnTemplateController m_NoHotZoneCtrl; // 0x298
	protected UIRoomToggleBtnTemplateController m_BRMoveSafeZoneCtrl; // 0x2A0
	protected UIRoomToggleBtnTemplateController m_SkillCtrl; // 0x2A8
	protected UIRoomToggleBtnTemplateController m_VehicleCtrl; // 0x2B0
	protected UIRoomToggleBtnTemplateController m_SaveZoneDamageCtrl; // 0x2B8
	protected UIRoomToggleBtnTemplateController m_UAVCtrl; // 0x2C0
	protected UIRoomToggleBtnTemplateController m_BombCtrl; // 0x2C8
	protected UIRoomToggleBtnTemplateController m_ReplayCtrl; // 0x2D0
	protected UIRoomToggleBtnTemplateController m_TakePhotoCtrl; // 0x2D8
	protected UIRoomToggleBtnTemplateController m_EmulatorCtrl; // 0x2E0
	protected UIRoomToggleBtnTemplateController m_ZeppelinCtrl; // 0x2E8
	protected UIRoomToggleBtnTemplateController m_ItemGeneratorCtrl; // 0x2F0
	protected UIRoomToggleBtnTemplateController m_GameAffixCtrl; // 0x2F8
	protected UIRoomToggleBtnTemplateController m_HideClothCtrl; // 0x300
	protected UIRoomToggleBtnTemplateController m_FriendlyFireCtrl; // 0x308
	protected UIRoomToggleBtnTemplateController m_HideHudCtrl; // 0x310
	protected UIRoomToggleBtnTemplateController m_RoomInGameChatCtrl; // 0x318
	protected UIRoomToggleBtnTemplateController m_ShopFlowCtrl; // 0x320
	protected UIRoomToggleBtnTemplateController m_UseRandomMapCtrl; // 0x328
	protected UIRoomToggleBtnTemplateController m_AuxAimCtrl; // 0x330
	protected UIRoomToggleBtnTemplateController m_GameMissionCtrl; // 0x338
	protected UIRoomToggleBtnTemplateController m_GlobalMissionCtrl; // 0x340
	protected UIRoomToggleBtnTemplateController m_AFKPunishmentCtrl; // 0x348
	protected UIRoomToggleBtnTemplateController m_HeadShotOnlyCtrl; // 0x350
	protected UIRoomToggleBtnTemplateController m_SoloActiveSkillCtrl; // 0x358
	protected UIRoomToggleBtnTemplateController m_BRWeaponBoxCtrl; // 0x360
	protected UIRoomToggleBtnTemplateController m_PrivilegeVoiceCtrl; // 0x368
	protected UIRoomToggleBtnTemplateController m_PrivilegeScoreBoardCtrl; // 0x370
	protected UIRoomToggleBtnTemplateController m_BanPickCtrl; // 0x378
	protected UIRoomShowWinRateToggleController m_ShowWinRateCtrl; // 0x380
	protected UIRoomDropListTemplateController m_MembersCtrl; // 0x388
	protected UIRoomDropListTemplateController m_SpectatorsCtrl; // 0x390
	protected UIRoomDropListTemplateController m_LevelLimitCtrl; // 0x398
	protected UIRoomDropListTemplateController m_HPCtrl; // 0x3A0
	protected UIRoomDropListTemplateController m_EPCtrl; // 0x3A8
	protected UIRoomDropListTemplateController m_SpeedCtrl; // 0x3B0
	protected UIRoomDropListTemplateController m_JumpHeghtCtrl; // 0x3B8
	protected UIRoomDropListTemplateController m_ReviveSwitchCtrl; // 0x3C0
	protected UIRoomDropListTemplateController m_MatchStartBuffCtrl; // 0x3C8
	protected UIRoomDropListTemplateController m_AirdropTypeCtrl; // 0x3D0
	protected UIRoomDropListTemplateController m_CSTotalRoundCtrl; // 0x3D8
	protected UIRoomDropListTemplateController m_CSInitEcoCtrl; // 0x3E0
	protected UIRoomDropListTemplateController m_FightClubTotalRoundCtrl; // 0x3E8
	protected UIPopMenuSmallControler m_SelectModePopMenuSmallCtrl; // 0x3F0
	protected uint m_RoomType; // 0x3F8
	protected UIRoomToggleBtnTemplateController m_PowerGunCtrl; // 0x400
	protected UICreateRoomSettingCSAdController m_SettingCSAdCtrl; // 0x408
	protected const int ROOM_CODE_MAX_LENGTH = 10;
	protected const uint ESPORTS_DROP_ID = 9;
	protected const uint RANDOM_ROOM_DROP_ID = 10;
	protected const float GAME_SETTING_PLAYER_MEMBER_POPMENU_OFFEST = 195;
	protected const float GAME_SETTING_DROP_LIST_GRID_POPMENU_OFFSET = 189;
	protected const float GAME_SETTING_CS_GRID_POPMENU_OFFSET = 189;
	protected bool m_IsSettingController; // 0x410
	protected Color disableColor; // 0x414
	protected List<uint> m_MapIdList; // 0x428
	private List<UICreateRoomMapItem> m_MapItemList; // 0x430
	private List<StandardTabItemViewData> m_tabs; // 0x438
	private bool m_WaitingForSharedPresetList; // 0x440
	private bool m_CheatCodeInit; // 0x441
	private bool m_PowerGunShow; // 0x442
	private bool m_ShowWinToggleStateInitialized; // 0x443
	private string m_ShowWinToggleStateInitializedKey; // 0x448
	protected RoomPreviewSettings m_RoomPreviewConfig; // 0x450
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x458
	private List<UIRoomDropListItemController> m_RoomDropListItems; // 0x460

	// Properties
	public uint MapConfigId { get; set; }
	public string CSTotalRound { get; }
	public uint RoomType { get; }
	protected List<UICreateRoomMapItem> MapItemList { get; }

	// Methods

	// RVA: 0x2FD4308 Offset: 0x2FD4308 VA: 0x2FD4308
	public uint get_MapConfigId() { }

	// RVA: 0x2FD4368 Offset: 0x2FD4368 VA: 0x2FD4368
	public void set_MapConfigId(uint value) { }

	// RVA: 0x2FD43D0 Offset: 0x2FD43D0 VA: 0x2FD43D0
	public string get_CSTotalRound() { }

	// RVA: 0x2FD4430 Offset: 0x2FD4430 VA: 0x2FD4430
	public uint get_RoomType() { }

	// RVA: 0x2FD4490 Offset: 0x2FD4490 VA: 0x2FD4490
	protected List<UICreateRoomMapItem> get_MapItemList() { }

	// RVA: 0x2FD4568 Offset: 0x2FD4568 VA: 0x2FD4568
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FD4614 Offset: 0x2FD4614 VA: 0x2FD4614 Slot: 14
	protected override void Awake() { }

	// RVA: 0x2FD4684 Offset: 0x2FD4684 VA: 0x2FD4684 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FD7980 Offset: 0x2FD7980 VA: 0x2FD7980 Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x2FD7DB0 Offset: 0x2FD7DB0 VA: 0x2FD7DB0
	private IEnumerator RefreshVisiblePresetData() { }

	// RVA: 0x2FD7E64 Offset: 0x2FD7E64 VA: 0x2FD7E64 Slot: 80
	protected virtual void RecordRoomSettingsAfterInit() { }

	// RVA: 0x2FD7F38 Offset: 0x2FD7F38 VA: 0x2FD7F38 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2FD8310 Offset: 0x2FD8310 VA: 0x2FD8310 Slot: 81
	protected virtual void InitPopMenus() { }

	// RVA: 0x2FD8FFC Offset: 0x2FD8FFC VA: 0x2FD8FFC Slot: 68
	protected override void OnInitDepth() { }

	// RVA: 0x2FD5B10 Offset: 0x2FD5B10 VA: 0x2FD5B10
	private void InitStandardTabs() { }

	// RVA: 0x2FD9344 Offset: 0x2FD9344 VA: 0x2FD9344 Slot: 82
	protected virtual void InitToggleBtns() { }

	// RVA: 0x2FD6B1C Offset: 0x2FD6B1C VA: 0x2FD6B1C
	protected void RefreshClanRoomBtn() { }

	// RVA: 0x2FDF640 Offset: 0x2FDF640 VA: 0x2FDF640
	private void InitRegionSwitch() { }

	// RVA: 0x2FDF890 Offset: 0x2FDF890 VA: 0x2FDF890
	private void SetTogglesStatus() { }

	// RVA: 0x2FDEFD8 Offset: 0x2FDEFD8 VA: 0x2FDEFD8
	private void RefreshGameMissionToggleStatus() { }

	// RVA: 0x2FDF2AC Offset: 0x2FDF2AC VA: 0x2FDF2AC
	private void RefreshGlobalMissionToggleStatus() { }

	// RVA: 0x2FE08CC Offset: 0x2FE08CC VA: 0x2FE08CC Slot: 83
	protected virtual void CalMapConfig() { }

	// RVA: 0x2FD6218 Offset: 0x2FD6218 VA: 0x2FD6218
	private void InitUIContents() { }

	// RVA: 0x2FE2A84 Offset: 0x2FE2A84 VA: 0x2FE2A84
	private void RegisterGameSettingRow(UIModelCustomRoom.ECustomRoomGameSetting setting, Transform row) { }

	// RVA: 0x2FE2C60 Offset: 0x2FE2C60 VA: 0x2FE2C60
	private void InitGameSettingSections() { }

	// RVA: 0x2FE2200 Offset: 0x2FE2200 VA: 0x2FE2200
	private void RefreshGameSettingSections() { }

	// RVA: 0x2FE3978 Offset: 0x2FE3978 VA: 0x2FE3978
	private void RepositionGameSettingFullRow(UIGrid grid) { }

	// RVA: 0x2FE0170 Offset: 0x2FE0170 VA: 0x2FE0170
	private void RepositionGameSettingSections() { }

	// RVA: 0x2FE2098 Offset: 0x2FE2098 VA: 0x2FE2098
	private void RefreshShowWinRateToggle(bool forceRefresh) { }

	// RVA: 0x2FE3CE0 Offset: 0x2FE3CE0 VA: 0x2FE3CE0
	private void InitShowWinToggleStateIfNeeded() { }

	// RVA: 0x2FE3EE0 Offset: 0x2FE3EE0 VA: 0x2FE3EE0
	private bool GetInitialShowWinToggleState() { }

	// RVA: 0x2FE3E3C Offset: 0x2FE3E3C VA: 0x2FE3E3C
	private string GetRoomCreateRuleKey() { }

	// RVA: 0x2FE3BE4 Offset: 0x2FE3BE4 VA: 0x2FE3BE4
	private uint GetRoomCreateRuleShowWinState() { }

	// RVA: 0x2FE3C68 Offset: 0x2FE3C68 VA: 0x2FE3C68
	protected bool ShouldShowShowWinRateToggle() { }

	// RVA: 0x2FE400C Offset: 0x2FE400C VA: 0x2FE400C
	protected bool GetShowWinUploadValue() { }

	// RVA: 0x2FE409C Offset: 0x2FE409C VA: 0x2FE409C
	protected uint ApplyShowWinSetting3(uint roomSetting3, bool showWin) { }

	// RVA: 0x2FE4168 Offset: 0x2FE4168 VA: 0x2FE4168
	private void OnSelectMap(UIToggleButton button) { }

	// RVA: 0x2FE437C Offset: 0x2FE437C VA: 0x2FE437C
	protected void OnSoloToggleClick() { }

	// RVA: 0x2FE445C Offset: 0x2FE445C VA: 0x2FE445C
	protected void OnDuoToggleClick() { }

	// RVA: 0x2FE44C0 Offset: 0x2FE44C0 VA: 0x2FE44C0
	protected void OnQuadToggleClick() { }

	// RVA: 0x2FE4524 Offset: 0x2FE4524 VA: 0x2FE4524
	protected void OnPentaToggleClick() { }

	// RVA: 0x2FE4588 Offset: 0x2FE4588 VA: 0x2FE4588
	protected void OnHexaToggleClick() { }

	// RVA: 0x2FE43E0 Offset: 0x2FE43E0 VA: 0x2FE43E0
	protected void OnGroupModeToggleClick(uint groupMode) { }

	// RVA: 0x2FE4CF8 Offset: 0x2FE4CF8 VA: 0x2FE4CF8
	protected void OnBtnLeagueNormalRoomClick() { }

	// RVA: 0x2FE4D60 Offset: 0x2FE4D60 VA: 0x2FE4D60 Slot: 84
	protected virtual void RefreshRoomPrivilegeState() { }

	// RVA: 0x2FE4F5C Offset: 0x2FE4F5C VA: 0x2FE4F5C
	private void RepositionRoomSettingSubTable() { }

	// RVA: 0x2FE506C Offset: 0x2FE506C VA: 0x2FE506C
	protected void OnBtnCasualRoomClick() { }

	// RVA: 0x2FE5118 Offset: 0x2FE5118 VA: 0x2FE5118
	protected void OnBtnBatchRoomClick() { }

	// RVA: 0x2FE5180 Offset: 0x2FE5180 VA: 0x2FE5180
	private void OnRoomSettingClick() { }

	// RVA: 0x2FE5454 Offset: 0x2FE5454 VA: 0x2FE5454
	private void OnGameSettingClick() { }

	// RVA: 0x2FE56F8 Offset: 0x2FE56F8 VA: 0x2FE56F8
	private void OnOBSettingClick() { }

	// RVA: 0x2FE5888 Offset: 0x2FE5888 VA: 0x2FE5888
	internal static bool TryOpenCSSettingLink(MessageInfo info, UILabel label) { }

	// RVA: 0x2FE5C6C Offset: 0x2FE5C6C VA: 0x2FE5C6C
	internal void SelectCSSettingTab(UICreateRoomSettingCSAdController.CSRoomSettingType settingType) { }

	// RVA: 0x2FE5DAC Offset: 0x2FE5DAC VA: 0x2FE5DAC
	private void OnCSAdSettingClick() { }

	// RVA: 0x2FE5310 Offset: 0x2FE5310 VA: 0x2FE5310
	private void ShowUnAvaliblePanelIfNeeded() { }

	// RVA: 0x2FE5F68 Offset: 0x2FE5F68 VA: 0x2FE5F68
	private UIToggleButton GetGroupModeToggleBtn(uint groupMode) { }

	// RVA: 0x2FE13E8 Offset: 0x2FE13E8 VA: 0x2FE13E8
	protected void SetFirstValidGroupMode() { }

	// RVA: 0x2FE4708 Offset: 0x2FE4708 VA: 0x2FE4708
	protected void SetValidMenuData() { }

	// RVA: 0x2FE6068 Offset: 0x2FE6068 VA: 0x2FE6068
	private void RefreshGameSettingInfo() { }

	// RVA: 0x2FD84E4 Offset: 0x2FD84E4 VA: 0x2FD84E4
	protected void RefreshGameDropInfo(bool selectDefault = true) { }

	// RVA: 0x2FE0FEC Offset: 0x2FE0FEC VA: 0x2FE0FEC
	protected void RepositionAllSettings() { }

	// RVA: 0x2FE11BC Offset: 0x2FE11BC VA: 0x2FE11BC
	protected void SetGameModeSpecificUI() { }

	// RVA: 0x2FE7334 Offset: 0x2FE7334 VA: 0x2FE7334
	private void UpdateBtnGrid() { }

	// RVA: 0x2FE76FC Offset: 0x2FE76FC VA: 0x2FE76FC
	private List<PopMenuData> GenerateMembersMenuData() { }

	// RVA: 0x2FE79F4 Offset: 0x2FE79F4 VA: 0x2FE79F4
	private void OnMemberSelected(object obj) { }

	// RVA: 0x2FE7C0C Offset: 0x2FE7C0C VA: 0x2FE7C0C
	private List<PopMenuData> GenerateLevelLimitMenuData() { }

	// RVA: 0x2FE7F04 Offset: 0x2FE7F04 VA: 0x2FE7F04
	private void OnLevelLimitSelected(object obj) { }

	// RVA: 0x2FE7FF4 Offset: 0x2FE7FF4 VA: 0x2FE7FF4
	private List<PopMenuData> GenerateSpectatorsMenuData() { }

	// RVA: 0x2FE82EC Offset: 0x2FE82EC VA: 0x2FE82EC
	private void OnSpectatorSelected(object obj) { }

	// RVA: 0x2FE8504 Offset: 0x2FE8504 VA: 0x2FE8504
	private List<PopMenuData> GenerateHPMenuData() { }

	// RVA: 0x2FE88D0 Offset: 0x2FE88D0 VA: 0x2FE88D0
	private void OnHPSelected(object obj) { }

	// RVA: 0x2FE8A80 Offset: 0x2FE8A80 VA: 0x2FE8A80
	private List<PopMenuData> GenerateEPMenuData() { }

	// RVA: 0x2FE8E4C Offset: 0x2FE8E4C VA: 0x2FE8E4C
	private void OnEPSelected(object obj) { }

	// RVA: 0x2FE8FFC Offset: 0x2FE8FFC VA: 0x2FE8FFC
	private List<PopMenuData> GenerateSpeedMenuData() { }

	// RVA: 0x2FE93C8 Offset: 0x2FE93C8 VA: 0x2FE93C8
	private void OnSpeedSelected(object obj) { }

	// RVA: 0x2FE9578 Offset: 0x2FE9578 VA: 0x2FE9578
	private List<PopMenuData> GenerateJumpHeightMenuData() { }

	// RVA: 0x2FE9944 Offset: 0x2FE9944 VA: 0x2FE9944
	private void OnJumpHeightSelected(object obj) { }

	// RVA: 0x2FE9AF4 Offset: 0x2FE9AF4 VA: 0x2FE9AF4
	private List<PopMenuData> GenerateReviveMenuData() { }

	// RVA: 0x2FE9ECC Offset: 0x2FE9ECC VA: 0x2FE9ECC
	private void OnReviveSelected(object data) { }

	// RVA: 0x2FEA0E0 Offset: 0x2FEA0E0 VA: 0x2FEA0E0
	private List<PopMenuData> GenerateMatchStartBuffData() { }

	// RVA: 0x2FE67B8 Offset: 0x2FE67B8 VA: 0x2FE67B8
	private void OnMatchStartBuffDSelected(object data) { }

	// RVA: 0x2FEA4B8 Offset: 0x2FEA4B8 VA: 0x2FEA4B8
	private List<PopMenuData> GenerateAirdropTypeData() { }

	// RVA: 0x2FE6944 Offset: 0x2FE6944 VA: 0x2FE6944
	private void OnAirDropTypeSelected(object data) { }

	// RVA: 0x2FEA058 Offset: 0x2FEA058 VA: 0x2FEA058
	public void AutoRevivalSetStates() { }

	// RVA: 0x2FE75E8 Offset: 0x2FE75E8 VA: 0x2FE75E8
	public void RefreshADCSRelatedInfo() { }

	// RVA: 0x2FEA890 Offset: 0x2FEA890 VA: 0x2FEA890
	public bool IsGameAffixOn() { }

	// RVA: 0x2FDEEA4 Offset: 0x2FDEEA4 VA: 0x2FDEEA4
	public void RefreshGameAffix() { }

	// RVA: 0x2FEA988 Offset: 0x2FEA988 VA: 0x2FEA988
	private List<PopMenuData> GenerateFightClubRoundNumMenuData() { }

	// RVA: 0x2FEAD54 Offset: 0x2FEAD54 VA: 0x2FEAD54
	private void OnFightClubRoundNumSelected(object obj) { }

	// RVA: 0x2FEAF04 Offset: 0x2FEAF04 VA: 0x2FEAF04
	private List<PopMenuData> GenerateRoundNumMenuData() { }

	// RVA: 0x2FEB290 Offset: 0x2FEB290 VA: 0x2FEB290
	private void OnRoundNumSelected(object obj) { }

	// RVA: 0x2FEB440 Offset: 0x2FEB440 VA: 0x2FEB440
	private List<PopMenuData> GenerateInitCoinMenuData() { }

	// RVA: 0x2FEB818 Offset: 0x2FEB818 VA: 0x2FEB818
	private void OnInitCoinSelected(object obj) { }

	// RVA: 0x2FEB9C0 Offset: 0x2FEB9C0 VA: 0x2FEB9C0
	private bool IsSocialRoomMode(uint modeId) { }

	// RVA: 0x2FD9288 Offset: 0x2FD9288 VA: 0x2FD9288
	private bool IsCurrentSocialRoomMode() { }

	// RVA: 0x2FEBA34 Offset: 0x2FEBA34 VA: 0x2FEBA34
	protected void GenerateGameModeMenuData() { }

	// RVA: 0x2FD8F0C Offset: 0x2FD8F0C VA: 0x2FD8F0C
	protected void RefreshHelpBtn() { }

	// RVA: 0x2FEBEA4 Offset: 0x2FEBEA4 VA: 0x2FEBEA4
	protected void OnModeSelected(object obj) { }

	// RVA: 0x2FE09F4 Offset: 0x2FE09F4 VA: 0x2FE09F4
	protected void RefreshMapGridView() { }

	// RVA: 0x2FE4BA0 Offset: 0x2FE4BA0 VA: 0x2FE4BA0
	private void RefreshHonorChallengeMapItems() { }

	// RVA: 0x2FEC844 Offset: 0x2FEC844 VA: 0x2FEC844
	protected void UpdateRoomMapItemDownloadStatus(uint mapID, uint gameMode, UICreateRoomMapItem item) { }

	// RVA: 0x2FECDF8 Offset: 0x2FECDF8 VA: 0x2FECDF8
	protected void OnMapToggleSelect(uint configID) { }

	// RVA: 0x2FECFF8 Offset: 0x2FECFF8 VA: 0x2FECFF8
	protected void OnMapItemClick() { }

	// RVA: 0x2FECEBC Offset: 0x2FECEBC VA: 0x2FECEBC
	private void ProcessWeatherOnMapSelected() { }

	// RVA: 0x2FEC6A4 Offset: 0x2FEC6A4 VA: 0x2FEC6A4
	protected uint SetFirstValidMapByMode(uint modeId) { }

	// RVA: 0x2FED054 Offset: 0x2FED054 VA: 0x2FED054
	protected void SelectDropListItem(uint drop, bool isInit) { }

	// RVA: 0x2FED308 Offset: 0x2FED308 VA: 0x2FED308
	protected void OnDropListItemSelected(DropListConfigInfo ctx) { }

	// RVA: 0x2FED808 Offset: 0x2FED808 VA: 0x2FED808
	protected void InitOtherSettingsByDrop(DropListConfigInfo info) { }

	// RVA: 0x2FEE1DC Offset: 0x2FEE1DC VA: 0x2FEE1DC
	private void UpdateSkillLoadoutExclusiveState() { }

	// RVA: 0x2FEE470 Offset: 0x2FEE470 VA: 0x2FEE470
	private void UpdateBanPickState() { }

	// RVA: 0x2FE6CE0 Offset: 0x2FE6CE0 VA: 0x2FE6CE0
	private void RefreshGameSettingTabNewTag() { }

	// RVA: 0x2FEDE94 Offset: 0x2FEDE94 VA: 0x2FEDE94
	private void UpdateSkillHelpKey() { }

	// RVA: 0x2FEE038 Offset: 0x2FEE038 VA: 0x2FEE038
	private void UpdateLoadoutHelpKey() { }

	// RVA: 0x2FEE62C Offset: 0x2FEE62C VA: 0x2FEE62C
	private void ApplyDefaultRoundNum(string defaultRound) { }

	// RVA: 0x2FEE87C Offset: 0x2FEE87C VA: 0x2FEE87C
	private void ApplyDefaultEconomy(string defaultEco) { }

	// RVA: 0x2FEEAC4 Offset: 0x2FEEAC4 VA: 0x2FEEAC4
	private void ApplyDefaultAirdropType(string defaultAirdrop) { }

	// RVA: 0x2FEED0C Offset: 0x2FEED0C VA: 0x2FEED0C
	private void ApplyDefaultLevelLimit() { }

	// RVA: 0x2FEEFF4 Offset: 0x2FEEFF4 VA: 0x2FEEFF4
	protected void OnBtnConfirm() { }

	// RVA: 0x2FEFA04 Offset: 0x2FEFA04 VA: 0x2FEFA04
	private void OnCreateRuleCDNClick() { }

	// RVA: 0x2FEFACC Offset: 0x2FEFACC VA: 0x2FEFACC
	private void OnHelpBtnCLick() { }

	// RVA: 0x2FEFBD4 Offset: 0x2FEFBD4 VA: 0x2FEFBD4
	private bool TryBuildCurrentRoomParams(out RoomParams param, bool showError = true) { }

	// RVA: 0x2FEFE9C Offset: 0x2FEFE9C VA: 0x2FEFE9C
	protected void AttachCurrentPresetMetadata(RoomParams param) { }

	// RVA: 0x2FEF8F4 Offset: 0x2FEF8F4 VA: 0x2FEF8F4
	private void ConfirmCreateRoom() { }

	// RVA: 0x2FF039C Offset: 0x2FF039C VA: 0x2FF039C
	private void SendCreateRoom(RoomParams param) { }

	// RVA: 0x2FF04B0 Offset: 0x2FF04B0 VA: 0x2FF04B0
	private void CloseUI() { }

	// RVA: 0x2FF0514 Offset: 0x2FF0514 VA: 0x2FF0514
	private void OnBtnClose() { }

	// RVA: 0x2FF0578 Offset: 0x2FF0578 VA: 0x2FF0578 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x2FF0628 Offset: 0x2FF0628 VA: 0x2FF0628
	private void OnBtnReset() { }

	// RVA: 0x2FDECF4 Offset: 0x2FDECF4 VA: 0x2FDECF4
	protected bool GetRoomSettingEnabled(RoomSettingField field) { }

	// RVA: 0x2FD5A7C Offset: 0x2FD5A7C VA: 0x2FD5A7C
	protected void SetRoomSettingEnabled(RoomSettingField field, bool enabled) { }

	// RVA: 0x2FEEF78 Offset: 0x2FEEF78 VA: 0x2FEEF78
	protected uint GetRoomSettingValue(RoomSettingField field) { }

	// RVA: 0x2FE6724 Offset: 0x2FE6724 VA: 0x2FE6724
	protected void SetRoomSettingValue(RoomSettingField field, uint value) { }

	// RVA: 0x2FE12FC Offset: 0x2FE12FC VA: 0x2FE12FC
	private void SetInGameChatEnableOnRoomTypeChange() { }

	// RVA: 0x2FF07B4 Offset: 0x2FF07B4 VA: 0x2FF07B4
	protected void OnBtnPresetSave() { }

	// RVA: 0x2FF1410 Offset: 0x2FF1410 VA: 0x2FF1410
	private void OnBtnPresetSaveAs() { }

	// RVA: 0x2FF1478 Offset: 0x2FF1478 VA: 0x2FF1478
	private void OnBtnPresetShare() { }

	// RVA: 0x2FF1534 Offset: 0x2FF1534 VA: 0x2FF1534
	private void OpenPresetShare(ulong presetId) { }

	// RVA: 0x2FF0A10 Offset: 0x2FF0A10 VA: 0x2FF0A10
	protected void OpenCurrentPresetEditor(bool saveAs, Action<RoomPresetRecord> onSaved) { }

	// RVA: 0x2FF16A4 Offset: 0x2FF16A4 VA: 0x2FF16A4
	private void AcceptSavedPreset(RoomPresetRecord saved) { }

	// RVA: 0x2FF1850 Offset: 0x2FF1850 VA: 0x2FF1850
	public void SaveSharedPresetAs(RoomPresetRecord source) { }

	// RVA: 0x2FF1C88 Offset: 0x2FF1C88 VA: 0x2FF1C88
	public void ShowGameSettings() { }

	// RVA: 0x2FF1D94 Offset: 0x2FF1D94 VA: 0x2FF1D94
	public void ReceiveSharedPreset() { }

	// RVA: 0x2FF2430 Offset: 0x2FF2430 VA: 0x2FF2430
	private void ApplyReceivedPreset(RoomPresetRecord preset) { }

	// RVA: 0x2FE6C04 Offset: 0x2FE6C04 VA: 0x2FE6C04
	private void ClearSystemPresetSelection() { }

	// RVA: 0x2FF0144 Offset: 0x2FF0144 VA: 0x2FF0144
	protected bool TryAttachSkillRestriction(RoomParams param, bool showError = true) { }

	// RVA: 0x2FF259C Offset: 0x2FF259C VA: 0x2FF259C
	private void SetCharacterSkillOption(ERoomCharacterSkillOption option) { }

	// RVA: 0x2FDED70 Offset: 0x2FDED70 VA: 0x2FDED70
	protected void RefreshSkillRestrictionSummary() { }

	[IDTag(1)]
	// RVA: 0x2FEDE24 Offset: 0x2FEDE24 VA: 0x2FEDE24
	protected void RefreshPresetAreaSummary(DropListConfigInfo info) { }

	[IDTag(0)]
	// RVA: 0x2FF2648 Offset: 0x2FF2648 VA: 0x2FF2648
	private void RefreshPresetAreaSummary(DropListConfigInfo info, bool selectSystem) { }

	// RVA: 0x2FF26F8 Offset: 0x2FF26F8 VA: 0x2FF26F8
	private void RefreshPresetArea(uint friendUsagePresetId) { }

	// RVA: 0x2FE6AD0 Offset: 0x2FE6AD0 VA: 0x2FE6AD0
	private void RefreshPresetTabRow() { }

	// RVA: 0x2FD7A28 Offset: 0x2FD7A28 VA: 0x2FD7A28
	protected void RefreshCurrentRoomPreset() { }

	// RVA: 0x2FF1770 Offset: 0x2FF1770 VA: 0x2FF1770
	private void OnPresetTabSelectionChanged() { }

	// RVA: 0x2FF292C Offset: 0x2FF292C VA: 0x2FF292C
	private void ApplySelectedPresetRules(RoomCreateReq currentRoomRules) { }

	// RVA: 0x2FF4904 Offset: 0x2FF4904 VA: 0x2FF4904
	protected void ResetRoomPresetModifiedFromRoomInfo() { }

	// RVA: 0x2FF4A10 Offset: 0x2FF4A10 VA: 0x2FF4A10
	protected void ResetRoomPresetModified(bool modified) { }

	// RVA: 0x2FEDD04 Offset: 0x2FEDD04 VA: 0x2FEDD04
	private void ReapplyRoomPresetModified() { }

	// RVA: 0x2FF02F0 Offset: 0x2FF02F0 VA: 0x2FF02F0
	protected bool IsRoomPresetModified() { }

	// RVA: 0x2FD7CF4 Offset: 0x2FD7CF4 VA: 0x2FD7CF4
	private void StartRoomPresetModifiedRefresh() { }

	[IteratorStateMachine]
	// RVA: 0x2FF4B20 Offset: 0x2FF4B20 VA: 0x2FF4B20
	private IEnumerator RefreshRoomPresetModifiedAfterEdit() { }

	// RVA: 0x2FF4A98 Offset: 0x2FF4A98 VA: 0x2FF4A98
	private void RefreshRoomPresetModified() { }

	// RVA: 0x2FF4BD4 Offset: 0x2FF4BD4 VA: 0x2FF4BD4
	private RoomCreateReq BuildRoomPresetCompareRules() { }

	// RVA: 0x2FE45EC Offset: 0x2FE45EC VA: 0x2FE45EC
	public void MarkPresetRulesDirty() { }

	[IteratorStateMachine]
	// RVA: 0x2FF4C8C Offset: 0x2FF4C8C VA: 0x2FF4C8C
	private IEnumerator RefreshPresetRulesAfterEdit() { }

	// RVA: 0x2FF0864 Offset: 0x2FF0864 VA: 0x2FF0864
	protected void RefreshPresetRulesDirty() { }

	// RVA: 0x2FF4D40 Offset: 0x2FF4D40 VA: 0x2FF4D40
	private void OnFriendUsageInfoClick() { }

	// RVA: 0x2FF4FD8 Offset: 0x2FF4FD8 VA: 0x2FF4FD8
	private void OnPresetRenameRequested(RoomPresetRecord record) { }

	// RVA: 0x2FF522C Offset: 0x2FF522C VA: 0x2FF522C
	private void OnPresetDeleteRequested(RoomPresetRecord record) { }

	// RVA: 0x2FF5674 Offset: 0x2FF5674 VA: 0x2FF5674
	private void OnSkillRestrictionSettingClick() { }

	// RVA: 0x2FF59EC Offset: 0x2FF59EC VA: 0x2FF59EC
	private void OnSkillRestrictionSaved(RoomSkillRestriction restriction) { }

	// RVA: 0x2FD6E48 Offset: 0x2FD6E48 VA: 0x2FD6E48
	private void RefreshPresetBtns() { }

	// RVA: 0x2FEC7DC Offset: 0x2FEC7DC VA: 0x2FEC7DC
	private void RefreshSaveBtnState(bool isSocialIsland) { }

	// RVA: 0x2FF5AB4 Offset: 0x2FF5AB4 VA: 0x2FF5AB4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2FF5BEC Offset: 0x2FF5BEC VA: 0x2FF5BEC
	public void PreparePresetRoomCreateOverride(MapModeData mapModeData, PresetRoomCreateRuleInfo ruleInfo, DropListConfigInfo dropInfo) { }

	// RVA: 0x2FF5F24 Offset: 0x2FF5F24 VA: 0x2FF5F24
	public void RequestCreateRoomForPreset() { }

	// RVA: 0x2FF5EA4 Offset: 0x2FF5EA4 VA: 0x2FF5EA4
	private static uint GetPresetFirstValue(uint[] values, uint defaultValue) { }

	// RVA: 0x2FF60F4 Offset: 0x2FF60F4 VA: 0x2FF60F4 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2FF6674 Offset: 0x2FF6674 VA: 0x2FF6674 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2FF6760 Offset: 0x2FF6760 VA: 0x2FF6760
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2FF6944 Offset: 0x2FF6944 VA: 0x2FF6944
	private bool <OnUIInit>b__145_0(Action proceed) { }

	[CompilerGenerated]
	// RVA: 0x2FF694C Offset: 0x2FF694C VA: 0x2FF694C
	private void <InitToggleBtns>b__153_0() { }

	[CompilerGenerated]
	// RVA: 0x2FF6958 Offset: 0x2FF6958 VA: 0x2FF6958
	private void <InitToggleBtns>b__153_1() { }

	[CompilerGenerated]
	// RVA: 0x2FF6960 Offset: 0x2FF6960 VA: 0x2FF6960
	private void <InitToggleBtns>b__153_2() { }

	[CompilerGenerated]
	// RVA: 0x2FF696C Offset: 0x2FF696C VA: 0x2FF696C
	private void <InitToggleBtns>b__153_3() { }

	[CompilerGenerated]
	// RVA: 0x2FF6974 Offset: 0x2FF6974 VA: 0x2FF6974
	private void <InitToggleBtns>b__153_4() { }

	[CompilerGenerated]
	// RVA: 0x2FF6A5C Offset: 0x2FF6A5C VA: 0x2FF6A5C
	private void <InitToggleBtns>b__153_5() { }

	[CompilerGenerated]
	// RVA: 0x2FF6A68 Offset: 0x2FF6A68 VA: 0x2FF6A68
	private void <InitToggleBtns>b__153_6() { }

	[CompilerGenerated]
	// RVA: 0x2FF6B38 Offset: 0x2FF6B38 VA: 0x2FF6B38
	private void <InitToggleBtns>b__153_7() { }

	[CompilerGenerated]
	// RVA: 0x2FF6C08 Offset: 0x2FF6C08 VA: 0x2FF6C08
	private void <InitToggleBtns>b__153_8() { }

	[CompilerGenerated]
	// RVA: 0x2FF6CD8 Offset: 0x2FF6CD8 VA: 0x2FF6CD8
	private void <InitToggleBtns>b__153_9() { }

	[CompilerGenerated]
	// RVA: 0x2FF6DA8 Offset: 0x2FF6DA8 VA: 0x2FF6DA8
	private void <InitToggleBtns>b__153_10() { }

	[CompilerGenerated]
	// RVA: 0x2FF6E78 Offset: 0x2FF6E78 VA: 0x2FF6E78
	private void <InitToggleBtns>b__153_11() { }

	[CompilerGenerated]
	// RVA: 0x2FF6F48 Offset: 0x2FF6F48 VA: 0x2FF6F48
	private void <InitToggleBtns>b__153_12() { }

	[CompilerGenerated]
	// RVA: 0x2FF7018 Offset: 0x2FF7018 VA: 0x2FF7018
	private void <InitToggleBtns>b__153_13() { }

	[CompilerGenerated]
	// RVA: 0x2FF70E8 Offset: 0x2FF70E8 VA: 0x2FF70E8
	private void <InitToggleBtns>b__153_14() { }

	[CompilerGenerated]
	// RVA: 0x2FF71B8 Offset: 0x2FF71B8 VA: 0x2FF71B8
	private void <InitToggleBtns>b__153_15() { }

	[CompilerGenerated]
	// RVA: 0x2FF7288 Offset: 0x2FF7288 VA: 0x2FF7288
	private void <InitToggleBtns>b__153_16() { }

	[CompilerGenerated]
	// RVA: 0x2FF7358 Offset: 0x2FF7358 VA: 0x2FF7358
	private void <InitToggleBtns>b__153_17() { }

	[CompilerGenerated]
	// RVA: 0x2FF7428 Offset: 0x2FF7428 VA: 0x2FF7428
	private void <InitToggleBtns>b__153_18() { }

	[CompilerGenerated]
	// RVA: 0x2FF74F8 Offset: 0x2FF74F8 VA: 0x2FF74F8
	private void <InitToggleBtns>b__153_19() { }

	[CompilerGenerated]
	// RVA: 0x2FF75C8 Offset: 0x2FF75C8 VA: 0x2FF75C8
	private void <InitToggleBtns>b__153_20() { }

	[CompilerGenerated]
	// RVA: 0x2FF76A8 Offset: 0x2FF76A8 VA: 0x2FF76A8
	private void <InitToggleBtns>b__153_21() { }

	[CompilerGenerated]
	// RVA: 0x2FF7788 Offset: 0x2FF7788 VA: 0x2FF7788
	private void <InitToggleBtns>b__153_22() { }

	[CompilerGenerated]
	// RVA: 0x2FF7858 Offset: 0x2FF7858 VA: 0x2FF7858
	private void <InitToggleBtns>b__153_23() { }

	[CompilerGenerated]
	// RVA: 0x2FF7928 Offset: 0x2FF7928 VA: 0x2FF7928
	private void <InitToggleBtns>b__153_24() { }

	[CompilerGenerated]
	// RVA: 0x2FF79F8 Offset: 0x2FF79F8 VA: 0x2FF79F8
	private void <InitToggleBtns>b__153_25() { }

	[CompilerGenerated]
	// RVA: 0x2FF7AC8 Offset: 0x2FF7AC8 VA: 0x2FF7AC8
	private void <InitToggleBtns>b__153_26() { }

	[CompilerGenerated]
	// RVA: 0x2FF7B98 Offset: 0x2FF7B98 VA: 0x2FF7B98
	private void <InitToggleBtns>b__153_27() { }

	[CompilerGenerated]
	// RVA: 0x2FF7C68 Offset: 0x2FF7C68 VA: 0x2FF7C68
	private void <InitToggleBtns>b__153_28() { }

	[CompilerGenerated]
	// RVA: 0x2FF7D38 Offset: 0x2FF7D38 VA: 0x2FF7D38
	private void <InitToggleBtns>b__153_29() { }

	[CompilerGenerated]
	// RVA: 0x2FF7E08 Offset: 0x2FF7E08 VA: 0x2FF7E08
	private void <InitToggleBtns>b__153_30() { }

	[CompilerGenerated]
	// RVA: 0x2FF7ED8 Offset: 0x2FF7ED8 VA: 0x2FF7ED8
	private void <InitToggleBtns>b__153_31() { }

	[CompilerGenerated]
	// RVA: 0x2FF7FA8 Offset: 0x2FF7FA8 VA: 0x2FF7FA8
	private void <InitToggleBtns>b__153_32() { }

	[CompilerGenerated]
	// RVA: 0x2FF7FB0 Offset: 0x2FF7FB0 VA: 0x2FF7FB0
	private void <InitToggleBtns>b__153_33() { }

	[CompilerGenerated]
	// RVA: 0x2FF7FB8 Offset: 0x2FF7FB8 VA: 0x2FF7FB8
	private void <InitToggleBtns>b__153_34() { }

	[CompilerGenerated]
	// RVA: 0x2FF8014 Offset: 0x2FF8014 VA: 0x2FF8014
	private void <InitToggleBtns>b__153_35() { }

	[CompilerGenerated]
	// RVA: 0x2FF801C Offset: 0x2FF801C VA: 0x2FF801C
	private void <InitToggleBtns>b__153_36() { }

	[CompilerGenerated]
	// RVA: 0x2FF80EC Offset: 0x2FF80EC VA: 0x2FF80EC
	private void <InitToggleBtns>b__153_37() { }

	[CompilerGenerated]
	// RVA: 0x2FF81BC Offset: 0x2FF81BC VA: 0x2FF81BC
	private void <InitToggleBtns>b__153_38() { }

	[CompilerGenerated]
	// RVA: 0x2FF828C Offset: 0x2FF828C VA: 0x2FF828C
	private void <InitToggleBtns>b__153_39() { }

	[CompilerGenerated]
	// RVA: 0x2FF835C Offset: 0x2FF835C VA: 0x2FF835C
	private void <InitToggleBtns>b__153_40() { }

	[CompilerGenerated]
	// RVA: 0x2FF842C Offset: 0x2FF842C VA: 0x2FF842C
	private void <InitToggleBtns>b__153_41() { }

	[CompilerGenerated]
	// RVA: 0x2FF84FC Offset: 0x2FF84FC VA: 0x2FF84FC
	private void <InitToggleBtns>b__153_42() { }

	[CompilerGenerated]
	// RVA: 0x2FF85CC Offset: 0x2FF85CC VA: 0x2FF85CC
	private void <InitToggleBtns>b__153_43() { }

	[CompilerGenerated]
	// RVA: 0x2FF869C Offset: 0x2FF869C VA: 0x2FF869C
	private void <InitToggleBtns>b__153_44() { }

	[CompilerGenerated]
	// RVA: 0x2FF8784 Offset: 0x2FF8784 VA: 0x2FF8784
	private void <InitToggleBtns>b__153_45() { }

	[CompilerGenerated]
	// RVA: 0x2FF8864 Offset: 0x2FF8864 VA: 0x2FF8864
	private void <InitToggleBtns>b__153_46() { }

	[CompilerGenerated]
	// RVA: 0x2FF8934 Offset: 0x2FF8934 VA: 0x2FF8934
	private void <InitToggleBtns>b__153_47() { }

	[CompilerGenerated]
	// RVA: 0x2FF8A04 Offset: 0x2FF8A04 VA: 0x2FF8A04
	private void <InitToggleBtns>b__153_48() { }

	[CompilerGenerated]
	// RVA: 0x2FF8AD4 Offset: 0x2FF8AD4 VA: 0x2FF8AD4
	private void <InitToggleBtns>b__153_49() { }

	[CompilerGenerated]
	// RVA: 0x2FF8BA4 Offset: 0x2FF8BA4 VA: 0x2FF8BA4
	private void <InitToggleBtns>b__153_50() { }

	[CompilerGenerated]
	// RVA: 0x2FF8C74 Offset: 0x2FF8C74 VA: 0x2FF8C74
	private void <InitToggleBtns>b__153_51() { }

	[CompilerGenerated]
	// RVA: 0x2FF8D44 Offset: 0x2FF8D44 VA: 0x2FF8D44
	private void <InitToggleBtns>b__153_52() { }

	[CompilerGenerated]
	// RVA: 0x2FF8E14 Offset: 0x2FF8E14 VA: 0x2FF8E14
	private void <InitToggleBtns>b__153_53() { }

	[CompilerGenerated]
	// RVA: 0x2FF8EE4 Offset: 0x2FF8EE4 VA: 0x2FF8EE4
	private void <InitToggleBtns>b__153_54() { }

	[CompilerGenerated]
	// RVA: 0x2FF8FB4 Offset: 0x2FF8FB4 VA: 0x2FF8FB4
	private void <InitToggleBtns>b__153_55() { }

	[CompilerGenerated]
	// RVA: 0x2FF9084 Offset: 0x2FF9084 VA: 0x2FF9084
	private void <InitToggleBtns>b__153_56() { }

	[CompilerGenerated]
	// RVA: 0x2FF9090 Offset: 0x2FF9090 VA: 0x2FF9090
	private void <InitToggleBtns>b__153_57() { }

	[CompilerGenerated]
	// RVA: 0x2FF9098 Offset: 0x2FF9098 VA: 0x2FF9098
	private void <InitToggleBtns>b__153_58() { }

	[CompilerGenerated]
	// RVA: 0x2FF9168 Offset: 0x2FF9168 VA: 0x2FF9168
	private void <InitToggleBtns>b__153_59() { }

	[CompilerGenerated]
	// RVA: 0x2FF9238 Offset: 0x2FF9238 VA: 0x2FF9238
	private void <InitToggleBtns>b__153_60() { }

	[CompilerGenerated]
	// RVA: 0x2FF9308 Offset: 0x2FF9308 VA: 0x2FF9308
	private void <InitToggleBtns>b__153_61() { }

	[CompilerGenerated]
	// RVA: 0x2FF93D8 Offset: 0x2FF93D8 VA: 0x2FF93D8
	private void <InitToggleBtns>b__153_62() { }

	[CompilerGenerated]
	// RVA: 0x2FF94A8 Offset: 0x2FF94A8 VA: 0x2FF94A8
	private void <InitToggleBtns>b__153_63() { }

	[CompilerGenerated]
	// RVA: 0x2FF9578 Offset: 0x2FF9578 VA: 0x2FF9578
	private void <InitToggleBtns>b__153_64() { }

	[CompilerGenerated]
	// RVA: 0x2FF9648 Offset: 0x2FF9648 VA: 0x2FF9648
	private void <InitToggleBtns>b__153_65() { }

	[CompilerGenerated]
	// RVA: 0x2FF9718 Offset: 0x2FF9718 VA: 0x2FF9718
	private void <InitToggleBtns>b__153_66() { }

	[CompilerGenerated]
	// RVA: 0x2FF97E8 Offset: 0x2FF97E8 VA: 0x2FF97E8
	private void <InitToggleBtns>b__153_67() { }

	[CompilerGenerated]
	// RVA: 0x2FF98B8 Offset: 0x2FF98B8 VA: 0x2FF98B8
	private void <InitToggleBtns>b__153_68() { }

	[CompilerGenerated]
	// RVA: 0x2FF98C4 Offset: 0x2FF98C4 VA: 0x2FF98C4
	private void <InitToggleBtns>b__153_69() { }

	[CompilerGenerated]
	// RVA: 0x2FF98CC Offset: 0x2FF98CC VA: 0x2FF98CC
	private void <InitToggleBtns>b__153_70() { }

	[CompilerGenerated]
	// RVA: 0x2FF98D8 Offset: 0x2FF98D8 VA: 0x2FF98D8
	private void <InitToggleBtns>b__153_71() { }

	[CompilerGenerated]
	// RVA: 0x2FF98E0 Offset: 0x2FF98E0 VA: 0x2FF98E0
	private void <InitToggleBtns>b__153_72() { }

	[CompilerGenerated]
	// RVA: 0x2FF98EC Offset: 0x2FF98EC VA: 0x2FF98EC
	private void <InitToggleBtns>b__153_73() { }

	[CompilerGenerated]
	// RVA: 0x2FF98F4 Offset: 0x2FF98F4 VA: 0x2FF98F4
	private void <InitToggleBtns>b__153_74() { }

	[CompilerGenerated]
	// RVA: 0x2FF99C4 Offset: 0x2FF99C4 VA: 0x2FF99C4
	private void <InitToggleBtns>b__153_75() { }

	[CompilerGenerated]
	// RVA: 0x2FF9A94 Offset: 0x2FF9A94 VA: 0x2FF9A94
	private void <InitToggleBtns>b__153_76() { }

	[CompilerGenerated]
	// RVA: 0x2FF9B64 Offset: 0x2FF9B64 VA: 0x2FF9B64
	private void <InitToggleBtns>b__153_77() { }

	[CompilerGenerated]
	// RVA: 0x2FF9C34 Offset: 0x2FF9C34 VA: 0x2FF9C34
	private void <InitToggleBtns>b__153_78() { }

	[CompilerGenerated]
	// RVA: 0x2FF9D04 Offset: 0x2FF9D04 VA: 0x2FF9D04
	private void <InitToggleBtns>b__153_79() { }

	[CompilerGenerated]
	// RVA: 0x2FF9DD4 Offset: 0x2FF9DD4 VA: 0x2FF9DD4
	private void <InitToggleBtns>b__153_80() { }

	[CompilerGenerated]
	// RVA: 0x2FF9EA4 Offset: 0x2FF9EA4 VA: 0x2FF9EA4
	private void <InitToggleBtns>b__153_81() { }

	[CompilerGenerated]
	// RVA: 0x2FF9F74 Offset: 0x2FF9F74 VA: 0x2FF9F74
	private void <InitToggleBtns>b__153_82() { }

	[CompilerGenerated]
	// RVA: 0x2FFA044 Offset: 0x2FFA044 VA: 0x2FFA044
	private void <InitToggleBtns>b__153_83() { }

	[CompilerGenerated]
	// RVA: 0x2FFA114 Offset: 0x2FFA114 VA: 0x2FFA114
	private void <InitToggleBtns>b__153_84() { }

	[CompilerGenerated]
	// RVA: 0x2FFA1E4 Offset: 0x2FFA1E4 VA: 0x2FFA1E4
	private void <InitToggleBtns>b__153_85() { }

	[CompilerGenerated]
	// RVA: 0x2FFA2B4 Offset: 0x2FFA2B4 VA: 0x2FFA2B4
	private void <InitToggleBtns>b__153_86() { }

	[CompilerGenerated]
	// RVA: 0x2FFA2C0 Offset: 0x2FFA2C0 VA: 0x2FFA2C0
	private void <InitToggleBtns>b__153_87() { }

	[CompilerGenerated]
	// RVA: 0x2FFA2C8 Offset: 0x2FFA2C8 VA: 0x2FFA2C8
	private void <InitToggleBtns>b__153_88() { }

	[CompilerGenerated]
	// RVA: 0x2FFA398 Offset: 0x2FFA398 VA: 0x2FFA398
	private void <InitToggleBtns>b__153_89() { }

	[CompilerGenerated]
	// RVA: 0x2FFA468 Offset: 0x2FFA468 VA: 0x2FFA468
	private void <InitToggleBtns>b__153_90() { }

	[CompilerGenerated]
	// RVA: 0x2FFA474 Offset: 0x2FFA474 VA: 0x2FFA474
	private void <InitToggleBtns>b__153_91() { }

	[CompilerGenerated]
	// RVA: 0x2FFA47C Offset: 0x2FFA47C VA: 0x2FFA47C
	private void <InitToggleBtns>b__153_92() { }

	[CompilerGenerated]
	// RVA: 0x2FFA54C Offset: 0x2FFA54C VA: 0x2FFA54C
	private void <InitToggleBtns>b__153_93() { }

	[CompilerGenerated]
	// RVA: 0x2FFA61C Offset: 0x2FFA61C VA: 0x2FFA61C
	private bool <SelectCSSettingTab>b__190_0(StandardTabItemViewData tab) { }

	[CompilerGenerated]
	// RVA: 0x2FFA6B4 Offset: 0x2FFA6B4 VA: 0x2FFA6B4
	private bool <RefreshMapGridView>b__236_0(uint mapId) { }

	[CompilerGenerated]
	// RVA: 0x2FFA6D4 Offset: 0x2FFA6D4 VA: 0x2FFA6D4
	private bool <OnDropListItemSelected>b__244_0(StandardTabItemViewData t) { }

	[CompilerGenerated]
	// RVA: 0x2FFA76C Offset: 0x2FFA76C VA: 0x2FFA76C
	private bool <RefreshGameSettingTabNewTag>b__248_0(StandardTabItemViewData t) { }

	[CompilerGenerated]
	// RVA: 0x2FFA804 Offset: 0x2FFA804 VA: 0x2FFA804
	private void <OnBtnReset>b__265_0() { }

	[CompilerGenerated]
	// RVA: 0x2FFA970 Offset: 0x2FFA970 VA: 0x2FFA970
	private void <SaveSharedPresetAs>b__277_0(RoomPresetRecord saved) { }

	[CompilerGenerated]
	// RVA: 0x2FFA9D4 Offset: 0x2FFA9D4 VA: 0x2FFA9D4
	private bool <ShowGameSettings>b__278_0(StandardTabItemViewData tab) { }

	[CompilerGenerated]
	// RVA: 0x2FFAA6C Offset: 0x2FFAA6C VA: 0x2FFAA6C
	private void <ReceiveSharedPreset>b__279_1(RoomPresetRecord saved) { }

	[CompilerGenerated]
	// RVA: 0x2FFAA7C Offset: 0x2FFAA7C VA: 0x2FFAA7C
	private void <OnSkillRestrictionSettingClick>b__306_0() { }

	// RVA: 0x2FFAAA8 Offset: 0x2FFAAA8 VA: 0x2FFAAA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FFAAB0 Offset: 0x2FFAAB0 VA: 0x2FFAAB0
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x2FFAAB8 Offset: 0x2FFAAB8 VA: 0x2FFAAB8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2FFAAC0 Offset: 0x2FFAAC0 VA: 0x2FFAAC0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2FFAAC8 Offset: 0x2FFAAC8 VA: 0x2FFAAC8
	public void <>iFixBaseProxy_OnInitDepth() { }

	// RVA: 0x2FFAAD0 Offset: 0x2FFAAD0 VA: 0x2FFAAD0
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x2FFAAD8 Offset: 0x2FFAAD8 VA: 0x2FFAAD8
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20280
{

	// Fields
	public static readonly UICreateRoomController.<>c <>9; // 0x0
	public static Predicate<DropListConfigInfo> <>9__197_0; // 0x8
	public static Comparison<DropListConfigInfo> <>9__197_1; // 0x10
	public static Comparison<DropListConfigInfo> <>9__197_2; // 0x18
	public static Comparison<DropListConfigInfo> <>9__197_3; // 0x20
	public static Predicate<DropListConfigInfo> <>9__248_1; // 0x28

	// Methods

	// RVA: 0x2FFCB3C Offset: 0x2FFCB3C VA: 0x2FFCB3C
	private static void .cctor() { }

	// RVA: 0x2FFCBA0 Offset: 0x2FFCBA0 VA: 0x2FFCBA0
	public void .ctor() { }

	// RVA: 0x2FFCBA8 Offset: 0x2FFCBA8 VA: 0x2FFCBA8
	internal bool <RefreshGameDropInfo>b__197_0(DropListConfigInfo cfg) { }

	// RVA: 0x2FFCBC8 Offset: 0x2FFCBC8 VA: 0x2FFCBC8
	internal int <RefreshGameDropInfo>b__197_1(DropListConfigInfo a, DropListConfigInfo b) { }

	// RVA: 0x2FFCC14 Offset: 0x2FFCC14 VA: 0x2FFCC14
	internal int <RefreshGameDropInfo>b__197_2(DropListConfigInfo a, DropListConfigInfo b) { }

	// RVA: 0x2FFCC60 Offset: 0x2FFCC60 VA: 0x2FFCC60
	internal int <RefreshGameDropInfo>b__197_3(DropListConfigInfo a, DropListConfigInfo b) { }

	// RVA: 0x2FFCC8C Offset: 0x2FFCC8C VA: 0x2FFCC8C
	internal bool <RefreshGameSettingTabNewTag>b__248_1(DropListConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass162_0 // TypeDefIndex: 20281
{

	// Fields
	public UIGrid grid; // 0x10
	public UICreateRoomController <>4__this; // 0x18

	// Methods

	// RVA: 0x2FFCCAC Offset: 0x2FFCCAC VA: 0x2FFCCAC
	public void .ctor() { }

	// RVA: 0x2FFCCB4 Offset: 0x2FFCCB4 VA: 0x2FFCCB4
	internal void <InitGameSettingSections>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass165_0 // TypeDefIndex: 20282
{

	// Fields
	public UIModelRoomPreset presetModel; // 0x10

	// Methods

	// RVA: 0x2FFCCD8 Offset: 0x2FFCCD8 VA: 0x2FFCCD8
	public void .ctor() { }

	// RVA: 0x2FFCCE0 Offset: 0x2FFCCE0 VA: 0x2FFCCE0
	internal int <RepositionGameSettingSections>b__0(uint left, uint right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass238_0 // TypeDefIndex: 20283
{

	// Fields
	public uint mapConfigId; // 0x10

	// Methods

	// RVA: 0x2FFCCFC Offset: 0x2FFCCFC VA: 0x2FFCCFC
	public void .ctor() { }

	// RVA: 0x2FFCD04 Offset: 0x2FFCD04 VA: 0x2FFCD04
	internal void <UpdateRoomMapItemDownloadStatus>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass243_0 // TypeDefIndex: 20284
{

	// Fields
	public uint drop; // 0x10

	// Methods

	// RVA: 0x2FFCD8C Offset: 0x2FFCD8C VA: 0x2FFCD8C
	public void .ctor() { }

	// RVA: 0x2FFCD94 Offset: 0x2FFCD94 VA: 0x2FFCD94
	internal bool <SelectDropListItem>b__0(UIRoomDropListItemController i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass275_0 // TypeDefIndex: 20285
{

	// Fields
	public UICreateRoomController <>4__this; // 0x10
	public Action<RoomPresetRecord> onSaved; // 0x18
	public RoomPresetRecord roomSource; // 0x20
	public UIModelRoomPreset model; // 0x28
	public ulong sourceRoomId; // 0x30

	// Methods

	// RVA: 0x2FFCDD0 Offset: 0x2FFCDD0 VA: 0x2FFCDD0
	public void .ctor() { }

	// RVA: 0x2FFCDD8 Offset: 0x2FFCDD8 VA: 0x2FFCDD8
	internal void <OpenCurrentPresetEditor>b__0(RoomPresetRecord saved) { }

	// RVA: 0x2FFCF3C Offset: 0x2FFCF3C VA: 0x2FFCF3C
	internal void <OpenCurrentPresetEditor>b__1(RoomPresetRecord saved) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass279_0 // TypeDefIndex: 20286
{

	// Fields
	public RoomPresetEditSession draft; // 0x10
	public UICreateRoomController <>4__this; // 0x18

	// Methods

	// RVA: 0x2FFD07C Offset: 0x2FFD07C VA: 0x2FFD07C
	public void .ctor() { }

	// RVA: 0x2FFD084 Offset: 0x2FFD084 VA: 0x2FFD084
	internal void <ReceiveSharedPreset>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass289_0 // TypeDefIndex: 20287
{

	// Fields
	public uint dropId; // 0x10

	// Methods

	// RVA: 0x2FFD28C Offset: 0x2FFD28C VA: 0x2FFD28C
	public void .ctor() { }

	// RVA: 0x2FFD294 Offset: 0x2FFD294 VA: 0x2FFD294
	internal bool <RefreshCurrentRoomPreset>b__0(DropListConfigInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass297_0 // TypeDefIndex: 20288
{

	// Fields
	public UICreateRoomController <>4__this; // 0x10
	public uint dropId; // 0x18

	// Methods

	// RVA: 0x2FFD2B8 Offset: 0x2FFD2B8 VA: 0x2FFD2B8
	public void .ctor() { }

	// RVA: 0x2FFD2C0 Offset: 0x2FFD2C0 VA: 0x2FFD2C0
	internal bool <RefreshRoomPresetModifiedAfterEdit>b__0(RoomCreateReq rules) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass304_0 // TypeDefIndex: 20289
{

	// Fields
	public UICreateRoomController <>4__this; // 0x10
	public RoomPresetRecord record; // 0x18

	// Methods

	// RVA: 0x2FFD394 Offset: 0x2FFD394 VA: 0x2FFD394
	public void .ctor() { }

	// RVA: 0x2FFD39C Offset: 0x2FFD39C VA: 0x2FFD39C
	internal void <OnPresetRenameRequested>b__0(RoomPresetRecord result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass305_0 // TypeDefIndex: 20290
{

	// Fields
	public UIModelRoomPreset model; // 0x10
	public RoomPresetRecord record; // 0x18

	// Methods

	// RVA: 0x2FFD634 Offset: 0x2FFD634 VA: 0x2FFD634
	public void .ctor() { }

	// RVA: 0x2FFD63C Offset: 0x2FFD63C VA: 0x2FFD63C
	internal void <OnPresetDeleteRequested>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass308_0 // TypeDefIndex: 20291
{

	// Fields
	public int shownFrame; // 0x10
	public UICommonGuideController guideCtrl; // 0x18
	public UICamera.VoidDelegate closeHint; // 0x20

	// Methods

	// RVA: 0x2FFD66C Offset: 0x2FFD66C VA: 0x2FFD66C
	public void .ctor() { }

	// RVA: 0x2FFD674 Offset: 0x2FFD674 VA: 0x2FFD674
	internal void <RefreshPresetBtns>b__0(GameObject target) { }

	// RVA: 0x2FFD6C8 Offset: 0x2FFD6C8 VA: 0x2FFD6C8
	internal void <RefreshPresetBtns>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshPresetRulesAfterEdit>d__301 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20292
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICreateRoomController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2FFD7AC Offset: 0x2FFD7AC VA: 0x2FFD7AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2FFD7D8 Offset: 0x2FFD7D8 VA: 0x2FFD7D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2FFD7DC Offset: 0x2FFD7DC VA: 0x2FFD7DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2FFD878 Offset: 0x2FFD878 VA: 0x2FFD878 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2FFD880 Offset: 0x2FFD880 VA: 0x2FFD880 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2FFD8C0 Offset: 0x2FFD8C0 VA: 0x2FFD8C0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshRoomPresetModifiedAfterEdit>d__297 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20293
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICreateRoomController <>4__this; // 0x20
	private UICreateRoomController.<>c__DisplayClass297_0 <>8__1; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2FFD8C8 Offset: 0x2FFD8C8 VA: 0x2FFD8C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2FFD8F4 Offset: 0x2FFD8F4 VA: 0x2FFD8F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2FFD8F8 Offset: 0x2FFD8F8 VA: 0x2FFD8F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2FFDB90 Offset: 0x2FFDB90 VA: 0x2FFDB90 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2FFDB98 Offset: 0x2FFDB98 VA: 0x2FFDB98 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2FFDBD8 Offset: 0x2FFDBD8 VA: 0x2FFDBD8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshVisiblePresetData>d__147 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20294
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICreateRoomController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2FFDBE0 Offset: 0x2FFDBE0 VA: 0x2FFDBE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2FFDC0C Offset: 0x2FFDC0C VA: 0x2FFDC0C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2FFDC10 Offset: 0x2FFDC10 VA: 0x2FFDC10 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2FFDD7C Offset: 0x2FFDD7C VA: 0x2FFDD7C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2FFDD84 Offset: 0x2FFDD84 VA: 0x2FFDD84 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2FFDDC4 Offset: 0x2FFDDC4 VA: 0x2FFDDC4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
