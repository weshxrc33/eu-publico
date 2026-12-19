// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMysteryPoolInfoRes // TypeDefIndex: 8387
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public List<MysteryPoolStoreItem> normal_reward_list; // 0x18
	[ProtoMember(3)]
	public MysteryPoolStoreItem super_reward; // 0x20
	[ProtoMember(4)]
	public List<ClientMysteryShopSwitchDesc> pool_desc_list; // 0x28

	// Methods

	// RVA: 0x3C977C4 Offset: 0x3C977C4 VA: 0x3C977C4
	public void .ctor() { }
}
