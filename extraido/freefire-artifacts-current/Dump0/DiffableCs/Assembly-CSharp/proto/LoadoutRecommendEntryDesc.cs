// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LoadoutRecommendEntryDesc // TypeDefIndex: 10257
{

	// Fields
	[ProtoMember(1)]
	public uint entry_id; // 0x10
	[ProtoMember(2)]
	public uint tab_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] tag_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string title; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string desc; // 0x28
	[ProtoMember(6)]
	public uint avatar_skill1; // 0x30
	[ProtoMember(7)]
	public uint avatar_skill2; // 0x34
	[ProtoMember(8)]
	public uint avatar_skill3; // 0x38
	[ProtoMember(9)]
	public uint avatar_skill4; // 0x3C
	[ProtoMember(10)]
	public uint pet_skill; // 0x40
	[ProtoMember(11)]
	public uint loadout_id; // 0x44
	[ProtoMember(12)]
	public uint recommend_type; // 0x48
	[ProtoMember(13)]
	public uint role; // 0x4C
	[ProtoMember(14)]
	public uint active_skill; // 0x50

	// Methods

	// RVA: 0x3DBE128 Offset: 0x3DBE128 VA: 0x3DBE128
	public void .ctor() { }
}
