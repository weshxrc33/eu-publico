// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopBasicInfoRes // TypeDefIndex: 8849
{

	// Fields
	[ProtoMember(3)]
	public List<WorkshopSubscribeSlotInfo> subscribe_slots_info; // 0x10
	[ProtoMember(5)]
	public bool workshop_banned; // 0x18
	[ProtoMember(6)]
	public bool is_manager; // 0x19
	[ProtoMember(7)]
	public List<WorkshopAuthorSlotInfo> author_slots_info; // 0x20
	[ProtoMember(9)]
	public WorkshopAdvancedEditorAccountDesc workshop_advanced_editor_account_desc; // 0x28
	[ProtoMember(10)]
	public uint author_tag; // 0x30
	[ProtoMember(11)]
	public uint max_author_slot_id; // 0x34
	[ProtoMember(12, IsPacked = true)]
	public uint[] unlock_author_slot_ids; // 0x38
	[ProtoMember(13)]
	public ulong editor_max_cost; // 0x40
	[ProtoMember(14)]
	public ResourceStoreLimit resource_store_limit; // 0x48
	[ProtoMember(15)]
	public bool enable_publish_monetization_map; // 0x50
	[ProtoMember(16)]
	public WorkshopCreatorStats creator_stats; // 0x58
	[ProtoMember(17)]
	public uint creator_add_slots; // 0x60
	[ProtoMember(18)]
	public CreatorPrivilegeSwitches privilege_switches; // 0x68
	[ProtoMember(19)]
	public uint creator_slots_id_from; // 0x70
	[ProtoMember(20)]
	public GalleryShow.SocialMediaType show_media; // 0x74
	[ProtoMember(21)]
	public GallerySocialMediaInfo media_info; // 0x78
	[ProtoMember(22)]
	public List<WorkshopAuthorSlotInfo> pre_release_slots_info; // 0x80

	// Methods

	// RVA: 0x3CA2B60 Offset: 0x3CA2B60 VA: 0x3CA2B60
	public void .ctor() { }
}
