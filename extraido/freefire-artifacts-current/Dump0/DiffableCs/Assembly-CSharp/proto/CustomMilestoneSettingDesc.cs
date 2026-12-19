// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomMilestoneSettingDesc // TypeDefIndex: 10529
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint token_id; // 0x14
	[ProtoMember(3)]
	public uint stage_distance_add; // 0x18
	[ProtoMember(4)]
	public uint animation_type; // 0x1C
	[ProtoMember(5)]
	[DefaultValue("")]
	public string animation_id; // 0x20
	[ProtoMember(6)]
	public int bubble_posx; // 0x28
	[ProtoMember(7)]
	public int bubble_posy; // 0x2C
	[ProtoMember(8)]
	public int button_posx; // 0x30
	[ProtoMember(9)]
	public int button_posy; // 0x34

	// Methods

	// RVA: 0x3FB7C50 Offset: 0x3FB7C50 VA: 0x3FB7C50
	public void .ctor() { }
}
