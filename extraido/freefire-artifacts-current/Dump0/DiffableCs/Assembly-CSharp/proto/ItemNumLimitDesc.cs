// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ItemNumLimitDesc : IMessage // TypeDefIndex: 10233
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(3)]
	public uint max_num; // 0x14
	[ProtoMember(4)]
	public uint max_type; // 0x18

	// Methods

	// RVA: 0x3DBC5BC Offset: 0x3DBC5BC VA: 0x3DBC5BC
	public void .ctor() { }

	// RVA: 0x3DBC5C4 Offset: 0x3DBC5C4 VA: 0x3DBC5C4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
