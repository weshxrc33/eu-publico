// Dll : Assembly-CSharp.dll
// Namespace: UMA
public static class UmaSettings // TypeDefIndex: 1079
{

	// Fields
	public static bool LogError; // 0x0
	public static bool LogDetail; // 0x1
	public static bool LogTimes; // 0x2
	public static bool UsingAvatarSimple; // 0x3
	public static bool SkipBuildIfNotVisibleV2; // 0x4
	public static bool SkipBuildIfNotVisible; // 0x5
	public static bool SkipBuildIfNoVisibleChange; // 0x6
	public static bool ReAddBaseSlotsWhenWardrobeLoadFailed; // 0x7
	public static bool PoolSlotOverlayData; // 0x8
	public static bool PoolSlotOverlayDataFixMatchOverlay; // 0x9
	public static bool OptBuildGc; // 0xA
	public static bool FaceFlow; // 0xB
	public static bool FixNoClothTextureMergeForAdditive; // 0xC
	public static bool BRUMAHeadSlotsAsyncLoading; // 0xD
	public static bool FixTexMergeForColorMask; // 0xE
	public static bool RGB565ForAllShader; // 0xF
	public const string StrAvatarAssetsDir = "umas/";
	public static readonly int StrAvatarAssetsDirLength; // 0x10
	public const bool SkipSlotOverlayesItemNames = true;
	public const bool RenameInApkSlotOverlayFileToHashes = true;
	public static bool UseSharedSbStrForSlotOverlayHashNames; // 0x14
	public static readonly int SlotOverlayHashNameSbCap; // 0x18
	public static bool UsingPreAsyncLoading; // 0x1C
	public static bool UsingPostAsyncLoading; // 0x1D
	public static bool BuildAfterWardrobeSlotsLoadedProtect; // 0x1E
	public const int MaxAssetCountPerType = 65535;
	public const int MaxSlotsPerRecipe = 15;
	public const int MaxOverlaysPerSlot = 1;
	public const int MaxAdditiveSlotsPerRecipe = 7;
	public const bool SaveAdditiveInfoInRecipeBytes = false;
	public const bool SortReplaceSlotToFront = true;
	public const bool SortReplaceSlotToTail = true;
	public const int EnumInvalidBits = 1;
	public static bool EnableDecompressDataNoGC; // 0x1F
	public static bool UsingSetBoneWeights; // 0x20
	public static bool UsingSetBoneWeights2; // 0x21
	public static bool UsingBindPosesList; // 0x22
	public static bool UsingUnloadFromGfxDevice; // 0x23
	public static string[] RaceNames; // 0x28
	public static string[] RaceRecipes; // 0x30
	public static string[] BaseSlotNames; // 0x38
	public static string[] WardrobeSlotNames; // 0x40

	// Properties
	public static bool UsingAsyncLoading { get; }

	// Methods

	// RVA: 0x18B1BE0 Offset: 0x18B1BE0 VA: 0x18B1BE0
	public static bool get_UsingAsyncLoading() { }

	// RVA: 0x18B1C9C Offset: 0x18B1C9C VA: 0x18B1C9C
	private static void .cctor() { }
}
