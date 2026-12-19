// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SocialHallSelectProfileReq // TypeDefIndex: 2010
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2)]
	public uint skin_color; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] clothes; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] skills; // 0x20
	[ProtoMember(5)]
	public bool is_trial_avatar; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] clothes_tailor_effects; // 0x30
	[ProtoMember(7)]
	public List<AccountCollectionCustomItemInfo> collection_custom_list; // 0x38

	// Methods

	// RVA: 0x220B428 Offset: 0x220B428 VA: 0x220B428
	public void .ctor() { }
}
