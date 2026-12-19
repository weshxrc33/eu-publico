// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GroupPhotoAvatar // TypeDefIndex: 23536
{

	// Fields
	public ulong account_id; // 0x10
	public string nick_name; // 0x18
	public UIMaleAvatar avatar; // 0x20
	public uint avatar_id; // 0x28
	public uint[] cloths; // 0x30
	public string alias; // 0x38
	public List<AccountCollectionCustomItemInfo> customData; // 0x40
	public bool is_shadow_clone; // 0x48
	public uint shadow_clone_source_pos_id; // 0x4C

	// Methods

	// RVA: 0x4019624 Offset: 0x4019624 VA: 0x4019624
	public List<ResourceID> GetNeedDownLoadList() { }

	// RVA: 0x40111C0 Offset: 0x40111C0 VA: 0x40111C0
	public void .ctor() { }
}
