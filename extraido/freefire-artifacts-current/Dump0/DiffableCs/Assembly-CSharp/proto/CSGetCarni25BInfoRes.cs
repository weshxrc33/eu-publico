// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCarni25BInfoRes // TypeDefIndex: 9891
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public Carni25BAccountInfo info; // 0x20
	[ProtoMember(4)]
	public Carni25BActiveList active_list; // 0x28

	// Methods

	// RVA: 0x3DB5650 Offset: 0x3DB5650 VA: 0x3DB5650
	public void .ctor() { }
}
