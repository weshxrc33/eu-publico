// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUploadWorkshopReq // TypeDefIndex: 8838
{

	// Fields
	[ProtoMember(2)]
	[DefaultValue("")]
	public string workshop_name; // 0x10
	[ProtoMember(3)]
	public ulong performance_cost; // 0x18
	[ProtoMember(4)]
	public byte[] workshop_settings; // 0x20
	[ProtoMember(5)]
	public uint slot_id; // 0x28
	[ProtoMember(6)]
	public ulong resource_statistics; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string workshop_desc; // 0x38
	[ProtoMember(8)]
	public uint game_mode; // 0x40
	[ProtoMember(9)]
	public byte[] mode_settings; // 0x48
	[ProtoMember(10)]
	public uint group_mode; // 0x50
	[ProtoMember(11, IsPacked = true)]
	public uint[] tags; // 0x58
	[ProtoMember(12)]
	public byte[] object_attribute_settings; // 0x60
	[ProtoMember(13)]
	public uint team_count; // 0x68
	[ProtoMember(14)]
	public byte[] mini_map_settings; // 0x70
	[ProtoMember(15)]
	public byte[] mini_map_object_settings; // 0x78

	// Methods

	// RVA: 0x3CA2844 Offset: 0x3CA2844 VA: 0x3CA2844
	public void .ctor() { }
}
