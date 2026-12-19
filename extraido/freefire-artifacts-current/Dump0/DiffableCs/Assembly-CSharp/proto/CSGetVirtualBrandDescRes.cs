// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetVirtualBrandDescRes : IMessage // TypeDefIndex: 9160
{

	// Fields
	[ProtoMember(1)]
	public List<VirtualBrandLogoDesc> virtual_brand_logo_list; // 0x10
	[ProtoMember(2)]
	public List<VirtualBrandCollectionReward> virtual_brand_rewards; // 0x18
	[ProtoMember(3)]
	public List<VirtualBrandClothes> virtual_brand_clothes; // 0x20
	[ProtoMember(4)]
	public List<VirtualBrandCollectionValueDesc> virtual_brand_collection_values; // 0x28
	[ProtoMember(5)]
	public List<VirtualBrandStoryDesc> virtual_brand_story_list; // 0x30
	[ProtoMember(6)]
	public List<VirtualBrandTagDesc> virtual_brand_tag_list; // 0x38

	// Methods

	// RVA: 0x3CAD12C Offset: 0x3CAD12C VA: 0x3CAD12C
	public void .ctor() { }

	// RVA: 0x3CAD34C Offset: 0x3CAD34C VA: 0x3CAD34C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
