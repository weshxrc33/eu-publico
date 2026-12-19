// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
internal class UGCAvatarMaterialOverride // TypeDefIndex: 38256
{

	// Fields
	public const int MAX_OVERRIDE_PER_ENTITY = 64;
	private readonly Dictionary<UGCAvatarMaterialOverride.OverrideKey, string> m_overrideMap; // 0x10
	private readonly Dictionary<uint, List<UGCAvatarMaterialOverride.OverrideKey>> m_partIndex; // 0x18
	private readonly Dictionary<uint, int> m_entityOverrideCount; // 0x20
	private readonly Dictionary<string, UGCAvatarMaterialOverride.MaterialCacheEntry> m_loadedMatCache; // 0x28
	private readonly Dictionary<UGCAvatarMaterialOverride.OverrideKey, UGCAvatarMaterialOverride.DefaultMaterialSnapshot> m_defaultMaterialSnapshot; // 0x30
	private readonly Dictionary<uint, UGCSkeletonAvatarSystem> m_avatarSystems; // 0x38
	private bool m_destroyed; // 0x40

	// Methods

	// RVA: 0x6EF2B40 Offset: 0x6EF2B40 VA: 0x6EF2B40
	public void BindAvatarSystem(EntityIndex entityIdx, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x6EF2D70 Offset: 0x6EF2D70 VA: 0x6EF2D70
	public void UnbindAvatarSystem(EntityIndex entityIdx, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x6EF398C Offset: 0x6EF398C VA: 0x6EF398C
	private void ClearDefaultSnapshots(uint entityIdx) { }

	// RVA: 0x6EF3D60 Offset: 0x6EF3D60 VA: 0x6EF3D60
	private bool IsCurrentRenderer(UGCAvatarMaterialOverride.OverrideKey key, Renderer renderer, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x6EF0AC0 Offset: 0x6EF0AC0 VA: 0x6EF0AC0
	public bool Set(EntityIndex entityIdx, string group, string part, int slotZeroBase, string materialResUUID, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x6EF111C Offset: 0x6EF111C VA: 0x6EF111C
	public bool Reset(EntityIndex entityIdx, string group, string part, int slotZeroBase, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x6EF1610 Offset: 0x6EF1610 VA: 0x6EF1610
	public bool ResetGroup(EntityIndex entityIdx, string group, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x6EF1BB8 Offset: 0x6EF1BB8 VA: 0x6EF1BB8
	public bool TryGet(EntityIndex entityIdx, string group, string part, int slotZeroBase, out string materialResUUID) { }

	// RVA: 0x6EF3540 Offset: 0x6EF3540 VA: 0x6EF3540
	public void ApplyToPart(EntityIndex entityIdx, string group, string part, Renderer renderer, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x6EF3AD8 Offset: 0x6EF3AD8 VA: 0x6EF3AD8
	private void ApplyOverride(UGCAvatarMaterialOverride.OverrideKey key, Renderer renderer, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x6EF3764 Offset: 0x6EF3764 VA: 0x6EF3764
	internal Material LookupForCombine(EntityIndex entityIdx, UGCSkeletonAvatarSystem avatarSystem, SkinnedMeshRenderer renderer, int subMeshIndex) { }

	// RVA: 0x6EEF0FC Offset: 0x6EEF0FC VA: 0x6EEF0FC
	public void ClearByEntity(EntityIndex entityIdx) { }

	// RVA: 0x6EEF8E8 Offset: 0x6EEF8E8 VA: 0x6EEF8E8
	public void Destroy() { }

	// RVA: 0x6EF3FDC Offset: 0x6EF3FDC VA: 0x6EF3FDC
	private void AddToPartIndex(UGCAvatarMaterialOverride.OverrideKey key) { }

	// RVA: 0x6EF441C Offset: 0x6EF441C VA: 0x6EF441C
	private void RemoveFromPartIndex(UGCAvatarMaterialOverride.OverrideKey key) { }

	// RVA: 0x6EF41AC Offset: 0x6EF41AC VA: 0x6EF41AC
	private void LoadMaterialAsync(string materialResUUID, Action<UGCMaterial> onLoaded) { }

	// RVA: 0x6EF4B84 Offset: 0x6EF4B84 VA: 0x6EF4B84
	private int CountMaterialReferences(string materialResUUID) { }

	// RVA: 0x6EF3EA0 Offset: 0x6EF3EA0 VA: 0x6EF3EA0
	private void DecRefMaterial(string materialResUUID) { }

	// RVA: 0x6EF47F8 Offset: 0x6EF47F8 VA: 0x6EF47F8
	private void ApplySlot(UGCAvatarMaterialOverride.OverrideKey key, Renderer renderer, int slotZeroBase, UGCMaterial mat) { }

	// RVA: 0x6EF4564 Offset: 0x6EF4564 VA: 0x6EF4564
	private void RestoreDefaultSlot(UGCAvatarMaterialOverride.OverrideKey key, Renderer renderer, int slotZeroBase) { }

	// RVA: 0x6EEE134 Offset: 0x6EEE134 VA: 0x6EEE134
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OverrideKey : IEquatable<UGCAvatarMaterialOverride.OverrideKey> // TypeDefIndex: 38250
{

	// Fields
	public uint entityIdx; // 0x10
	public string group; // 0x18
	public string part; // 0x20
	public int slotZeroBase; // 0x28

	// Methods

	[IDTag(0)]
	// RVA: 0x6EF4D28 Offset: 0x6EF4D28 VA: 0x6EF4D28 Slot: 4
	public bool Equals(UGCAvatarMaterialOverride.OverrideKey other) { }

	[IDTag(1)]
	// RVA: 0x6EF4DE0 Offset: 0x6EF4DE0 VA: 0x6EF4DE0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x6EF4EC4 Offset: 0x6EF4EC4 VA: 0x6EF4EC4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x6EF3E98 Offset: 0x6EF3E98 VA: 0x6EF3E98
	public void .ctor() { }

	// RVA: 0x6EF4FA8 Offset: 0x6EF4FA8 VA: 0x6EF4FA8
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x6EF4FB0 Offset: 0x6EF4FB0 VA: 0x6EF4FB0
	public int <>iFixBaseProxy_GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MaterialCacheEntry // TypeDefIndex: 38251
{

	// Fields
	public UGCMaterial material; // 0x10
	public int refCount; // 0x18

	// Methods

	// RVA: 0x6EF4FB8 Offset: 0x6EF4FB8 VA: 0x6EF4FB8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct DefaultMaterialSnapshot // TypeDefIndex: 38252
{

	// Fields
	public Renderer renderer; // 0x0
	public Material material; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 38253
{

	// Fields
	public UGCAvatarMaterialOverride <>4__this; // 0x10
	public UGCAvatarMaterialOverride.OverrideKey key; // 0x18
	public string capturedMatID; // 0x20
	public string capturedEntityID; // 0x28
	public string capturedGroup; // 0x30
	public string capturedPart; // 0x38
	public int capturedSlot; // 0x40
	public uint eid; // 0x44
	public UGCSkeletonAvatarSystem avatarSystem; // 0x48

	// Methods

	// RVA: 0x6EF3E90 Offset: 0x6EF3E90 VA: 0x6EF3E90
	public void .ctor() { }

	// RVA: 0x6EF4FFC Offset: 0x6EF4FFC VA: 0x6EF4FFC
	internal void <Set>b__0(UGCMaterial mat) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 38254
{

	// Fields
	public Renderer renderer; // 0x10
	public UGCAvatarMaterialOverride <>4__this; // 0x18
	public UGCAvatarMaterialOverride.OverrideKey key; // 0x20
	public UGCSkeletonAvatarSystem avatarSystem; // 0x28
	public string matID; // 0x30

	// Methods

	// RVA: 0x6EF47F0 Offset: 0x6EF47F0 VA: 0x6EF47F0
	public void .ctor() { }

	// RVA: 0x6EF5344 Offset: 0x6EF5344 VA: 0x6EF5344
	internal void <ApplyOverride>b__0(UGCMaterial mat) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 38255
{

	// Fields
	public UGCAvatarMaterialOverride <>4__this; // 0x10
	public string materialResUUID; // 0x18
	public Action<UGCMaterial> onLoaded; // 0x20

	// Methods

	// RVA: 0x6EF4B7C Offset: 0x6EF4B7C VA: 0x6EF4B7C
	public void .ctor() { }

	// RVA: 0x6EF54E0 Offset: 0x6EF54E0 VA: 0x6EF54E0
	internal void <LoadMaterialAsync>b__0(bool succ, UGCMaterial resObj) { }
}
