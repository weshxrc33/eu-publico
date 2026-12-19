// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSASysInfoRes // TypeDefIndex: 10170
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public SASysAccountInfo self_info; // 0x20

	// Methods

	// RVA: 0x3DBB940 Offset: 0x3DBB940 VA: 0x3DBB940
	public void .ctor() { }
}
