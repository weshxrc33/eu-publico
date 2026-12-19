// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.Impl
public class Score : IScore // TypeDefIndex: 44311
{

	// Fields
	private DateTime m_Date; // 0x10
	private string m_FormattedValue; // 0x18
	private string m_UserID; // 0x20
	private int m_Rank; // 0x28
	[DebuggerBrowsable]
	[CompilerGenerated]
	private string <leaderboardID>k__BackingField; // 0x30
	[CompilerGenerated]
	[DebuggerBrowsable]
	private long <value>k__BackingField; // 0x38

	// Properties
	public string leaderboardID { get; set; }
	public long value { get; set; }

	// Methods

	// RVA: 0x8DD16DC Offset: 0x8DD16DC VA: 0x8DD16DC
	public void .ctor(string leaderboardID, long value) { }

	// RVA: 0x8DD17D0 Offset: 0x8DD17D0 VA: 0x8DD17D0
	public void .ctor(string leaderboardID, long value, string userID, DateTime date, string formattedValue, int rank) { }

	// RVA: 0x8DD1860 Offset: 0x8DD1860 VA: 0x8DD1860 Slot: 3
	public override string ToString() { }

	[CompilerGenerated]
	// RVA: 0x8DD1AC4 Offset: 0x8DD1AC4 VA: 0x8DD1AC4 Slot: 4
	public string get_leaderboardID() { }

	[CompilerGenerated]
	// RVA: 0x8DD1ACC Offset: 0x8DD1ACC VA: 0x8DD1ACC Slot: 5
	public void set_leaderboardID(string value) { }

	[CompilerGenerated]
	// RVA: 0x8DD1AD4 Offset: 0x8DD1AD4 VA: 0x8DD1AD4 Slot: 6
	public long get_value() { }

	[CompilerGenerated]
	// RVA: 0x8DD1ADC Offset: 0x8DD1ADC VA: 0x8DD1ADC Slot: 7
	public void set_value(long value) { }
}
