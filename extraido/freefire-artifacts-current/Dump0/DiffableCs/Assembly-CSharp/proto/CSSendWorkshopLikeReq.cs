// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSendWorkshopLikeReq // TypeDefIndex: 8867
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public ulong match_id; // 0x18
	[ProtoMember(3)]
	public EWorkshop.LikeType like_type; // 0x20
	[ProtoMember(4)]
	public uint match_mode; // 0x24
	[ProtoMember(5)]
	public uint game_mode; // 0x28
	[ProtoMember(6)]
	public uint workshop_map_scene; // 0x2C

	// Methods

	// RVA: 0x3CA319C Offset: 0x3CA319C VA: 0x3CA319C
	public void .ctor() { }
}
