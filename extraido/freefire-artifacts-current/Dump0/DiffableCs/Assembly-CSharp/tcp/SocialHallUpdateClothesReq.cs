// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SocialHallUpdateClothesReq // TypeDefIndex: 2009
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] clothes; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] clothes_tailor_effects; // 0x18
	[ProtoMember(3)]
	public List<AccountCollectionCustomItemInfo> collection_custom_list; // 0x20

	// Methods

	// RVA: 0x220B39C Offset: 0x220B39C VA: 0x220B39C
	public void .ctor() { }
}
