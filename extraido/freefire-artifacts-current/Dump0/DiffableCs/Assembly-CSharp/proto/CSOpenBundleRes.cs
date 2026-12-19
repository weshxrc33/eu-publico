// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSOpenBundleRes // TypeDefIndex: 7793
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData data; // 0x10
	[ProtoMember(3, IsPacked = true)]
	public uint[] extra_legend_clothes_id; // 0x18
	[ProtoMember(4)]
	public List<ItemTagInfo> new_tag_items; // 0x20

	// Methods

	// RVA: 0x3A9BA14 Offset: 0x3A9BA14 VA: 0x3A9BA14
	public void .ctor() { }
}
