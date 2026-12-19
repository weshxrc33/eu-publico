// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.Impl
public class Leaderboard : ILeaderboard // TypeDefIndex: 44312
{

	// Fields
	private bool m_Loading; // 0x10
	private IScore m_LocalUserScore; // 0x18
	private uint m_MaxRange; // 0x20
	private IScore[] m_Scores; // 0x28
	private string m_Title; // 0x30
	private string[] m_UserIDs; // 0x38
	[CompilerGenerated]
	[DebuggerBrowsable]
	private string <id>k__BackingField; // 0x40
	[DebuggerBrowsable]
	[CompilerGenerated]
	private UserScope <userScope>k__BackingField; // 0x48
	[DebuggerBrowsable]
	[CompilerGenerated]
	private Range <range>k__BackingField; // 0x4C
	[CompilerGenerated]
	[DebuggerBrowsable]
	private TimeScope <timeScope>k__BackingField; // 0x54

	// Properties
	public string id { get; set; }
	public UserScope userScope { get; set; }
	public Range range { get; set; }
	public TimeScope timeScope { get; set; }

	// Methods

	// RVA: 0x8DD1AE4 Offset: 0x8DD1AE4 VA: 0x8DD1AE4
	public void .ctor() { }

	// RVA: 0x8DD1C1C Offset: 0x8DD1C1C VA: 0x8DD1C1C Slot: 3
	public override string ToString() { }

	// RVA: 0x8DD20DC Offset: 0x8DD20DC VA: 0x8DD20DC
	public void SetLocalUserScore(IScore score) { }

	// RVA: 0x8DD20E4 Offset: 0x8DD20E4 VA: 0x8DD20E4
	public void SetMaxRange(uint maxRange) { }

	// RVA: 0x8DD20EC Offset: 0x8DD20EC VA: 0x8DD20EC
	public void SetScores(IScore[] scores) { }

	// RVA: 0x8DD20F4 Offset: 0x8DD20F4 VA: 0x8DD20F4
	public void SetTitle(string title) { }

	// RVA: 0x8DD20FC Offset: 0x8DD20FC VA: 0x8DD20FC
	public string[] GetUserFilter() { }

	[CompilerGenerated]
	// RVA: 0x8DD2104 Offset: 0x8DD2104 VA: 0x8DD2104 Slot: 4
	public string get_id() { }

	[CompilerGenerated]
	// RVA: 0x8DD210C Offset: 0x8DD210C VA: 0x8DD210C Slot: 8
	public void set_id(string value) { }

	[CompilerGenerated]
	// RVA: 0x8DD2114 Offset: 0x8DD2114 VA: 0x8DD2114 Slot: 5
	public UserScope get_userScope() { }

	[CompilerGenerated]
	// RVA: 0x8DD211C Offset: 0x8DD211C VA: 0x8DD211C Slot: 9
	public void set_userScope(UserScope value) { }

	[CompilerGenerated]
	// RVA: 0x8DD2124 Offset: 0x8DD2124 VA: 0x8DD2124 Slot: 6
	public Range get_range() { }

	[CompilerGenerated]
	// RVA: 0x8DD212C Offset: 0x8DD212C VA: 0x8DD212C Slot: 10
	public void set_range(Range value) { }

	[CompilerGenerated]
	// RVA: 0x8DD2134 Offset: 0x8DD2134 VA: 0x8DD2134 Slot: 7
	public TimeScope get_timeScope() { }

	[CompilerGenerated]
	// RVA: 0x8DD213C Offset: 0x8DD213C VA: 0x8DD213C Slot: 11
	public void set_timeScope(TimeScope value) { }
}
