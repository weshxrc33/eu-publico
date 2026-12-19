// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBlueTears26BInfoRes // TypeDefIndex: 10020
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public BlueTears26BAccountInfo info; // 0x20

	// Methods

	// RVA: 0x3DB9654 Offset: 0x3DB9654 VA: 0x3DB9654
	public void .ctor() { }
}
