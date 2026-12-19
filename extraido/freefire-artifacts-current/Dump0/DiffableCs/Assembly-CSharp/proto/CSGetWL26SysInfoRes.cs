// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWL26SysInfoRes // TypeDefIndex: 10206
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public WL26SysAccountInfo info; // 0x20

	// Methods

	// RVA: 0x3DBC030 Offset: 0x3DBC030 VA: 0x3DBC030
	public void .ctor() { }
}
