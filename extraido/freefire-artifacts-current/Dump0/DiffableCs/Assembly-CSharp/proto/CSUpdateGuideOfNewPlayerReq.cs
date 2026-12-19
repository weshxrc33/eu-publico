// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUpdateGuideOfNewPlayerReq // TypeDefIndex: 8512
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] update_guides; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] update_ingame_guides; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] update_red_points; // 0x20

	// Methods

	// RVA: 0x3C9A478 Offset: 0x3C9A478 VA: 0x3C9A478
	public void .ctor() { }
}
