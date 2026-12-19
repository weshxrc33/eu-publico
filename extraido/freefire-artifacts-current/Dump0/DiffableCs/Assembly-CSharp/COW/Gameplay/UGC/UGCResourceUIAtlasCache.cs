// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceUIAtlasCache // TypeDefIndex: 33386
{

	// Fields
	private static UGCResourceUIAtlasCache _instance; // 0x0
	private Dictionary<string, UGCResourceUIAtlasCache.CacheData> m_cache; // 0x10
	private Dictionary<UISprite, UGCResourceUIAtlasCache.SpriteRefData> m_spriteToKey; // 0x18
	private Action<UIAtlas, string, string> m_asyncCallback; // 0x20
	private const int INACTIVE_ATLAS_CACHE_LIMIT_LOW = 0;
	private const int INACTIVE_ATLAS_CACHE_LIMIT_MEDIUM = 2;
	private const int INACTIVE_ATLAS_CACHE_LIMIT_HIGH = 4;

	// Properties
	public static UGCResourceUIAtlasCache instance { get; }

	// Methods

	// RVA: 0x5922C2C Offset: 0x5922C2C VA: 0x5922C2C
	public static UGCResourceUIAtlasCache get_instance() { }

	// RVA: 0x5922CF0 Offset: 0x5922CF0 VA: 0x5922CF0
	private void .ctor() { }

	// RVA: 0x5922E2C Offset: 0x5922E2C VA: 0x5922E2C
	private int GetInactiveAtlasCacheLimit() { }

	// RVA: 0x5922ED8 Offset: 0x5922ED8 VA: 0x5922ED8
	private bool IsInactiveCustomAtlasCache(UGCResourceUIAtlasCache.CacheData cache) { }

	// RVA: 0x5922F78 Offset: 0x5922F78 VA: 0x5922F78
	private void ReleaseCustomAtlasCache(string atlasKey, UGCResourceUIAtlasCache.CacheData cache) { }

	// RVA: 0x5923034 Offset: 0x5923034 VA: 0x5923034
	private void TrimInactiveAtlasCache() { }

	// RVA: 0x592376C Offset: 0x592376C VA: 0x592376C
	private void ReleaseSpriteRef(UISprite sp, UGCResourceUIAtlasCache.SpriteRefData spriteRef, bool trimInactive) { }

	// RVA: 0x5923384 Offset: 0x5923384 VA: 0x5923384
	private void CleanupDestroyedSpriteRefs() { }

	// RVA: 0x5923940 Offset: 0x5923940 VA: 0x5923940
	public void Clear() { }

	// RVA: 0x5923B70 Offset: 0x5923B70 VA: 0x5923B70
	private void onAsyncCallback(UIAtlas atlas, string spriteName, string atlasAndSpriteStr) { }

	// RVA: 0x5923DB4 Offset: 0x5923DB4 VA: 0x5923DB4
	private bool TryParseCustomAtlas(string atlasAndSpriteStr, out string atlasKey, out string spriteName) { }

	// RVA: 0x5923F74 Offset: 0x5923F74 VA: 0x5923F74
	private void AddDelaySprite(UGCResourceUIAtlasCache.CacheData cache, UISprite sp, string spriteName) { }

	// RVA: 0x592408C Offset: 0x592408C VA: 0x592408C
	private void EnsureSpriteReleaseTracker(UISprite sp) { }

	// RVA: 0x5924290 Offset: 0x5924290 VA: 0x5924290
	private void RemoveSpriteRefsForCache(string atlasKey, UGCResourceUIAtlasCache.CacheData cache) { }

	// RVA: 0x59245A4 Offset: 0x59245A4 VA: 0x59245A4
	private void OnCustomAtlasLoaded(string atlasKey, UGCResourceUIAtlas atlasRes) { }

	// RVA: 0x5924A54 Offset: 0x5924A54 VA: 0x5924A54
	public void ReleaseSprite(UISprite sp) { }

	// RVA: 0x5924B84 Offset: 0x5924B84 VA: 0x5924B84
	public void AsyncSetSprite(UISprite sp, string atlasAndSpriteStr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CacheData // TypeDefIndex: 33383
{

	// Fields
	public bool isLoaded; // 0x10
	public UIAtlas atlas; // 0x18
	public UGCResourceUIAtlas atlasRes; // 0x20
	public string spriteName; // 0x28
	public List<UISprite> delaySetSpriteList; // 0x30
	public Dictionary<UISprite, string> delaySetSpriteMap; // 0x38
	public int refCount; // 0x40
	public bool isCustomAtlas; // 0x44
	public int lastUsedFrame; // 0x48

	// Methods

	// RVA: 0x5925458 Offset: 0x5925458 VA: 0x5925458
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SpriteRefData // TypeDefIndex: 33384
{

	// Fields
	public string atlasKey; // 0x10
	public string spriteName; // 0x18
	public string fullKey; // 0x20

	// Methods

	// RVA: 0x5925460 Offset: 0x5925460 VA: 0x5925460
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 33385
{

	// Fields
	public UGCResourceUIAtlasCache <>4__this; // 0x10
	public string atlasKey; // 0x18

	// Methods

	// RVA: 0x5925450 Offset: 0x5925450 VA: 0x5925450
	public void .ctor() { }

	// RVA: 0x5925468 Offset: 0x5925468 VA: 0x5925468
	internal void <AsyncSetSprite>b__0(bool succ, UGCResourceUIAtlas atlasRes) { }
}
