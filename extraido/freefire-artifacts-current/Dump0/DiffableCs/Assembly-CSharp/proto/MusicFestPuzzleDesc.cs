// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MusicFestPuzzleDesc // TypeDefIndex: 10664
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string range_name; // 0x18
	[ProtoMember(3)]
	public uint range_pace_num; // 0x20
	[ProtoMember(4)]
	public uint range_pace_id; // 0x24
	[ProtoMember(5)]
	public AwardDesc award; // 0x28

	// Methods

	// RVA: 0x3FBD450 Offset: 0x3FBD450 VA: 0x3FBD450
	public void .ctor() { }
}
