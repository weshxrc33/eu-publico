// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountOutfitRes // TypeDefIndex: 9399
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] show_selected_items; // 0x10
	[ProtoMember(2)]
	public AvatarProfile profile; // 0x18
	[ProtoMember(3)]
	public List<AccountCollectionCustomItemInfo> collection_custom_list; // 0x20

	// Methods

	// RVA: 0x3CB4160 Offset: 0x3CB4160 VA: 0x3CB4160
	public void .ctor() { }
}
