// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BonusCardDesc : IMessage // TypeDefIndex: 10236
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string name; // 0x18
	[ProtoMember(3)]
	public EInventory.BonusCardType card_type; // 0x20
	[ProtoMember(4)]
	public uint gold_factor; // 0x24
	[ProtoMember(5)]
	public uint exp_factor; // 0x28
	[ProtoMember(6)]
	public uint ep_debris_factor; // 0x2C
	[ProtoMember(7)]
	public uint mentoring_intimacy_factor; // 0x30
	[ProtoMember(8)]
	public uint link_factor; // 0x34

	// Methods

	// RVA: 0x3DBCB20 Offset: 0x3DBCB20 VA: 0x3DBCB20
	public void .ctor() { }

	// RVA: 0x3DBCB84 Offset: 0x3DBCB84 VA: 0x3DBCB84 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
