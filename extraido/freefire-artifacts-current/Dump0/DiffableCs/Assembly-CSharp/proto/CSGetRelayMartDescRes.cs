// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRelayMartDescRes : IMessage // TypeDefIndex: 9853
{

	// Fields
	[ProtoMember(1)]
	public RelayMartSettingDesc setting_desc; // 0x10
	[ProtoMember(2)]
	public List<RelayMartShopDesc> shop_descs; // 0x18

	// Methods

	// RVA: 0x3DB44FC Offset: 0x3DB44FC VA: 0x3DB44FC
	public void .ctor() { }

	// RVA: 0x3DB4588 Offset: 0x3DB4588 VA: 0x3DB4588 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
