// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterFestStrategySettings // TypeDefIndex: 8691
{

	// Fields
	[ProtoMember(1)]
	public List<WinterFestStrategyMainBuildingDesc> main_buiding_setting; // 0x10
	[ProtoMember(2)]
	public List<WinterFestStrategyOrderDesc> order_setting; // 0x18
	[ProtoMember(3)]
	public List<WinterFestStrategyBuildingDesc> building_setting; // 0x20
	[ProtoMember(4)]
	public List<WinterFestStrategyResourceDesc> resource_setting; // 0x28
	[ProtoMember(5)]
	public WinterFestStrategySettingDesc other_setting; // 0x30
	[ProtoMember(6)]
	public List<WinterFestStrategyItemDesc> item_setting; // 0x38

	// Methods

	// RVA: 0x3C9FEB0 Offset: 0x3C9FEB0 VA: 0x3C9FEB0
	public void .ctor() { }
}
