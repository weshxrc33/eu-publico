// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCreate25BInfoRes // TypeDefIndex: 9595
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public Create25BAccountInfo info; // 0x20
	[ProtoMember(4)]
	public long time_now; // 0x28

	// Methods

	// RVA: 0x3DAF440 Offset: 0x3DAF440 VA: 0x3DAF440
	public void .ctor() { }
}
