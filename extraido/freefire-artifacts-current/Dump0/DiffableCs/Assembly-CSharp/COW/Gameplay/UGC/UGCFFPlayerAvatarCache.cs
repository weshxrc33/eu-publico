// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCFFPlayerAvatarCache : MonoBehaviour // TypeDefIndex: 32956
{

	// Fields
	private Dictionary<int, List<UGCFFPlayerAvatarCache.UGCFFPlayerAvatarCacheItem>> m_cache; // 0x20

	// Methods

	// RVA: 0x57B5030 Offset: 0x57B5030 VA: 0x57B5030
	public static UGCFFPlayerAvatarCache Instance() { }

	// RVA: 0x57B5188 Offset: 0x57B5188 VA: 0x57B5188
	public bool IsHavePlayerAvatarPushed(int playerID) { }

	// RVA: 0x57B5248 Offset: 0x57B5248 VA: 0x57B5248
	public void PopFFPlayerAvatar(int playerID, Transform parent) { }

	// RVA: 0x57B552C Offset: 0x57B552C VA: 0x57B552C
	public void PushFFPlayerAvatar(int playerID, GameObject go) { }

	// RVA: 0x57B5370 Offset: 0x57B5370 VA: 0x57B5370
	private UGCFFPlayerAvatarCache.UGCFFPlayerAvatarCacheItem RestoreBoneTree(List<UGCFFPlayerAvatarCache.UGCFFPlayerAvatarCacheItem> items, Transform parent) { }

	// RVA: 0x57B5A00 Offset: 0x57B5A00 VA: 0x57B5A00
	private void BackupBoneTree(List<UGCFFPlayerAvatarCache.UGCFFPlayerAvatarCacheItem> items, UGCFFPlayerAvatarCache.UGCFFPlayerAvatarCacheItem parentItem) { }

	// RVA: 0x57B5CEC Offset: 0x57B5CEC VA: 0x57B5CEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UGCFFPlayerAvatarCacheItem // TypeDefIndex: 32955
{

	// Fields
	public int instanceID; // 0x10
	public Transform self; // 0x18
	public Transform parent; // 0x20
	public Vector3 localPosition; // 0x28
	public Vector3 localScale; // 0x34
	public Quaternion localRotation; // 0x40

	// Methods

	// RVA: 0x57B595C Offset: 0x57B595C VA: 0x57B595C
	public void BackupTransform() { }

	// RVA: 0x57B5C4C Offset: 0x57B5C4C VA: 0x57B5C4C
	public void RestoreTransform() { }

	// RVA: 0x57B5954 Offset: 0x57B5954 VA: 0x57B5954
	public void .ctor() { }
}
