// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventMatchNPCProcessDesc // TypeDefIndex: 10510
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
	[ProtoMember(3)]
	public uint process_amount; // 0x18
	[ProtoMember(4)]
	public uint process_story_id; // 0x1C
	[ProtoMember(5)]
	public List<AwardDesc> awards; // 0x20
	[ProtoMember(6)]
	public uint normal_cdnid; // 0x28
	[ProtoMember(7)]
	public uint open_cdnid; // 0x2C
	[DefaultValue("")]
	[ProtoMember(8)]
	public string effect_fbx; // 0x30

	// Methods

	// RVA: 0x3FB7078 Offset: 0x3FB7078 VA: 0x3FB7078
	public void .ctor() { }
}
