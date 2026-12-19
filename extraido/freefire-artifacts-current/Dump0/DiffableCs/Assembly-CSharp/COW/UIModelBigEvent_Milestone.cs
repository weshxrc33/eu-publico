// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBigEvent_Milestone : UIBaseModel // TypeDefIndex: 14974
{

	// Fields
	private UIModelBigEvent_Milestone.IProgressAnimation m_Animation; // 0x20
	public const uint PropID_GetMilestoneSetting = 2;
	public const uint PropID_GetMilestoneInfo = 4;
	public const uint PropID_ProgressRefersh = 8;
	public const uint PropID_ProgressState = 16;
	public const string FirstInEvt = "Ramadan24B_FirstInAnim_Evt";
	public const string Main_Enter = "UIFX_Milestone24B_MainPage_Ani";
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x28
	[CompilerGenerated]
	private uint <CustomEventId>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <CustomTokenId>k__BackingField; // 0x34
	[CompilerGenerated]
	private uint <Explore_StageID>k__BackingField; // 0x38
	[CompilerGenerated]
	private uint <CurProgress>k__BackingField; // 0x3C
	[CompilerGenerated]
	private uint <AddMileage>k__BackingField; // 0x40
	private UIModelBigEvent_Milestone.ERamadanType m_RamadanType; // 0x44
	[CompilerGenerated]
	private string <CommonSpineVFX>k__BackingField; // 0x48
	[CompilerGenerated]
	private Vector2 <BubblePosition>k__BackingField; // 0x50
	[CompilerGenerated]
	private Vector2 <ButtonPosition>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <MissionStatus>k__BackingField; // 0x60
	private bool m_MilestoneSettingFetched; // 0x64
	private Dictionary<uint, CustomMilestoneProgressDesc> m_DicProgressSettings; // 0x68
	private Dictionary<uint, CustomMilestoneShareDesc> m_DicShareSettings; // 0x70
	private List<UIModelBigEvent_Milestone.IProgressInfo> m_ListProgressInfos; // 0x78
	private bool m_IsConsumeTokenMsg; // 0x80
	private ulong m_ConsumeTokenMsgTimeStamp; // 0x88

	// Properties
	public uint CustomEventId { get; set; }
	public uint CustomTokenId { get; set; }
	public uint Explore_StageID { get; set; }
	public uint CurProgress { get; set; }
	public uint AddMileage { get; set; }
	public bool isRamadan { get; }
	public bool isRamadanAnimation { get; }
	public string CommonSpineVFX { get; set; }
	public Vector2 BubblePosition { get; set; }
	public Vector2 ButtonPosition { get; set; }
	public int MissionStatus { get; set; }
	public string GetFirstInAnimKey { get; }

	// Methods

	// RVA: 0x17E9CC8 Offset: 0x17E9CC8 VA: 0x17E9CC8
	public void OpenAnimationController(UIModelBigEvent_Milestone.IProgressAnimation animation) { }

	// RVA: 0x17E9D30 Offset: 0x17E9D30 VA: 0x17E9D30
	public void CloseAnimationController() { }

	// RVA: 0x17E9D90 Offset: 0x17E9D90 VA: 0x17E9D90 Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x17E9DE8 Offset: 0x17E9DE8 VA: 0x17E9DE8
	public uint get_CustomEventId() { }

	[CompilerGenerated]
	// RVA: 0x17E9DF0 Offset: 0x17E9DF0 VA: 0x17E9DF0
	private void set_CustomEventId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17E9DF8 Offset: 0x17E9DF8 VA: 0x17E9DF8
	public uint get_CustomTokenId() { }

	[CompilerGenerated]
	// RVA: 0x17E9E00 Offset: 0x17E9E00 VA: 0x17E9E00
	private void set_CustomTokenId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17E9E08 Offset: 0x17E9E08 VA: 0x17E9E08
	public uint get_Explore_StageID() { }

	[CompilerGenerated]
	// RVA: 0x17E9E10 Offset: 0x17E9E10 VA: 0x17E9E10
	private void set_Explore_StageID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17E9E18 Offset: 0x17E9E18 VA: 0x17E9E18
	public uint get_CurProgress() { }

	[CompilerGenerated]
	// RVA: 0x17E9E20 Offset: 0x17E9E20 VA: 0x17E9E20
	private void set_CurProgress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17E9E28 Offset: 0x17E9E28 VA: 0x17E9E28
	public uint get_AddMileage() { }

	[CompilerGenerated]
	// RVA: 0x17E9E30 Offset: 0x17E9E30 VA: 0x17E9E30
	private void set_AddMileage(uint value) { }

	// RVA: 0x17E9E38 Offset: 0x17E9E38 VA: 0x17E9E38
	public bool get_isRamadan() { }

	// RVA: 0x17E9E8C Offset: 0x17E9E8C VA: 0x17E9E8C
	public bool get_isRamadanAnimation() { }

	[CompilerGenerated]
	// RVA: 0x17E9EE0 Offset: 0x17E9EE0 VA: 0x17E9EE0
	public string get_CommonSpineVFX() { }

	[CompilerGenerated]
	// RVA: 0x17E9EE8 Offset: 0x17E9EE8 VA: 0x17E9EE8
	private void set_CommonSpineVFX(string value) { }

	[CompilerGenerated]
	// RVA: 0x17E9EF0 Offset: 0x17E9EF0 VA: 0x17E9EF0
	public Vector2 get_BubblePosition() { }

	[CompilerGenerated]
	// RVA: 0x17E9EF8 Offset: 0x17E9EF8 VA: 0x17E9EF8
	private void set_BubblePosition(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x17E9F00 Offset: 0x17E9F00 VA: 0x17E9F00
	public Vector2 get_ButtonPosition() { }

	[CompilerGenerated]
	// RVA: 0x17E9F08 Offset: 0x17E9F08 VA: 0x17E9F08
	private void set_ButtonPosition(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x17E9F10 Offset: 0x17E9F10 VA: 0x17E9F10
	public int get_MissionStatus() { }

	[CompilerGenerated]
	// RVA: 0x17E9F18 Offset: 0x17E9F18 VA: 0x17E9F18
	private void set_MissionStatus(int value) { }

	// RVA: 0x17E9F20 Offset: 0x17E9F20 VA: 0x17E9F20
	public string get_GetFirstInAnimKey() { }

	// RVA: 0x17EA06C Offset: 0x17EA06C VA: 0x17EA06C Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x17EA258 Offset: 0x17EA258 VA: 0x17EA258 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x17EA2C8 Offset: 0x17EA2C8 VA: 0x17EA2C8 Slot: 4
	public override void Init() { }

	// RVA: 0x17EA0DC Offset: 0x17EA0DC VA: 0x17EA0DC
	private void ClearCachedData() { }

	// RVA: 0x17EA38C Offset: 0x17EA38C VA: 0x17EA38C
	public void RequestCustomSetting(uint useType) { }

	// RVA: 0x17EA630 Offset: 0x17EA630 VA: 0x17EA630
	public void RequestCustomMainInfo() { }

	// RVA: 0x17EA81C Offset: 0x17EA81C VA: 0x17EA81C
	public void RequsetConsumeToken() { }

	// RVA: 0x17E42C0 Offset: 0x17E42C0 VA: 0x17E42C0
	public void RequsetMilestoneReward(uint stage_id) { }

	// RVA: 0x17EAE88 Offset: 0x17EAE88 VA: 0x17EAE88
	private int CompareProgressSort(UIModelBigEvent_Milestone.IProgressInfo left, UIModelBigEvent_Milestone.IProgressInfo right) { }

	// RVA: 0x17EAC68 Offset: 0x17EAC68 VA: 0x17EAC68
	public UIModelBigEvent_Milestone.IProgressInfo GetProgressInfo(uint stage_id) { }

	// RVA: 0x17EB20C Offset: 0x17EB20C VA: 0x17EB20C
	public UIModelBigEvent_Milestone.IProgressInfo GetProgressInfoByIndex(int index) { }

	// RVA: 0x17EB2DC Offset: 0x17EB2DC VA: 0x17EB2DC
	public uint GetGrandPrizeStageId() { }

	// RVA: 0x17E1D6C Offset: 0x17E1D6C VA: 0x17E1D6C
	public CustomMilestoneProgressDesc GetProgressDesc(uint stage_id) { }

	// RVA: 0x17E60F4 Offset: 0x17E60F4 VA: 0x17E60F4
	public CustomMilestoneShareDesc GetShareDesc(uint share_id) { }

	// RVA: 0x17EB4B8 Offset: 0x17EB4B8 VA: 0x17EB4B8
	public string GetNoTokenWndBgCDNUrl(uint useType) { }

	// RVA: 0x17EB528 Offset: 0x17EB528 VA: 0x17EB528
	public string GetSpecialMissionItemBGUrl(uint useType) { }

	// RVA: 0x17EB598 Offset: 0x17EB598 VA: 0x17EB598
	public string GetSpecialMissionSubItemBGUrl1(uint useType) { }

	// RVA: 0x17EB608 Offset: 0x17EB608 VA: 0x17EB608
	public string GetSpecialMissionSubItemBGUrl2(uint useType) { }

	// RVA: 0x17E1FB8 Offset: 0x17E1FB8 VA: 0x17E1FB8
	public string GetCycleProgressRedDotUrl(uint useType) { }

	// RVA: 0x17E61B0 Offset: 0x17E61B0 VA: 0x17E61B0
	public string GetGrandPrizeConditionBgUrl(uint useType) { }

	// RVA: 0x17E8C98 Offset: 0x17E8C98 VA: 0x17E8C98
	public string GetGrandPrizeProgressLockBgUrl(uint useType) { }

	// RVA: 0x17EB678 Offset: 0x17EB678 VA: 0x17EB678
	public string GetProgressValueBgUrl(uint useType) { }

	// RVA: 0x17E6220 Offset: 0x17E6220 VA: 0x17E6220
	public string GetProgressShareIconUrl(uint useType) { }

	// RVA: 0x17EB6E8 Offset: 0x17EB6E8 VA: 0x17EB6E8
	public string GetProgressHighLightUrl(uint useType) { }

	// RVA: 0x17EB758 Offset: 0x17EB758 VA: 0x17EB758
	public string GetProgressMaskBgUrl(uint useType) { }

	// RVA: 0x17EB7C8 Offset: 0x17EB7C8 VA: 0x17EB7C8
	public string GetAccBtnUrl(uint useType) { }

	// RVA: 0x17EB838 Offset: 0x17EB838 VA: 0x17EB838
	public string GetAccTokenBgUrl(uint useType) { }

	// RVA: 0x17EB8A8 Offset: 0x17EB8A8 VA: 0x17EB8A8
	public string GetMileagePromptUrl(uint useType) { }

	// RVA: 0x17EB918 Offset: 0x17EB918 VA: 0x17EB918
	public string GetProgressGoCdnUrl(uint useType) { }

	// RVA: 0x17EB988 Offset: 0x17EB988 VA: 0x17EB988
	public string GetProgressNumLockCdnUrl(uint useType) { }

	// RVA: 0x17EB9F8 Offset: 0x17EB9F8 VA: 0x17EB9F8
	public string GetProgressNumUnLockCdnUrl(uint useType) { }

	// RVA: 0x17EBA68 Offset: 0x17EBA68 VA: 0x17EBA68
	public string GetShareNormalTabCdnUrl(uint useType) { }

	// RVA: 0x17EBAD8 Offset: 0x17EBAD8 VA: 0x17EBAD8
	public string GetShareSelectedTabCdnUrl(uint useType) { }

	// RVA: 0x17EBB48 Offset: 0x17EBB48 VA: 0x17EBB48
	public string GetShareSelectedKuangCdnUrl(uint useType) { }

	// RVA: 0x17EBBB8 Offset: 0x17EBBB8 VA: 0x17EBBB8
	public string GetShareBtnCdnUrl(uint useType) { }

	// RVA: 0x17EBC28 Offset: 0x17EBC28 VA: 0x17EBC28
	public string GetShareGiftIconCdnUrl(uint useType) { }

	// RVA: 0x17EBC98 Offset: 0x17EBC98 VA: 0x17EBC98
	public string GetShareGiftBgCdnUrl(uint useType) { }

	// RVA: 0x17EBD08 Offset: 0x17EBD08 VA: 0x17EBD08
	public string GetShareGiftArrowCdnUrl(uint useType) { }

	// RVA: 0x17EBD78 Offset: 0x17EBD78 VA: 0x17EBD78
	public string GetShareItemDragBgCdnUrl(uint useType) { }

	// RVA: 0x17EBDE8 Offset: 0x17EBDE8 VA: 0x17EBDE8
	public string GetShareItemDragFlagCdnUrl(uint useType) { }

	// RVA: 0x17EBE58 Offset: 0x17EBE58 VA: 0x17EBE58
	public string GetCorePlayProgressBackgroundCdnUrl(uint useType) { }

	// RVA: 0x17EBEC8 Offset: 0x17EBEC8 VA: 0x17EBEC8
	public string GetCorePlayProgressForegroundCdnUrl(uint useType) { }

	// RVA: 0x17EBF38 Offset: 0x17EBF38 VA: 0x17EBF38
	public string GetCorePlayProgressHighlightCdnUrl(uint useType) { }

	// RVA: 0x17EBFA8 Offset: 0x17EBFA8 VA: 0x17EBFA8
	public string GetCorePlayKellyRunBackgroundCdnUrl(uint useType) { }

	// RVA: 0x17EC018 Offset: 0x17EC018 VA: 0x17EC018
	public string GetLeftMaskCdnUrl(uint useType) { }

	// RVA: 0x17EC088 Offset: 0x17EC088 VA: 0x17EC088
	public string GetMissionSpecRedDotCdn(uint useType) { }

	// RVA: 0x17EC0F8 Offset: 0x17EC0F8 VA: 0x17EC0F8
	public string GetMSMileageFirstStageCdn(uint useType) { }

	// RVA: 0x17EC26C Offset: 0x17EC26C VA: 0x17EC26C
	public string GetMSMileageSecondStageCdn(uint useType) { }

	// RVA: 0x17EC2D4 Offset: 0x17EC2D4 VA: 0x17EC2D4
	public string GetMSMileageThirdStageCdn(uint useType) { }

	// RVA: 0x17EC33C Offset: 0x17EC33C VA: 0x17EC33C
	public string GetMSMileageForthStageCdn(uint useType) { }

	// RVA: 0x17EC3A4 Offset: 0x17EC3A4 VA: 0x17EC3A4
	public string GetMSMileageFifthStageCdn(uint useType) { }

	// RVA: 0x17EC160 Offset: 0x17EC160 VA: 0x17EC160
	private string GetMSMileageStageCdnByConfigKey(uint useType, EBigEventTemplateConfigKey configKey) { }

	// RVA: 0x17EC40C Offset: 0x17EC40C VA: 0x17EC40C
	public float GetMSMileageFirstStageCndTime(uint useType) { }

	// RVA: 0x17EC520 Offset: 0x17EC520 VA: 0x17EC520
	public float GetMSMileageSecondStageCndTime(uint useType) { }

	// RVA: 0x17EC588 Offset: 0x17EC588 VA: 0x17EC588
	public float GetMSMileageThirdStageCndTime(uint useType) { }

	// RVA: 0x17EC5F0 Offset: 0x17EC5F0 VA: 0x17EC5F0
	public float GetMSMileageForthStageCndTime(uint useType) { }

	// RVA: 0x17EC658 Offset: 0x17EC658 VA: 0x17EC658
	public float GetMSMileageFifthStageCndTime(uint useType) { }

	// RVA: 0x17EC474 Offset: 0x17EC474 VA: 0x17EC474
	private float GetMSMileageStageCndTimeByConfigKey(uint useType, EBigEventTemplateConfigKey configKey) { }

	// RVA: 0x17EC6C0 Offset: 0x17EC6C0 VA: 0x17EC6C0
	public UIModelBigEventTemplate.LocStrWithColor GetNoTokenWndTitleDescLoc(uint useType) { }

	// RVA: 0x17EC798 Offset: 0x17EC798 VA: 0x17EC798
	public UIModelBigEventTemplate.LocStrWithColor GetSpecialMissionTitleDescLoc(uint useType) { }

	// RVA: 0x17EC870 Offset: 0x17EC870 VA: 0x17EC870
	public UIModelBigEventTemplate.LocStrWithColor GetProgressGoLoc(uint useType) { }

	// RVA: 0x17EC948 Offset: 0x17EC948 VA: 0x17EC948
	public UIModelBigEventTemplate.LocStrWithColor GetProgressStageLoc(uint useType, uint mileage) { }

	// RVA: 0x17E1E28 Offset: 0x17E1E28 VA: 0x17E1E28
	public UIModelBigEventTemplate.LocStrWithColor GetCycleProgressStageLoc(uint useType, uint mileage, uint progress) { }

	// RVA: 0x17E6368 Offset: 0x17E6368 VA: 0x17E6368
	public UIModelBigEventTemplate.LocStrWithColor GetGrandPrizeTitleLoc(uint useType) { }

	// RVA: 0x17E6440 Offset: 0x17E6440 VA: 0x17E6440
	public UIModelBigEventTemplate.LabelEffect GetGrandPrizeTitleLabelEffect(uint useType) { }

	// RVA: 0x17E7BC0 Offset: 0x17E7BC0 VA: 0x17E7BC0
	public UIModelBigEventTemplate.LocStrWithColor GetGrandPrizeTimeConditionLoc(uint useType, string time) { }

	// RVA: 0x17E6290 Offset: 0x17E6290 VA: 0x17E6290
	public UIModelBigEventTemplate.LocStrWithColor GetGrandPrizeStageConditionLoc(uint useType) { }

	// RVA: 0x17ECAA8 Offset: 0x17ECAA8 VA: 0x17ECAA8
	public UIModelBigEventTemplate.LocStrWithColor GetProgressValueLoc(uint useType, uint mileage) { }

	// RVA: 0x17ECC08 Offset: 0x17ECC08 VA: 0x17ECC08
	public UIModelBigEventTemplate.LocStrWithColor GetMileageAddLoc(uint useType, uint mileage) { }

	// RVA: 0x17ECD68 Offset: 0x17ECD68 VA: 0x17ECD68
	public UIModelBigEventTemplate.LabelEffect GetMileageAddLabelEffect(uint useType) { }

	// RVA: 0x17ECE4C Offset: 0x17ECE4C VA: 0x17ECE4C
	public UIModelBigEventTemplate.LabelGradient GetMileageAddLabelGradient(uint useType) { }

	// RVA: 0x17ECF30 Offset: 0x17ECF30 VA: 0x17ECF30
	public UIModelBigEventTemplate.LocStrWithColor GetAccBtnLoc(uint useType) { }

	// RVA: 0x17ED008 Offset: 0x17ED008 VA: 0x17ED008
	public UIModelBigEventTemplate.LocStrWithColor GetMileageStartPromptLoc(uint useType) { }

	// RVA: 0x17ED0E0 Offset: 0x17ED0E0 VA: 0x17ED0E0
	public UIModelBigEventTemplate.LocStrWithColor GetMileageCyclePromptLoc(uint useType, uint mileage) { }

	// RVA: 0x17E46A0 Offset: 0x17E46A0 VA: 0x17E46A0
	public UIModelBigEventTemplate.LocStrWithColor GetStageRewardPreviewTitleLoc(uint useType) { }

	// RVA: 0x17ED240 Offset: 0x17ED240 VA: 0x17ED240
	public UIModelBigEventTemplate.LocStrWithColor GetStageRewardPreviewContentLoc(uint useType) { }

	// RVA: 0x17E4778 Offset: 0x17E4778 VA: 0x17E4778
	public UIModelBigEventTemplate.LocStrWithColor GetCycleStageRewardPreviewContentLoc(uint useType) { }

	// RVA: 0x17ED318 Offset: 0x17ED318 VA: 0x17ED318
	public UIModelBigEventTemplate.LocStrWithColor GetShareGiftLoc(uint useType) { }

	// RVA: 0x17ED3F0 Offset: 0x17ED3F0 VA: 0x17ED3F0
	public UIModelBigEventTemplate.LocStrWithColor GetShareBtnLoc(uint useType) { }

	// RVA: 0x17ED4C8 Offset: 0x17ED4C8 VA: 0x17ED4C8
	public Color GetMSMissionSpecSubItemDescColor1(uint useType) { }

	// RVA: 0x17ED5A0 Offset: 0x17ED5A0 VA: 0x17ED5A0
	public Color GetMSMissionSpecSubItemDescColor2(uint useType) { }

	// RVA: 0x17ED678 Offset: 0x17ED678 VA: 0x17ED678
	public UIModelBigEventTemplate.LocStrWithColor GetShareTitlePromptLoc(uint useType) { }

	// RVA: 0x17ED750 Offset: 0x17ED750 VA: 0x17ED750
	public UIModelBigEventTemplate.LabelEffect GetShareTitlePromptEffect(uint useType) { }

	// RVA: 0x17ED834 Offset: 0x17ED834 VA: 0x17ED834
	public UIModelBigEventTemplate.LocStrWithColor GetMSMileageFirstStageLoc(uint useType) { }

	// RVA: 0x17ED8A4 Offset: 0x17ED8A4 VA: 0x17ED8A4
	public UIModelBigEventTemplate.LocStrWithColor GetMSMileageSecondStageLoc(uint useType) { }

	// RVA: 0x17ED914 Offset: 0x17ED914 VA: 0x17ED914
	public UIModelBigEventTemplate.LocStrWithColor GetMSMileageThirdStageLoc(uint useType) { }

	// RVA: 0x17ED984 Offset: 0x17ED984 VA: 0x17ED984
	public UIModelBigEventTemplate.LocStrWithColor GetMSMileageForthStageLoc(uint useType) { }

	// RVA: 0x17ED9F4 Offset: 0x17ED9F4 VA: 0x17ED9F4
	public UIModelBigEventTemplate.LocStrWithColor GetMSMileageFifthStageLoc(uint useType) { }

	// RVA: 0x17EDA64 Offset: 0x17EDA64 VA: 0x17EDA64
	public UIModelBigEventTemplate.LocStrWithColor GetMSMileageClamRemindStageLoc(uint useType) { }

	// RVA: 0x17EDAD4 Offset: 0x17EDAD4 VA: 0x17EDAD4
	public UIModelBigEventTemplate.LocStrWithColor GetSpeaMileagePromptLoc(uint useType, uint stageIndex, uint mileage) { }

	// RVA: 0x17EDD8C Offset: 0x17EDD8C VA: 0x17EDD8C
	private bool GetResult(string str) { }

	// RVA: 0x17EDE3C Offset: 0x17EDE3C VA: 0x17EDE3C
	public ResourceID GetSpecMissionClaimableVFX1(uint useType) { }

	// RVA: 0x17EE020 Offset: 0x17EE020 VA: 0x17EE020
	public ResourceID GetSpecMissionClaimableVFX2(uint useType) { }

	// RVA: 0x17EE204 Offset: 0x17EE204 VA: 0x17EE204
	public ResourceID GetProgressHighLightVFX(uint useType) { }

	// RVA: 0x17E8D08 Offset: 0x17E8D08 VA: 0x17E8D08
	public ResourceID GetGrandPrizeStageLockVFX(uint useType) { }

	// RVA: 0x17EE3E8 Offset: 0x17EE3E8 VA: 0x17EE3E8
	public ResourceID GetFlyEffectVFX(uint useType) { }

	// RVA: 0x17E240C Offset: 0x17E240C VA: 0x17E240C
	public ResourceID GetCycleStageUnlockVFX(uint useType) { }

	// RVA: 0x17E6B0C Offset: 0x17E6B0C VA: 0x17E6B0C
	public ResourceID GetGrandPrizeStageUnlockVFX(uint useType) { }

	// RVA: 0x17EE5CC Offset: 0x17EE5CC VA: 0x17EE5CC
	public ResourceID GetMainPageTitleEnterVFX(uint useType) { }

	// RVA: 0x17EE7B0 Offset: 0x17EE7B0 VA: 0x17EE7B0
	public ResourceID GetAddMileageVFX(uint useType) { }

	// RVA: 0x17EE994 Offset: 0x17EE994 VA: 0x17EE994
	public ResourceID GetAccBtnEnterVFX(uint useType) { }

	// RVA: 0x17EEB78 Offset: 0x17EEB78 VA: 0x17EEB78
	public ResourceID GetAccBtnClaimableVFX(uint useType) { }

	// RVA: 0x17EED5C Offset: 0x17EED5C VA: 0x17EED5C
	public ResourceID GetProgressMaskEnterVFX(uint useType) { }

	// RVA: 0x17EEF40 Offset: 0x17EEF40 VA: 0x17EEF40
	public ResourceID GetFlySound(uint useType) { }

	// RVA: 0x17E25F0 Offset: 0x17E25F0 VA: 0x17E25F0
	public ResourceID GetCycleStageUnlockSound(uint useType) { }

	// RVA: 0x17E6CF0 Offset: 0x17E6CF0 VA: 0x17E6CF0
	public ResourceID GetGrandPrizeStageUnlockSound(uint useType) { }

	// RVA: 0x17EF124 Offset: 0x17EF124 VA: 0x17EF124
	public ResourceID GetKellyRunSound(uint useType) { }

	// RVA: 0x17EF308 Offset: 0x17EF308 VA: 0x17EF308
	public ResourceID GetNormalStageAchievedSound(uint useType) { }

	// RVA: 0x17EF4EC Offset: 0x17EF4EC VA: 0x17EF4EC
	public ResourceID GetNormalStageProgressSound(uint useType) { }

	// RVA: 0x17EF6D0 Offset: 0x17EF6D0 VA: 0x17EF6D0
	public ResourceID GetAddMileageSound(uint useType) { }

	// RVA: 0x17E8740 Offset: 0x17E8740 VA: 0x17E8740
	public ResourceID GetShareRewardSwitchSound(uint useType) { }

	// RVA: 0x17EF8B4 Offset: 0x17EF8B4 VA: 0x17EF8B4
	public void ShowGoposPopupWindow(Type type) { }

	// RVA: 0x17EFB9C Offset: 0x17EFB9C VA: 0x17EFB9C
	public bool IsLobbyEntranceTipsNeedShow(uint useType, out bool showRewardTips) { }

	// RVA: 0x17F0220 Offset: 0x17F0220 VA: 0x17F0220
	public void ComputeMissionStatus(uint useType) { }

	// RVA: 0x17F0624 Offset: 0x17F0624 VA: 0x17F0624
	private bool LoginOnSpecialTimeConditionCalculate(EActivity.PreConditionType condition_type, uint condition_value, ulong value) { }

	// RVA: 0x17E0C10 Offset: 0x17E0C10 VA: 0x17E0C10
	public bool IsInLoginOnSpecialTime(ClientActivityDesc activityDesc) { }

	// RVA: 0x17F06DC Offset: 0x17F06DC VA: 0x17F06DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x17F06E4 Offset: 0x17F06E4 VA: 0x17F06E4
	private void <RequestCustomSetting>b__73_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x17F0FEC Offset: 0x17F0FEC VA: 0x17F0FEC
	private void <RequestCustomMainInfo>b__74_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x17F12F0 Offset: 0x17F12F0 VA: 0x17F12F0
	private void <RequsetConsumeToken>b__75_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x17F1744 Offset: 0x17F1744 VA: 0x17F1744
	private void <RequsetMilestoneReward>b__76_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x17F1AE8 Offset: 0x17F1AE8 VA: 0x17F1AE8
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x17F1AF0 Offset: 0x17F1AF0 VA: 0x17F1AF0
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x17F1AF8 Offset: 0x17F1AF8 VA: 0x17F1AF8
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ProgressStatus // TypeDefIndex: 14964
{

	// Fields
	public int value__; // 0x0
	public const UIModelBigEvent_Milestone.ProgressStatus Lock = 0;
	public const UIModelBigEvent_Milestone.ProgressStatus Explore = 1;
	public const UIModelBigEvent_Milestone.ProgressStatus Claimable = 2;
	public const UIModelBigEvent_Milestone.ProgressStatus Claimed = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ProgressType // TypeDefIndex: 14965
{

	// Fields
	public uint value__; // 0x0
	public const UIModelBigEvent_Milestone.ProgressType Normal = 0;
	public const UIModelBigEvent_Milestone.ProgressType GrandPrize = 1;
	public const UIModelBigEvent_Milestone.ProgressType Cycle = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IProgressInfo // TypeDefIndex: 14966
{

	// Properties
	public abstract uint stage_id { get; }
	public abstract uint unlock_progress { get; }
	public abstract uint progress { get; }
	public abstract uint value { get; }
	public abstract uint type { get; }
	public abstract UIModelBigEvent_Milestone.ProgressStatus status { get; }

	// Methods

	//  Slot: 0
	public abstract uint get_stage_id();

	//  Slot: 1
	public abstract uint get_unlock_progress();

	//  Slot: 2
	public abstract uint get_progress();

	//  Slot: 3
	public abstract uint get_value();

	//  Slot: 4
	public abstract uint get_type();

	//  Slot: 5
	public abstract UIModelBigEvent_Milestone.ProgressStatus get_status();

	//  Slot: 6
	public abstract float GetFillAmount(uint cur_progress);

	//  Slot: 7
	public abstract uint GetNextValue(uint cur_progress);

	//  Slot: 8
	public abstract uint GetValue(uint cur_progress);

	//  Slot: 9
	public abstract int Init(uint cur_progress, uint[] claimed_stages, uint claimed_circle_progress);

	//  Slot: 10
	public abstract int SetProgress(uint cur_progress);

	//  Slot: 11
	public abstract bool SetStatus(uint[] claimed_stages, uint claimed_circle_progress);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IProgressAnimation // TypeDefIndex: 14967
{

	// Properties
	public abstract bool isPlaying { get; }

	// Methods

	//  Slot: 0
	public abstract bool get_isPlaying();

	//  Slot: 1
	public abstract void PlayAnimation(uint old_stage_id, uint cur_stage_id, uint add_mileage);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IGrandPrizeUpdater // TypeDefIndex: 14968
{

	// Properties
	public abstract bool isNeed { get; }

	// Methods

	//  Slot: 0
	public abstract bool get_isNeed();

	//  Slot: 1
	public abstract void Update();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NormalProgressInfo : UIModelBigEvent_Milestone.IProgressInfo // TypeDefIndex: 14969
{

	// Fields
	[CompilerGenerated]
	private uint <stage_id>k__BackingField; // 0x10
	[CompilerGenerated]
	private uint <unlock_progress>k__BackingField; // 0x14
	[CompilerGenerated]
	private uint <progress>k__BackingField; // 0x18
	[CompilerGenerated]
	private uint <value>k__BackingField; // 0x1C
	[CompilerGenerated]
	private UIModelBigEvent_Milestone.ProgressStatus <status>k__BackingField; // 0x20

	// Properties
	public uint stage_id { get; set; }
	public uint unlock_progress { get; set; }
	public uint progress { get; set; }
	public uint value { get; set; }
	public uint type { get; }
	public UIModelBigEvent_Milestone.ProgressStatus status { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x17F1B00 Offset: 0x17F1B00 VA: 0x17F1B00 Slot: 4
	public uint get_stage_id() { }

	[CompilerGenerated]
	// RVA: 0x17F1B08 Offset: 0x17F1B08 VA: 0x17F1B08
	private void set_stage_id(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17F1B10 Offset: 0x17F1B10 VA: 0x17F1B10 Slot: 5
	public uint get_unlock_progress() { }

	[CompilerGenerated]
	// RVA: 0x17F1B18 Offset: 0x17F1B18 VA: 0x17F1B18
	private void set_unlock_progress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17F1B20 Offset: 0x17F1B20 VA: 0x17F1B20 Slot: 6
	public uint get_progress() { }

	[CompilerGenerated]
	// RVA: 0x17F1B28 Offset: 0x17F1B28 VA: 0x17F1B28
	private void set_progress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17F1B30 Offset: 0x17F1B30 VA: 0x17F1B30 Slot: 7
	public uint get_value() { }

	[CompilerGenerated]
	// RVA: 0x17F1B38 Offset: 0x17F1B38 VA: 0x17F1B38
	private void set_value(uint value) { }

	// RVA: 0x17F1B40 Offset: 0x17F1B40 VA: 0x17F1B40 Slot: 8
	public uint get_type() { }

	[CompilerGenerated]
	// RVA: 0x17F1B94 Offset: 0x17F1B94 VA: 0x17F1B94 Slot: 9
	public UIModelBigEvent_Milestone.ProgressStatus get_status() { }

	[CompilerGenerated]
	// RVA: 0x17F1B9C Offset: 0x17F1B9C VA: 0x17F1B9C
	private void set_status(UIModelBigEvent_Milestone.ProgressStatus value) { }

	// RVA: 0x17F1BA4 Offset: 0x17F1BA4 VA: 0x17F1BA4
	public void .ctor(uint id, uint unlock_progress, uint progress) { }

	// RVA: 0x17F1BE4 Offset: 0x17F1BE4 VA: 0x17F1BE4 Slot: 10
	public float GetFillAmount(uint cur_progress) { }

	// RVA: 0x17F1C70 Offset: 0x17F1C70 VA: 0x17F1C70 Slot: 11
	public uint GetNextValue(uint cur_progress) { }

	// RVA: 0x17F1CD8 Offset: 0x17F1CD8 VA: 0x17F1CD8 Slot: 12
	public uint GetValue(uint cur_progress) { }

	// RVA: 0x17F1D38 Offset: 0x17F1D38 VA: 0x17F1D38 Slot: 13
	public int Init(uint cur_progress, uint[] claimed_stages, uint claimed_circle_progress) { }

	// RVA: 0x17F1E54 Offset: 0x17F1E54 VA: 0x17F1E54 Slot: 14
	public int SetProgress(uint cur_progress) { }

	// RVA: 0x17F1F1C Offset: 0x17F1F1C VA: 0x17F1F1C Slot: 15
	public bool SetStatus(uint[] claimed_stages, uint claimed_circle_progress) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CycleProgressInfo : UIModelBigEvent_Milestone.IProgressInfo // TypeDefIndex: 14970
{

	// Fields
	[CompilerGenerated]
	private uint <stage_id>k__BackingField; // 0x10
	[CompilerGenerated]
	private uint <unlock_progress>k__BackingField; // 0x14
	[CompilerGenerated]
	private uint <progress>k__BackingField; // 0x18
	private uint total_progress; // 0x1C
	private uint claimed_count; // 0x20
	private uint total_claimed_count; // 0x24
	private UIModelBigEvent_Milestone.ProgressStatus mStatues; // 0x28

	// Properties
	public uint stage_id { get; set; }
	public uint unlock_progress { get; set; }
	public uint progress { get; set; }
	public uint value { get; }
	public uint award_count { get; }
	public uint type { get; }
	public UIModelBigEvent_Milestone.ProgressStatus status { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x17F1FE4 Offset: 0x17F1FE4 VA: 0x17F1FE4 Slot: 4
	public uint get_stage_id() { }

	[CompilerGenerated]
	// RVA: 0x17F1FEC Offset: 0x17F1FEC VA: 0x17F1FEC
	private void set_stage_id(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17F1FF4 Offset: 0x17F1FF4 VA: 0x17F1FF4 Slot: 5
	public uint get_unlock_progress() { }

	[CompilerGenerated]
	// RVA: 0x17F1FFC Offset: 0x17F1FFC VA: 0x17F1FFC
	private void set_unlock_progress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17F2004 Offset: 0x17F2004 VA: 0x17F2004 Slot: 6
	public uint get_progress() { }

	[CompilerGenerated]
	// RVA: 0x17F200C Offset: 0x17F200C VA: 0x17F200C
	private void set_progress(uint value) { }

	// RVA: 0x17F2014 Offset: 0x17F2014 VA: 0x17F2014 Slot: 7
	public uint get_value() { }

	// RVA: 0x17F2148 Offset: 0x17F2148 VA: 0x17F2148
	public uint get_award_count() { }

	// RVA: 0x17F21A4 Offset: 0x17F21A4 VA: 0x17F21A4 Slot: 8
	public uint get_type() { }

	// RVA: 0x17F2084 Offset: 0x17F2084 VA: 0x17F2084 Slot: 9
	public UIModelBigEvent_Milestone.ProgressStatus get_status() { }

	// RVA: 0x17F21FC Offset: 0x17F21FC VA: 0x17F21FC
	public void .ctor(uint id, uint unlock_progress, uint progress) { }

	// RVA: 0x17F223C Offset: 0x17F223C VA: 0x17F223C Slot: 10
	public float GetFillAmount(uint cur_progress) { }

	// RVA: 0x17F22CC Offset: 0x17F22CC VA: 0x17F22CC Slot: 11
	public uint GetNextValue(uint cur_progress) { }

	// RVA: 0x17F2358 Offset: 0x17F2358 VA: 0x17F2358 Slot: 12
	public uint GetValue(uint cur_progress) { }

	// RVA: 0x17F2428 Offset: 0x17F2428 VA: 0x17F2428 Slot: 13
	public int Init(uint cur_progress, uint[] claimed_stages, uint claimed_circle_progress) { }

	// RVA: 0x17F24F8 Offset: 0x17F24F8 VA: 0x17F24F8 Slot: 14
	public int SetProgress(uint cur_progress) { }

	// RVA: 0x17F25D8 Offset: 0x17F25D8 VA: 0x17F25D8 Slot: 15
	public bool SetStatus(uint[] claimed_stages, uint claimed_circle_progress) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GrandPrizeProgressInfo : UIModelBigEvent_Milestone.IProgressInfo, UIModelBigEvent_Milestone.IGrandPrizeUpdater // TypeDefIndex: 14972
{

	// Fields
	[CompilerGenerated]
	private uint <stage_id>k__BackingField; // 0x10
	[CompilerGenerated]
	private uint <unlock_progress>k__BackingField; // 0x14
	[CompilerGenerated]
	private ulong <unlock_time>k__BackingField; // 0x18
	[CompilerGenerated]
	private uint <progress>k__BackingField; // 0x20
	private uint total_progress; // 0x24
	[CompilerGenerated]
	private UIModelBigEvent_Milestone.ProgressStatus <status>k__BackingField; // 0x28
	[CompilerGenerated]
	private UIModelBigEvent_Milestone.GrandPrizeProgressInfo.LockType <lockType>k__BackingField; // 0x2C
	[CompilerGenerated]
	private bool <isNeed>k__BackingField; // 0x30

	// Properties
	public uint stage_id { get; set; }
	public uint unlock_progress { get; set; }
	public ulong unlock_time { get; set; }
	public uint progress { get; set; }
	public uint value { get; }
	public uint type { get; }
	public UIModelBigEvent_Milestone.ProgressStatus status { get; set; }
	public UIModelBigEvent_Milestone.GrandPrizeProgressInfo.LockType lockType { get; set; }
	public bool isNeed { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x17F2694 Offset: 0x17F2694 VA: 0x17F2694 Slot: 4
	public uint get_stage_id() { }

	[CompilerGenerated]
	// RVA: 0x17F269C Offset: 0x17F269C VA: 0x17F269C
	private void set_stage_id(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17F26A4 Offset: 0x17F26A4 VA: 0x17F26A4 Slot: 5
	public uint get_unlock_progress() { }

	[CompilerGenerated]
	// RVA: 0x17F26AC Offset: 0x17F26AC VA: 0x17F26AC
	private void set_unlock_progress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x17F26B4 Offset: 0x17F26B4 VA: 0x17F26B4
	public ulong get_unlock_time() { }

	[CompilerGenerated]
	// RVA: 0x17F26BC Offset: 0x17F26BC VA: 0x17F26BC
	private void set_unlock_time(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x17F26C4 Offset: 0x17F26C4 VA: 0x17F26C4 Slot: 6
	public uint get_progress() { }

	[CompilerGenerated]
	// RVA: 0x17F26CC Offset: 0x17F26CC VA: 0x17F26CC
	private void set_progress(uint value) { }

	// RVA: 0x17F26D4 Offset: 0x17F26D4 VA: 0x17F26D4 Slot: 7
	public uint get_value() { }

	// RVA: 0x17F2728 Offset: 0x17F2728 VA: 0x17F2728 Slot: 8
	public uint get_type() { }

	[CompilerGenerated]
	// RVA: 0x17F2780 Offset: 0x17F2780 VA: 0x17F2780 Slot: 9
	public UIModelBigEvent_Milestone.ProgressStatus get_status() { }

	[CompilerGenerated]
	// RVA: 0x17F2788 Offset: 0x17F2788 VA: 0x17F2788
	private void set_status(UIModelBigEvent_Milestone.ProgressStatus value) { }

	[CompilerGenerated]
	// RVA: 0x17F2790 Offset: 0x17F2790 VA: 0x17F2790
	public UIModelBigEvent_Milestone.GrandPrizeProgressInfo.LockType get_lockType() { }

	[CompilerGenerated]
	// RVA: 0x17F2798 Offset: 0x17F2798 VA: 0x17F2798
	private void set_lockType(UIModelBigEvent_Milestone.GrandPrizeProgressInfo.LockType value) { }

	[CompilerGenerated]
	// RVA: 0x17F27A0 Offset: 0x17F27A0 VA: 0x17F27A0 Slot: 16
	public bool get_isNeed() { }

	[CompilerGenerated]
	// RVA: 0x17F27A8 Offset: 0x17F27A8 VA: 0x17F27A8
	private void set_isNeed(bool value) { }

	// RVA: 0x17F27B0 Offset: 0x17F27B0 VA: 0x17F27B0
	public void .ctor(uint id, uint unlock_progress, uint unlock_timestamp) { }

	// RVA: 0x17F27F4 Offset: 0x17F27F4 VA: 0x17F27F4 Slot: 10
	public float GetFillAmount(uint cur_progress) { }

	// RVA: 0x17F2864 Offset: 0x17F2864 VA: 0x17F2864 Slot: 11
	public uint GetNextValue(uint cur_progress) { }

	// RVA: 0x17F28C0 Offset: 0x17F28C0 VA: 0x17F28C0 Slot: 12
	public uint GetValue(uint cur_progress) { }

	// RVA: 0x17F2920 Offset: 0x17F2920 VA: 0x17F2920 Slot: 13
	public int Init(uint cur_progress, uint[] claimed_stages, uint claimed_circle_progress) { }

	// RVA: 0x17F2B50 Offset: 0x17F2B50 VA: 0x17F2B50 Slot: 14
	public int SetProgress(uint cur_progress) { }

	// RVA: 0x17F2BBC Offset: 0x17F2BBC VA: 0x17F2BBC Slot: 15
	public bool SetStatus(uint[] claimed_stages, uint claimed_circle_progress) { }

	// RVA: 0x17F29F8 Offset: 0x17F29F8 VA: 0x17F29F8 Slot: 17
	public void Update() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LockType // TypeDefIndex: 14971
{

	// Fields
	public int value__; // 0x0
	public const UIModelBigEvent_Milestone.GrandPrizeProgressInfo.LockType ALL = 0;
	public const UIModelBigEvent_Milestone.GrandPrizeProgressInfo.LockType TIME = 1;
	public const UIModelBigEvent_Milestone.GrandPrizeProgressInfo.LockType PROGRESS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERamadanType // TypeDefIndex: 14973
{

	// Fields
	public uint value__; // 0x0
	public const UIModelBigEvent_Milestone.ERamadanType Ramadan_Animation = 0;
	public const UIModelBigEvent_Milestone.ERamadanType Ramadan = 1;
	public const UIModelBigEvent_Milestone.ERamadanType Milestone = 2;
}
