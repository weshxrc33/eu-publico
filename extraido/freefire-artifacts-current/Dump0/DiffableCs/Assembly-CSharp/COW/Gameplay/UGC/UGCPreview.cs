// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCPreview // TypeDefIndex: 33264
{

	// Fields
	public UGCAssetRef Asset; // 0x10
	public UGCAssetPreviewKind Kind; // 0x18
	public Texture2D Texture; // 0x20
	public string IconResName; // 0x28
	public ResourceID ResourceId; // 0x30
	public GameObject PreviewGameObject; // 0x38
	public DateTime CachedAtUtc; // 0x40
	public string ResolvedDisplayName; // 0x48
	public long MemoryUsageBytes; // 0x50
	public DateTime LastAccessTime; // 0x58
	public int AccessCount; // 0x60

	// Methods

	// RVA: 0x58EE5BC Offset: 0x58EE5BC VA: 0x58EE5BC
	public void NotifyChanged() { }

	// RVA: 0x58EE618 Offset: 0x58EE618 VA: 0x58EE618
	public void .ctor() { }
}
