// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VirtualBrandInfo // TypeDefIndex: 9164
{

	// Fields
	[ProtoMember(1)]
	public uint brand_id; // 0x10
	[ProtoMember(2)]
	public uint collection_value; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_condition_ids; // 0x18
	[ProtoMember(4)]
	public bool is_like_reward_claimed; // 0x20

	// Methods

	// RVA: 0x3CAE1A0 Offset: 0x3CAE1A0 VA: 0x3CAE1A0
	public void .ctor() { }
}
