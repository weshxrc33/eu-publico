// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountFreshInfoRes // TypeDefIndex: 8497
{

	// Fields
	[ProtoMember(1)]
	public uint day; // 0x10
	[ProtoMember(2)]
	public ulong expire_time; // 0x18
	[ProtoMember(3)]
	public List<FreshRewardItem> reward_items; // 0x20
	[ProtoMember(4)]
	public List<ActivityInfo> activitys; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public bool[] guide_reward_claimed; // 0x30

	// Methods

	// RVA: 0x3C99FC4 Offset: 0x3C99FC4 VA: 0x3C99FC4
	public void .ctor() { }

	// RVA: 0x3C9A0A4 Offset: 0x3C9A0A4 VA: 0x3C9A0A4
	public bool IsDefault() { }
}
