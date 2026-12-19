// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityInteractionDesc : IMessage // TypeDefIndex: 10272
{

	// Fields
	[ProtoMember(1)]
	public uint activity_id; // 0x10
	[ProtoMember(2)]
	public ulong interaction_id; // 0x18
	[ProtoMember(3)]
	public uint component_type; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string component_param1; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string component_param2; // 0x30
	[ProtoMember(6)]
	public uint component_posx; // 0x38
	[ProtoMember(7)]
	public uint component_posy; // 0x3C
	[ProtoMember(8)]
	public uint height_size; // 0x40
	[ProtoMember(9)]
	public uint width_size; // 0x44
	[ProtoMember(10)]
	public uint interaction_type; // 0x48
	[ProtoMember(11)]
	[DefaultValue("")]
	public string interaction_param1; // 0x50
	[ProtoMember(12)]
	[DefaultValue("")]
	public string interaction_param2; // 0x58
	[DefaultValue("")]
	[ProtoMember(13)]
	public string language; // 0x60

	// Methods

	// RVA: 0x3DBFB04 Offset: 0x3DBFB04 VA: 0x3DBFB04
	public void .ctor() { }

	// RVA: 0x3DBFBA8 Offset: 0x3DBFBA8 VA: 0x3DBFBA8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
