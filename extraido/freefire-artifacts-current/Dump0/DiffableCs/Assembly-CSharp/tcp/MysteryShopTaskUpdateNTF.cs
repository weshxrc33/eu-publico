// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MysteryShopTaskUpdateNTF // TypeDefIndex: 2239
{

	// Fields
	[ProtoMember(1)]
	public uint shop_id; // 0x10
	[ProtoMember(2)]
	public uint extra_draw_chance; // 0x14
	[ProtoMember(3)]
	public uint task_complete_count; // 0x18
	[ProtoMember(4)]
	public List<MysteryShopTask> tasks; // 0x20

	// Methods

	// RVA: 0x220E580 Offset: 0x220E580 VA: 0x220E580
	public void .ctor() { }
}
