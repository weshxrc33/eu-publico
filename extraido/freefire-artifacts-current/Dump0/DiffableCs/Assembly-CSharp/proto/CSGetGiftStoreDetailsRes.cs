// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGiftStoreDetailsRes : IMessage // TypeDefIndex: 8317
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public List<GiftItem> items; // 0x18
	[ProtoMember(3)]
	public uint send_gift_times_today; // 0x20
	[ProtoMember(4)]
	public uint prime_send_gift_times_today; // 0x24

	// Methods

	// RVA: 0x3C941F4 Offset: 0x3C941F4 VA: 0x3C941F4
	public void .ctor() { }

	// RVA: 0x3C94280 Offset: 0x3C94280 VA: 0x3C94280 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
