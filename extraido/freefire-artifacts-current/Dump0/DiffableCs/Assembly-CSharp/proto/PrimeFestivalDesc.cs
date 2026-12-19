// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimeFestivalDesc : IMessage // TypeDefIndex: 10737
{

	// Fields
	[ProtoMember(1)]
	public uint festival_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string festival_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string festival_icon; // 0x20
	[ProtoMember(4)]
	public long start_time; // 0x28
	[ProtoMember(5)]
	public long end_time; // 0x30
	[ProtoMember(6)]
	public uint festival_type; // 0x38
	[ProtoMember(7)]
	public List<string> festival_regions; // 0x40
	[ProtoMember(8)]
	public uint birthday_range; // 0x48
	[ProtoMember(9)]
	public uint start_year; // 0x4C
	[ProtoMember(10)]
	public uint end_year; // 0x50
	[ProtoMember(11)]
	public bool coming_soon; // 0x54

	// Methods

	// RVA: 0x3FBF9F0 Offset: 0x3FBF9F0 VA: 0x3FBF9F0
	public void .ctor() { }

	// RVA: 0x3FBFAB8 Offset: 0x3FBFAB8 VA: 0x3FBFAB8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
