// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopMapPoolCfgDesc // TypeDefIndex: 10716
{

	// Fields
	[ProtoMember(1)]
	public uint pool_id; // 0x10
	[ProtoMember(2)]
	public bool is_leaderboard; // 0x14
	[DefaultValue("")]
	[ProtoMember(4)]
	public string quality; // 0x18
	[ProtoMember(6)]
	public uint expire_time; // 0x20

	// Methods

	// RVA: 0x3FBE61C Offset: 0x3FBE61C VA: 0x3FBE61C
	public void .ctor() { }
}
