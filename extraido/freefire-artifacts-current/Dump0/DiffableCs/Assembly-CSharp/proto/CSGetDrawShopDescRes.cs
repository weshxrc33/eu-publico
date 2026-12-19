// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetDrawShopDescRes : IMessage // TypeDefIndex: 9980
{

	// Fields
	[ProtoMember(1)]
	public List<DrawShopCommonDesc> common_descs; // 0x10
	[ProtoMember(2)]
	public LimitedPoolDrawShopDesc limited_pool_desc; // 0x18
	[ProtoMember(3)]
	public List<UnlimitedWheelDrawShopDesc> unlimited_wheel_desc; // 0x20
	[ProtoMember(4)]
	public List<UnlimitedDrowShopTowerDesc> unlimited_tower_descs; // 0x28

	// Methods

	// RVA: 0x3DB6E44 Offset: 0x3DB6E44 VA: 0x3DB6E44
	public void .ctor() { }

	// RVA: 0x3DB6F78 Offset: 0x3DB6F78 VA: 0x3DB6F78 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
