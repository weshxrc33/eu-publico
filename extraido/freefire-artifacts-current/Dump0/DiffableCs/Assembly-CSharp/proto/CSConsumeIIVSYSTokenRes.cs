// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSConsumeIIVSYSTokenRes // TypeDefIndex: 9755
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2)]
	public ExchangeChangeData rewards; // 0x18
	[ProtoMember(3)]
	public List<IIVRateControlDesc> rate_results; // 0x20

	// Methods

	// RVA: 0x3DB2840 Offset: 0x3DB2840 VA: 0x3DB2840
	public void .ctor() { }
}
