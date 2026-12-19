// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupChestDesc : IMessage // TypeDefIndex: 10655
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3)]
	public uint chest_id; // 0x18
	[ProtoMember(5, IsPacked = true)]
	public uint[] chest_tier; // 0x20
	[ProtoMember(6)]
	public uint chest_unlock_wins; // 0x28
	[ProtoMember(7)]
	[DefaultValue("")]
	public string chest_res; // 0x30
	[ProtoMember(9)]
	[DefaultValue("")]
	public string chest_name; // 0x38
	[ProtoMember(10, IsPacked = true)]
	public uint[] ticket_item_id; // 0x40
	[ProtoMember(11)]
	public List<AwardDesc> awards; // 0x48

	// Methods

	// RVA: 0x3FBCBAC Offset: 0x3FBCBAC VA: 0x3FBCBAC
	public void .ctor() { }

	// RVA: 0x3FBCC74 Offset: 0x3FBCC74 VA: 0x3FBCC74 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
