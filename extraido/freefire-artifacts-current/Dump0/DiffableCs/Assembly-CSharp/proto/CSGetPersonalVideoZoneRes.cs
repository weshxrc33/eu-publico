// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPersonalVideoZoneRes // TypeDefIndex: 8413
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string nickname; // 0x10
	[ProtoMember(2)]
	public EInventory.GenderType sex; // 0x18
	[ProtoMember(3)]
	public uint fan_count; // 0x1C
	[ProtoMember(4)]
	public uint head_pic; // 0x20
	[ProtoMember(5)]
	public ELive.FollowerType follower_type; // 0x24
	[ProtoMember(6)]
	public List<VideoDetail> video_list; // 0x28

	// Methods

	// RVA: 0x3C9810C Offset: 0x3C9810C VA: 0x3C9810C
	public void .ctor() { }
}
