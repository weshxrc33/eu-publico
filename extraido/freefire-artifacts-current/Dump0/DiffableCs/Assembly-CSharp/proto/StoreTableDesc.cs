// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class StoreTableDesc : IMessage // TypeDefIndex: 8373
{

	// Fields
	[ProtoMember(1)]
	public uint table_type; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string language; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string table_name; // 0x20
	[ProtoMember(4)]
	public uint mall_type; // 0x28
	[ProtoMember(5)]
	public uint sort_id; // 0x2C

	// Methods

	// RVA: 0x3C96BA0 Offset: 0x3C96BA0 VA: 0x3C96BA0
	public void .ctor() { }

	// RVA: 0x3C96C14 Offset: 0x3C96C14 VA: 0x3C96C14 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
