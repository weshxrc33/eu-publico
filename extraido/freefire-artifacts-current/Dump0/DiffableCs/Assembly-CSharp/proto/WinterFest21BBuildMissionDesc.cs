// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterFest21BBuildMissionDesc // TypeDefIndex: 10636
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string title; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string desc; // 0x20
	[ProtoMember(4)]
	public uint pre_mission_id; // 0x28
	[ProtoMember(5)]
	public uint building_id; // 0x2C
	[ProtoMember(6)]
	public uint unlock_level; // 0x30
	[ProtoMember(7)]
	public List<AwardDesc> award; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string target_cdn; // 0x40

	// Methods

	// RVA: 0x3FBBA8C Offset: 0x3FBBA8C VA: 0x3FBBA8C
	public void .ctor() { }
}
