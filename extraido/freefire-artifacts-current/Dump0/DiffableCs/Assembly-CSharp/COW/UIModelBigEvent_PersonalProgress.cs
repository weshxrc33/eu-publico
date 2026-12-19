// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBigEvent_PersonalProgress : UIBaseModel // TypeDefIndex: 24735
{

	// Fields
	public Dictionary<uint, CustomEventPersonalProgressDesc> DictProgressAwardsSettings; // 0x20
	public List<uint> ListHaveClaimedRewardProgressId; // 0x28
	private int m_TodayCurrentAssistCnt; // 0x30
	private uint m_MaxProgressTokenAmount; // 0x34
	private CustomEventShareConfigDesc m_CustomEventShareConfigDesc; // 0x38
	private List<AssistanceInfo> m_AssistanceInfos; // 0x40
	private List<ulong> m_AssistantIdsBetweenTimeList; // 0x48
	private AssistanceInfoCompare m_assistanceInfoComparer; // 0x50
	private bool m_needShowAssistanceInfo; // 0x58
	public const int PropID_GetProgressSettingAndShareConfigDesc = 2;
	public const int PropID_GetPlayerShareInfo = 4;
	public const int PropID_ClaimProcessRewards = 8;

	// Methods

	// RVA: 0x44CE93C Offset: 0x44CE93C VA: 0x44CE93C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x44CE99C Offset: 0x44CE99C VA: 0x44CE99C Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x44CEA0C Offset: 0x44CEA0C VA: 0x44CEA0C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x44CEA84 Offset: 0x44CEA84 VA: 0x44CEA84
	private void ClearCachedData() { }

	// RVA: 0x44CEBCC Offset: 0x44CEBCC VA: 0x44CEBCC
	public bool CanGetProgressSetting() { }

	// RVA: 0x44CEC60 Offset: 0x44CEC60 VA: 0x44CEC60
	private CustomEventPersonalProgressDesc GetProgressSettingByProgressId(uint progressId) { }

	// RVA: 0x44CEDC0 Offset: 0x44CEDC0 VA: 0x44CEDC0
	public uint GetMaxProgressTokenAmount() { }

	// RVA: 0x44CEE18 Offset: 0x44CEE18 VA: 0x44CEE18
	public uint GetPersonalProgressTokenAmountByProgressId(uint progressId) { }

	// RVA: 0x44CEE88 Offset: 0x44CEE88 VA: 0x44CEE88
	public float GetPersonalProgressPercentageByProgressId(uint progressId) { }

	// RVA: 0x44CEF58 Offset: 0x44CEF58 VA: 0x44CEF58
	public List<ulong> GetAssistantIdList() { }

	// RVA: 0x44CEFB0 Offset: 0x44CEFB0 VA: 0x44CEFB0
	public CustomEventShareConfigDesc GetCustomEventShareConfigDesc() { }

	// RVA: 0x44CF008 Offset: 0x44CF008 VA: 0x44CF008
	public uint GetTokenId() { }

	// RVA: 0x44CF078 Offset: 0x44CF078 VA: 0x44CF078
	public bool IsReachMaxAssistNum() { }

	// RVA: 0x44CF0F4 Offset: 0x44CF0F4 VA: 0x44CF0F4
	public bool IsClaimedFinalAward() { }

	// RVA: 0x44CF22C Offset: 0x44CF22C VA: 0x44CF22C
	private List<ulong> GetAssistantIdsBetweenTimeList() { }

	// RVA: 0x44CF9F0 Offset: 0x44CF9F0 VA: 0x44CF9F0
	public bool NeedShowAssistanceInfo() { }

	// RVA: 0x44CFA48 Offset: 0x44CFA48 VA: 0x44CFA48
	public void RequestPersonalProgressSettingAndShareConfig(uint useType, bool forceReq = false) { }

	// RVA: 0x44CFD5C Offset: 0x44CFD5C VA: 0x44CFD5C
	public void RequestGetGetCustomEventPlayerShareInfo(uint useType) { }

	// RVA: 0x44CFF90 Offset: 0x44CFF90 VA: 0x44CFF90
	public void RequestClaimProgressRewards(uint useType, uint processId) { }

	// RVA: 0x44D0214 Offset: 0x44D0214 VA: 0x44D0214
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x44D0414 Offset: 0x44D0414 VA: 0x44D0414
	private void <RequestPersonalProgressSettingAndShareConfig>b__28_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44D06C8 Offset: 0x44D06C8 VA: 0x44D06C8
	private void <RequestGetGetCustomEventPlayerShareInfo>b__29_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x44D0864 Offset: 0x44D0864 VA: 0x44D0864
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x44D086C Offset: 0x44D086C VA: 0x44D086C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 24734
{

	// Fields
	public UIModelBigEvent_PersonalProgress <>4__this; // 0x10
	public uint processId; // 0x18

	// Methods

	// RVA: 0x44D0874 Offset: 0x44D0874 VA: 0x44D0874
	public void .ctor() { }

	// RVA: 0x44D087C Offset: 0x44D087C VA: 0x44D087C
	internal void <RequestClaimProgressRewards>b__0(HttpErrorCode errorCode, object res) { }
}
