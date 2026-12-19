// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TalentPVEDesc // TypeDefIndex: 10828
{

	// Fields
	[ProtoMember(1)]
	public uint talent_id; // 0x10
	[ProtoMember(2)]
	public uint talent_group; // 0x14
	[ProtoMember(3)]
	public uint talent_level; // 0x18
	[ProtoMember(4)]
	public Item item; // 0x20
	[ProtoMember(5)]
	public uint talent_type; // 0x28
	[ProtoMember(6)]
	public uint replace_id; // 0x2C
	[ProtoMember(7)]
	public AwardDesc award_desc; // 0x30

	// Methods

	// RVA: 0x40A6920 Offset: 0x40A6920 VA: 0x40A6920
	public void .ctor() { }
}
