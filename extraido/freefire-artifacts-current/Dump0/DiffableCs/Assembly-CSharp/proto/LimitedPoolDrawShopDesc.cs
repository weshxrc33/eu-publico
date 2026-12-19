// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LimitedPoolDrawShopDesc : IMessage // TypeDefIndex: 9981
{

	// Fields
	[ProtoMember(1)]
	public List<DrawShopLimitedPoolSettingDesc> setting_descs; // 0x10
	[ProtoMember(2)]
	public List<ClientDrawShopLimitedPoolGoodsDesc> goods_descs; // 0x18
	[ProtoMember(3)]
	public List<DrawShopLimitedPoolChangeSkinDesc> change_skin_descs; // 0x20

	// Methods

	// RVA: 0x3DB752C Offset: 0x3DB752C VA: 0x3DB752C
	public void .ctor() { }

	// RVA: 0x3DB7660 Offset: 0x3DB7660 VA: 0x3DB7660 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
