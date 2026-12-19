// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NinthSysAccountInfo // TypeDefIndex: 10071
{

	// Fields
	[ProtoMember(1)]
	public bool is_free; // 0x10
	[ProtoMember(2)]
	public long update_time; // 0x18
	[ProtoMember(3)]
	public uint guaranteed_draw_count; // 0x20
	[ProtoMember(4)]
	public bool is_in_cycle; // 0x24
	[ProtoMember(5)]
	public bool got_first_draw_award; // 0x25

	// Methods

	// RVA: 0x3DBA148 Offset: 0x3DBA148 VA: 0x3DBA148
	public void .ctor() { }
}
