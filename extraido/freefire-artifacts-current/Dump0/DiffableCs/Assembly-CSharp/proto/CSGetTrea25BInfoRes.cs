// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetTrea25BInfoRes // TypeDefIndex: 9912
{

	// Fields
	[ProtoMember(1)]
	public uint goldenshovel_count; // 0x10
	[ProtoMember(2)]
	public uint daily_be_helped_count; // 0x14
	[ProtoMember(3)]
	public List<Trea25BMapInfo> maps; // 0x18
	[ProtoMember(4)]
	public long help_send_time; // 0x20
	[ProtoMember(5)]
	public uint cur_progress; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] claimed_progress; // 0x30

	// Methods

	// RVA: 0x3DB5BD0 Offset: 0x3DB5BD0 VA: 0x3DB5BD0
	public void .ctor() { }
}
