// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditPunishDesc : IMessage // TypeDefIndex: 10761
{

	// Fields
	[ProtoMember(1)]
	public uint credit_score; // 0x10
	[ProtoMember(2)]
	public ECreditScore.CreditCdtType credit_cdt_type; // 0x14
	[ProtoMember(3)]
	public uint credit_cdt_value1; // 0x18
	[ProtoMember(4)]
	public uint credit_cdt_value2; // 0x1C
	[ProtoMember(5)]
	public uint credit_cdt_value3; // 0x20

	// Methods

	// RVA: 0x3FC10CC Offset: 0x3FC10CC VA: 0x3FC10CC
	public void .ctor() { }

	// RVA: 0x3FC10D4 Offset: 0x3FC10D4 VA: 0x3FC10D4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
