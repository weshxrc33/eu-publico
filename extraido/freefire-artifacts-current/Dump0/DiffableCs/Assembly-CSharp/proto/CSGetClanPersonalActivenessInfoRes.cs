// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetClanPersonalActivenessInfoRes // TypeDefIndex: 8019
{

	// Fields
	[ProtoMember(1)]
	public uint week; // 0x10
	[ProtoMember(2)]
	public uint personal_week_activeness; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_reward_levels; // 0x18
	[ProtoMember(4)]
	public uint activeness_from_gems_cost; // 0x20

	// Methods

	// RVA: 0x3BA3F08 Offset: 0x3BA3F08 VA: 0x3BA3F08
	public void .ctor() { }
}
