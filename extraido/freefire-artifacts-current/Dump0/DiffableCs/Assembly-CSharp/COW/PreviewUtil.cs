// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class PreviewUtil // TypeDefIndex: 24142
{

	// Fields
	private static readonly Color32 GREEN; // 0x0
	private static readonly Color32 YELLOW; // 0x4
	private static readonly Color32 RED; // 0x8

	// Methods

	// RVA: 0x42AE844 Offset: 0x42AE844 VA: 0x42AE844
	public static Vector3 GetEvoGunNavigationRotation(SkinOwnAndOpenInfo info, WeaponSetData weaponSet) { }

	[IteratorStateMachine]
	// RVA: 0x42AE8E0 Offset: 0x42AE8E0 VA: 0x42AE8E0
	public static IEnumerator ResetWeaponTransform(GameObject model, Vector3 rotation, Nullable<Vector3> position, Nullable<Vector3> scale, float duration = 2) { }

	// RVA: 0x42AEA34 Offset: 0x42AEA34 VA: 0x42AEA34
	public static EInventory.AwardType GetBaseItemInfoAwardType(BaseItemInfo info) { }

	// RVA: 0x42AEAFC Offset: 0x42AEAFC VA: 0x42AEAFC
	public static bool IsAvatarCantWearHeadAdditive(uint avatarId, AvatarWardrobeData clothes, bool canEquipDefault = true) { }

	// RVA: 0x42AEBD0 Offset: 0x42AEBD0 VA: 0x42AEBD0
	public static Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2) { }

	[IDTag(0)]
	// RVA: 0x42AECE8 Offset: 0x42AECE8 VA: 0x42AECE8
	public static bool IsItemABReady(uint item_id) { }

	[IDTag(1)]
	// RVA: 0x42AEDB8 Offset: 0x42AEDB8 VA: 0x42AEDB8
	public static bool IsItemABReady(CSSharedItemData item_data) { }

	// RVA: 0x42AFBE8 Offset: 0x42AFBE8 VA: 0x42AFBE8
	public static bool IsTriggerEffectAnimABReady(ClothTriggerEffectPreviewData data) { }

	// RVA: 0x42AFC98 Offset: 0x42AFC98 VA: 0x42AFC98
	public static void FindTriggerEffectAnimNeedDownloadRes(ClothTriggerEffectPreviewData data, List<ResourceID> resList) { }

	// RVA: 0x42AF33C Offset: 0x42AF33C VA: 0x42AF33C
	public static List<CSSharedItemData> TransformBundle2ItemList(CSSharedItemData item_data) { }

	[IDTag(1)]
	// RVA: 0x42AFE1C Offset: 0x42AFE1C VA: 0x42AFE1C
	public static void FindItemNeedDownloadRes(uint itemId, ref List<ResourceID> need_download_res_list) { }

	[IDTag(0)]
	// RVA: 0x42AFF20 Offset: 0x42AFF20 VA: 0x42AFF20
	public static void FindItemNeedDownloadRes(CSSharedItemData item_data, ref List<ResourceID> need_download_res_list) { }

	// RVA: 0x42B0078 Offset: 0x42B0078 VA: 0x42B0078
	public static List<uint> GetAvatarClothList() { }

	// RVA: 0x42B062C Offset: 0x42B062C VA: 0x42B062C
	public static Vector3 TransStringToVector3(string str) { }

	// RVA: 0x42B077C Offset: 0x42B077C VA: 0x42B077C
	public static Color32 GetSkillBgColor(char type) { }

	// RVA: 0x42B08CC Offset: 0x42B08CC VA: 0x42B08CC
	public static uint GetBundleNoAvatarShowId(uint bundleID) { }

	[IDTag(1)]
	// RVA: 0x42B0AB8 Offset: 0x42B0AB8 VA: 0x42B0AB8
	public static bool IsSpecialPreviewBundle(uint itemID, bool checkOwned = false) { }

	[IDTag(0)]
	// RVA: 0x42B0C24 Offset: 0x42B0C24 VA: 0x42B0C24
	public static bool IsSpecialPreviewBundle(List<BundleShowData> bundleList, bool checkOwned = false) { }

	[IDTag(2)]
	// RVA: 0x42B1450 Offset: 0x42B1450 VA: 0x42B1450
	public static uint GetPreviewAvatarId(uint clothesID) { }

	[IDTag(0)]
	// RVA: 0x42B1104 Offset: 0x42B1104 VA: 0x42B1104
	private static uint GetPreviewAvatarId(AvatarWardrobeData wData, uint bundleShowFemale, uint bundleShowMale) { }

	[IDTag(1)]
	// RVA: 0x42B135C Offset: 0x42B135C VA: 0x42B135C
	private static uint GetPreviewAvatarId(uint bundleShowFemale, uint bundleShowMale) { }

	// RVA: 0x42B1548 Offset: 0x42B1548 VA: 0x42B1548
	public static List<uint> GetClothEffectTriggerIDsFromBundle(CSSharedItemData itemData) { }

	// RVA: 0x42B1A3C Offset: 0x42B1A3C VA: 0x42B1A3C
	public static void GetClothListInBundle(CSSharedItemData itemData, ref List<uint> clothList) { }

	// RVA: 0x42B2104 Offset: 0x42B2104 VA: 0x42B2104
	public static uint GetClothIDWithEffectWithoutAvatarFromBundle(CSSharedItemData itemData, uint curTriggerID) { }

	// RVA: 0x42B25E0 Offset: 0x42B25E0 VA: 0x42B25E0
	public static List<uint> TransformBundleID2PreviewList(uint bundleid) { }

	// RVA: 0x42B2B60 Offset: 0x42B2B60 VA: 0x42B2B60
	public static List<uint> TransformBundleList2PreviewList(List<BaseBundleItemInfo> bundle) { }

	// RVA: 0x42B3180 Offset: 0x42B3180 VA: 0x42B3180
	public static UIModelAvatarBase.EClothGenderType GetGenderTypeById(uint id) { }

	// RVA: 0x42B32CC Offset: 0x42B32CC VA: 0x42B32CC
	public static UIModelAvatarBase.EClothGenderType GetBundleGenderType(uint id) { }

	// RVA: 0x42B3484 Offset: 0x42B3484 VA: 0x42B3484
	public static UIModelAvatarBase.EClothGenderType GetBundleGenderTypeOnlyClothes(uint id) { }

	// RVA: 0x42B3648 Offset: 0x42B3648 VA: 0x42B3648
	public static void SkipModelAnimation(GameObject model) { }

	// RVA: 0x42B39B4 Offset: 0x42B39B4 VA: 0x42B39B4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetWeaponTransform>d__1 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24141
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameObject model; // 0x20
	public Vector3 rotation; // 0x28
	public float duration; // 0x34
	public Nullable<Vector3> position; // 0x38
	public Nullable<Vector3> scale; // 0x48
	private Quaternion <startRotation>5__2; // 0x58
	private Quaternion <endRotation>5__3; // 0x68
	private Vector3 <startPosition>5__4; // 0x78
	private Vector3 <startScale>5__5; // 0x84
	private float <time>5__6; // 0x90

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x42AEA08 Offset: 0x42AEA08 VA: 0x42AEA08
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x42B3A30 Offset: 0x42B3A30 VA: 0x42B3A30 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x42B3A34 Offset: 0x42B3A34 VA: 0x42B3A34 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x42B3D98 Offset: 0x42B3D98 VA: 0x42B3D98 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x42B3DA0 Offset: 0x42B3DA0 VA: 0x42B3DA0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x42B3DE0 Offset: 0x42B3DE0 VA: 0x42B3DE0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
