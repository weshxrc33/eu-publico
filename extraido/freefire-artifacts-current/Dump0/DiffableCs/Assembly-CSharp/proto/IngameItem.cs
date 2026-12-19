// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class IngameItem // TypeDefIndex: 7616
{

	// Fields
	[ProtoMember(1)]
	public uint itemtable_id; // 0x10
	[ProtoMember(2)]
	public Item item; // 0x18
	[ProtoMember(3)]
	public bool reach_daily_limit; // 0x20
	[ProtoMember(4)]
	public uint daily_limit_cnt; // 0x24
	[ProtoMember(5)]
	public uint daily_ingame_drop; // 0x28
	[ProtoMember(6)]
	public long real_cnt; // 0x30

	// Methods

	// RVA: 0x3A95D00 Offset: 0x3A95D00 VA: 0x3A95D00
	public void .ctor() { }
}
