// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollectionHeadSignDesc : IMessage // TypeDefIndex: 10242
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string res_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string name; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string desc; // 0x28
	[ProtoMember(6)]
	public bool is_hide; // 0x30

	// Methods

	// RVA: 0x3DBCE8C Offset: 0x3DBCE8C VA: 0x3DBCE8C
	public void .ctor() { }

	// RVA: 0x3DBCF10 Offset: 0x3DBCF10 VA: 0x3DBCF10 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
