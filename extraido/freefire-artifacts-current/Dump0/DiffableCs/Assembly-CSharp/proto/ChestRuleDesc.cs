// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChestRuleDesc : IMessage // TypeDefIndex: 10415
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint chest_sub_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string language; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string chest_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string chest_rule; // 0x28

	// Methods

	// RVA: 0x3EC3450 Offset: 0x3EC3450 VA: 0x3EC3450
	public void .ctor() { }

	// RVA: 0x3EC34D4 Offset: 0x3EC34D4 VA: 0x3EC34D4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
