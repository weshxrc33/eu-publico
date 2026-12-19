// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OccupationInfo : IMessage // TypeDefIndex: 7294
{

	// Fields
	[ProtoMember(1)]
	public uint occupation_id; // 0x10
	[ProtoMember(2)]
	public ulong scores; // 0x18
	[ProtoMember(3)]
	public ulong proficients; // 0x20
	[ProtoMember(4)]
	public uint proficient_lv; // 0x28
	[ProtoMember(5)]
	public bool is_select; // 0x2C

	// Methods

	// RVA: 0x3A8FC68 Offset: 0x3A8FC68 VA: 0x3A8FC68
	public void .ctor() { }

	// RVA: 0x3A8FC70 Offset: 0x3A8FC70 VA: 0x3A8FC70 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
