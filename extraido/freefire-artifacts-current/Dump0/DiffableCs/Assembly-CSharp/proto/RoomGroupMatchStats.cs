// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomGroupMatchStats // TypeDefIndex: 7362
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x18
	[ProtoMember(3)]
	public uint score; // 0x1C
	[DefaultValue("")]
	[ProtoMember(4)]
	public string name; // 0x20
	[ProtoMember(5)]
	public List<RoomPlayerMatchStats> members; // 0x28
	[ProtoMember(6)]
	public uint group_index; // 0x30

	// Methods

	// RVA: 0x3A91660 Offset: 0x3A91660 VA: 0x3A91660
	public void .ctor() { }
}
