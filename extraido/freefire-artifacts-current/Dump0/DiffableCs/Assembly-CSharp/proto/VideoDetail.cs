// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VideoDetail // TypeDefIndex: 8420
{

	// Fields
	[ProtoMember(1)]
	public uint video_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string video_url; // 0x18
	[ProtoMember(3)]
	public uint video_type; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string video_name; // 0x28
	[ProtoMember(5)]
	public uint video_sort_id; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string thumbnail_url; // 0x38
	[ProtoMember(7)]
	public uint create_at; // 0x40
	[ProtoMember(8)]
	public ulong hit_count; // 0x48
	[ProtoMember(9)]
	public ulong streamer_account_id; // 0x50
	[DefaultValue("")]
	[ProtoMember(10)]
	public string streamer_nickname; // 0x58
	[ProtoMember(11)]
	public EInventory.GenderType streamer_sex; // 0x60
	[DefaultValue("")]
	[ProtoMember(12)]
	public string create_date; // 0x68

	// Methods

	// RVA: 0x3C982FC Offset: 0x3C982FC VA: 0x3C982FC
	public void .ctor() { }
}
