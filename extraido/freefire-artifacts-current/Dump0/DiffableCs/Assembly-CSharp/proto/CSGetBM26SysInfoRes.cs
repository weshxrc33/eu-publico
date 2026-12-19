// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBM26SysInfoRes // TypeDefIndex: 10080
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DBA478 Offset: 0x3DBA478 VA: 0x3DBA478
	public void .ctor() { }
}
