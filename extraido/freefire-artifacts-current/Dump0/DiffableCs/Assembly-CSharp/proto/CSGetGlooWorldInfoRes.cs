// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGlooWorldInfoRes // TypeDefIndex: 9476
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public GlooWorldAccountInfo info; // 0x20

	// Methods

	// RVA: 0x3DACAD0 Offset: 0x3DACAD0 VA: 0x3DACAD0
	public void .ctor() { }
}
