// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 16510
{

	// Fields
	private const int MAX_TAB_NUM_IN_GRID = 6;
	private UIDrawShopView m_View; // 0x150
	private UIModelDrawShop m_ModelDrawShop; // 0x158
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x160
	private UIModelInventory m_ModelInventory; // 0x168
	private UIModelPrime m_ModelPrime; // 0x170
	private UIModelBooyahPass m_ModelBooyahPass; // 0x178
	private bool m_AudioScopeEntered; // 0x180
	private int m_SelectedTabIdx; // 0x184
	private int m_LastSelectedTabIdx; // 0x188
	private List<UIDrawShopTabItemController> m_TabCtrlList; // 0x190
	private uint m_CurrentChestId; // 0x198
	private UIDrawShopContentBaseController m_CurContent; // 0x1A0
	private Dictionary<int, UIDrawShopContentBaseController> m_ContentCache; // 0x1A8
	private UIDrawShopPreviewManager m_PreviewManager; // 0x1B0
	private bool m_IsPlayingAnimation; // 0x1B8
	private float m_AnimPlayTime; // 0x1BC
	private bool m_HasPlayedTabInAnim; // 0x1C0
	private bool m_ForbidEsc; // 0x1C1
	private int m_NavigationTargetDrawShopId; // 0x1C4
	private uint m_NavigationTargetItemId; // 0x1C8
	private bool m_IsAchorManuallyUpdated; // 0x1CC
	public static List<Type> InterestedModel; // 0x0

	// Methods

	// RVA: 0x1DEF8E0 Offset: 0x1DEF8E0 VA: 0x1DEF8E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DEF98C Offset: 0x1DEF98C VA: 0x1DEF98C
	public static void BeforeInit() { }

	// RVA: 0x1DEFB84 Offset: 0x1DEFB84 VA: 0x1DEFB84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DF0468 Offset: 0x1DF0468 VA: 0x1DF0468 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1DF0714 Offset: 0x1DF0714 VA: 0x1DF0714 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1DF0828 Offset: 0x1DF0828 VA: 0x1DF0828 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x1DEFDEC Offset: 0x1DEFDEC VA: 0x1DEFDEC
	private void EnterAudioScope() { }

	// RVA: 0x1DF07B4 Offset: 0x1DF07B4 VA: 0x1DF07B4
	private void ExitAudioScope() { }

	// RVA: 0x1DF08C8 Offset: 0x1DF08C8 VA: 0x1DF08C8
	private void Update() { }

	// RVA: 0x1DEFE60 Offset: 0x1DEFE60 VA: 0x1DEFE60
	private void InitModels() { }

	// RVA: 0x1DF0054 Offset: 0x1DF0054 VA: 0x1DF0054
	private void RegisterEvents() { }

	// RVA: 0x1DF0358 Offset: 0x1DF0358 VA: 0x1DF0358
	private void InitPreviewManager() { }

	// RVA: 0x1DF0948 Offset: 0x1DF0948 VA: 0x1DF0948 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1DF0E9C Offset: 0x1DF0E9C VA: 0x1DF0E9C
	private void RefreshAllUI() { }

	// RVA: 0x1DF1A9C Offset: 0x1DF1A9C VA: 0x1DF1A9C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1DF1BC4 Offset: 0x1DF1BC4 VA: 0x1DF1BC4 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x1DF0D10 Offset: 0x1DF0D10 VA: 0x1DF0D10
	private void ParseNavigationParams(UINavigationData navigationData) { }

	// RVA: 0x1DF0F40 Offset: 0x1DF0F40 VA: 0x1DF0F40
	private void InitTabs() { }

	// RVA: 0x1DF1C1C Offset: 0x1DF1C1C VA: 0x1DF1C1C
	public void OnTabClick(int tabIndex, bool forceRefresh = false) { }

	// RVA: 0x1DF20A4 Offset: 0x1DF20A4 VA: 0x1DF20A4
	private void RefreshTabState() { }

	// RVA: 0x1DF218C Offset: 0x1DF218C VA: 0x1DF218C
	private void ScrollTabToSelected() { }

	[IteratorStateMachine]
	// RVA: 0x1DF22C8 Offset: 0x1DF22C8 VA: 0x1DF22C8
	private IEnumerator DelayScrollToSelectedTab() { }

	// RVA: 0x1DF2374 Offset: 0x1DF2374 VA: 0x1DF2374
	public void RefreshAllTabs() { }

	// RVA: 0x1DEE724 Offset: 0x1DEE724 VA: 0x1DEE724
	public void RebuildTabsKeepSelection() { }

	// RVA: 0x1DF1374 Offset: 0x1DF1374 VA: 0x1DF1374
	private int GetDefaultTabIndex() { }

	// RVA: 0x1DF1270 Offset: 0x1DF1270 VA: 0x1DF1270
	private int ConvertIdToTabIndex(int id) { }

	// RVA: 0x1DF1F74 Offset: 0x1DF1F74 VA: 0x1DF1F74
	private uint ConvertTabIndexToId(int tabIndex) { }

	// RVA: 0x1DF2514 Offset: 0x1DF2514 VA: 0x1DF2514
	public void SetSelectedTab(int tabIndex) { }

	// RVA: 0x1DF25F8 Offset: 0x1DF25F8 VA: 0x1DF25F8
	public uint GetCurrentChestId() { }

	// RVA: 0x1DF148C Offset: 0x1DF148C VA: 0x1DF148C
	private void RefreshCurrentScene() { }

	// RVA: 0x1DF27A4 Offset: 0x1DF27A4 VA: 0x1DF27A4
	private UIDrawShopContentBaseController GetOrCreateContentByChestId(uint chestId) { }

	// RVA: 0x1DF3524 Offset: 0x1DF3524 VA: 0x1DF3524
	private UIDrawShopContentBaseController CreateContentByShopType(UIModelDrawShop.EDrawShopType shopType, uint chestId) { }

	// RVA: 0x1DF33DC Offset: 0x1DF33DC VA: 0x1DF33DC
	private UIModelDrawShop.EDrawShopCachedContentType GetCachedContentType(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x1DF3970 Offset: 0x1DF3970 VA: 0x1DF3970
	private UIModelDrawShop.EDrawShopCachedContentType GetCachedTokenWheelContentType(uint chestId) { }

	// RVA: 0x1DF3824 Offset: 0x1DF3824 VA: 0x1DF3824
	private UIDrawShopContentBaseController CreateTokenWheelContent(uint chestId) { }

	// RVA: 0x1DF268C Offset: 0x1DF268C VA: 0x1DF268C
	private void CloseCurrentContent() { }

	// RVA: 0x1DF3A04 Offset: 0x1DF3A04 VA: 0x1DF3A04 Slot: 106
	protected override void OnTempHidePreview() { }

	// RVA: 0x1DF3B04 Offset: 0x1DF3B04 VA: 0x1DF3B04 Slot: 107
	protected override void OnRecoverPreview() { }

	// RVA: 0x1DF3C04 Offset: 0x1DF3C04 VA: 0x1DF3C04 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x1DF04F8 Offset: 0x1DF04F8 VA: 0x1DF04F8
	private void ClearContentCache() { }

	// RVA: 0x1DF2950 Offset: 0x1DF2950 VA: 0x1DF2950
	public void RefreshBackground(string bgUrl = "", string bgVFX = "", string bgVFXPos = "", string bgVFXScale = "") { }

	// RVA: 0x1DF40E0 Offset: 0x1DF40E0 VA: 0x1DF40E0
	private Vector3 ParseBgEffectVector(string valueStr) { }

	// RVA: 0x1DF4250 Offset: 0x1DF4250 VA: 0x1DF4250
	private void RefreshTopbar(uint id) { }

	// RVA: 0x1DF32EC Offset: 0x1DF32EC VA: 0x1DF32EC
	private void PlayTabInAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x1DF434C Offset: 0x1DF434C VA: 0x1DF434C
	private IEnumerator PlayTabInAnimationDelayed() { }

	// RVA: 0x1DEC830 Offset: 0x1DEC830 VA: 0x1DEC830
	public void SetAnimationState(bool isPlaying) { }

	// RVA: 0x1DF43F8 Offset: 0x1DF43F8 VA: 0x1DF43F8
	private void OnDrawAnimStart() { }

	// RVA: 0x1DF4458 Offset: 0x1DF4458 VA: 0x1DF4458
	private void OnDrawAnimEnd() { }

	// RVA: 0x1DF44B8 Offset: 0x1DF44B8 VA: 0x1DF44B8
	private void OnDrawAnimSkip() { }

	// RVA: 0x1DEC89C Offset: 0x1DEC89C VA: 0x1DEC89C
	public void SetSkipMaskVisible(bool drawAnimMask, bool fullScreenAnimMask) { }

	// RVA: 0x1DF4518 Offset: 0x1DF4518 VA: 0x1DF4518
	private void OnInterfaceMaskClick() { }

	// RVA: 0x1DF45FC Offset: 0x1DF45FC VA: 0x1DF45FC
	private void OnInterfaceContentMaskClick() { }

	// RVA: 0x1DEC9A8 Offset: 0x1DEC9A8 VA: 0x1DEC9A8
	public void OnAnimationComplete() { }

	// RVA: 0x1DF320C Offset: 0x1DF320C VA: 0x1DF320C
	private bool CurrentAnimationIsFullScreen() { }

	// RVA: 0x1DF2D40 Offset: 0x1DF2D40 VA: 0x1DF2D40
	private bool CheckNeedPlayAnimation() { }

	// RVA: 0x1DF4700 Offset: 0x1DF4700 VA: 0x1DF4700
	private void CheckForPlayAnimation(bool needShowAnim) { }

	// RVA: 0x1DF328C Offset: 0x1DF328C VA: 0x1DF328C
	private void HideViewOnPlayAnimation() { }

	// RVA: 0x1DF0B84 Offset: 0x1DF0B84 VA: 0x1DF0B84
	private void ShowViewOnOverAnimation() { }

	// RVA: 0x1DF480C Offset: 0x1DF480C VA: 0x1DF480C
	private void OnFullScreenAnimShowContent(UiGachaShowContentContext ctx) { }

	// RVA: 0x1DF2C54 Offset: 0x1DF2C54 VA: 0x1DF2C54
	private void RefreshAnimPlayBtnView() { }

	// RVA: 0x1DF486C Offset: 0x1DF486C VA: 0x1DF486C
	private void OnAnimPlayBtnClick() { }

	// RVA: 0x1DF4A34 Offset: 0x1DF4A34 VA: 0x1DF4A34
	public void RefreshPreviewScene(bool needSkipAnimation = false) { }

	[IDTag(0)]
	// RVA: 0x1DF4B34 Offset: 0x1DF4B34 VA: 0x1DF4B34
	public void ShowPreviewItem(uint itemId, bool skipAnim = false) { }

	[IDTag(1)]
	// RVA: 0x1DF4BC8 Offset: 0x1DF4BC8 VA: 0x1DF4BC8
	public void ShowPreviewItem(BaseItemInfo itemInfo, bool skipAnim = false, bool needSkipKillNotify = false, bool notShowAvatar = false) { }

	// RVA: 0x1DF2BDC Offset: 0x1DF2BDC VA: 0x1DF2BDC
	public void SetPreviewSceneBorder(UIWidget widget) { }

	// RVA: 0x1DF4C84 Offset: 0x1DF4C84 VA: 0x1DF4C84
	public void PlayPreviewAnimation() { }

	// RVA: 0x1DF4CF0 Offset: 0x1DF4CF0 VA: 0x1DF4CF0
	public bool HasPreviewAnimation() { }

	// RVA: 0x1DF4D5C Offset: 0x1DF4D5C VA: 0x1DF4D5C
	public bool IsPlayingFullScreenAnim() { }

	// RVA: 0x1DF4DC8 Offset: 0x1DF4DC8 VA: 0x1DF4DC8
	public void SetCurrentSceneShowType(UIDrawShopSceneShowType showType) { }

	// RVA: 0x1DF4E40 Offset: 0x1DF4E40 VA: 0x1DF4E40
	public UIDrawShopSceneShowType GetCurrentSceneShowType() { }

	// RVA: 0x1DF4EAC Offset: 0x1DF4EAC VA: 0x1DF4EAC Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1DF4FF0 Offset: 0x1DF4FF0 VA: 0x1DF4FF0 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1DF5938 Offset: 0x1DF5938 VA: 0x1DF5938
	public uint GetCurrentId() { }

	// RVA: 0x1DF5994 Offset: 0x1DF5994 VA: 0x1DF5994
	public bool IsPlayingAnimation() { }

	// RVA: 0x1DF59EC Offset: 0x1DF59EC VA: 0x1DF59EC
	public UIDrawShopPreviewManager GetPreviewManager() { }

	// RVA: 0x1DF5A44 Offset: 0x1DF5A44 VA: 0x1DF5A44
	public bool IsContentCoveredByPreviewPopWindow() { }

	// RVA: 0x1DF5AA0 Offset: 0x1DF5AA0 VA: 0x1DF5AA0 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x1DF5B00 Offset: 0x1DF5B00 VA: 0x1DF5B00
	public UIWidget GetPreviewBorder() { }

	// RVA: 0x1DF5B60 Offset: 0x1DF5B60 VA: 0x1DF5B60
	public UIWidget GetLimitedPreviewBorder() { }

	// RVA: 0x1DF5BC0 Offset: 0x1DF5BC0 VA: 0x1DF5BC0 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x1DF5CA8 Offset: 0x1DF5CA8 VA: 0x1DF5CA8 Slot: 99
	protected override FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x1DF5D3C Offset: 0x1DF5D3C VA: 0x1DF5D3C Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x1DF5FC4 Offset: 0x1DF5FC4 VA: 0x1DF5FC4
	private uint TabIdx2ChestID(int tabIdx) { }

	// RVA: 0x1DF603C Offset: 0x1DF603C VA: 0x1DF603C
	public void .ctor() { }

	// RVA: 0x1DF6130 Offset: 0x1DF6130 VA: 0x1DF6130
	private static void .cctor() { }

	// RVA: 0x1DF64E0 Offset: 0x1DF64E0 VA: 0x1DF64E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DF64E8 Offset: 0x1DF64E8 VA: 0x1DF64E8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1DF64F0 Offset: 0x1DF64F0 VA: 0x1DF64F0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1DF64F8 Offset: 0x1DF64F8 VA: 0x1DF64F8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x1DF6500 Offset: 0x1DF6500 VA: 0x1DF6500
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1DF6508 Offset: 0x1DF6508 VA: 0x1DF6508
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1DF6510 Offset: 0x1DF6510 VA: 0x1DF6510
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x1DF6518 Offset: 0x1DF6518 VA: 0x1DF6518
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x1DF6520 Offset: 0x1DF6520 VA: 0x1DF6520
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x1DF6528 Offset: 0x1DF6528 VA: 0x1DF6528
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x1DF6530 Offset: 0x1DF6530 VA: 0x1DF6530
	public FrontEndPreviewComponent <>iFixBaseProxy_GetFrontEndPreviewComponent() { }

	// RVA: 0x1DF6538 Offset: 0x1DF6538 VA: 0x1DF6538
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayScrollToSelectedTab>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16508
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDrawShopController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1DF6540 Offset: 0x1DF6540 VA: 0x1DF6540
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1DF656C Offset: 0x1DF656C VA: 0x1DF656C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1DF6570 Offset: 0x1DF6570 VA: 0x1DF6570 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1DF670C Offset: 0x1DF670C VA: 0x1DF670C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1DF6714 Offset: 0x1DF6714 VA: 0x1DF6714 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1DF6754 Offset: 0x1DF6754 VA: 0x1DF6754 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayTabInAnimationDelayed>d__67 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16509
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDrawShopController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1DF675C Offset: 0x1DF675C VA: 0x1DF675C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1DF6788 Offset: 0x1DF6788 VA: 0x1DF6788 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1DF678C Offset: 0x1DF678C VA: 0x1DF678C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1DF68B4 Offset: 0x1DF68B4 VA: 0x1DF68B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1DF68BC Offset: 0x1DF68BC VA: 0x1DF68BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1DF68FC Offset: 0x1DF68FC VA: 0x1DF68FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
