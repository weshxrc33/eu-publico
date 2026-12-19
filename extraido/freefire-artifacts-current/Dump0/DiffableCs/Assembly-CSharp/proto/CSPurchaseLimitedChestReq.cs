// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPurchaseLimitedChestReq // TypeDefIndex: 9009
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint chest_sub_id; // 0x14
	[ProtoMember(3)]
	public uint show_type; // 0x18
	[ProtoMember(4)]
	public bool is_lucky_spin; // 0x1C
	[ProtoMember(5)]
	public uint prime_gems; // 0x20

	// Methods

	// RVA: 0x3CA9454 Offset: 0x3CA9454 VA: 0x3CA9454
	public void .ctor() { }
}
