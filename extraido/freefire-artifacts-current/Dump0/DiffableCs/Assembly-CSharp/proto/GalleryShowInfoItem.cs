// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GalleryShowInfoItem // TypeDefIndex: 7326
{

	// Fields
	[ProtoMember(1)]
	public uint type; // 0x10
	[ProtoMember(2)]
	public uint sub_type; // 0x14
	[ProtoMember(3)]
	public bool is_extra; // 0x18
	[ProtoMember(4)]
	public uint position_x; // 0x1C
	[ProtoMember(5)]
	public uint position_y; // 0x20
	[ProtoMember(6)]
	public GalleryShowExtraInfo extra_info; // 0x28

	// Methods

	// RVA: 0x3A90760 Offset: 0x3A90760 VA: 0x3A90760
	public void .ctor() { }
}
