// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSReadMailRes // TypeDefIndex: 7937
{

	// Fields
	[ProtoMember(1)]
	public AwardData rewards; // 0x10
	[ProtoMember(2)]
	public List<ExchangedAward> exchangedAwards; // 0x18
	[ProtoMember(3)]
	public ExchangeChangeData change_data; // 0x20

	// Methods

	// RVA: 0x3BA19A8 Offset: 0x3BA19A8 VA: 0x3BA19A8
	public void .ctor() { }
}
