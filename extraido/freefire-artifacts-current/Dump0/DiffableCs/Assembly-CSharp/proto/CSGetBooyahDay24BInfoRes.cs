// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBooyahDay24BInfoRes // TypeDefIndex: 9489
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public BooyahDay24BAccountInfo info; // 0x20

	// Methods

	// RVA: 0x3DACE24 Offset: 0x3DACE24 VA: 0x3DACE24
	public void .ctor() { }
}
