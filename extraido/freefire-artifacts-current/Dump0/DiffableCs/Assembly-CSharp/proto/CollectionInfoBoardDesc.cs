// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollectionInfoBoardDesc : IMessage // TypeDefIndex: 10241
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string res_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string name; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string desc; // 0x28
	[ProtoMember(6)]
	public bool is_hide; // 0x30

	// Methods

	// RVA: 0x3DBCCEC Offset: 0x3DBCCEC VA: 0x3DBCCEC
	public void .ctor() { }

	// RVA: 0x3DBCD70 Offset: 0x3DBCD70 VA: 0x3DBCD70 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
