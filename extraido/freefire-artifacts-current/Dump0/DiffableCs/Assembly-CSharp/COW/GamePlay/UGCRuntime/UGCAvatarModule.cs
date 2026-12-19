// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCAvatarModule : IUGCModuleAvatar, IUGCModule // TypeDefIndex: 38246
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private UGCEntityDataStore dataStore; // 0x18
	private Dictionary<uint, UGCAvatarController> avatarMap; // 0x20
	private UGCAvatarMaterialOverride m_materialOverride; // 0x28

	// Methods

	// RVA: 0x6EEE010 Offset: 0x6EEE010 VA: 0x6EEE010
	public IUGCModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6EEE354 Offset: 0x6EEE354 VA: 0x6EEE354 Slot: 13
	public void Init(object[] args) { }

	// RVA: 0x6EEE70C Offset: 0x6EEE70C VA: 0x6EEE70C
	private void OnAddPlayer(string entityID) { }

	// RVA: 0x6EEEC24 Offset: 0x6EEEC24 VA: 0x6EEEC24
	private void OnAddCustomLevelObject(string entityID) { }

	// RVA: 0x6EEEEE8 Offset: 0x6EEEEE8 VA: 0x6EEEEE8
	private void OnRemoveCustomLevelObject(string entityID) { }

	// RVA: 0x6EEF538 Offset: 0x6EEF538 VA: 0x6EEF538 Slot: 14
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6EEF59C Offset: 0x6EEF59C VA: 0x6EEF59C Slot: 15
	public void Destroy() { }

	// RVA: 0x6EEED70 Offset: 0x6EEED70 VA: 0x6EEED70 Slot: 4
	public void CreateAvatarController(EntityIndex avatarAbleID, string avatarResUUID) { }

	// RVA: 0x6EEFE8C Offset: 0x6EEFE8C VA: 0x6EEFE8C Slot: 8
	public bool IsAvatarableEntity(EntityIndex avatarAbleID) { }

	// RVA: 0x6EEFF28 Offset: 0x6EEFF28 VA: 0x6EEFF28
	private bool TryGetAvatarController(EntityIndex avatarAbleID, out UGCAvatarController controller) { }

	// RVA: 0x6EEEB18 Offset: 0x6EEEB18 VA: 0x6EEEB18
	internal void LinkAvatarSystem(EntityIndex avatarAbleID, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x6EF030C Offset: 0x6EF030C VA: 0x6EF030C Slot: 9
	public bool SetAppearanceMaterial(EntityIndex avatarAbleID, string group, string part, int slotOneBase, string materialResUUID) { }

	// RVA: 0x6EF0F18 Offset: 0x6EF0F18 VA: 0x6EF0F18 Slot: 10
	public bool ResetAppearanceMaterial(EntityIndex avatarAbleID, string group, string part, int slotOneBase) { }

	// RVA: 0x6EF144C Offset: 0x6EF144C VA: 0x6EF144C Slot: 11
	public bool ResetAppearanceMaterialGroup(EntityIndex avatarAbleID, string group) { }

	// RVA: 0x6EF19E4 Offset: 0x6EF19E4 VA: 0x6EF19E4 Slot: 12
	public bool TryGetAppearanceMaterial(EntityIndex avatarAbleID, string group, string part, int slotOneBase, out string materialResUUID) { }

	// RVA: 0x6EF0508 Offset: 0x6EF0508 VA: 0x6EF0508
	private static void LogError(EntityIndex eid, string group, string part, int slotOneBase, string code) { }

	// RVA: 0x6EF1D08 Offset: 0x6EF1D08 VA: 0x6EF1D08 Slot: 5
	public void ChangeAvatarPart(EntityIndex avatarAbleID, string partName) { }

	// RVA: 0x6EF2210 Offset: 0x6EF2210 VA: 0x6EF2210 Slot: 6
	public void DisableAvatarPart(EntityIndex avatarAbleID, string partName) { }

	// RVA: 0x6EF2524 Offset: 0x6EF2524 VA: 0x6EF2524 Slot: 7
	public void EnableAvatarPart(EntityIndex avatarAbleID, string partName) { }

	// RVA: 0x6EF283C Offset: 0x6EF283C VA: 0x6EF283C
	public void .ctor() { }
}
