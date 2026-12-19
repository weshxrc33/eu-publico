// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamSeasonStats // TypeDefIndex: 8479
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint championship_type; // 0x18
	[ProtoMember(3)]
	public uint championship_id; // 0x1C
	[ProtoMember(4)]
	public uint kills; // 0x20
	[ProtoMember(5)]
	public uint score; // 0x24
	[ProtoMember(6)]
	public uint pos; // 0x28

	// Methods

	// RVA: 0x3C99B00 Offset: 0x3C99B00 VA: 0x3C99B00
	public void .ctor() { }
}
