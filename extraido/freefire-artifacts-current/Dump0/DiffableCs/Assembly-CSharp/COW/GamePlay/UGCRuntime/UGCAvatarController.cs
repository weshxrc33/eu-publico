// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCAvatarController // TypeDefIndex: 38249
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private NDMHIHLBPPG loadedAvatarData; // 0x18
	private bool isPlayer; // 0x20
	private List<UGCAvatarPartInfo> partList; // 0x28
	private UGCLogicEntity ControllerEntity; // 0x30
	private UGCEntityDataStore entityModule; // 0x38
	private List<int> tempDisableGroupList; // 0x40
	private string ControllerEntityName; // 0x48
	private bool isDestroyed; // 0x50
	private UGCSkeletonAvatarSystem m_linkedAvatarSystem; // 0x58
	private Action<string, string, Renderer> m_onPartCreatedHandler; // 0x60
	private EntityIndex m_avatarAbleID; // 0x68
	private UGCAvatarMaterialOverride m_materialOverride; // 0x78

	// Properties
	private NDMHIHLBPPG resController { get; set; }

	// Methods

	// RVA: 0x6EF284C Offset: 0x6EF284C VA: 0x6EF284C
	private NDMHIHLBPPG get_resController() { }

	// RVA: 0x6EF2944 Offset: 0x6EF2944 VA: 0x6EF2944
	private void set_resController(NDMHIHLBPPG value) { }

	// RVA: 0x6EF0A60 Offset: 0x6EF0A60 VA: 0x6EF0A60
	internal UGCSkeletonAvatarSystem GetLinkedAvatarSystem() { }

	// RVA: 0x6EF0024 Offset: 0x6EF0024 VA: 0x6EF0024
	internal void LinkAvatarSystem(UGCSkeletonAvatarSystem avatarSystem, EntityIndex avatarAbleID, UGCAvatarMaterialOverride materialOverride) { }

	// RVA: 0x6EF29BC Offset: 0x6EF29BC VA: 0x6EF29BC
	internal void UnlinkAvatarSystem() { }

	// RVA: 0x6EF0794 Offset: 0x6EF0794 VA: 0x6EF0794
	public bool HasGroup(string group) { }

	// RVA: 0x6EF08E0 Offset: 0x6EF08E0 VA: 0x6EF08E0
	public bool HasPart(string group, string part) { }

	// RVA: 0x6EEE934 Offset: 0x6EEE934 VA: 0x6EEE934
	public void Create(UGCLogicEntity controllerEntity, UGCEntityDataStore entityModule, UGCRuntime ugcRuntime) { }

	// RVA: 0x6EEFB64 Offset: 0x6EEFB64 VA: 0x6EEFB64
	public void LoadControllerByResUUID(string resUUID, UGCRuntime ugcRuntime) { }

	// RVA: 0x6EEF03C Offset: 0x6EEF03C VA: 0x6EEF03C
	internal void Destroy() { }

	// RVA: 0x6EF2EC0 Offset: 0x6EF2EC0 VA: 0x6EF2EC0
	public void LoadUGCResAvatarController(NDMHIHLBPPG controller) { }

	// RVA: 0x6EEFCA0 Offset: 0x6EEFCA0 VA: 0x6EEFCA0
	public void LoadDefaultPart() { }

	// RVA: 0x6EF2F7C Offset: 0x6EF2F7C VA: 0x6EF2F7C
	public bool IsAllResLoaded() { }

	// RVA: 0x6EF2FE8 Offset: 0x6EF2FE8 VA: 0x6EF2FE8
	private bool IsInTempDisableList(int groupID) { }

	// RVA: 0x6EF1E0C Offset: 0x6EF1E0C VA: 0x6EF1E0C
	public void ChangeAvatarPart(string partName) { }

	// RVA: 0x6EF2314 Offset: 0x6EF2314 VA: 0x6EF2314
	public void DisableAvatarPart(string partName) { }

	// RVA: 0x6EF2628 Offset: 0x6EF2628 VA: 0x6EF2628
	public void EnableAvatarPart(string partName) { }

	// RVA: 0x6EF31E0 Offset: 0x6EF31E0 VA: 0x6EF31E0
	private void DisableAvatarPartByBitIndex(int partBitIndex) { }

	// RVA: 0x6EF30D0 Offset: 0x6EF30D0 VA: 0x6EF30D0
	private void EnableAvatarPartByBitIndex(int partBitIndex) { }

	// RVA: 0x6EF32F0 Offset: 0x6EF32F0 VA: 0x6EF32F0
	private void SetAvatarPartByBitIndex(long propID, int partBitIndex, int baseIndex, bool enable) { }

	// RVA: 0x6EEE92C Offset: 0x6EEE92C VA: 0x6EEE92C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6EF344C Offset: 0x6EF344C VA: 0x6EF344C
	private void <LoadControllerByResUUID>b__22_0(bool succ, UGCResOneAvatar resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 38248
{

	// Fields
	public UGCAvatarMaterialOverride materialOverride; // 0x10
	public UGCAvatarController <>4__this; // 0x18
	public UGCSkeletonAvatarSystem capturedSysForPart; // 0x20
	public UGCAvatarMaterialOverride capturedOverride; // 0x28
	public EntityIndex capturedEid; // 0x30
	public UGCSkeletonAvatarSystem capturedSys; // 0x40

	// Methods

	// RVA: 0x6EF29B4 Offset: 0x6EF29B4 VA: 0x6EF29B4
	public void .ctor() { }

	// RVA: 0x6EF3504 Offset: 0x6EF3504 VA: 0x6EF3504
	internal void <LinkAvatarSystem>b__0(string group, string part, Renderer rd) { }

	// RVA: 0x6EF3738 Offset: 0x6EF3738 VA: 0x6EF3738
	internal Material <LinkAvatarSystem>b__1(SkinnedMeshRenderer renderer, int subMeshIndex) { }
}
