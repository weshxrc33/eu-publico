// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBanPick : UIBaseModel // TypeDefIndex: 25364
{

	// Fields
	private UIModelLoadout m_ModelLoadout; // 0x20
	private ulong m_RoomID; // 0x28
	private ECSBPPhase m_BPStatus; // 0x30
	public const uint PropID_StageChange = 2;
	public const uint PropID_PlayerPrePickChange = 4;
	public const uint PropID_CurrentBanPlayerChange = 8;
	public const uint PropID_PreBanSkillChanhge = 16;
	public const uint Prop_TotalBanResultChange = 32;
	public const uint Prop_PickPlayerChange = 64;
	public const uint Prop_PickPlayerSelectChange = 128;
	public const uint Prop_PlayerLockSkillChange = 256;
	public const uint Prop_OnReciveHelpPick = 512;
	public const uint Prop_OnHelpPickAnswer = 1024;
	public const uint Prop_OnPlayerPassiveSkillChange = 2048;
	public const uint Prop_OnPlayerRequestChangeSkill = 4096;
	public const uint Prop_OnPlayerChangeSkillAnswer = 8192;
	public const uint Prop_OnBanResultChange = 16384;
	public const uint Prop_OnHelpPickResult = 32768;
	public const uint Prop_OnExchangeSkillComplete = 65536;
	public const uint Prop_CurrentPlayerSkillChange = 131072;
	public const uint Prop_BPErrorCodeChange = 262144;
	public const uint Prop_OnReceiveAskBan = 524288;
	private RoomBPPhaseInfo m_RoomPhaseInfo; // 0x38
	private CSBPContext m_Context; // 0x40
	private uint m_CurrentPlayerSkillId; // 0x48
	private bool m_IsCurrentPlayerLockSkill; // 0x4C

	// Properties
	private UIModelLoadout ModelLoadout { get; }
	public ulong RoomID { get; }
	public ECSBPPhase BPStatus { get; }
	public CSBPContext Context { get; }
	public uint CurrentPlayerSkillId { get; }
	public bool IsCurrentPlayerLockSkill { get; }

	// Methods

	// RVA: 0x468C318 Offset: 0x468C318 VA: 0x468C318
	private UIModelLoadout get_ModelLoadout() { }

	// RVA: 0x468C3E4 Offset: 0x468C3E4 VA: 0x468C3E4
	public ulong get_RoomID() { }

	// RVA: 0x468C444 Offset: 0x468C444 VA: 0x468C444
	public ECSBPPhase get_BPStatus() { }

	// RVA: 0x468C4A4 Offset: 0x468C4A4 VA: 0x468C4A4
	public CSBPContext get_Context() { }

	// RVA: 0x468C4FC Offset: 0x468C4FC VA: 0x468C4FC
	public uint get_CurrentPlayerSkillId() { }

	// RVA: 0x468C554 Offset: 0x468C554 VA: 0x468C554
	public bool get_IsCurrentPlayerLockSkill() { }

	// RVA: 0x468C5AC Offset: 0x468C5AC VA: 0x468C5AC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x468C60C Offset: 0x468C60C VA: 0x468C60C
	private void SyncCurrentSkillToLoadoutModel() { }

	// RVA: -1 Offset: -1
	private static string ListToLogString<T>(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DF28C Offset: 0x79DF28C VA: 0x79DF28C
	|-UIModelBanPick.ListToLogString<uint>
	|
	|-RVA: 0x79DF504 Offset: 0x79DF504 VA: 0x79DF504
	|-UIModelBanPick.ListToLogString<ulong>
	|
	|-RVA: 0x79DF77C Offset: 0x79DF77C VA: 0x79DF77C
	|-UIModelBanPick.ListToLogString<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x468C880 Offset: 0x468C880 VA: 0x468C880
	public void OnBPPhaseStartNtf(RoomBPPhaseStartNtf resData) { }

	// RVA: 0x468E5A8 Offset: 0x468E5A8 VA: 0x468E5A8
	public void OnBPTurnChangeNtf(RoomBPTurnChangeNtf resData) { }

	// RVA: 0x468D458 Offset: 0x468D458 VA: 0x468D458
	private void DisposeContext(RoomPlayerInfo myInfo) { }

	// RVA: 0x468EC7C Offset: 0x468EC7C VA: 0x468EC7C
	public void RequestBPSkillOperate(uint skillID, ERoom.BPOperateType operate) { }

	// RVA: 0x468EFB8 Offset: 0x468EFB8 VA: 0x468EFB8
	public void OnBPSkillOperateNtf(RoomBPSkillOperateNtf resData) { }

	// RVA: 0x468FE54 Offset: 0x468FE54 VA: 0x468FE54
	public void OnAdjustPassiveSkillLoadout(PlayerPlanItem planItem) { }

	// RVA: 0x468FF8C Offset: 0x468FF8C VA: 0x468FF8C
	public void OnBPAdjustPassiveSkillLoadoutNtf(RoomBPAdjustLoadoutNtf resData) { }

	// RVA: 0x4690210 Offset: 0x4690210 VA: 0x4690210
	public void OnRequestHelpPick(uint skillID) { }

	// RVA: 0x46906D4 Offset: 0x46906D4 VA: 0x46906D4
	public void RequestHelpPickNtf(RoomBPGrabSkillNtf resData) { }

	// RVA: 0x4690BAC Offset: 0x4690BAC VA: 0x4690BAC
	public void RequestHelpPickResponse(bool isAccept, ulong requestPlayerId) { }

	// RVA: 0x4690EE8 Offset: 0x4690EE8 VA: 0x4690EE8
	public void OnRequestHelpPickResponseNtf(RoomBPGrabSkillResponseNtf resData) { }

	// RVA: 0x46913B4 Offset: 0x46913B4 VA: 0x46913B4
	public void OnHelpPickResultNtf(RoomBPGrabSkillResultNtf resData) { }

	// RVA: 0x46921CC Offset: 0x46921CC VA: 0x46921CC
	public void OnClickExChangeSkill(ulong receiverID) { }

	// RVA: 0x4692478 Offset: 0x4692478 VA: 0x4692478
	public void OnRequestExChangeSkillNtf(RoomBPExchangeSkillNtf resData) { }

	// RVA: 0x46928EC Offset: 0x46928EC VA: 0x46928EC
	public void OnClickAnswerExchangeSkill(bool isAccept, ulong requestPlayerId) { }

	// RVA: 0x4692C28 Offset: 0x4692C28 VA: 0x4692C28
	public void OnAnswerExchangeSkillNtf(RoomBPExchangeSkillResponseNtf resData) { }

	// RVA: 0x46930BC Offset: 0x46930BC VA: 0x46930BC
	public void OnExchangeSkillCompleteNtf(RoomBPExchangeSkillResultNtf resData) { }

	// RVA: 0x4693AAC Offset: 0x4693AAC VA: 0x4693AAC
	public void RefreshReconnectRoomData(RoomBPPhaseInfo phaseInfo) { }

	// RVA: 0x4695830 Offset: 0x4695830 VA: 0x4695830
	public void OnReconnectBPRoom(RoomBPPhaseInfo phaseInfo) { }

	// RVA: 0x46959A0 Offset: 0x46959A0 VA: 0x46959A0
	internal bool TryGetChronoOriginalAvatarIcon(AvatarSkillData skillData, out ResourceID avatarIcon) { }

	// RVA: 0x4695C34 Offset: 0x4695C34 VA: 0x4695C34
	public List<uint> GetAvailableSkills() { }

	// RVA: 0x468D504 Offset: 0x468D504 VA: 0x468D504
	private void LogPhaseInfoRawData(string caller, ulong roomId, RoomBPPhaseInfo phaseInfo) { }

	// RVA: 0x4693FDC Offset: 0x4693FDC VA: 0x4693FDC
	private void RoomBPPhaseInfoToLogString(RoomBPPhaseInfo phaseInfo) { }

	// RVA: 0x46963F8 Offset: 0x46963F8 VA: 0x46963F8
	public void HandleBPErrorCode(uint errorCode) { }

	// RVA: 0x4696530 Offset: 0x4696530 VA: 0x4696530
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25363
{

	// Fields
	public static readonly UIModelBanPick.<>c <>9; // 0x0
	public static Converter<ulong, string> <>9__52_0; // 0x8
	public static Converter<ulong, string> <>9__62_0; // 0x10
	public static Converter<ulong, string> <>9__62_1; // 0x18
	public static Converter<ulong, string> <>9__63_0; // 0x20
	public static Converter<ulong, string> <>9__63_1; // 0x28

	// Methods

	// RVA: 0x4696538 Offset: 0x4696538 VA: 0x4696538
	private static void .cctor() { }

	// RVA: 0x469659C Offset: 0x469659C VA: 0x469659C
	public void .ctor() { }

	// RVA: 0x46965A4 Offset: 0x46965A4 VA: 0x46965A4
	internal string <OnHelpPickResultNtf>b__52_0(ulong id) { }

	// RVA: 0x46965CC Offset: 0x46965CC VA: 0x46965CC
	internal string <LogPhaseInfoRawData>b__62_0(ulong id) { }

	// RVA: 0x46965F4 Offset: 0x46965F4 VA: 0x46965F4
	internal string <LogPhaseInfoRawData>b__62_1(ulong id) { }

	// RVA: 0x469661C Offset: 0x469661C VA: 0x469661C
	internal string <RoomBPPhaseInfoToLogString>b__63_0(ulong id) { }

	// RVA: 0x4696644 Offset: 0x4696644 VA: 0x4696644
	internal string <RoomBPPhaseInfoToLogString>b__63_1(ulong id) { }
}
