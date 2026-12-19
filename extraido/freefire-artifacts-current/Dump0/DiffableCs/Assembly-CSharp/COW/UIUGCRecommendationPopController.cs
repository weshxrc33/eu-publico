// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCRecommendationPopController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23764
{

	// Fields
	private UIUGCRecommendationPopView m_View; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	private UIUGCRecommendationPopController.ERecommendationSrc m_Src; // 0x100
	private string m_FromInfo; // 0x108
	private List<UISceneEditRecommendMapItemController> m_CachedSelfdomMapItemList; // 0x110
	private List<UIUGCRecommendationPopMapSlotController> m_CachedUnifiedMapSlotList; // 0x118
	private int CDNTextureHeight; // 0x120
	private float DescOrginalPosY; // 0x124
	public Action<SceneEditSlotInfo> OnClickMap; // 0x128

	// Methods

	// RVA: 0x40F2EB0 Offset: 0x40F2EB0 VA: 0x40F2EB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x40F2F5C Offset: 0x40F2F5C VA: 0x40F2F5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40E9D24 Offset: 0x40E9D24 VA: 0x40E9D24
	public void SetViewData(UIUGCRecommendationPopController.ERecommendationSrc src, WorkshopEditorChoiceDesc desc, List<UISceneEditRecommendationItemInfo> infos, string fromInfo) { }

	// RVA: 0x40F3388 Offset: 0x40F3388 VA: 0x40F3388
	private void ProcessEditorChoiceRec(WorkshopEditorChoiceDesc desc) { }

	// RVA: 0x40F38B8 Offset: 0x40F38B8 VA: 0x40F38B8
	private void ProcessHot() { }

	// RVA: 0x40F3FB8 Offset: 0x40F3FB8 VA: 0x40F3FB8
	private void ProcessExternalNewPlayer(WorkshopEditorChoiceDesc desc, List<UISceneEditRecommendationItemInfo> infos) { }

	// RVA: 0x40F3C4C Offset: 0x40F3C4C VA: 0x40F3C4C
	private void ProcessExternalDisplay(WorkshopEditorChoiceDesc desc, List<UISceneEditRecommendationItemInfo> infos) { }

	// RVA: 0x40F3BE0 Offset: 0x40F3BE0 VA: 0x40F3BE0
	private void ProcessSelfdomRec() { }

	[IteratorStateMachine]
	// RVA: 0x40F450C Offset: 0x40F450C VA: 0x40F450C
	private IEnumerator Reposition() { }

	// RVA: 0x40F45E8 Offset: 0x40F45E8 VA: 0x40F45E8
	private void OnBlackBGClick() { }

	// RVA: 0x40F464C Offset: 0x40F464C VA: 0x40F464C
	private void OnRecomRefreshBtnClick() { }

	// RVA: 0x40F46F4 Offset: 0x40F46F4 VA: 0x40F46F4
	private void RefreshEditorChoiceItems(List<WorkshopEditorChoiceInfo> data) { }

	// RVA: 0x40F4A14 Offset: 0x40F4A14 VA: 0x40F4A14
	private void RefreshSelfdomRecommendMapItems(List<WorkshopPersonalRecommendationInfo> mapDataList) { }

	// RVA: 0x40F4D24 Offset: 0x40F4D24 VA: 0x40F4D24 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40F502C Offset: 0x40F502C VA: 0x40F502C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40F50BC Offset: 0x40F50BC VA: 0x40F50BC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40F519C Offset: 0x40F519C VA: 0x40F519C
	private void <OnUIInit>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x40F51C8 Offset: 0x40F51C8 VA: 0x40F51C8
	private void <ProcessEditorChoiceRec>b__13_0() { }

	// RVA: 0x40F52BC Offset: 0x40F52BC VA: 0x40F52BC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERecommendationSrc // TypeDefIndex: 23762
{

	// Fields
	public int value__; // 0x0
	public const UIUGCRecommendationPopController.ERecommendationSrc EEditorMainRec = 0;
	public const UIUGCRecommendationPopController.ERecommendationSrc EEditorSideRec = 1;
	public const UIUGCRecommendationPopController.ERecommendationSrc EHot = 2;
	public const UIUGCRecommendationPopController.ERecommendationSrc ESelfdom = 3;
	public const UIUGCRecommendationPopController.ERecommendationSrc EExternalDisplay = 4;
	public const UIUGCRecommendationPopController.ERecommendationSrc EExternalNewPlayer = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Reposition>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23763
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCRecommendationPopController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x40F45BC Offset: 0x40F45BC VA: 0x40F45BC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x40F52C4 Offset: 0x40F52C4 VA: 0x40F52C4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x40F52C8 Offset: 0x40F52C8 VA: 0x40F52C8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40F543C Offset: 0x40F543C VA: 0x40F543C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40F5444 Offset: 0x40F5444 VA: 0x40F5444 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x40F5484 Offset: 0x40F5484 VA: 0x40F5484 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
