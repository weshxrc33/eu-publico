// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBigEvent_MatchNPC : UIBaseModel // TypeDefIndex: 24731
{

	// Fields
	private List<CustomEventMatchNPCStoryDesc> m_StoryClass; // 0x20
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x28
	private Dictionary<uint, List<CustomEventMatchNPCStoryDesc>> m_BigEventMatchNpcStoryDict; // 0x30
	private Dictionary<uint, CustomEventMatchNPCProcessDesc> m_BigEventMatchNpcProcessDict; // 0x38
	private Dictionary<uint, BigEventTemplateVFXDesc> m_BigEventMatchNpcProcessVFXDict; // 0x40
	private Dictionary<uint, AutoOpenIntegrationData> m_ProcessIdRewardBaseDict; // 0x48
	private AutoOpenIntegrationData m_ProcessRepeatRewards; // 0x50
	private CustomEventMatchNPCSettingDesc m_BigEventMatchNpcSettingDesc; // 0x58
	private CSCustomEventMatchNPCAccountInfoRes m_PlayerAccountInfo; // 0x60
	private bool m_HaveInitData; // 0x68
	private uint m_PlayerProcess; // 0x6C
	private uint m_NpcProcess; // 0x70
	private uint m_LastPlayerProcess; // 0x74
	private uint m_LastNpcProcess; // 0x78
	private uint m_PlayerProcessAll; // 0x7C
	private uint m_PlayerDetalProcessAll; // 0x80
	private uint m_OneAddTokenMaxCount; // 0x84
	private ulong m_NpcCountDownBeginTimeStamp; // 0x88
	private uint m_Custom_Event_Id; // 0x90
	private uint m_TotalProcessMaxAmount; // 0x94
	private const uint STATEOFFSET = 6;
	public const int PropID_MatchNPCSettingInfoRefresh = 2;
	public const int PropID_MatchNPCProcessRefresh = 4;
	public const int PropID_MatchNPCProcessClaimReward = 8;
	public const int PropID_MatchNPCPlayerAccountInfoRefresh = 16;
	public const int PropID_MatchNPCPlayerTotalProcessRefresh = 32;
	public const int PropID_MatchNPCPlayerAddTokenRefresh = 64;
	public const int PropID_MatchNPCPlayerTurnFinishedRefresh = 128;
	private List<int> m_VFXProcessIdList; // 0x98

	// Properties
	public uint CustomEventId { get; }

	// Methods

	// RVA: 0x44C835C Offset: 0x44C835C VA: 0x44C835C
	public uint get_CustomEventId() { }

	// RVA: 0x44C83B4 Offset: 0x44C83B4 VA: 0x44C83B4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x44C8414 Offset: 0x44C8414 VA: 0x44C8414 Slot: 4
	public override void Init() { }

	// RVA: 0x44C84E0 Offset: 0x44C84E0 VA: 0x44C84E0 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x44C8544 Offset: 0x44C8544 VA: 0x44C8544 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x44C86DC Offset: 0x44C86DC VA: 0x44C86DC
	private void ClearCacheDataForMatchNpcCustomEvent() { }

	// RVA: 0x44C8770 Offset: 0x44C8770 VA: 0x44C8770
	public void RequestMatchNpcCustomEvent(uint useType, uint custom_event_id) { }

	// RVA: 0x44C89B0 Offset: 0x44C89B0 VA: 0x44C89B0
	public void RequestMatchNpcRoundFinishedPlayerTotalProcess() { }

	// RVA: 0x44C8B94 Offset: 0x44C8B94 VA: 0x44C8B94
	public void RequestPlayerAccountInfo() { }

	// RVA: 0x44C8D78 Offset: 0x44C8D78 VA: 0x44C8D78
	public void RequestAddMatchNpcToken(uint add_token_num) { }

	// RVA: 0x44C8F68 Offset: 0x44C8F68 VA: 0x44C8F68
	public void RequestClaimProcessReward(uint process_amount, bool isClaimrepeatReward = false) { }

	// RVA: 0x44C9314 Offset: 0x44C9314 VA: 0x44C9314
	private void ProcessStory(List<CustomEventMatchNPCStoryDesc> story_desc_List) { }

	// RVA: 0x44C999C Offset: 0x44C999C VA: 0x44C999C
	private void ProcessProcessDesc(List<CustomEventMatchNPCProcessDesc> process_desc_list) { }

	// RVA: 0x44C9C44 Offset: 0x44C9C44 VA: 0x44C9C44
	private void RefreshPlayerAndNpcProcess(uint player_process, uint npc_process) { }

	[IDTag(1)]
	// RVA: 0x44C9D10 Offset: 0x44C9D10 VA: 0x44C9D10
	public void RefreshNpcProcess() { }

	[IDTag(0)]
	// RVA: 0x44C9D74 Offset: 0x44C9D74 VA: 0x44C9D74
	public void RefreshNpcProcess(uint process) { }

	// RVA: 0x44C9DD4 Offset: 0x44C9DD4 VA: 0x44C9DD4
	private void RefreshPlayerOnceAddMaxToken() { }

	// RVA: 0x44C9E40 Offset: 0x44C9E40 VA: 0x44C9E40
	private void RefreshPlayerTotalProcess(uint player_process_all) { }

	// RVA: 0x44C9F08 Offset: 0x44C9F08 VA: 0x44C9F08
	private void refreshCircleClaimTimes() { }

	// RVA: 0x44CA06C Offset: 0x44CA06C VA: 0x44CA06C
	private uint GetCurrentRewardProcessIDInternal() { }

	// RVA: 0x44CA0DC Offset: 0x44CA0DC VA: 0x44CA0DC
	public CustomEventMatchNPCStoryDesc GetStoryClassByStoryCdt(BigEventMatchNpcTriggerDialogState state) { }

	// RVA: 0x44CA234 Offset: 0x44CA234 VA: 0x44CA234
	public CustomEventMatchNPCStoryDesc GetStoryClassByStoryId(uint story_id) { }

	// RVA: 0x44CA380 Offset: 0x44CA380 VA: 0x44CA380
	public string GetStoryLocKey(uint loc_id) { }

	// RVA: 0x44CA448 Offset: 0x44CA448 VA: 0x44CA448
	public AutoOpenIntegrationData GetStoryEndRewardItemInfoListByProcessAmount(uint process_amount) { }

	// RVA: 0x44CA544 Offset: 0x44CA544 VA: 0x44CA544
	public AutoOpenIntegrationData GetRepeatReward() { }

	// RVA: 0x44CA59C Offset: 0x44CA59C VA: 0x44CA59C
	public bool IsStageRewardTipsNeedShow(uint processID, uint stageProcess) { }

	// RVA: 0x44CA684 Offset: 0x44CA684 VA: 0x44CA684
	public bool IsRepeatRewardTipsNeedShow() { }

	// RVA: 0x44CA7E0 Offset: 0x44CA7E0 VA: 0x44CA7E0
	public bool IsTurnFinishedTipsNeedShow() { }

	// RVA: 0x44CA87C Offset: 0x44CA87C VA: 0x44CA87C
	public bool IsLobbyEntranceTipsNeedShow() { }

	// RVA: 0x44CAB4C Offset: 0x44CAB4C VA: 0x44CAB4C
	public BaseItemInfo GetRepeatRewardBaseItemInfo() { }

	// RVA: 0x44C9214 Offset: 0x44C9214 VA: 0x44C9214
	public CustomEventMatchNPCProcessDesc GetProcessRewardItemInfo(uint process_amount) { }

	// RVA: 0x44CAC28 Offset: 0x44CAC28 VA: 0x44CAC28
	public bool IsPlayerGetThisProcessReward(uint process_amount) { }

	// RVA: 0x44CACBC Offset: 0x44CACBC VA: 0x44CACBC
	public CustomEventMatchNPCStoryDesc GetStoryClassByProcessAmount(uint process_amount) { }

	// RVA: 0x44CADD0 Offset: 0x44CADD0 VA: 0x44CADD0
	public List<uint> GetProcessAmountKeyList() { }

	// RVA: 0x44CAEDC Offset: 0x44CAEDC VA: 0x44CAEDC
	public CustomEventMatchNPCSettingDesc GetMatchNpcSettingDesc() { }

	// RVA: 0x44CAF34 Offset: 0x44CAF34 VA: 0x44CAF34
	public uint GetPlayerProcess() { }

	// RVA: 0x44CAF8C Offset: 0x44CAF8C VA: 0x44CAF8C
	public uint GetPlayerLastTurnProcess() { }

	// RVA: 0x44CAFE4 Offset: 0x44CAFE4 VA: 0x44CAFE4
	public uint GetNpcProcess() { }

	// RVA: 0x44CB03C Offset: 0x44CB03C VA: 0x44CB03C
	public uint GetNpcLastTurnProcess() { }

	// RVA: 0x44CB094 Offset: 0x44CB094 VA: 0x44CB094
	public void NpcProcessUpgrade() { }

	// RVA: 0x44CB0F4 Offset: 0x44CB0F4 VA: 0x44CB0F4
	public uint GetPlayerMaxProcess() { }

	// RVA: 0x44CB164 Offset: 0x44CB164 VA: 0x44CB164
	public uint GetTotalProcessMaxAmount() { }

	// RVA: 0x44CB228 Offset: 0x44CB228 VA: 0x44CB228
	public uint GetNpcMaxProcess() { }

	// RVA: 0x44CB2F0 Offset: 0x44CB2F0 VA: 0x44CB2F0
	public uint GetNpcProcessPreHour() { }

	// RVA: 0x44CA6EC Offset: 0x44CA6EC VA: 0x44CA6EC
	public uint GetRepeatAwardProcess() { }

	// RVA: 0x44C9F78 Offset: 0x44C9F78 VA: 0x44C9F78
	public uint GetNowRepeatRewardTimes() { }

	// RVA: 0x44CB3B8 Offset: 0x44CB3B8 VA: 0x44CB3B8
	public uint GetNowToNextRepeatRewardProcess() { }

	// RVA: 0x44CB4B0 Offset: 0x44CB4B0 VA: 0x44CB4B0
	public uint GetPlayerProcessAll() { }

	// RVA: 0x44CB508 Offset: 0x44CB508 VA: 0x44CB508
	public uint GetPlayerGainProcessAll() { }

	// RVA: 0x44CB560 Offset: 0x44CB560 VA: 0x44CB560
	public uint GetTokenId() { }

	// RVA: 0x44CB5D0 Offset: 0x44CB5D0 VA: 0x44CB5D0
	public uint GetPlayerPorceePerToken() { }

	// RVA: 0x44CB640 Offset: 0x44CB640 VA: 0x44CB640
	public ulong GetNpcCountDownBeginTimeStamp() { }

	// RVA: 0x44CB6F4 Offset: 0x44CB6F4 VA: 0x44CB6F4
	public uint GetPlayerWinExtraProcess() { }

	// RVA: 0x44CB764 Offset: 0x44CB764 VA: 0x44CB764
	public uint GetSettingPlayerRepeatProcess() { }

	// RVA: 0x44CB7D4 Offset: 0x44CB7D4 VA: 0x44CB7D4
	public uint GetMatchNpcPlayerLeftOrRight(uint useType) { }

	// RVA: 0x44CB844 Offset: 0x44CB844 VA: 0x44CB844
	public string GetPlayerIconCDNUrl(uint useType) { }

	// RVA: 0x44CB8B4 Offset: 0x44CB8B4 VA: 0x44CB8B4
	public string GetLeftCharBgCDNUrl(uint useType) { }

	// RVA: 0x44CB924 Offset: 0x44CB924 VA: 0x44CB924
	public string GetLeftCharNameBgCDNUrl(uint useType) { }

	// RVA: 0x44CB994 Offset: 0x44CB994 VA: 0x44CB994
	public string GetLeftCharDiaolgueBgCDNUrl(uint useType) { }

	// RVA: 0x44CBA04 Offset: 0x44CBA04 VA: 0x44CBA04
	public string GetRightCharBgCDNUrl(uint useType) { }

	// RVA: 0x44CBA74 Offset: 0x44CBA74 VA: 0x44CBA74
	public string GetRightCharNameBgCDNUrl(uint useType) { }

	// RVA: 0x44CBAE4 Offset: 0x44CBAE4 VA: 0x44CBAE4
	public string GetRightCharDiaolgueBgCDNUrl(uint useType) { }

	// RVA: 0x44CBB54 Offset: 0x44CBB54 VA: 0x44CBB54
	public string GetSpecialDiaolgueBgCDNUrl(uint useType) { }

	// RVA: 0x44CBBC4 Offset: 0x44CBBC4 VA: 0x44CBBC4
	public string GetSpecialDialogueLeftCharNameBgCDNUrl(uint useType) { }

	// RVA: 0x44CBC34 Offset: 0x44CBC34 VA: 0x44CBC34
	public string GetSpecialDiaolgueRightCharNameBgCDNUrl(uint useType) { }

	// RVA: 0x44CBCA4 Offset: 0x44CBCA4 VA: 0x44CBCA4
	public string GetSpecialDiaolgueClickIconCDNUrl(uint useType) { }

	// RVA: 0x44CBD14 Offset: 0x44CBD14 VA: 0x44CBD14
	public string GetRoundWinIconCDNUrl(uint useType) { }

	// RVA: 0x44CBD84 Offset: 0x44CBD84 VA: 0x44CBD84
	public string GetRoundEndNoticeBgCDNUrl(uint useType) { }

	// RVA: 0x44CBDF4 Offset: 0x44CBDF4 VA: 0x44CBDF4
	public string GetAddTokenButtonRectangleCDNUrl(uint useType) { }

	// RVA: 0x44CBE64 Offset: 0x44CBE64 VA: 0x44CBE64
	public string GetAddTokenButtonBgCDNUrl(uint useType) { }

	// RVA: 0x44CBED4 Offset: 0x44CBED4 VA: 0x44CBED4
	public string GetAddNoTokenButtonRectangleCDNUrl(uint useType) { }

	// RVA: 0x44CBF44 Offset: 0x44CBF44 VA: 0x44CBF44
	public string GetAddNoTokenButtonBgCDNUrl(uint useType) { }

	// RVA: 0x44CBFB4 Offset: 0x44CBFB4 VA: 0x44CBFB4
	public string GetShowResultButtonRectangleCDNUrl(uint useType) { }

	// RVA: 0x44CC024 Offset: 0x44CC024 VA: 0x44CC024
	public string GetShowResultButtonBgCDNUrl(uint useType) { }

	// RVA: 0x44CC094 Offset: 0x44CC094 VA: 0x44CC094
	public string GetTotalProcessRepeatBoxBgCDNUrl(uint useType) { }

	// RVA: 0x44CC104 Offset: 0x44CC104 VA: 0x44CC104
	public string GetNoTokenWndBgCDNUrl(uint useType) { }

	// RVA: 0x44CC174 Offset: 0x44CC174 VA: 0x44CC174
	public string GetTotalProcessAwardMarkBgCDNUrl(uint useType) { }

	// RVA: 0x44CC1E4 Offset: 0x44CC1E4 VA: 0x44CC1E4
	public string GetTotalProcessAwardWndBgCDNUrl(uint useType) { }

	// RVA: 0x44CC254 Offset: 0x44CC254 VA: 0x44CC254
	public string GetDivideProcessIconCDNUrl(uint useType) { }

	// RVA: 0x44CC2C4 Offset: 0x44CC2C4 VA: 0x44CC2C4
	public string GetRewardPopBgCDNUrl(uint useType) { }

	// RVA: 0x44CC334 Offset: 0x44CC334 VA: 0x44CC334
	public string GetRewardPopButtonBgCDNUrl(uint useType) { }

	// RVA: 0x44CC3A4 Offset: 0x44CC3A4 VA: 0x44CC3A4
	public string GetRepeatAwardPopoverBgCDNUrl(uint useType) { }

	// RVA: 0x44CC414 Offset: 0x44CC414 VA: 0x44CC414
	public string GetTotalProcessDescBgCDNUrl(uint useType) { }

	// RVA: 0x44CC484 Offset: 0x44CC484 VA: 0x44CC484
	public string GetTotalProcessFrontCDNUrl(uint useType) { }

	// RVA: 0x44CC4F4 Offset: 0x44CC4F4 VA: 0x44CC4F4
	public string GetTotalProcessBgCDNUrl(uint useType) { }

	// RVA: 0x44CC564 Offset: 0x44CC564 VA: 0x44CC564
	public string GetResultWinWndTitleCDNUrl(uint useType) { }

	// RVA: 0x44CC5D4 Offset: 0x44CC5D4 VA: 0x44CC5D4
	public string GetResultLoseWndTitleCDNUrl(uint useType) { }

	// RVA: 0x44CC644 Offset: 0x44CC644 VA: 0x44CC644
	public string GetResultWndPlayerBgUrl(uint useType) { }

	// RVA: 0x44CC6B4 Offset: 0x44CC6B4 VA: 0x44CC6B4
	public string GetResultWndNPCBgUrl(uint useType) { }

	// RVA: 0x44CC724 Offset: 0x44CC724 VA: 0x44CC724
	public Color GetLeftDialogueTextColor(uint useType) { }

	// RVA: 0x44CC794 Offset: 0x44CC794 VA: 0x44CC794
	public Color GetLeftCharProcessFilledColor(uint useType) { }

	// RVA: 0x44CC804 Offset: 0x44CC804 VA: 0x44CC804
	public Color GetLeftCharProcessUnfilledColor(uint useType) { }

	// RVA: 0x44CC874 Offset: 0x44CC874 VA: 0x44CC874
	public Color GetRightCharDiaolgueTextColor(uint useType) { }

	// RVA: 0x44CC8E4 Offset: 0x44CC8E4 VA: 0x44CC8E4
	public Color GetRightCharProcessFilledColor(uint useType) { }

	// RVA: 0x44CC954 Offset: 0x44CC954 VA: 0x44CC954
	public Color GetRightCharProcessUnfilledColor(uint useType) { }

	// RVA: 0x44CC9C4 Offset: 0x44CC9C4 VA: 0x44CC9C4
	public Color GetSpecialDiaolgueTextColor(uint useType) { }

	// RVA: 0x44CCA34 Offset: 0x44CCA34 VA: 0x44CCA34
	public Color GetTotalProcessAwardWndCloseColor(uint useType) { }

	// RVA: 0x44CCAA4 Offset: 0x44CCAA4 VA: 0x44CCAA4
	public Color GetTotalProcessDescTextColor(uint useType) { }

	// RVA: 0x44CCB14 Offset: 0x44CCB14 VA: 0x44CCB14
	public Color GetTotalProcessAwardMarkTextColor(uint useType) { }

	// RVA: 0x44CCB84 Offset: 0x44CCB84 VA: 0x44CCB84
	public Color GetTotalProcessFilledColor(uint useType) { }

	// RVA: 0x44CCBF4 Offset: 0x44CCBF4 VA: 0x44CCBF4
	public Color GetTotalProcessUnFilledColor(uint useType) { }

	// RVA: 0x44CCC64 Offset: 0x44CCC64 VA: 0x44CCC64
	public Color GetNPCDescIconColor(uint useType) { }

	// RVA: 0x44CCCD4 Offset: 0x44CCCD4 VA: 0x44CCCD4
	public Color GetCountdownTextColor(uint useType) { }

	// RVA: 0x44CCD44 Offset: 0x44CCD44 VA: 0x44CCD44
	public UIModelBigEventTemplate.LocStrWithColor GetNpcDescLoc(uint useType) { }

	// RVA: 0x44CCDB4 Offset: 0x44CCDB4 VA: 0x44CCDB4
	public string GetNoTokenWndTitleDescLoc(uint useType) { }

	// RVA: 0x44CCE80 Offset: 0x44CCE80 VA: 0x44CCE80
	public UIModelBigEventTemplate.LocStrWithColor GetAddTokenButtonDescLocWithColor(uint useType) { }

	// RVA: 0x44CCEF0 Offset: 0x44CCEF0 VA: 0x44CCEF0
	public UIModelBigEventTemplate.LocStrWithColor GetShowResultButtonDescLocWithColor(uint useType) { }

	// RVA: 0x44CCF60 Offset: 0x44CCF60 VA: 0x44CCF60
	public UIModelBigEventTemplate.LocStrWithColor GetRewardTitleDescLocWithColor(uint useType) { }

	// RVA: 0x44CCFD0 Offset: 0x44CCFD0 VA: 0x44CCFD0
	public UIModelBigEventTemplate.LocStrWithColor GetResultWndNpcNameLocWithColor(uint useType) { }

	// RVA: 0x44CD040 Offset: 0x44CD040 VA: 0x44CD040
	public UIModelBigEventTemplate.LocStrWithColor GetResultWndPlayerNameLocWithColor(uint useType) { }

	// RVA: 0x44CD0B0 Offset: 0x44CD0B0 VA: 0x44CD0B0
	private void ProcessMatchNpcVFX(uint useType) { }

	// RVA: 0x44CD2D0 Offset: 0x44CD2D0 VA: 0x44CD2D0
	public BigEventTemplateVFXDesc GetBigEventVFXDesc(uint configKey) { }

	// RVA: 0x44CD3CC Offset: 0x44CD3CC VA: 0x44CD3CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x44CDED0 Offset: 0x44CDED0 VA: 0x44CDED0
	private void <RequestMatchNpcRoundFinishedPlayerTotalProcess>b__37_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44CDFF0 Offset: 0x44CDFF0 VA: 0x44CDFF0
	private void <RequestPlayerAccountInfo>b__38_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44CE184 Offset: 0x44CE184 VA: 0x44CE184
	private void <RequestAddMatchNpcToken>b__39_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x44CE264 Offset: 0x44CE264 VA: 0x44CE264
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x44CE26C Offset: 0x44CE26C VA: 0x44CE26C
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x44CE274 Offset: 0x44CE274 VA: 0x44CE274
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 24727
{

	// Fields
	public UIModelBigEvent_MatchNPC <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44C89A8 Offset: 0x44C89A8 VA: 0x44C89A8
	public void .ctor() { }

	// RVA: 0x44CE27C Offset: 0x44CE27C VA: 0x44CE27C
	internal void <RequestMatchNpcCustomEvent>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 24728
{

	// Fields
	public UIModelBigEvent_MatchNPC <>4__this; // 0x10
	public CustomEventMatchNPCProcessDesc desc; // 0x18
	public bool isClaimrepeatReward; // 0x20
	public uint process_amount; // 0x24

	// Methods

	// RVA: 0x44C920C Offset: 0x44C920C VA: 0x44C920C
	public void .ctor() { }

	// RVA: 0x44CE490 Offset: 0x44CE490 VA: 0x44CE490
	internal void <RequestClaimProcessReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 24729
{

	// Fields
	public CustomEventMatchNPCStoryDesc story_desc; // 0x10
	public Predicate<CustomEventMatchNPCStoryDesc> <>9__1; // 0x18

	// Methods

	// RVA: 0x44C9954 Offset: 0x44C9954 VA: 0x44C9954
	public void .ctor() { }

	// RVA: 0x44CE778 Offset: 0x44CE778 VA: 0x44CE778
	internal bool <ProcessStory>b__0(CustomEventMatchNPCStoryDesc x) { }

	// RVA: 0x44CE7A8 Offset: 0x44CE7A8 VA: 0x44CE7A8
	internal bool <ProcessStory>b__1(CustomEventMatchNPCStoryDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 24730
{

	// Fields
	public uint story_id; // 0x10

	// Methods

	// RVA: 0x44CA378 Offset: 0x44CA378 VA: 0x44CA378
	public void .ctor() { }

	// RVA: 0x44CE7D8 Offset: 0x44CE7D8 VA: 0x44CE7D8
	internal bool <GetStoryClassByStoryId>b__0(CustomEventMatchNPCStoryDesc x) { }
}
