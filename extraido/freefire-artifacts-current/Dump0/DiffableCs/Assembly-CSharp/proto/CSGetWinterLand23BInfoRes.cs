// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterLand23BInfoRes // TypeDefIndex: 9368
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public bool is_used_free; // 0x20
	[ProtoMember(4)]
	public uint left_must_drop_num; // 0x24

	// Methods

	// RVA: 0x3CB3510 Offset: 0x3CB3510 VA: 0x3CB3510
	public void .ctor() { }
}
