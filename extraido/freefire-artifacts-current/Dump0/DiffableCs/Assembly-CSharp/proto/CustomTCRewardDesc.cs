// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomTCRewardDesc // TypeDefIndex: 10525
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint piece; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x18
	[ProtoMember(4)]
	public uint normal_cdnid; // 0x20
	[ProtoMember(5)]
	public uint open_cdnid; // 0x24
	[ProtoMember(6)]
	[DefaultValue("")]
	public string effect_fbx; // 0x28
	[ProtoMember(7)]
	public uint lock_cdnid; // 0x30

	// Methods

	// RVA: 0x3FB7AC8 Offset: 0x3FB7AC8 VA: 0x3FB7AC8
	public void .ctor() { }
}
