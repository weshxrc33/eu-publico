// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSConsumeEighthBTokenRes // TypeDefIndex: 9657
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2)]
	public ExchangeChangeData rewards; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] decorations; // 0x20

	// Methods

	// RVA: 0x3DB071C Offset: 0x3DB071C VA: 0x3DB071C
	public void .ctor() { }
}
