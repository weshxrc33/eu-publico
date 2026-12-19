// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetJSSysInfoRes // TypeDefIndex: 10148
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public JSSysAccountInfo info; // 0x20

	// Methods

	// RVA: 0x3DBB23C Offset: 0x3DBB23C VA: 0x3DBB23C
	public void .ctor() { }
}
