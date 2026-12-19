// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGBSysInfoRes // TypeDefIndex: 10030
{

	// Fields
	[ProtoMember(1)]
	public GBSysAccountInfo account_info; // 0x10
	[ProtoMember(2)]
	public uint cur_progress; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_progress; // 0x20

	// Methods

	// RVA: 0x3DB98D8 Offset: 0x3DB98D8 VA: 0x3DB98D8
	public void .ctor() { }
}
