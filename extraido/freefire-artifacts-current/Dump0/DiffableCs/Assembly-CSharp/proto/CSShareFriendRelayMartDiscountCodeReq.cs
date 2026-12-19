// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSShareFriendRelayMartDiscountCodeReq // TypeDefIndex: 9867
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string discount_code; // 0x18
	[ProtoMember(3)]
	public uint relay_mart_id; // 0x20

	// Methods

	// RVA: 0x3DB4DD8 Offset: 0x3DB4DD8 VA: 0x3DB4DD8
	public void .ctor() { }
}
