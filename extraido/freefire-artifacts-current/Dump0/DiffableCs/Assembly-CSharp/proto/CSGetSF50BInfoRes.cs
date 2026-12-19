// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSF50BInfoRes // TypeDefIndex: 9708
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public SF50BAccountInfo info; // 0x20
	[ProtoMember(4)]
	public SF50BFixedCareerDesc fixed_career_desc; // 0x28

	// Methods

	// RVA: 0x3DB1E0C Offset: 0x3DB1E0C VA: 0x3DB1E0C
	public void .ctor() { }
}
