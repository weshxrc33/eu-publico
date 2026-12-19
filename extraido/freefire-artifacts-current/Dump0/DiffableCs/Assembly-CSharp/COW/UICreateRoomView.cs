// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICreateRoomView : UIBaseView // TypeDefIndex: 28423
{

	// Fields
	public GameObject RoomTypeBtns; // 0x88
	public GameObject LeagueNormalRoomTab; // 0x90
	public UIToggleButton LeagueNormalToggleBtn; // 0x98
	public GameObject CasualRoomTab; // 0xA0
	public UIToggleButton CasualToggleBtn; // 0xA8
	public GameObject BatchRoomTab; // 0xB0
	public UIToggleButton BatchToggleBtn; // 0xB8
	public GameObject TabBg; // 0xC0
	public GameObject RoomGameSettingBtnGo; // 0xC8
	public UILabel Title; // 0xD0
	public GameObject RoomCardGo; // 0xD8
	public GameObject InfoPanel; // 0xE0
	public UIPanel GameSettingMaskPanel; // 0xE8
	public UIButton GameSettingMask; // 0xF0
	public UIPanel RoomSettingPanel; // 0xF8
	public UIScrollView RoomSettingPanelScorll; // 0x100
	public UIGrid UIGridMapGrid; // 0x108
	public UIToggleButtonGroup UIToggleButtonGroupMapGrid; // 0x110
	public UICreateRoomMapItem MapItemObj; // 0x118
	public UIWidget GameModePopMenu; // 0x120
	public UIButton HelpeBtn; // 0x128
	public UIInput NameInput; // 0x130
	public UIInput CodeInput; // 0x138
	public UILabel GroupModeLabel; // 0x140
	public GameObject Mode; // 0x148
	public UIToggleButton SoloToggle; // 0x150
	public UISprite SoloLabelCheckmark; // 0x158
	public UILabel SoloLabel; // 0x160
	public UIToggleButton DuoToggle; // 0x168
	public UISprite DuoCheckmark; // 0x170
	public UILabel DuoLabel; // 0x178
	public UIToggleButton QuadToggle; // 0x180
	public UISprite QuadCheckmark; // 0x188
	public UILabel QuadLabel; // 0x190
	public UIToggleButton HexaToggle; // 0x198
	public UISprite HexaCheckmark; // 0x1A0
	public UILabel HexaLabel; // 0x1A8
	public UIGrid RoomSettingDropListGrid; // 0x1B0
	public GameObject MembersGo; // 0x1B8
	public GameObject SpectatorsGo; // 0x1C0
	public UIPanel RoomSettingMaskPanel; // 0x1C8
	public UIButton RoomSettingMask; // 0x1D0
	public GameObject GameSettingDragCollider; // 0x1D8
	public UIPanel UIPanelGameSettingPanel; // 0x1E0
	public UIScrollView UIScrollViewGameSettingPanel; // 0x1E8
	public UITable GameSettingTable; // 0x1F0
	public UIGrid UIGridDropListGrid; // 0x1F8
	public UIToggleButtonGroup UIToggleButtonGroupDropListGrid; // 0x200
	public UILabel LblSubModeDes; // 0x208
	public GameObject GameSettingCSModeGo; // 0x210
	public GameObject CSTotalRoundGo; // 0x218
	public GameObject CSInitCoinGo; // 0x220
	public UIGrid GameSettingDropListGrid; // 0x228
	public GameObject FightClubTotalRoundGo; // 0x230
	public GameObject ReviveGo; // 0x238
	public GameObject HPGo; // 0x240
	public GameObject EPGo; // 0x248
	public GameObject SpeedGo; // 0x250
	public GameObject JumpHeightGo; // 0x258
	public UIGrid GameSettingToggleGrid; // 0x260
	public GameObject WeatherTypeGo; // 0x268
	public GameObject UnlimitedAmmoGo; // 0x270
	public GameObject NoFallingDamageGo; // 0x278
	public GameObject NoLoadoutGo; // 0x280
	public GameObject NoAirdropGo; // 0x288
	public GameObject SkillRestrictionRow; // 0x290
	public GameObject NoVehicleGo; // 0x298
	public GameObject PowerGunGo; // 0x2A0
	public GameObject NoUAVGo; // 0x2A8
	public GameObject NoBombGo; // 0x2B0
	public GameObject NoZeppelinGo; // 0x2B8
	public GameObject HideEnemyClothGo; // 0x2C0
	public GameObject HideHudGo; // 0x2C8
	public GameObject FriendDmgGo; // 0x2D0
	public GameObject InGameChatGo; // 0x2D8
	public GameObject ShopFlowGo; // 0x2E0
	public GameObject UseRandomMapGo; // 0x2E8
	public GameObject AuxAimGo; // 0x2F0
	public GameObject GameSettingPanelArrow; // 0x2F8
	public UIWidget OBSettingPanel; // 0x300
	public UIGrid OBSettingToggleGrid; // 0x308
	public GameObject OBEnabledGo; // 0x310
	public GameObject AccDataGo; // 0x318
	public GameObject HideKillInfoGo; // 0x320
	public GameObject ReplayEnabledGo; // 0x328
	public GameObject Emulator; // 0x330
	public GameObject EnableRoleCheck; // 0x338
	public UIButton OBSettingMask; // 0x340
	public GameObject CSAdSettingPanel; // 0x348
	public GameObject UnavailablePanel; // 0x350
	public UILabel UnavailableTxt; // 0x358
	public UIGrid ModeGrid; // 0x360
	public UIToggleButton PentaToggle; // 0x368
	public UISprite PentaCheckmark; // 0x370
	public UILabel PentaLabel; // 0x378
	public GameObject AutoRevival; // 0x380
	public GameObject SaveZoneSpeed; // 0x388
	public GameObject SaveZoneDamage; // 0x390
	public UIScrollView MapScrollView; // 0x398
	public Transform MatchStartBuff; // 0x3A0
	public GameObject GameMissionGo; // 0x3A8
	public GameObject ScoreVisible; // 0x3B0
	public GameObject LevelLimitGo; // 0x3B8
	public GameObject BagPackLogoEnableGo; // 0x3C0
	public GameObject GlobalMissionGo; // 0x3C8
	public GameObject OBSwitchSeat; // 0x3D0
	public GameObject FightReplayEnableGo; // 0x3D8
	public Transform TechAirdrop; // 0x3E0
	public GameObject NoHotZone; // 0x3E8
	public GameObject TopLeft; // 0x3F0
	public GameObject MoveSafeZoneGo; // 0x3F8
	public GameObject AFKPunishment; // 0x400
	public UIButton CreateRuleCDN; // 0x408
	public GameObject HeadShotOnlyGo; // 0x410
	public GameObject SoloActiveSkillGo; // 0x418
	public GameObject DoubleKillScoreGo; // 0x420
	public GameObject BRWeaponBox; // 0x428
	public GameObject UnlimitedThrowables; // 0x430
	public Transform PrivilegeVoice; // 0x438
	public Transform ScoreBoard; // 0x440
	public UITable RoomSettingTable; // 0x448
	public GameObject ItemGeneratorGo; // 0x450
	public GameObject SettingCon; // 0x458
	public GameObject GameAffixGo; // 0x460
	public GameObject BanPickGo; // 0x468
	public GameObject ShowWinRateGo; // 0x470
	public UILabel SkillRestrictionLabel; // 0x478
	public UIButton SkillRestrictionSettingButton; // 0x480
	public GameObject PresetArea; // 0x488
	public UITable PresetTagsRoot; // 0x490
	public GameObject FriendUsage; // 0x498
	public UILabel FriendUsageLabel; // 0x4A0
	public UIButton FriendUsageInfoButton; // 0x4A8
	public UIGrid CommonSettingGrid; // 0x4B0
	public UIGrid SupplyGrid; // 0x4B8
	public UIGrid BattleMachenismGrid; // 0x4C0
	public UIGrid EnvRuleGrid; // 0x4C8
	public GameObject CommonSettingSubtitle; // 0x4D0
	public GameObject SupplyTitle; // 0x4D8
	public GameObject BattleMachenismSubtitle; // 0x4E0
	public GameObject EnvRuleSubtitle; // 0x4E8
	public GameObject CustomPresetLable; // 0x4F0
	public UITable BtnTable; // 0x4F8
	public UIButton CancelBtn; // 0x500
	public UIButton PresetSaveBtn; // 0x508
	public UIButton PresetCreateBtn; // 0x510
	public UISprite PresetCreateBtnWidget; // 0x518
	public UIButton PresetShareBtn; // 0x520
	public UIButton ConfirmBtn; // 0x528
	public UIButton ReOpenBtn; // 0x530
	public UILabel ConfirmNormalLabel; // 0x538
	public UICountDownLabel CountDownLabel; // 0x540
	public UITable RoomSettingSubTable; // 0x548
	public Transform TakePhoto; // 0x550
	public UIButton UnableSaveBtn; // 0x558

	// Methods

	// RVA: 0x506A668 Offset: 0x506A668 VA: 0x506A668 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x506C81C Offset: 0x506C81C VA: 0x506C81C
	public void .ctor() { }

	// RVA: 0x506C824 Offset: 0x506C824 VA: 0x506C824
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}
