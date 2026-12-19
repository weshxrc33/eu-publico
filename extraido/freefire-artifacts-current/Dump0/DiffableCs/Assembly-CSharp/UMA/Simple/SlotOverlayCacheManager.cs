// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class SlotOverlayCacheManager : TSingleton<SlotOverlayCacheManager> // TypeDefIndex: 1182
{

	// Fields
	private const ulong AnonymousUserID = 0;
	public const bool UnloadSlotOverlays = true;
	public static bool UnloadSlotMeshAssets; // 0x0
	public static bool UnloadOverlayTextures; // 0x1
	public static bool ClearSlotMeshAssets; // 0x2
	public const bool PreloadBotAssets = true;
	public static bool PreloadBotAssetsInRootCache; // 0x3
	public const bool UnloadBotAssets = true;
	public static bool FixSlotOverlayCacheBotId; // 0x4
	private bool m_IsWaitingCabin; // 0x10
	private bool m_ScenePreloading; // 0x11
	private bool m_PreloadingTeammateOnly; // 0x12
	private bool m_PreloadingClothes; // 0x13
	[CompilerGenerated]
	private bool <LoadNoCache>k__BackingField; // 0x14
	[CompilerGenerated]
	private bool <UnloadAssets>k__BackingField; // 0x15
	[CompilerGenerated]
	private bool <DisableRefs>k__BackingField; // 0x16
	private bool m_HasCaches; // 0x17
	private SlotOverlayAssetCacheWithRefsDic m_RootCache; // 0x18
	private SlotOverlayAssetCacheWithRefsDic m_WaitingCache; // 0x20
	private Dictionary<ulong, SlotOverlayAssetCacheWithRefsChild> m_PlayerCaches; // 0x28
	private Dictionary<uint, SlotOverlayAssetCacheWithRefsChild> m_BotCaches; // 0x30
	private HashSet<SlotOverlayAssetCache> m_AnonymousCaches; // 0x38
	private uint m_UnloadDelayCall; // 0x40
	protected List<SlotDataAsset> m_UnloadingSlots; // 0x48
	protected List<OverlayDataAsset> m_UnloadingOverlays; // 0x50
	private static List<int> s_SharedRecipeList; // 0x8

	// Properties
	public bool LoadNoCache { get; set; }
	public bool UnloadAssets { get; set; }
	public bool DisableRefs { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1BC9C68 Offset: 0x1BC9C68 VA: 0x1BC9C68
	public bool get_LoadNoCache() { }

	[CompilerGenerated]
	// RVA: 0x1BC9C70 Offset: 0x1BC9C70 VA: 0x1BC9C70
	private void set_LoadNoCache(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1BC9C78 Offset: 0x1BC9C78 VA: 0x1BC9C78
	public bool get_UnloadAssets() { }

	[CompilerGenerated]
	// RVA: 0x1BC9C80 Offset: 0x1BC9C80 VA: 0x1BC9C80
	private void set_UnloadAssets(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1BC9C88 Offset: 0x1BC9C88 VA: 0x1BC9C88
	public bool get_DisableRefs() { }

	[CompilerGenerated]
	// RVA: 0x1BC9C90 Offset: 0x1BC9C90 VA: 0x1BC9C90
	private void set_DisableRefs(bool value) { }

	// RVA: 0x1BC9C98 Offset: 0x1BC9C98 VA: 0x1BC9C98
	public void SetLobbyOptions() { }

	// RVA: 0x1BCA0FC Offset: 0x1BCA0FC VA: 0x1BCA0FC
	public void SetGameOptions(bool isWaitingCabin, bool needPreload3p, bool preloadTeammateOnly, bool needRelease) { }

	// RVA: 0x1BC9F38 Offset: 0x1BC9F38 VA: 0x1BC9F38
	private void SetUnloadAssetsOnCacheDestroy(bool unload) { }

	// RVA: 0x1BC9E3C Offset: 0x1BC9E3C VA: 0x1BC9E3C
	private void SetNeedPreloadAssets(bool preload3p, bool teammateOnly) { }

	// RVA: 0x1BC9D0C Offset: 0x1BC9D0C VA: 0x1BC9D0C
	private void SetLoadNoCache(bool noCache) { }

	// RVA: 0x1BCA164 Offset: 0x1BCA164 VA: 0x1BCA164
	private void UpdateDisableRefCount() { }

	// RVA: 0x1BCA6E8 Offset: 0x1BCA6E8 VA: 0x1BCA6E8
	private void SyncChildDisableRefCount(SlotOverlayAssetCacheWithRefsChild child) { }

	// RVA: 0x1BCA794 Offset: 0x1BCA794 VA: 0x1BCA794
	private void EnsureRootCache() { }

	// RVA: 0x1BCA858 Offset: 0x1BCA858 VA: 0x1BCA858
	private void EnsureWaitingCache() { }

	// RVA: 0x1BCA904 Offset: 0x1BCA904 VA: 0x1BCA904
	public SlotOverlayAssetCacheWithRefs GetRootCache() { }

	// RVA: 0x1BCA928 Offset: 0x1BCA928 VA: 0x1BCA928
	public SlotOverlayAssetCacheWithRefs GetPlayerCache(ulong uid, HMGPJFPFGNN pid, bool showClothesInBattle, bool isTeammate) { }

	// RVA: 0x1BCACFC Offset: 0x1BCACFC VA: 0x1BCACFC
	public SlotOverlayAssetCache CreateAnonymousCache(bool noCache = false) { }

	// RVA: 0x1BCADA8 Offset: 0x1BCADA8 VA: 0x1BCADA8
	public void PreloadClothes(ulong userID, HMGPJFPFGNN pid, bool useHighQualityAvatar, uint avatarId, List<uint> clothList, bool async) { }

	// RVA: 0x1BCB40C Offset: 0x1BCB40C VA: 0x1BCB40C
	public void PreloadBaseClothes() { }

	// RVA: 0x1BCB52C Offset: 0x1BCB52C VA: 0x1BCB52C
	public void PreloadBaseClothes(string raceName) { }

	// RVA: 0x1BCB7E8 Offset: 0x1BCB7E8 VA: 0x1BCB7E8
	public bool PreloadClothes(int hash) { }

	// RVA: 0x1BCB850 Offset: 0x1BCB850 VA: 0x1BCB850
	public void ClearCaches(bool removeChildren = true) { }

	// RVA: 0x1BCC094 Offset: 0x1BCC094 VA: 0x1BCC094
	public void ReleaseCache(SlotOverlayAssetCache cache) { }

	// RVA: 0x1BCC370 Offset: 0x1BCC370 VA: 0x1BCC370
	private bool RemoveCache(SlotOverlayAssetCacheWithRefsChild cache) { }

	// RVA: 0x1BCC414 Offset: 0x1BCC414 VA: 0x1BCC414
	private void UpdateHasCaches() { }

	// RVA: 0x1BCC4EC Offset: 0x1BCC4EC VA: 0x1BCC4EC
	private void UnloadCache(SlotOverlayAssetCacheWithRefsChild cache) { }

	// RVA: 0x1BCBFE8 Offset: 0x1BCBFE8 VA: 0x1BCBFE8
	private void ClearUnloadingLists() { }

	// RVA: 0x1BCC660 Offset: 0x1BCC660 VA: 0x1BCC660
	private bool HasUnloadingAssets() { }

	// RVA: 0x1BCA5A0 Offset: 0x1BCA5A0 VA: 0x1BCA5A0
	private void StartOrStopUnloading() { }

	// RVA: 0x1BCC220 Offset: 0x1BCC220 VA: 0x1BCC220
	private void StartOrStopUnloading(bool start, bool clearOnStop = true) { }

	// RVA: 0x1BCC6E4 Offset: 0x1BCC6E4 VA: 0x1BCC6E4
	private void TryUpdateUnloading() { }

	// RVA: 0x1BCC8B0 Offset: 0x1BCC8B0 VA: 0x1BCC8B0
	private bool DoUpdateUnloading() { }

	// RVA: -1 Offset: -1
	private bool CheckAndUnload<T>(bool isSlot, List<T> list, Action<T> unloadFunc) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AC508 Offset: 0x79AC508 VA: 0x79AC508
	|-SlotOverlayCacheManager.CheckAndUnload<object>
	*/

	// RVA: 0x1BCCA90 Offset: 0x1BCCA90 VA: 0x1BCCA90
	private void UnloadSlot(SlotDataAsset slot) { }

	// RVA: 0x1BCCD08 Offset: 0x1BCCD08 VA: 0x1BCCD08
	private void UnloadOverlay(OverlayDataAsset overlay) { }

	// RVA: 0x1BCCCFC Offset: 0x1BCCCFC VA: 0x1BCCCFC
	private void UnloadAsset(Object asset) { }

	// RVA: 0x1BCD06C Offset: 0x1BCD06C VA: 0x1BCD06C
	public void .ctor() { }

	// RVA: 0x1BCD254 Offset: 0x1BCD254 VA: 0x1BCD254
	private static void .cctor() { }
}
