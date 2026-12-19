// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GroupPhotoTemplateData // TypeDefIndex: 27289
{

	// Fields
	public uint template_id; // 0x10
	public uint sort_id; // 0x14
	public string name; // 0x18
	public string desc; // 0x20
	public uint member_count; // 0x28
	public ResourceID camera_prefab; // 0x2C
	public List<GroupPhotoTemplatePoseData> pose_datas; // 0x30
	public string preview_icon_cdn; // 0x38
	public bool is_vertical; // 0x40
	public bool is_no_show; // 0x41
	public uint gopos; // 0x44
	public string subgopos; // 0x48
	public GroupPhotoTemplateChannel channel; // 0x50
	public ulong expireTime; // 0x58
	public bool isOwned; // 0x60
	public string GrandPrizePreviewCDN; // 0x68
	public string exclusive_background; // 0x70
	public bool isNew; // 0x78
	public List<uint> same_avatar_ids; // 0x80

	// Methods

	// RVA: 0x4D658F8 Offset: 0x4D658F8 VA: 0x4D658F8
	public GroupPhotoTemplatePoseData GetPoseDataByPosId(uint pos_id) { }

	// RVA: 0x4D659CC Offset: 0x4D659CC VA: 0x4D659CC
	public ResourceID GetResIdByPosId(uint pos_id, bool isFemale) { }

	// RVA: 0x4D65B14 Offset: 0x4D65B14 VA: 0x4D65B14
	public Vector3 GetNamePosByPosId(uint pos_id, bool isRankPhoto = false) { }

	// RVA: 0x4D65C58 Offset: 0x4D65C58 VA: 0x4D65C58
	public bool NeedDownLoadResId(ref List<ResourceID> resourceIDs) { }

	// RVA: 0x4D66658 Offset: 0x4D66658 VA: 0x4D66658
	public bool IsPhotoTemplateGot() { }

	// RVA: 0x4D66768 Offset: 0x4D66768 VA: 0x4D66768
	public bool HaveGopos() { }

	// RVA: 0x4D667D0 Offset: 0x4D667D0 VA: 0x4D667D0
	public void .ctor() { }
}
