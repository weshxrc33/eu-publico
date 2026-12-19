// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinCustomPopWndController : UINavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23843
{

	// Fields
	private UIWeaponSkinCustomPopWndView m_View; // 0x128
	private UIModelCollection m_ModelCollection; // 0x130
	private UIModelRandomCollection m_ModelRandomCollection; // 0x138
	private UIModelInventory m_ModelInventory; // 0x140
	private UIModelWeaponSkinCustom m_ModelWeaponSkinCustom; // 0x148
	private UIPopMenuSmallControler m_AttributeSortFilter; // 0x150
	private UINewDownloadInfoController m_DownloadCtrl; // 0x158
	private bool m_IsItemABReady; // 0x160
	private uint m_WeaponId; // 0x164
	private uint m_WeaponSkinId; // 0x168
	private uint m_WeaponPowerId; // 0x16C
	private uint m_UniqueId; // 0x170
	private UICommonGuideController m_GuideCtrl; // 0x178
	private bool m_isDuringGuide; // 0x180
	private uint m_GuideDelayCall; // 0x184
	private uint m_WeaponShowDelayCall; // 0x188
	private uint m_WeaponSkillId; // 0x18C
	private bool m_IsOpenMultiSelect; // 0x190
	private List<WeaponSkinBaseInfo> m_WeaponInfoList; // 0x198
	private List<WeaponSkinBaseInfo> m_AfterSortAttributeList; // 0x1A0
	private List<WeaponSkinBaseInfo> m_AfterSortAppearanceList; // 0x1A8
	private const int ATTRIBUTE_LINE_COUNT = 1;
	private int m_SkillIndex; // 0x1B0
	private int m_SecondSkillIndex; // 0x1B4
	private uint m_FirstSkillId; // 0x1B8
	private uint m_SecondSkillId; // 0x1BC
	private const float m_RotateRate = 0.5;
	private GameObject m_PreviewWeaponObj; // 0x1C0
	private UIItemInputHandler m_ItemInputHandler; // 0x1C8
	private Quaternion m_StopPos; // 0x1D0
	private GameObject m_ItemCameraGo; // 0x1E0
	private Camera m_ItemCamera; // 0x1E8
	private Vector3 m_WeaponPos; // 0x1F0
	private Vector3 m_StartWeaponPos; // 0x1FC
	private TweenPosition m_WeaponTeen; // 0x208
	private bool isFirstRefresh; // 0x210
	private bool isAttributeFirstClick; // 0x211
	private bool m_IsForceRefresh; // 0x212
	private const uint DEFAULT_SORT = 99;
	private uint m_CurrentSelectSortType; // 0x214
	public List<uint> SortIndexsList; // 0x218
	private int m_GuideStep; // 0x220

	// Properties
	public uint WeaponPowerId { get; }
	public uint WeaponSkillId { get; }
	public bool IsOpenMultiSelect { get; }
	public uint WeaponSkinId { get; }

	// Methods

	// RVA: 0x4135B10 Offset: 0x4135B10 VA: 0x4135B10
	public uint get_WeaponPowerId() { }

	// RVA: 0x4136BC0 Offset: 0x4136BC0 VA: 0x4136BC0
	public uint get_WeaponSkillId() { }

	// RVA: 0x4132A40 Offset: 0x4132A40 VA: 0x4132A40
	public bool get_IsOpenMultiSelect() { }

	// RVA: 0x4132E60 Offset: 0x4132E60 VA: 0x4132E60
	public uint get_WeaponSkinId() { }

	// RVA: 0x4136C20 Offset: 0x4136C20 VA: 0x4136C20
	public static ResourceID GetResourceID() { }

	// RVA: 0x4136CCC Offset: 0x4136CCC VA: 0x4136CCC Slot: 14
	protected override void Awake() { }

	// RVA: 0x4136D30 Offset: 0x4136D30 VA: 0x4136D30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41376B8 Offset: 0x41376B8 VA: 0x41376B8 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x4137D98 Offset: 0x4137D98 VA: 0x4137D98 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4137938 Offset: 0x4137938 VA: 0x4137938
	private void InitData() { }

	// RVA: 0x41381E8 Offset: 0x41381E8 VA: 0x41381E8
	private void InitCamera() { }

	// RVA: 0x4138418 Offset: 0x4138418 VA: 0x4138418
	private void InitWeaponList() { }

	// RVA: 0x4139118 Offset: 0x4139118 VA: 0x4139118
	private int SortAppearanceList(WeaponSkinBaseInfo x, WeaponSkinBaseInfo y) { }

	// RVA: 0x413880C Offset: 0x413880C VA: 0x413880C
	private void InitListTemplate() { }

	// RVA: 0x4138F7C Offset: 0x4138F7C VA: 0x4138F7C
	public void RefreshWeaponAfterOpenWnd() { }

	// RVA: 0x4138940 Offset: 0x4138940 VA: 0x4138940
	private void RefreshAttributeList(uint sortType = 99) { }

	// RVA: 0x4138EA4 Offset: 0x4138EA4 VA: 0x4138EA4
	private void RefreshAppearanceList() { }

	// RVA: 0x4137DFC Offset: 0x4137DFC VA: 0x4137DFC
	private void InitMultiSelect() { }

	// RVA: 0x4132AA0 Offset: 0x4132AA0 VA: 0x4132AA0
	public void RefreshMultiSelectLabel() { }

	// RVA: 0x4139B8C Offset: 0x4139B8C VA: 0x4139B8C
	private void OnClickRandomCheckBoxBtn() { }

	// RVA: 0x413A280 Offset: 0x413A280 VA: 0x413A280
	private void GenerateAttributeMenuData() { }

	// RVA: 0x413A408 Offset: 0x413A408 VA: 0x413A408
	private List<PopMenuData> GetPopMenuDataList() { }

	// RVA: 0x413AA60 Offset: 0x413AA60 VA: 0x413AA60
	private void OnSortTypeSelected(uint popSortType) { }

	// RVA: 0x413AAE8 Offset: 0x413AAE8 VA: 0x413AAE8
	private float GetSkinAttributeScore(uint skinId, uint attributeTypeIndex) { }

	// RVA: 0x413AC08 Offset: 0x413AC08 VA: 0x413AC08 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x413AE38 Offset: 0x413AE38 VA: 0x413AE38
	private void OnCloseBtnClick() { }

	// RVA: 0x413AEF8 Offset: 0x413AEF8 VA: 0x413AEF8
	private void OnHelpBntClick() { }

	// RVA: 0x413B030 Offset: 0x413B030 VA: 0x413B030
	private void OnSaveBtnClick() { }

	// RVA: 0x4139F34 Offset: 0x4139F34 VA: 0x4139F34
	private void OnAppearanceItemClick(uint skinId) { }

	// RVA: 0x413BF38 Offset: 0x413BF38 VA: 0x413BF38
	private void OnAttributeItemClick(UiWeaponskinAttributeItemSelectContext ctx) { }

	// RVA: 0x413C6C4 Offset: 0x413C6C4 VA: 0x413C6C4
	private void OnSkillItemClick(uint id) { }

	// RVA: 0x413C8BC Offset: 0x413C8BC VA: 0x413C8BC
	private void OnRefreshEventTrigger(bool flag, bool flag1) { }

	// RVA: 0x413CAA4 Offset: 0x413CAA4 VA: 0x413CAA4
	protected void Ondraging(GameObject go, Vector2 delta) { }

	// RVA: 0x413CC28 Offset: 0x413CC28 VA: 0x413CC28
	private void OndragStart(GameObject gameObject) { }

	// RVA: 0x413CC94 Offset: 0x413CC94 VA: 0x413CC94
	private void OndragEnd(GameObject gameObject) { }

	[IteratorStateMachine]
	// RVA: 0x413CD0C Offset: 0x413CD0C VA: 0x413CD0C
	private IEnumerator ResetWeapon() { }

	// RVA: 0x413B7C8 Offset: 0x413B7C8 VA: 0x413B7C8
	private void Refresh3dWeapon(ResourceID model_id, bool isFirstCreate = false) { }

	// RVA: 0x413CDE8 Offset: 0x413CDE8 VA: 0x413CDE8
	private void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, float scaley = 0.5, bool isAvatar = false) { }

	// RVA: 0x413D590 Offset: 0x413D590 VA: 0x413D590
	private void AutoShift3DPreview(ref GameObject go, float scalex, float scaley) { }

	// RVA: 0x413CFA0 Offset: 0x413CFA0 VA: 0x413CFA0
	private void AutoGen3DPreviewCollider(GameObject go, bool isAvatar = false) { }

	// RVA: 0x413D874 Offset: 0x413D874 VA: 0x413D874
	private bool CheckInvaildCollider(Renderer render) { }

	// RVA: 0x413DA68 Offset: 0x413DA68 VA: 0x413DA68 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x413DB48 Offset: 0x413DB48 VA: 0x413DB48 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x413B22C Offset: 0x413B22C VA: 0x413B22C
	public void SetHotFixTextShow(bool show) { }

	// RVA: 0x413DBC0 Offset: 0x413DBC0 VA: 0x413DBC0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x413DDA8 Offset: 0x413DDA8 VA: 0x413DDA8 Slot: 80
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x413DE34 Offset: 0x413DE34 VA: 0x413DE34 Slot: 79
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x413949C Offset: 0x413949C VA: 0x413949C
	private void CheckWeaponSkinCustomGuide() { }

	// RVA: 0x413E0C4 Offset: 0x413E0C4 VA: 0x413E0C4
	private void AutoCloseGuide(float time) { }

	// RVA: 0x413E1F0 Offset: 0x413E1F0 VA: 0x413E1F0
	private void OnClickMultiTipsBtn() { }

	// RVA: 0x413E41C Offset: 0x413E41C VA: 0x413E41C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x413E57C Offset: 0x413E57C VA: 0x413E57C
	private UITable2.IUITable2Item <InitListTemplate>b__60_0() { }

	[CompilerGenerated]
	// RVA: 0x413E630 Offset: 0x413E630 VA: 0x413E630
	private UITable2.IUITable2Item <InitListTemplate>b__60_1() { }

	[CompilerGenerated]
	// RVA: 0x413E6E4 Offset: 0x413E6E4 VA: 0x413E6E4
	private bool <OnAttributeItemClick>b__76_0(WeaponSkinBaseInfo x) { }

	[CompilerGenerated]
	// RVA: 0x413E704 Offset: 0x413E704 VA: 0x413E704
	private void <AutoCloseGuide>b__95_0() { }

	// RVA: 0x413E76C Offset: 0x413E76C VA: 0x413E76C
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x413E774 Offset: 0x413E774 VA: 0x413E774
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x413E77C Offset: 0x413E77C VA: 0x413E77C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x413E784 Offset: 0x413E784 VA: 0x413E784
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x413E78C Offset: 0x413E78C VA: 0x413E78C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x413E794 Offset: 0x413E794 VA: 0x413E794
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AttributeItemType // TypeDefIndex: 23835
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinCustomPopWndController.AttributeItemType AttributeItem = 0;
	public const UIWeaponSkinCustomPopWndController.AttributeItemType SkillItem = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23836
{

	// Fields
	public static readonly UIWeaponSkinCustomPopWndController.<>c <>9; // 0x0
	public static Action <>9__90_0; // 0x8

	// Methods

	// RVA: 0x413E79C Offset: 0x413E79C VA: 0x413E79C
	private static void .cctor() { }

	// RVA: 0x413E800 Offset: 0x413E800 VA: 0x413E800
	public void .ctor() { }

	// RVA: 0x413E808 Offset: 0x413E808 VA: 0x413E808
	internal void <SetHotFixTextShow>b__90_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 23837
{

	// Fields
	public UIWeaponSkinCustomPopWndController <>4__this; // 0x10
	public uint sortType; // 0x18

	// Methods

	// RVA: 0x4139B7C Offset: 0x4139B7C VA: 0x4139B7C
	public void .ctor() { }

	// RVA: 0x413EA18 Offset: 0x413EA18 VA: 0x413EA18
	internal int <RefreshAttributeList>b__0(WeaponSkinBaseInfo a, WeaponSkinBaseInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_1 // TypeDefIndex: 23838
{

	// Fields
	public bool hasCustom; // 0x10
	public UIWeaponSkinCustomPopWndController.<>c__DisplayClass62_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4139B84 Offset: 0x4139B84 VA: 0x4139B84
	public void .ctor() { }

	// RVA: 0x413EB78 Offset: 0x413EB78 VA: 0x413EB78
	internal int <RefreshAttributeList>b__1(WeaponSkinBaseInfo x, WeaponSkinBaseInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 23839
{

	// Fields
	public List<WeaponScoreName> scoreNameList; // 0x10
	public UIWeaponSkinCustomPopWndController <>4__this; // 0x18
	public Action<object> <>9__2; // 0x20

	// Methods

	// RVA: 0x413AA58 Offset: 0x413AA58 VA: 0x413AA58
	public void .ctor() { }

	// RVA: 0x413EED4 Offset: 0x413EED4 VA: 0x413EED4
	internal int <GetPopMenuDataList>b__0(uint x, uint y) { }

	// RVA: 0x413EF6C Offset: 0x413EF6C VA: 0x413EF6C
	internal void <GetPopMenuDataList>b__1(object obj) { }

	// RVA: 0x413F060 Offset: 0x413F060 VA: 0x413F060
	internal void <GetPopMenuDataList>b__2(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_0 // TypeDefIndex: 23840
{

	// Fields
	public UIWeaponSkinCustomPopWndController <>4__this; // 0x10
	public WeaponSkinData skinData; // 0x18

	// Methods

	// RVA: 0x413B224 Offset: 0x413B224 VA: 0x413B224
	public void .ctor() { }

	// RVA: 0x413F154 Offset: 0x413F154 VA: 0x413F154
	internal void <OnAppearanceItemClick>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_0 // TypeDefIndex: 23841
{

	// Fields
	public UIWeaponSkinCustomPopWndController <>4__this; // 0x10
	public CSSharedItemData item_data; // 0x18
	public List<ResourceID> res_list; // 0x20

	// Methods

	// RVA: 0x413DBB8 Offset: 0x413DBB8 VA: 0x413DBB8
	public void .ctor() { }

	// RVA: 0x413F180 Offset: 0x413F180 VA: 0x413F180
	internal void <SetHotFixTextShow>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetWeapon>d__82 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23842
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWeaponSkinCustomPopWndController <>4__this; // 0x20
	private Quaternion <lerproate>5__2; // 0x28
	private float <time>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x413CDBC Offset: 0x413CDBC VA: 0x413CDBC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x413F52C Offset: 0x413F52C VA: 0x413F52C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x413F530 Offset: 0x413F530 VA: 0x413F530 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x413F6FC Offset: 0x413F6FC VA: 0x413F6FC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x413F704 Offset: 0x413F704 VA: 0x413F704 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x413F744 Offset: 0x413F744 VA: 0x413F744 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
