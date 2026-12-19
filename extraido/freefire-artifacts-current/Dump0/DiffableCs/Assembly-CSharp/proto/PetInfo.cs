// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PetInfo : IMessage // TypeDefIndex: 6663
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(3)]
	public uint level; // 0x20
	[ProtoMember(4)]
	public uint exp; // 0x24
	[ProtoMember(5)]
	public bool is_selected; // 0x28
	[ProtoMember(6)]
	public uint skin_id; // 0x2C
	[ProtoMember(7, IsPacked = true)]
	public uint[] actions; // 0x30
	[ProtoMember(8)]
	public List<PetSkillInfo> skills; // 0x38
	[ProtoMember(9)]
	public uint selected_skill_id; // 0x40
	[ProtoMember(10)]
	public bool is_marked_star; // 0x44
	[ProtoMember(11)]
	public uint end_time; // 0x48

	// Methods

	// RVA: 0x3A851C8 Offset: 0x3A851C8 VA: 0x3A851C8
	public void .ctor() { }

	// RVA: 0x3A85280 Offset: 0x3A85280 VA: 0x3A85280 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
