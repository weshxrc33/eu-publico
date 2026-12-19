// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCAvatarEditorController : UIPreviewPopUpWindowController // TypeDefIndex: 19408
{

	// Fields
	private UIUGCAvatarEditorView m_View; // 0x118
	private uint m_showingAvatarID; // 0x120
	private List<uint> m_showingItemIDs; // 0x128
	private int m_showingEmoteID; // 0x130
	private string m_showingClipUUID; // 0x138
	private int m_showingWeaponID; // 0x140
	private int m_showingBagID; // 0x144
	private Dictionary<string, UIUGCAvatarEditorController.BoneEditingInfo> m_boneEditingInfos; // 0x148
	private List<UIUGCAvatarEditorController.BoneEditingInfo> m_boneEditingInfoList; // 0x150
	private int m_avatarType; // 0x158
	private UIUGCAvatarEditorController.OnFinalSelected m_okCallback; // 0x160
	private NDMHIHLBPPG m_editingProtoData; // 0x168
	private GameObject m_cacheRealtimeLight; // 0x170
	private SceneEditGridMesh m_cacheEditGrid; // 0x178
	[AutoBindVariable]
	private UIVariable var_CommonItems; // 0x180
	[AutoBindVariable]
	private UIVariable var_EmoteItems; // 0x188
	[AutoBindVariable]
	private UIVariable var_CurFirstTabID; // 0x190
	[AutoBindVariable]
	private UIVariable var_CurSecondTabID; // 0x198
	[AutoBindVariable]
	private UIVariable var_SecondTabItems; // 0x1A0
	[AutoBindVariable]
	private UIVariable var_FirstTabItems; // 0x1A8
	[AutoBindVariable]
	private UIVariable var_CurrentSelectCommonItemID; // 0x1B0
	[AutoBindVariable]
	private UIVariable var_BoneItems; // 0x1B8
	[AutoBindVariable]
	private UIVariable var_HasSecondTab; // 0x1C0
	[AutoBindVariable]
	private UIVariable var_HasThirdTypeSelect; // 0x1C8
	[AutoBindVariable]
	private UIVariable var_ThirdMainTypeList; // 0x1D0
	[AutoBindVariable]
	private UIVariable var_ThirdSubTypeList; // 0x1D8
	[AutoBindVariable]
	private UIVariable var_CurThirdMainType; // 0x1E0
	[AutoBindVariable]
	private UIVariable var_CurThirdSubType; // 0x1E8
	[AutoBindVariable]
	private UIVariable var_WeaponItems; // 0x1F0
	private List<UIUGCAvatarEditorController.ThirdMainTypeInfo> m_weaponMainTypeList; // 0x1F8
	private Dictionary<int, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_weaponShowIndex2WeaponListMap; // 0x200
	private List<string> m_cacheThirdMainTypeList; // 0x208
	private List<string> m_cacheThirdSubTypeList; // 0x210
	private List<UIModelUGCResourceSelect.AvatarEditorTabData> m_avatarEditorAnimationTabs; // 0x218
	private List<int> m_commonItems; // 0x220
	private List<UIModelUGCResourceSelect.AvatarEditorItemData> m_debugItems; // 0x228
	private List<WorkshopNPCRigName> m_cacheNpcRigNames; // 0x230
	private BodyPartUtilByName m_boneScaleComponent; // 0x238
	private float m_nextFindBoneScaleComponentTime; // 0x240
	private AnimationClip m_previewAnimStateClip; // 0x248
	private UIPetAvatar m_previewPetAvatar; // 0x250
	private UIMaleAvatar m_previewPlayerAvatar; // 0x258

	// Properties
	private int CurFirstTabIndex { get; set; }
	private int CurSecondTabIndex { get; set; }
	private UIModelUGCResourceSelect.EAvatarFirstTab CurFirstTabID { get; }
	private UIModelUGCResourceSelect.EAvatarFirstTab CurSecondTabID { get; }

	// Methods

	// RVA: 0x2B99B5C Offset: 0x2B99B5C VA: 0x2B99B5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B99C08 Offset: 0x2B99C08 VA: 0x2B99C08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B99E30 Offset: 0x2B99E30 VA: 0x2B99E30 Slot: 96
	protected override FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x2B99ECC Offset: 0x2B99ECC VA: 0x2B99ECC Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2B99F34 Offset: 0x2B99F34 VA: 0x2B99F34 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2B99F94 Offset: 0x2B99F94 VA: 0x2B99F94 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2B9A510 Offset: 0x2B9A510 VA: 0x2B9A510 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2B9A754 Offset: 0x2B9A754 VA: 0x2B9A754
	public void SetEditingDataAndCallback(NDMHIHLBPPG data, UIUGCAvatarEditorController.OnFinalSelected callback) { }

	// RVA: 0x2B9B520 Offset: 0x2B9B520 VA: 0x2B9B520
	public static UIUGCAvatarEditorController.EAvatarType AvatarRefFFID2Type(uint ffid) { }

	// RVA: 0x2B9A888 Offset: 0x2B9A888 VA: 0x2B9A888
	private void protoData2EditingData(NDMHIHLBPPG data) { }

	// RVA: 0x2B9B604 Offset: 0x2B9B604 VA: 0x2B9B604
	private POGJOIMIDAM createPart() { }

	// RVA: 0x2B9B780 Offset: 0x2B9B780 VA: 0x2B9B780
	private void editingData2ProtoData(NDMHIHLBPPG data) { }

	// RVA: 0x2B9A01C Offset: 0x2B9A01C VA: 0x2B9A01C
	private void setupLighting() { }

	// RVA: 0x2B9A57C Offset: 0x2B9A57C VA: 0x2B9A57C
	private void restoreLighting() { }

	// RVA: 0x2B9BF98 Offset: 0x2B9BF98 VA: 0x2B9BF98
	private int get_CurFirstTabIndex() { }

	// RVA: 0x2B9C000 Offset: 0x2B9C000 VA: 0x2B9C000
	private void set_CurFirstTabIndex(int value) { }

	// RVA: 0x2B9C078 Offset: 0x2B9C078 VA: 0x2B9C078
	private int get_CurSecondTabIndex() { }

	// RVA: 0x2B9C0E0 Offset: 0x2B9C0E0 VA: 0x2B9C0E0
	private void set_CurSecondTabIndex(int value) { }

	// RVA: 0x2B9C158 Offset: 0x2B9C158 VA: 0x2B9C158
	private UIModelUGCResourceSelect.EAvatarFirstTab get_CurFirstTabID() { }

	// RVA: 0x2B9C2AC Offset: 0x2B9C2AC VA: 0x2B9C2AC
	private UIModelUGCResourceSelect.EAvatarFirstTab get_CurSecondTabID() { }

	[AutoBindEvent]
	// RVA: 0x2B9C570 Offset: 0x2B9C570 VA: 0x2B9C570
	private void event_OnSecondTabIDChanged(object[] args) { }

	[AutoBindEvent]
	// RVA: 0x2B9CB48 Offset: 0x2B9CB48 VA: 0x2B9CB48
	private void event_OnFirstTabIDChanged(object[] args) { }

	// RVA: 0x2B9ADDC Offset: 0x2B9ADDC VA: 0x2B9ADDC
	private void reactFirstTab() { }

	[AutoBindEvent]
	// RVA: 0x2B9D0C0 Offset: 0x2B9D0C0 VA: 0x2B9D0C0
	private void event_OnClickCommonItem(object[] args) { }

	[AutoBindEvent]
	// RVA: 0x2B9D5A0 Offset: 0x2B9D5A0 VA: 0x2B9D5A0
	private void event_OnClickEmoteItem(object[] args) { }

	[AutoBindEvent]
	// RVA: 0x2B9D604 Offset: 0x2B9D604 VA: 0x2B9D604
	private void event_OnBoneScaleChanged(object[] args) { }

	[AutoBindEvent]
	// RVA: 0x2B9D934 Offset: 0x2B9D934 VA: 0x2B9D934
	private void event_OnClose(object[] args) { }

	[AutoBindEvent]
	// RVA: 0x2B9D9C8 Offset: 0x2B9D9C8 VA: 0x2B9D9C8
	private void event_OnThirdMainTypeChanged(object[] args) { }

	[AutoBindEvent]
	// RVA: 0x2B9DE60 Offset: 0x2B9DE60 VA: 0x2B9DE60
	private void event_OnThirdSubTypeChanged(object[] args) { }

	// RVA: 0x2B9DEC8 Offset: 0x2B9DEC8 VA: 0x2B9DEC8
	private void addItemWeaponShowListMap(int nWeaponID, UIModelUGCResourceSelect.AvatarEditorItemData item) { }

	// RVA: 0x2B9C894 Offset: 0x2B9C894 VA: 0x2B9C894
	private bool fetchWeaponMainSubTypeIndexFromWeaponItemID(uint weaponItemID, out int mainTypeIndex, out int subTypeIndex) { }

	// RVA: 0x2B9E2E0 Offset: 0x2B9E2E0 VA: 0x2B9E2E0
	private void initWeaponMainSubTypes() { }

	// RVA: 0x2B9F36C Offset: 0x2B9F36C VA: 0x2B9F36C
	private void refreshWeaponMainSubTypes() { }

	// RVA: 0x2B9DA50 Offset: 0x2B9DA50 VA: 0x2B9DA50
	private void refreshWeaponSubTypes() { }

	// RVA: 0x2B9DCE4 Offset: 0x2B9DCE4 VA: 0x2B9DCE4
	private void refreshWeaponItems() { }

	// RVA: 0x2B9C670 Offset: 0x2B9C670 VA: 0x2B9C670
	private int getIntFromArgs(object[] args) { }

	// RVA: 0x2B9A3DC Offset: 0x2B9A3DC VA: 0x2B9A3DC
	private void refreshFirstTabIDs() { }

	// RVA: 0x2B9CBE0 Offset: 0x2B9CBE0 VA: 0x2B9CBE0
	private void refreshSecondTabIDs() { }

	// RVA: 0x2B9F674 Offset: 0x2B9F674 VA: 0x2B9F674
	private void refreshSecondTabEnables() { }

	// RVA: 0x2B9CFC0 Offset: 0x2B9CFC0 VA: 0x2B9CFC0
	private void refreshAvatarItems() { }

	// RVA: 0x2B9F3D4 Offset: 0x2B9F3D4 VA: 0x2B9F3D4
	private void refreshClothItems() { }

	// RVA: 0x2B9FDE4 Offset: 0x2B9FDE4 VA: 0x2B9FDE4
	private void refreshEmoteItems() { }

	// RVA: 0x2BA000C Offset: 0x2BA000C VA: 0x2BA000C
	private void refreshBoneItems() { }

	// RVA: 0x2B9CA7C Offset: 0x2B9CA7C VA: 0x2B9CA7C
	private void refreshCommonItems() { }

	// RVA: 0x2B9D220 Offset: 0x2B9D220 VA: 0x2B9D220
	private void onSelectedEditorItem(UIModelUGCResourceSelect.AvatarEditorItemData item, UIModelUGCResourceSelect.EAvatarFirstTab curSecondTab) { }

	// RVA: 0x2BA0C00 Offset: 0x2BA0C00 VA: 0x2BA0C00
	private string getDefaultAnimClipUUID() { }

	// RVA: 0x2BA05A8 Offset: 0x2BA05A8 VA: 0x2BA05A8
	private void onSelectedAvatarItem(UIModelUGCResourceSelect.AvatarEditorItemData item) { }

	// RVA: 0x2BA0918 Offset: 0x2BA0918 VA: 0x2BA0918
	private void onSelectedClothItem(UIModelUGCResourceSelect.AvatarEditorItemData item) { }

	// RVA: 0x2BA033C Offset: 0x2BA033C VA: 0x2BA033C
	private void refreshPreviewEmote() { }

	// RVA: 0x2BA137C Offset: 0x2BA137C VA: 0x2BA137C
	private void Update() { }

	// RVA: 0x2BA0D88 Offset: 0x2BA0D88 VA: 0x2BA0D88
	private void clearBoneScale() { }

	// RVA: 0x2BA14A4 Offset: 0x2BA14A4 VA: 0x2BA14A4
	private void applyPetBoneScale() { }

	// RVA: 0x2BA166C Offset: 0x2BA166C VA: 0x2BA166C
	private void applyPlayerBoneScale() { }

	// RVA: 0x2B9D78C Offset: 0x2B9D78C VA: 0x2B9D78C
	private void applyBoneScale(bool find = true) { }

	// RVA: 0x2BA1834 Offset: 0x2BA1834 VA: 0x2BA1834
	private void onPetAvatarCreated(GameObject obj) { }

	// RVA: 0x2BA1900 Offset: 0x2BA1900 VA: 0x2BA1900
	private void onPlayerAvatarCreated(GameObject obj) { }

	// RVA: 0x2BA19CC Offset: 0x2BA19CC VA: 0x2BA19CC
	private void onResAnimationClipLoaded(bool succ, UGCResAnimationClip resObj, string loadingClipUUID, bool enableCheckReload) { }

	// RVA: 0x2BA0EC0 Offset: 0x2BA0EC0 VA: 0x2BA0EC0
	private void previewAnimStateClip(bool tryLoad, bool skipCheckNeedDownload) { }

	// RVA: 0x2BA2130 Offset: 0x2BA2130 VA: 0x2BA2130
	private bool onCheckDownloadResourceID(List<ResourceID> resourceIDs) { }

	// RVA: 0x2BA2440 Offset: 0x2BA2440 VA: 0x2BA2440
	private void onAllResourcePrepared() { }

	// RVA: 0x2BA24C0 Offset: 0x2BA24C0 VA: 0x2BA24C0
	private bool isAllResDownload() { }

	// RVA: 0x2BA1D74 Offset: 0x2BA1D74 VA: 0x2BA1D74
	private bool checkIfNeedDownload() { }

	// RVA: 0x2B9AED4 Offset: 0x2B9AED4 VA: 0x2B9AED4
	private void refreshPreview() { }

	// RVA: 0x2BA29CC Offset: 0x2BA29CC VA: 0x2BA29CC
	public void .ctor() { }

	// RVA: 0x2BA2C04 Offset: 0x2BA2C04 VA: 0x2BA2C04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BA2C0C Offset: 0x2BA2C0C VA: 0x2BA2C0C
	public FrontEndPreviewComponent <>iFixBaseProxy_GetFrontEndPreviewComponent() { }

	// RVA: 0x2BA2C14 Offset: 0x2BA2C14 VA: 0x2BA2C14
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2BA2C1C Offset: 0x2BA2C1C VA: 0x2BA2C1C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BoneEditingInfo // TypeDefIndex: 19399
{

	// Fields
	public string BoneName; // 0x10
	public WorkshopNPCRigName BoneConfig; // 0x18
	public float BoneScalePct; // 0x20

	// Methods

	// RVA: 0x2B9B5FC Offset: 0x2B9B5FC VA: 0x2B9B5FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAvatarType // TypeDefIndex: 19400
{

	// Fields
	public int value__; // 0x0
	public const UIUGCAvatarEditorController.EAvatarType Female = 1;
	public const UIUGCAvatarEditorController.EAvatarType Male = 2;
	public const UIUGCAvatarEditorController.EAvatarType Pet = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnFinalSelected : MulticastDelegate // TypeDefIndex: 19401
{

	// Methods

	// RVA: 0x2BA2E9C Offset: 0x2BA2E9C VA: 0x2BA2E9C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BA2FC0 Offset: 0x2BA2FC0 VA: 0x2BA2FC0 Slot: 13
	public virtual void Invoke(NDMHIHLBPPG resultData);

	// RVA: 0x2BA2FD4 Offset: 0x2BA2FD4 VA: 0x2BA2FD4 Slot: 14
	public virtual IAsyncResult BeginInvoke(NDMHIHLBPPG resultData, AsyncCallback callback, object object);

	// RVA: 0x2BA3024 Offset: 0x2BA3024 VA: 0x2BA3024 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ThirdSubTypeInfo // TypeDefIndex: 19402
{

	// Fields
	public int ShowIndex; // 0x10
	public string NameKey; // 0x18
	public int ValueID; // 0x20

	// Methods

	// RVA: 0x2BA3030 Offset: 0x2BA3030 VA: 0x2BA3030
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ThirdMainTypeInfo // TypeDefIndex: 19403
{

	// Fields
	public int TypeID; // 0x10
	public string NameKey; // 0x18
	public List<UIUGCAvatarEditorController.ThirdSubTypeInfo> SubTypes; // 0x20

	// Methods

	// RVA: 0x2B9F138 Offset: 0x2B9F138 VA: 0x2B9F138
	public void AddSubTypeInfo(int typeID, string name) { }

	// RVA: 0x2B9F130 Offset: 0x2B9F130 VA: 0x2B9F130
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 19404
{

	// Fields
	public UIUGCAvatarEditorController <>4__this; // 0x10
	public string loadingClipUUID; // 0x18

	// Methods

	// RVA: 0x2BA1D64 Offset: 0x2BA1D64 VA: 0x2BA1D64
	public void .ctor() { }

	// RVA: 0x2BA3038 Offset: 0x2BA3038 VA: 0x2BA3038
	internal void <onResAnimationClipLoaded>b__0(bool succ2, UGCResAnimationClip resObj2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass108_0 // TypeDefIndex: 19405
{

	// Fields
	public UIUGCAvatarEditorController <>4__this; // 0x10
	public string loadingClipUUID; // 0x18

	// Methods

	// RVA: 0x2BA1D6C Offset: 0x2BA1D6C VA: 0x2BA1D6C
	public void .ctor() { }

	// RVA: 0x2BA305C Offset: 0x2BA305C VA: 0x2BA305C
	internal void <previewAnimStateClip>b__0(bool succ, UGCResAnimationClip resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_0 // TypeDefIndex: 19406
{

	// Fields
	public UIModelUGCResourceSelect.EAvatarFirstTab curSecondTab; // 0x10
	public UIModelUGCResourceSelect modelResSelect; // 0x18

	// Methods

	// RVA: 0x2BA0334 Offset: 0x2BA0334 VA: 0x2BA0334
	public void .ctor() { }

	// RVA: 0x2BA3080 Offset: 0x2BA3080 VA: 0x2BA3080
	internal bool <onSelectedEditorItem>b__0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 19407
{

	// Fields
	public UIModelUGCResourceSelect modelResSelect; // 0x10
	public UIModelUGCResourceSelect.AvatarEditorItemData item; // 0x18

	// Methods

	// RVA: 0x2BA0EB8 Offset: 0x2BA0EB8 VA: 0x2BA0EB8
	public void .ctor() { }

	// RVA: 0x2BA30CC Offset: 0x2BA30CC VA: 0x2BA30CC
	internal bool <onSelectedClothItem>b__0(uint id) { }

	// RVA: 0x2BA3128 Offset: 0x2BA3128 VA: 0x2BA3128
	internal bool <onSelectedClothItem>b__1(uint id) { }
}
