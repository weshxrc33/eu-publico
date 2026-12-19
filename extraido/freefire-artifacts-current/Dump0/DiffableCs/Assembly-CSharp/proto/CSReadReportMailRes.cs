// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSReadReportMailRes // TypeDefIndex: 7938
{

	// Fields
	[ProtoMember(1)]
	public AwardData rewards; // 0x10
	[ProtoMember(2)]
	public List<ExchangedAward> exchangedAwards; // 0x18
	[ProtoMember(3)]
	public ExchangeChangeData change_data; // 0x20

	// Methods

	// RVA: 0x3BA1A34 Offset: 0x3BA1A34 VA: 0x3BA1A34
	public void .ctor() { }
}
