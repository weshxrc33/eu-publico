// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetEclipse26BInfoRes // TypeDefIndex: 10040
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public long process_finish_time; // 0x20

	// Methods

	// RVA: 0x3DB9AA8 Offset: 0x3DB9AA8 VA: 0x3DB9AA8
	public void .ctor() { }
}
