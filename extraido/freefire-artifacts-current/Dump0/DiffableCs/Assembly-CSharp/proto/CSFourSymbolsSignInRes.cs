// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFourSymbolsSignInRes // TypeDefIndex: 8808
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

	// Methods

	// RVA: 0x3CA205C Offset: 0x3CA205C VA: 0x3CA205C
	public void .ctor() { }
}
