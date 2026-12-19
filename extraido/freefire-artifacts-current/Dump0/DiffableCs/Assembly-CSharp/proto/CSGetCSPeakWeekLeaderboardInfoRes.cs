// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCSPeakWeekLeaderboardInfoRes // TypeDefIndex: 9702
{

	// Fields
	[ProtoMember(1)]
	public long start_timestamp; // 0x10
	[ProtoMember(2)]
	public long end_timestamp; // 0x18
	[ProtoMember(3)]
	public long next_refresh_timestamp; // 0x20
	[ProtoMember(4)]
	public ulong sub_key; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string start_time; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string end_time; // 0x38

	// Methods

	// RVA: 0x3DB1A94 Offset: 0x3DB1A94 VA: 0x3DB1A94
	public void .ctor() { }
}
