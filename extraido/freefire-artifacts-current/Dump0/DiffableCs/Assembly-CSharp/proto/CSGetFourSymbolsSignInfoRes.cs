// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFourSymbolsSignInfoRes // TypeDefIndex: 8806
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public bool signed; // 0x14
	[ProtoMember(3)]
	public ELimitedEvent.FourSymbolsID symbol; // 0x18
	[ProtoMember(4)]
	public uint accumulated_days; // 0x1C
	[ProtoMember(5)]
	public bool accumulated_award_rewarded; // 0x20

	// Methods

	// RVA: 0x3CA204C Offset: 0x3CA204C VA: 0x3CA204C
	public void .ctor() { }
}
