// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopUGCOpeningInfoDesc // TypeDefIndex: 10834
{

	// Fields
	[ProtoMember(1)]
	public uint difficulty; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string mode_name_key; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string map_name_key; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] map_ids; // 0x28
	[ProtoMember(5)]
	public List<string> map_codes; // 0x30
	[ProtoMember(6)]
	public uint map_type; // 0x38
	[ProtoMember(7)]
	public bool available_map_choose; // 0x3C
	[ProtoMember(8)]
	[DefaultValue("")]
	public string guide_tutorial; // 0x40
	[ProtoMember(9)]
	public long shelf_time; // 0x48
	[ProtoMember(10)]
	public long under_time; // 0x50

	// Methods

	// RVA: 0x40A6BBC Offset: 0x40A6BBC VA: 0x40A6BBC
	public void .ctor() { }
}
