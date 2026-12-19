// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelEmote : UIBaseModel // TypeDefIndex: 25854
{

	// Fields
	private const uint BRMasterRankInfoEmoteID = 269162543;
	private const uint CSMasterRankInfoEmoteID = 269424687;
	public static bool LocalInviterIsAwaitingAccept; // 0x0
	public static ulong LocalPlayerAcceptInviterId; // 0x8

	// Methods

	// RVA: 0x47F4414 Offset: 0x47F4414 VA: 0x47F4414
	public void RequestOwnedRankEmoteLastSeasonInfo() { }

	// RVA: 0x47F45E4 Offset: 0x47F45E4 VA: 0x47F45E4
	public void FillRankEmoteInfo(ulong accountId, EmoteExtralInfo info) { }

	// RVA: 0x47F4A0C Offset: 0x47F4A0C VA: 0x47F4A0C
	private void FillBRRankEmoteDetails(ulong accountId, RankEmoteInfo info) { }

	// RVA: 0x47F4C00 Offset: 0x47F4C00 VA: 0x47F4C00
	private void FillCSRankEmoteDetails(ulong accountId, RankEmoteInfo info) { }

	// RVA: 0x47F46C8 Offset: 0x47F46C8 VA: 0x47F46C8
	private void FillRankEmoteMode(ulong accountId, EEmoteRankMode mode, ref uint season, ref int rank, ref uint masterLevel) { }

	// RVA: 0x47F4EC8 Offset: 0x47F4EC8 VA: 0x47F4EC8
	public static LadderLevelData GetRankEmoteLevelData(EEmoteRankMode mode, int rank) { }

	// RVA: 0x47F4DD4 Offset: 0x47F4DD4 VA: 0x47F4DD4
	public static uint GetRankEmoteCurrentSeason(EEmoteRankMode mode) { }

	// RVA: 0x47F4FF0 Offset: 0x47F4FF0 VA: 0x47F4FF0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47F5050 Offset: 0x47F5050 VA: 0x47F5050
	public static void RequestInviteDuoEmote(uint emoteId) { }

	// RVA: 0x47F55DC Offset: 0x47F55DC VA: 0x47F55DC
	public static void RequestPlayDuoEmoteToTarget(uint emoteId, ulong targetAccount) { }

	// RVA: 0x47F58C4 Offset: 0x47F58C4 VA: 0x47F58C4
	public static bool IsDuoEmoteTargetAvailable(ulong targetAccount) { }

	// RVA: 0x47F59C0 Offset: 0x47F59C0 VA: 0x47F59C0
	private static void ShowDuoEmoteTargetFailTip(uint emoteId, ulong inviteeAccount) { }

	// RVA: 0x47F545C Offset: 0x47F545C VA: 0x47F545C
	public static void InternalInviteDuoEmote(uint emoteId, ulong inviterAccount) { }

	// RVA: 0x47F6414 Offset: 0x47F6414 VA: 0x47F6414
	public static void RequestAcceptDuoEmote(uint emoteId, ulong inviterAccount) { }

	// RVA: 0x47F5BF0 Offset: 0x47F5BF0 VA: 0x47F5BF0
	private static void PlayDuoEmote(uint emoteId, ulong inviterAccount, ulong inviteeAccount) { }

	// RVA: 0x47F6654 Offset: 0x47F6654 VA: 0x47F6654
	public static void ReceiveDuoEmoteInviteBehavior(uint emoteId, ulong inviterAccount, ulong[] inviteeAccount) { }

	// RVA: 0x47F67BC Offset: 0x47F67BC VA: 0x47F67BC
	public static void ReceiveDuoEmoteAcceptBehavior(uint emoteId, ulong inviterAccount, ulong inviteeAccount) { }

	// RVA: 0x47F6A5C Offset: 0x47F6A5C VA: 0x47F6A5C
	public static void ReceiveDuoEmoteConfirmBehavior(uint emoteId, ulong inviterAccount, ulong inviteeAccount) { }

	// RVA: 0x47F6BE4 Offset: 0x47F6BE4 VA: 0x47F6BE4
	public static bool LocalPlayerRequestPlayEmote(uint emoteId) { }

	// RVA: 0x47F605C Offset: 0x47F605C VA: 0x47F605C
	private static GEventShowEmote InternalPlayEmote(ulong accountId, uint emoteId, EDuoEmoteStage eDuoEmoteStage, EmoteExtralInfo extralInfo) { }

	// RVA: 0x47F7704 Offset: 0x47F7704 VA: 0x47F7704
	private static void SendDanceGroupEmoteLog(GEventShowEmote showEmoteData, UIModelGroup modelGroup) { }

	// RVA: 0x47F738C Offset: 0x47F738C VA: 0x47F738C
	private static void SendCooperateEmoteLog(GEventShowEmote showEmoteData) { }

	// RVA: 0x47F795C Offset: 0x47F795C VA: 0x47F795C
	public static bool LocalPlayerRequestPlayFollowDanceEmote(int emoteID) { }

	// RVA: 0x47F7F18 Offset: 0x47F7F18 VA: 0x47F7F18
	public static bool LocalPlayerRequestPlayTransform(TransformData transformData, int transformerLevel) { }

	// RVA: 0x47F8424 Offset: 0x47F8424 VA: 0x47F8424
	public static void PlayTransformSuccess(uint emoteID, uint level, uint extraInfo = 0) { }

	// RVA: 0x47F8704 Offset: 0x47F8704 VA: 0x47F8704
	public static void QuitPlayTransform(uint emoteID, uint level) { }

	// RVA: 0x47F88BC Offset: 0x47F88BC VA: 0x47F88BC
	private static List<TeammateEmoteInfo> BuildDanceGroupTeammateInfo(EmoteData leadData, ulong leaderAccountId, UIModelGroup modelGroup) { }

	// RVA: 0x47F7128 Offset: 0x47F7128 VA: 0x47F7128
	private static List<TeammateEmoteInfo> BuildTeammateEmoteInfo(EmoteData emoteData, ulong accountId, UIModelGroup modelGroup, bool isFemale) { }

	// RVA: 0x47F81D4 Offset: 0x47F81D4 VA: 0x47F81D4
	private static bool InternalPlayTransform(TransformData transformData, int transformerLevel, Action successAction) { }

	// RVA: 0x47F91C8 Offset: 0x47F91C8 VA: 0x47F91C8
	public EAvatarModelIngameType GetTargetTransformType(EAvatarModelIngameType currentTransformType, TransformData transformData, EAvatarModelIngameType uitype) { }

	// RVA: 0x47F93C4 Offset: 0x47F93C4 VA: 0x47F93C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DanceGroupCandidate // TypeDefIndex: 25850
{

	// Fields
	public ulong AccountID; // 0x10
	public EDanceGroupSide Side; // 0x18
	public int PosID; // 0x1C

	// Methods

	// RVA: 0x47F9180 Offset: 0x47F9180 VA: 0x47F9180
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25851
{

	// Fields
	public static readonly UIModelEmote.<>c <>9; // 0x0
	public static Comparison<UIModelEmote.DanceGroupCandidate> <>9__30_0; // 0x8

	// Methods

	// RVA: 0x47F93CC Offset: 0x47F93CC VA: 0x47F93CC
	private static void .cctor() { }

	// RVA: 0x47F9430 Offset: 0x47F9430 VA: 0x47F9430
	public void .ctor() { }

	// RVA: 0x47F9438 Offset: 0x47F9438 VA: 0x47F9438
	internal int <BuildDanceGroupTeammateInfo>b__30_0(UIModelEmote.DanceGroupCandidate a, UIModelEmote.DanceGroupCandidate b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 25852
{

	// Fields
	public TransformData transformData; // 0x10
	public int transformerLevel; // 0x18

	// Methods

	// RVA: 0x47F81CC Offset: 0x47F81CC VA: 0x47F81CC
	public void .ctor() { }

	// RVA: 0x47F9464 Offset: 0x47F9464 VA: 0x47F9464
	internal void <LocalPlayerRequestPlayTransform>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 25853
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x47F86FC Offset: 0x47F86FC VA: 0x47F86FC
	public void .ctor() { }

	// RVA: 0x47F948C Offset: 0x47F948C VA: 0x47F948C
	internal bool <PlayTransformSuccess>b__0(GroupMemberInfo o) { }
}
