// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PreviewAvatarManager // TypeDefIndex: 13792
{

	// Fields
	public static List<UIMaleAvatar> UImaleAvatarPool; // 0x0
	public const string FORTUNEIdleAnimId = "INGAME_ANIMATION_COS_FORTUNE_IDLE_MALE";
	public const string PHOENIXAnimId = "INGAME_ANIMATION_COS_PHOENIX_IDLE_FEMALE";
	public const string SanTaGirlSpecialAnimId = "INGAME_ANIMATION_DOUBLEANIM_SANTAGIRL_SPECIAL";
	public const string SanTaGirlIdleAnimId = "INGAME_ANIMATION_DOUBLEANIM_SANTAGIRL_IDLE";
	public const string SanTaBoySpecialAnimId = "INGAME_ANIMATION_DOUBLEANIM_SANTABOY_SPECIAL";
	public const string SanTaBoyIdleAnimId = "INGAME_ANIMATION_DOUBLEANIM_SANTABOY_IDLE";

	// Methods

	// RVA: 0x6A22008 Offset: 0x6A22008 VA: 0x6A22008
	private static void AddOptionalClothRes(ResourceID resId, ref List<ResourceID> clothResList, bool needAllClothes) { }

	[IDTag(0)]
	// RVA: 0x6A221B8 Offset: 0x6A221B8 VA: 0x6A221B8
	public static void GetOptionalClothRes(uint itemID, ref List<ResourceID> cloth_res_list, bool needAllClothes = false) { }

	[IDTag(1)]
	// RVA: 0x6A238E8 Offset: 0x6A238E8 VA: 0x6A238E8
	public static void GetOptionalClothRes(uint[] item_id_list, ref List<ResourceID> cloth_res_list) { }

	// RVA: 0x6A23A2C Offset: 0x6A23A2C VA: 0x6A23A2C
	public static void GetAvatarAllNeedCheckABReadyRes(CSSharedAvatarData aData, List<ResourceID> resList, bool checkIngameResReady = true, bool needAllRes = false) { }

	// RVA: 0x6A23B0C Offset: 0x6A23B0C VA: 0x6A23B0C
	public static void GetAvatarAnimationAndClothresRes(CSSharedAvatarData aData, List<ResourceID> resList, bool checkIngameResReady = true, bool needAllRes = false) { }

	// RVA: 0x6A24200 Offset: 0x6A24200 VA: 0x6A24200
	public static bool CheckClothreOptionalResReady(uint clothresId) { }

	// RVA: 0x6A23FA8 Offset: 0x6A23FA8 VA: 0x6A23FA8
	public static void GetAvatarFaceRecipeRes(CSSharedAvatarData aData, List<ResourceID> resList, bool checkIngameResReady = true, bool needAllRes = false) { }

	[IDTag(0)]
	// RVA: 0x6A24360 Offset: 0x6A24360 VA: 0x6A24360
	public static bool CheckAvatarABReady(CSSharedAvatarData aData, EAvatarResCheckPart part = 0) { }

	[IDTag(1)]
	// RVA: 0x6A24530 Offset: 0x6A24530 VA: 0x6A24530
	public static bool CheckAvatarABReady(uint avatarid, EAvatarResCheckPart part = 0) { }

	// RVA: 0x6A24634 Offset: 0x6A24634 VA: 0x6A24634
	public static bool CheckClothEffectABReady(uint itemID) { }

	// RVA: 0x6A247D8 Offset: 0x6A247D8 VA: 0x6A247D8
	public static bool CheckTriggerEffectAnimABReady(ClothTriggerEffectPreviewData data) { }

	// RVA: 0x6A248B4 Offset: 0x6A248B4 VA: 0x6A248B4
	public static bool IsClothBundleABReady(uint[] bundles) { }

	// RVA: 0x6A249AC Offset: 0x6A249AC VA: 0x6A249AC
	public static void ClearAvatarPool() { }

	// RVA: 0x6A24BD0 Offset: 0x6A24BD0 VA: 0x6A24BD0
	public static void RecycleAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x6A24E6C Offset: 0x6A24E6C VA: 0x6A24E6C
	private static int GetUsefulAvatarIndex(bool isfemale) { }

	// RVA: 0x6A25078 Offset: 0x6A25078 VA: 0x6A25078
	public static void SetAvatarLightLayer(UIMaleAvatar avatar, string layername, string shadowname) { }

	// RVA: 0x6A2525C Offset: 0x6A2525C VA: 0x6A2525C
	public static UIMaleAvatar CreateAvatar(List<uint> idlist, Vector3 scale, Vector3 pos, bool playSpecial, int avatarlighttype = 1, bool changeanim = true, int doubleanimid = 0, string resspecial = "", string residle = "", bool createwithlight = true, uint avatarIndex = 1, bool playIdleAlternative = false, FrontEndPreviewComponent frontEndPreviewComponent, uint clothEffectItemID = 0, HashSet<uint> unLockClothEffectItemIds, Vector3 roation, bool needAddLobbyCloth = false, uint selectedCloth = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, bool playTriggerEffect = true, ulong accountID = 0) { }

	// RVA: 0x6A26B04 Offset: 0x6A26B04 VA: 0x6A26B04
	private static void InjectFrontEndPreviewComponent(UIMaleAvatar avatar, FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x6A26C14 Offset: 0x6A26C14 VA: 0x6A26C14
	public static void ResetAvatarDir(UIMaleAvatar avatar) { }

	// RVA: 0x6A26D50 Offset: 0x6A26D50 VA: 0x6A26D50
	public static void SetGameobjectLayer(GameObject avatarobj, int layer) { }

	// RVA: 0x6A26E3C Offset: 0x6A26E3C VA: 0x6A26E3C
	public static uint ModifyChangeAvatarId(uint id) { }

	// RVA: 0x6A25E2C Offset: 0x6A25E2C VA: 0x6A25E2C
	public static void PreviewClothes(UIMaleAvatar avatar, uint avatarId, uint selectClothes, uint[] clothes, bool addLobbyClothes, bool playClothesAnim, bool keepHairWhenSameAvatarId, bool changeanim = true, int doubleanimid = 0, bool playTriggerEffect = true, uint avatarIndex = 1, bool playIdleAlternative = false, FrontEndPreviewComponent frontEndPreviewComponent, uint clothEffectItemID = 0, HashSet<uint> unLockClothEffectItemIds, PreviewBackpackParams backpackParams, Nullable<uint> skinColor) { }

	// RVA: 0x6A26E9C Offset: 0x6A26E9C VA: 0x6A26E9C
	public void .ctor() { }

	// RVA: 0x6A26EA4 Offset: 0x6A26EA4 VA: 0x6A26EA4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 13791
{

	// Fields
	public FrontEndPreviewComponent frontEndPreviewComponent; // 0x10
	public uint avatarIndex; // 0x18
	public UIMaleAvatar avatar; // 0x20
	public uint clothEffectItemID; // 0x28

	// Methods

	// RVA: 0x6A26E94 Offset: 0x6A26E94 VA: 0x6A26E94
	public void .ctor() { }

	// RVA: 0x6A26F38 Offset: 0x6A26F38 VA: 0x6A26F38
	internal void <PreviewClothes>b__0(UIStatedAvatar s) { }

	// RVA: 0x6A26F80 Offset: 0x6A26F80 VA: 0x6A26F80
	internal void <PreviewClothes>b__1(UIStatedAvatar s) { }

	// RVA: 0x6A26FD0 Offset: 0x6A26FD0 VA: 0x6A26FD0
	internal void <PreviewClothes>b__2() { }

	// RVA: 0x6A26FF4 Offset: 0x6A26FF4 VA: 0x6A26FF4
	internal void <PreviewClothes>b__3() { }

	// RVA: 0x6A27018 Offset: 0x6A27018 VA: 0x6A27018
	internal void <PreviewClothes>b__4() { }

	// RVA: 0x6A27034 Offset: 0x6A27034 VA: 0x6A27034
	internal void <PreviewClothes>b__5() { }
}
