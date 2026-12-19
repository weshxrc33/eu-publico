// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountDrawShopInfoRes // TypeDefIndex: 9983
{

	// Fields
	[ProtoMember(1)]
	public List<PBAccountDrawShopWheelInfo> wheel_infos; // 0x10
	[ProtoMember(2)]
	public List<PBAccountDrawShopTowerInfo> tower_infos; // 0x18
	[ProtoMember(3)]
	public List<LimitedPoolInfo> limited_pool_infos; // 0x20

	// Methods

	// RVA: 0x3DB82F4 Offset: 0x3DB82F4 VA: 0x3DB82F4
	public void .ctor() { }
}
