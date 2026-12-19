// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class GameVoiceDebugMonitor // TypeDefIndex: 14277
{

	// Fields
	private static readonly HashSet<string> s_Members; // 0x0
	private static readonly Dictionary<string, bool> s_ListenOff; // 0x8
	private static readonly Dictionary<string, uint> s_UserVolume; // 0x10
	private static string s_WhiteList; // 0x18
	private static bool s_HasSetReciver; // 0x20
	private static readonly List<string> s_ReportedUsers; // 0x28
	private static bool s_RecordedMicMute; // 0x30
	private static bool s_RecordedSpeakerMute; // 0x31
	private static readonly StringBuilder s_Builder; // 0x38
	private static GameVoiceDebugOverlay s_Overlay; // 0x40
	private static bool s_HasRuntimeOverride; // 0x48
	private static ulong s_RuntimeOverrideId; // 0x50

	// Properties
	public static ulong DebugAccountId { get; }
	public static bool Enabled { get; }
	private static bool ShouldRecord { get; }
	private static string WatchedUserId { get; }

	// Methods

	// RVA: 0x77E6C04 Offset: 0x77E6C04 VA: 0x77E6C04
	public static ulong get_DebugAccountId() { }

	// RVA: 0x77E6D10 Offset: 0x77E6D10 VA: 0x77E6D10
	public static bool get_Enabled() { }

	// RVA: 0x77E6E00 Offset: 0x77E6E00 VA: 0x77E6E00
	private static bool get_ShouldRecord() { }

	// RVA: 0x77E6EAC Offset: 0x77E6EAC VA: 0x77E6EAC
	private static string get_WatchedUserId() { }

	// RVA: 0x77E6F50 Offset: 0x77E6F50 VA: 0x77E6F50
	public static void SetDebugAccountId(ulong accountId) { }

	// RVA: 0x77E7488 Offset: 0x77E7488 VA: 0x77E7488
	public static void SyncOverlay(GameObject host) { }

	// RVA: 0x77E76F0 Offset: 0x77E76F0 VA: 0x77E76F0
	public static void RecordMuteTargetPlayer(string playerId, bool isMute) { }

	// RVA: 0x77E7804 Offset: 0x77E7804 VA: 0x77E7804
	public static void RecordSetUserVolume(string userId, uint volume) { }

	// RVA: 0x77E7940 Offset: 0x77E7940 VA: 0x77E7940
	public static void RecordSetVoiceReciver(string roomId, string userList) { }

	// RVA: 0x77E7A34 Offset: 0x77E7A34 VA: 0x77E7A34
	public static void RecordReportUserAudio(string userId) { }

	// RVA: 0x77E7BD4 Offset: 0x77E7BD4 VA: 0x77E7BD4
	public static void RecordMicMute(bool mute) { }

	// RVA: 0x77E7CAC Offset: 0x77E7CAC VA: 0x77E7CAC
	public static void RecordSpeakerMute(bool mute) { }

	// RVA: 0x77E7D84 Offset: 0x77E7D84 VA: 0x77E7D84
	public static void RecordMemberChange(string userId, bool isJoin) { }

	// RVA: 0x77E7EDC Offset: 0x77E7EDC VA: 0x77E7EDC
	public static void ResetChannelState() { }

	// RVA: 0x77E8068 Offset: 0x77E8068 VA: 0x77E8068
	public static string GetReportText() { }

	// RVA: 0x77E8DAC Offset: 0x77E8DAC VA: 0x77E8DAC
	private static void AppendVoiceState(GameVoiceEngine engine, bool localInChannel) { }

	// RVA: 0x77E960C Offset: 0x77E960C VA: 0x77E960C
	private static void AppendUserVolume() { }

	// RVA: 0x77E9A4C Offset: 0x77E9A4C VA: 0x77E9A4C
	private static void AppendMuteOther() { }

	// RVA: 0x77E9DA8 Offset: 0x77E9DA8 VA: 0x77E9DA8
	private static void AppendReciver() { }

	// RVA: 0x77EA070 Offset: 0x77EA070 VA: 0x77EA070
	private static void AppendReportedUsers() { }

	// RVA: 0x77E84CC Offset: 0x77E84CC VA: 0x77E84CC
	private static string BuildHearResult(GameVoiceEngine engine, string watched, bool sameChannel) { }

	// RVA: 0x77E8A6C Offset: 0x77E8A6C VA: 0x77E8A6C
	private static string BuildTalkResult(GameVoiceEngine engine, string watched, bool sameChannel) { }

	// RVA: 0x77EA4B0 Offset: 0x77EA4B0 VA: 0x77EA4B0
	private static bool IsWhiteListExcluding(string watched) { }

	// RVA: 0x77EA2BC Offset: 0x77EA2BC VA: 0x77EA2BC
	private static string FormatResult(List<string> reasons) { }

	// RVA: 0x77EA664 Offset: 0x77EA664 VA: 0x77EA664
	private static void .cctor() { }
}
