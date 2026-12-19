// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TrendAgentBThemeDesc // TypeDefIndex: 10841
{

	// Fields
	[ProtoMember(1)]
	public uint theme_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string start_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string end_time; // 0x20
	[ProtoMember(4)]
	public long start_time_stamp; // 0x28
	[ProtoMember(5)]
	public long end_time_stamp; // 0x30
	[ProtoMember(6)]
	public uint token_id; // 0x38
	[ProtoMember(7)]
	public uint vote_limit; // 0x3C

	// Methods

	// RVA: 0x40A703C Offset: 0x40A703C VA: 0x40A703C
	public void .ctor() { }
}
