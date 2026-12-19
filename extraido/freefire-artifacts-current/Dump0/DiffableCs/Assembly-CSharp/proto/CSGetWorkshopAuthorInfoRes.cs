// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopAuthorInfoRes // TypeDefIndex: 8925
{

	// Fields
	[ProtoMember(1)]
	public List<WorkshopAuthorSlotInfo> author_slots_info; // 0x10
	[ProtoMember(3)]
	public WorkshopAccountInfo account_info; // 0x18
	[ProtoMember(4)]
	public ulong author_id; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] label_ids; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string workshop_kol_content; // 0x30
	[ProtoMember(7)]
	public WorkshopCreatorStats creator_stats; // 0x38
	[ProtoMember(8)]
	public GalleryShow.SocialMediaType show_media; // 0x40
	[ProtoMember(9)]
	public GallerySocialMediaInfo media_info; // 0x48

	// Methods

	// RVA: 0x3CA55F8 Offset: 0x3CA55F8 VA: 0x3CA55F8
	public void .ctor() { }
}
