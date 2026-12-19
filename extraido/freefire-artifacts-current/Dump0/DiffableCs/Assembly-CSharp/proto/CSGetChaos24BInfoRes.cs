// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetChaos24BInfoRes // TypeDefIndex: 9386
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public Chaos24BInfo info; // 0x20
	[ProtoMember(4)]
	public uint token_num; // 0x28
	[ProtoMember(5)]
	public long time_now; // 0x30

	// Methods

	// RVA: 0x3CB3F08 Offset: 0x3CB3F08 VA: 0x3CB3F08
	public void .ctor() { }
}
