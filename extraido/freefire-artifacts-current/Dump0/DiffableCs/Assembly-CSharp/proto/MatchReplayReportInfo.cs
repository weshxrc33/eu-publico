// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchReplayReportInfo // TypeDefIndex: 9181
{

	// Fields
	[ProtoMember(1)]
	public uint create_time; // 0x10
	[ProtoMember(2)]
	public uint end_time; // 0x14
	[ProtoMember(3)]
	public uint game_mode; // 0x18
	[ProtoMember(4)]
	public uint group_mode; // 0x1C
	[ProtoMember(5)]
	public List<MatchReplayOffender> offenders; // 0x20
	[ProtoMember(6)]
	public bool is_in_special_pool; // 0x28

	// Methods

	// RVA: 0x3CAEAB0 Offset: 0x3CAEAB0 VA: 0x3CAEAB0
	public void .ctor() { }
}
