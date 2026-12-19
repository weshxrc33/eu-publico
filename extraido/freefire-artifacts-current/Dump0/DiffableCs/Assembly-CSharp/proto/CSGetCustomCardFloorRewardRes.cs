// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCustomCardFloorRewardRes // TypeDefIndex: 9294
{

	// Fields
	[ProtoMember(1)]
	public uint floor; // 0x10
	[ProtoMember(2)]
	public List<CustomCardInfo> cards; // 0x18
	[ProtoMember(3)]
	public ExchangeChangeData exchange_awards; // 0x20

	// Methods

	// RVA: 0x3CB11F8 Offset: 0x3CB11F8 VA: 0x3CB11F8
	public void .ctor() { }
}
