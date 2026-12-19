// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSixthBCorePlayInfoRes // TypeDefIndex: 8667
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_box_progress; // 0x18
	[ProtoMember(3)]
	public List<StickerInfo> sticker_list; // 0x20
	[ProtoMember(4)]
	public uint cs_vrp_remaining_times; // 0x28
	[ProtoMember(5)]
	public uint br_vrp_remaining_times; // 0x2C

	// Methods

	// RVA: 0x3C9F664 Offset: 0x3C9F664 VA: 0x3C9F664
	public void .ctor() { }
}
