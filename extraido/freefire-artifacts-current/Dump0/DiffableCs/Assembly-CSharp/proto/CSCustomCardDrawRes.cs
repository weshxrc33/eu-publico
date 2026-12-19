// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCustomCardDrawRes // TypeDefIndex: 9292
{

	// Fields
	[ProtoMember(1)]
	public List<AwardDesc> award; // 0x10
	[ProtoMember(2)]
	public uint free_num; // 0x18
	[ProtoMember(3)]
	public List<CustomCardInfo> cards; // 0x20
	[ProtoMember(4)]
	public ExchangeChangeData exchange_awards; // 0x28

	// Methods

	// RVA: 0x3CB1110 Offset: 0x3CB1110 VA: 0x3CB1110
	public void .ctor() { }
}
