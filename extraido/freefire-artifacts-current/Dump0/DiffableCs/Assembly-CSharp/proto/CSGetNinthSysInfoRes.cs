// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNinthSysInfoRes // TypeDefIndex: 10073
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public bool is_free; // 0x20
	[ProtoMember(4)]
	public uint guaranteed_draw_count; // 0x24

	// Methods

	// RVA: 0x3DBA3BC Offset: 0x3DBA3BC VA: 0x3DBA3BC
	public void .ctor() { }
}
