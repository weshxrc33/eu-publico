// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCheckOwnedBeforeSendGiftReq // TypeDefIndex: 8318
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] receiver_account_ids; // 0x10
	[ProtoMember(3)]
	public uint commodity_id; // 0x18
	[ProtoMember(4)]
	public uint send_gift_type; // 0x1C

	// Methods

	// RVA: 0x3C944C8 Offset: 0x3C944C8 VA: 0x3C944C8
	public void .ctor() { }
}
