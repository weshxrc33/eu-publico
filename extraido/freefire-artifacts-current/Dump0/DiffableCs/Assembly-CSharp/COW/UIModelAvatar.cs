// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAvatar : UIModelAvatarBase // TypeDefIndex: 25355
{

	// Fields
	private static Dictionary<string, List<string>> m_TempDict; // 0x0
	public static Dictionary<int, bool> CachedRecipeReadyList; // 0x8
	private Dictionary<int, List<CSSharedAvatarData>> m_DictBackpackAvatar; // 0x20
	private Dictionary<int, List<InventoryClothInfo>> m_DictBackpackCloth; // 0x28
	private Dictionary<uint, UIModelAvatarBase.AvatarData> m_Avatars; // 0x30
	private UIModelAvatarBase.AvatarData m_CurrentAvatar; // 0x38
	private UIModelAvatarBase.AvatarData m_CachedAvatar; // 0x40
	private uint m_FemaleDefaultModifyId; // 0x48
	private uint m_MaleDefaultModifyId; // 0x4C
	private uint m_CacheAvatarId; // 0x50
	private float m_CacheAvatarColor; // 0x54
	private UIAvatarWindowController.AvatarSetting m_lobbyAvatarSetting; // 0x58
	private UIAvatarWindowController.AvatarPetSetting m_lobbyPetSetting; // 0x60

	// Properties
	public UIModelAvatarBase.AvatarData CurrentAvatarData { get; }

	// Methods

	// RVA: 0x4675B90 Offset: 0x4675B90 VA: 0x4675B90 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4675D54 Offset: 0x4675D54 VA: 0x4675D54
	public void RefreshDefaultModelId(GetOppositeSexModelRes res) { }

	// RVA: 0x4675E7C Offset: 0x4675E7C VA: 0x4675E7C
	public uint GetDefaultModelId(bool isfamale) { }

	// RVA: 0x4675EF0 Offset: 0x4675EF0 VA: 0x4675EF0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4675FFC Offset: 0x4675FFC VA: 0x4675FFC Slot: 12
	protected override void OnSceneChange(object[] data) { }

	// RVA: 0x46760BC Offset: 0x46760BC VA: 0x46760BC
	public static void ClearCachedRecipeReadyDict() { }

	// RVA: 0x4676194 Offset: 0x4676194 VA: 0x4676194
	public Dictionary<int, List<InventoryClothInfo>> GetBackpackClothDict() { }

	// RVA: 0x46761F4 Offset: 0x46761F4 VA: 0x46761F4
	public UIModelAvatarBase.AvatarData get_CurrentAvatarData() { }

	// RVA: 0x467624C Offset: 0x467624C VA: 0x467624C
	public uint GetAvatarID() { }

	// RVA: 0x46762BC Offset: 0x46762BC VA: 0x46762BC
	public bool IsSelfFemale() { }

	[IDTag(1)]
	// RVA: 0x4676320 Offset: 0x4676320 VA: 0x4676320
	public string GetBaseRaceName() { }

	[IDTag(0)]
	// RVA: 0x4676468 Offset: 0x4676468 VA: 0x4676468
	public static string GetBaseRaceName(UIModelAvatarBase.EGenderType t, bool useHigh = true) { }

	// RVA: 0x46765B0 Offset: 0x46765B0 VA: 0x46765B0
	public float GetSkinColorNormalized() { }

	// RVA: 0x4676638 Offset: 0x4676638 VA: 0x4676638
	public float GetSkinColorNormalizedByAvatarID(uint avatarID) { }

	// RVA: 0x4676724 Offset: 0x4676724 VA: 0x4676724
	public float GetDefaultSkinColor() { }

	[IDTag(0)]
	// RVA: 0x4676784 Offset: 0x4676784 VA: 0x4676784
	public Dictionary<int, uint> GetCurrentClothDict() { }

	// RVA: 0x46767E4 Offset: 0x46767E4 VA: 0x46767E4
	public Dictionary<int, uint> GetCachedClothDict() { }

	[IDTag(1)]
	// RVA: 0x4676854 Offset: 0x4676854 VA: 0x4676854
	public Dictionary<int, uint> GetCurrentClothDict(uint avatarId) { }

	// RVA: 0x4676930 Offset: 0x4676930 VA: 0x4676930
	public bool CheckHasClothesSetInCurrentAvatar() { }

	// RVA: 0x4676A4C Offset: 0x4676A4C VA: 0x4676A4C
	public UIAvatarWindowController.AvatarSetting GetLobbyAvatarSetting() { }

	// RVA: 0x4676AAC Offset: 0x4676AAC VA: 0x4676AAC
	public UIAvatarWindowController.AvatarPetSetting GetLobbyPetSetting() { }

	// RVA: 0x4676B0C Offset: 0x4676B0C VA: 0x4676B0C
	public void UpdateAvatarList(AvatarProfile[] avatarList) { }

	// RVA: 0x4676EB8 Offset: 0x4676EB8 VA: 0x4676EB8
	public void UpdateAvatar(AvatarProfile avatar) { }

	// RVA: 0x46771F0 Offset: 0x46771F0 VA: 0x46771F0
	public void AfterGetBackPack(Dictionary<int, List<CSSharedAvatarData>> dictAvatar, Dictionary<int, List<InventoryClothInfo>> dictWardrobe) { }

	// RVA: 0x46772D0 Offset: 0x46772D0 VA: 0x46772D0
	public void UpdateCurAvatarId(uint id) { }

	[IDTag(0)]
	// RVA: 0x4677428 Offset: 0x4677428 VA: 0x4677428
	public bool RemoveSetSlotInNeed(AvatarWardrobeData data) { }

	[IDTag(0)]
	// RVA: 0x467758C Offset: 0x467758C VA: 0x467758C
	public bool RemoveConflictSlotInNeed(AvatarWardrobeData data, bool removeSuppress = false) { }

	[IDTag(1)]
	// RVA: 0x46777FC Offset: 0x46777FC VA: 0x46777FC
	public bool RemoveSetSlotInNeed(List<uint> clothList, AvatarWardrobeData data) { }

	[IDTag(1)]
	// RVA: 0x4677998 Offset: 0x4677998 VA: 0x4677998
	public bool RemoveConflictSlotInNeed(List<uint> clothList, AvatarWardrobeData data, bool removeSuppress = false) { }

	// RVA: 0x4677BDC Offset: 0x4677BDC VA: 0x4677BDC
	public static bool CheckHelmetHide(uint dataId, FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x4677D34 Offset: 0x4677D34 VA: 0x4677D34
	public static bool CheckVestHide(uint dataId, FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x4677E8C Offset: 0x4677E8C VA: 0x4677E8C
	public static bool CheckHasFace(uint dataId, FrontEndPreviewComponent frontEndPreviewComponent) { }

	[IDTag(1)]
	// RVA: 0x4677FE4 Offset: 0x4677FE4 VA: 0x4677FE4
	public void LocalSaveClothData(AvatarWardrobeData data) { }

	[IDTag(0)]
	// RVA: 0x4678134 Offset: 0x4678134 VA: 0x4678134
	public void LocalSaveClothData(uint avatarID, AvatarWardrobeData data) { }

	// RVA: 0x4678294 Offset: 0x4678294 VA: 0x4678294
	public void LocalRemoveClothData(int wardrobeType) { }

	// RVA: 0x46783A0 Offset: 0x46783A0 VA: 0x46783A0
	public void RequestChooseAvatar() { }

	// RVA: 0x46783FC Offset: 0x46783FC VA: 0x46783FC
	public void RequestNewChooseCloth(uint avatarID = 0, bool cloneBeforeRequest = true, bool refreshState = false, Action callback) { }

	// RVA: 0x4678984 Offset: 0x4678984 VA: 0x4678984
	public void RequestChooseCloth(uint avatarID = 0, bool cloneBeforeRequest = true, bool refreshState = false) { }

	// RVA: 0x4678EF0 Offset: 0x4678EF0 VA: 0x4678EF0
	public void CacheAvatarSkinColor(uint avatarID, float color) { }

	// RVA: 0x4678F70 Offset: 0x4678F70 VA: 0x4678F70
	public void SendCacheAvatarSkinColor(bool refresh = false) { }

	// RVA: 0x4679030 Offset: 0x4679030 VA: 0x4679030
	private uint GetOrginSkinColor(uint avatarID) { }

	// RVA: 0x4679114 Offset: 0x4679114 VA: 0x4679114
	public void SetAvatarSkinColor(uint avatarID, float color) { }

	// RVA: 0x4679210 Offset: 0x4679210 VA: 0x4679210
	public Dictionary<uint, UIModelAvatarBase.AvatarData> GetAvatars() { }

	// RVA: 0x4679268 Offset: 0x4679268 VA: 0x4679268
	public void SetLobbyAvatarSetting(UIAvatarWindowController.AvatarSetting setting) { }

	// RVA: 0x46792D8 Offset: 0x46792D8 VA: 0x46792D8
	public void SetLobbyPetSetting(UIAvatarWindowController.AvatarPetSetting setting) { }

	// RVA: 0x4679348 Offset: 0x4679348 VA: 0x4679348
	public bool CheckIsInvisibleSkill(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x4679574 Offset: 0x4679574 VA: 0x4679574
	public bool CanEquipCloth(CSSharedItemData itemData, uint avatarid = 0) { }

	[IDTag(1)]
	// RVA: 0x4679788 Offset: 0x4679788 VA: 0x4679788
	public bool CanEquipCloth(uint itemId, uint avatarid = 0) { }

	[IDTag(0)]
	// RVA: 0x4679844 Offset: 0x4679844 VA: 0x4679844
	private static void LogRecipeAbReadyError(string s) { }

	[IDTag(1)]
	// RVA: 0x46798E0 Offset: 0x46798E0 VA: 0x46798E0
	private static void LogRecipeAbReadyError(string s, UMATextRecipe recipe) { }

	[IDTag(2)]
	// RVA: 0x4679A3C Offset: 0x4679A3C VA: 0x4679A3C
	public static void GetRecipeResID(int recipe, ref List<ResourceID> not_download_res_list, bool skipDownloadedCheck = false, bool needAll = false) { }

	[IDTag(0)]
	// RVA: 0x4679BB4 Offset: 0x4679BB4 VA: 0x4679BB4
	public static void GetRecipeResID(UMATextRecipe recipe, ref List<ResourceID> not_download_res_list, bool skipDownloadedCheck = false, bool needAll = false) { }

	[IDTag(1)]
	// RVA: 0x467A1BC Offset: 0x467A1BC VA: 0x467A1BC
	public static void GetRecipeResID(UmaRecipeSimple recipe, ref List<ResourceID> not_download_res_list, bool skipDownloadedCheck = false, bool needAll = false) { }

	[IDTag(1)]
	// RVA: 0x467A7B8 Offset: 0x467A7B8 VA: 0x467A7B8
	public static bool IsRecipeAbReady(uint itemID, AvatarWardrobeData wData, uint avatarId, bool isFemale, bool highquality, bool checkLoad, UMAContextSimple context) { }

	[IDTag(0)]
	// RVA: 0x467A994 Offset: 0x467A994 VA: 0x467A994
	public static bool IsRecipeAbReady(int recipe, bool checkLoad = false, bool forAsync = false, UMAContextSimple context) { }

	[IDTag(0)]
	// RVA: 0x467ACCC Offset: 0x467ACCC VA: 0x467ACCC
	private static bool CheckRecipeAbReady(UMAContextSimple context, UMATextRecipe recipe, bool checkLoad = false) { }

	// RVA: -1 Offset: -1
	private static UIModelAvatar.AbReadyState CheckSlotOrOverlayAbState<T>(UMAContextSimple context, string name, bool checkLoad) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DEF28 Offset: 0x79DEF28 VA: 0x79DEF28
	|-UIModelAvatar.CheckSlotOrOverlayAbState<object>
	*/

	[IDTag(1)]
	// RVA: 0x467B048 Offset: 0x467B048 VA: 0x467B048
	private static bool CheckRecipeAbReady(UMAContextSimple context, UmaRecipeSimple recipe, bool checkLoad = false, bool forAsync = false) { }

	// RVA: 0x467B71C Offset: 0x467B71C VA: 0x467B71C
	private static bool IsSlotOverlayInSameAb(int slotHash, int overlayHash) { }

	// RVA: 0x467B4DC Offset: 0x467B4DC VA: 0x467B4DC
	private static UIModelAvatar.AbReadyState CheckSlotOrOverlayAbState(UMAContextSimple context, int hash, bool isSlot, bool checkLoad) { }

	// RVA: 0x467B874 Offset: 0x467B874 VA: 0x467B874
	public bool WeaponResChange(LEIDHOPHNBO data1, LEIDHOPHNBO data2) { }

	[IDTag(1)]
	// RVA: 0x467B994 Offset: 0x467B994 VA: 0x467B994
	public void AvatarPlayEnterTeamAnim(bool playIdleAlternate = false, bool isCheckLowestDisplay = true) { }

	// RVA: 0x467C04C Offset: 0x467C04C VA: 0x467C04C
	public bool CanPlayGroupAnim(UIMaleAvatar avatar, bool isFemale, uint groupAnim, bool checkLowestDisplay, out GroupAnimData animData, out ResourceID resID) { }

	[IDTag(0)]
	// RVA: 0x467BC88 Offset: 0x467BC88 VA: 0x467BC88
	public void AvatarPlayEnterTeamAnim(UIMaleAvatar avatar, bool isFemale, uint groupAnim, bool playIdleAlternate = false, bool isCheckLowestDisplay = true, bool inGroupAnim = false, bool forceNotPlayIdleAlternate = false, bool showMvpAnim = false, int teamPos = 0) { }

	// RVA: 0x467C29C Offset: 0x467C29C VA: 0x467C29C
	public ResourceID GetEnterTeamAnimByGroupAnimRes(UIMaleAvatar avatar, uint groupAnim, bool isFemale) { }

	// RVA: 0x467C4E0 Offset: 0x467C4E0 VA: 0x467C4E0
	public List<uint> GetEquipedItemID() { }

	// RVA: 0x467C744 Offset: 0x467C744 VA: 0x467C744
	public void .ctor() { }

	// RVA: 0x467C9C0 Offset: 0x467C9C0 VA: 0x467C9C0
	private static void .cctor() { }

	// RVA: 0x467CA54 Offset: 0x467CA54 VA: 0x467CA54
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x467CA5C Offset: 0x467CA5C VA: 0x467CA5C
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x467CA64 Offset: 0x467CA64 VA: 0x467CA64
	public void <>iFixBaseProxy_OnSceneChange(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum AbReadyState // TypeDefIndex: 25352
{

	// Fields
	public int value__; // 0x0
	public const UIModelAvatar.AbReadyState NoResId = 0;
	public const UIModelAvatar.AbReadyState NoAb = 1;
	public const UIModelAvatar.AbReadyState AbReady = 2;
	public const UIModelAvatar.AbReadyState AbNotReady = 3;
	public const UIModelAvatar.AbReadyState LoadFailed = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 25353
{

	// Fields
	public uint avatarID; // 0x10
	public UIModelAvatar <>4__this; // 0x18
	public bool refreshState; // 0x20
	public bool cloneBeforeRequest; // 0x21
	public Action callback; // 0x28
	public CSChangeClothesReq req; // 0x30

	// Methods

	// RVA: 0x467897C Offset: 0x467897C VA: 0x467897C
	public void .ctor() { }

	// RVA: 0x467CA6C Offset: 0x467CA6C VA: 0x467CA6C
	internal void <RequestNewChooseCloth>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 25354
{

	// Fields
	public uint avatarID; // 0x10
	public UIModelAvatar <>4__this; // 0x18
	public bool refreshState; // 0x20
	public bool cloneBeforeRequest; // 0x21
	public CSChangeClothesReq req; // 0x28

	// Methods

	// RVA: 0x4678EE8 Offset: 0x4678EE8 VA: 0x4678EE8
	public void .ctor() { }

	// RVA: 0x467D04C Offset: 0x467D04C VA: 0x467D04C
	internal void <RequestChooseCloth>b__0(HttpErrorCode errorCode, object res) { }
}
