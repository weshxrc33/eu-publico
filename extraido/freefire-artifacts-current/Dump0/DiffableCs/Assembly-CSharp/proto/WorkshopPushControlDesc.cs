// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopPushControlDesc // TypeDefIndex: 10723
{

	// Fields
	[ProtoMember(1)]
	public uint push_id; // 0x10
	[ProtoMember(2)]
	public uint push_type; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string map_code; // 0x18
	[ProtoMember(4)]
	public uint time_delta; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string region; // 0x28
	[ProtoMember(6)]
	public long push_time; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string desc; // 0x38

	// Methods

	// RVA: 0x3FBE7A8 Offset: 0x3FBE7A8 VA: 0x3FBE7A8
	public void .ctor() { }
}
