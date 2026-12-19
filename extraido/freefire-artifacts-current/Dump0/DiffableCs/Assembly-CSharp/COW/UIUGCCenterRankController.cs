// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCenterRankController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18908
{

	// Fields
	public Action OnSwipeToNext; // 0xB0
	private UIUGCCenterRankView m_View; // 0xB8
	private UIModelSceneEdit m_Model; // 0xC0
	private List<WaterfallPoolData> m_PoolDataList; // 0xC8
	private bool[] m_PoolLoaded; // 0xD0
	private bool m_SwipeTriggered; // 0xD8
	private Dictionary<int, int> m_ConfigIdToItemIndex; // 0xE0
	private const int RequestCountPerRank = 8;
	private const int CheckCountPerRank = 4;
	private const int RankItemWidth = 1190;
	private const int RankItemHeight = 252;
	private const int RankPlaceholderFullHeight = 610;
	private int m_NeedScrollToConfigId; // 0xE8
	private bool m_NeedRestore; // 0xEC

	// Methods

	// RVA: 0x2948AB0 Offset: 0x2948AB0 VA: 0x2948AB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2948B64 Offset: 0x2948B64 VA: 0x2948B64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29497BC Offset: 0x29497BC VA: 0x29497BC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2949220 Offset: 0x2949220 VA: 0x2949220
	private void InitRankData() { }

	// RVA: 0x2949B08 Offset: 0x2949B08 VA: 0x2949B08
	private bool IsAllPoolsLoaded() { }

	// RVA: 0x2949A2C Offset: 0x2949A2C VA: 0x2949A2C
	private void ShowEmptyPlaceholder() { }

	// RVA: 0x2948E44 Offset: 0x2948E44 VA: 0x2948E44
	private void InitTable2Templates() { }

	// RVA: 0x2949BB4 Offset: 0x2949BB4 VA: 0x2949BB4
	private void RefreshRankTable2() { }

	// RVA: 0x294A7DC Offset: 0x294A7DC VA: 0x294A7DC
	private void MarkFirstScreenImportant() { }

	// RVA: 0x294A304 Offset: 0x294A304 VA: 0x294A304
	private void AddRankPlaceholder(int rankItemCount) { }

	// RVA: 0x294AA1C Offset: 0x294AA1C VA: 0x294AA1C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x294AC88 Offset: 0x294AC88 VA: 0x294AC88 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2948F78 Offset: 0x2948F78 VA: 0x2948F78
	private void BindScrollView() { }

	// RVA: 0x294AD18 Offset: 0x294AD18 VA: 0x294AD18
	private float GetScrollViewBottomDelta(UIScrollView scrollView) { }

	// RVA: 0x2949870 Offset: 0x2949870 VA: 0x2949870
	private void ResetScrollViewMotion() { }

	// RVA: 0x2940074 Offset: 0x2940074 VA: 0x2940074
	public void ScrollToItemById(int configId) { }

	// RVA: 0x294A6C8 Offset: 0x294A6C8 VA: 0x294A6C8
	private void DoScrollToItemById() { }

	// RVA: 0x294AE40 Offset: 0x294AE40 VA: 0x294AE40
	private void OnUserDragStarted() { }

	// RVA: 0x293DBF8 Offset: 0x293DBF8 VA: 0x293DBF8
	public void StoreBeforeClose() { }

	// RVA: 0x294000C Offset: 0x294000C VA: 0x294000C
	public void RestoreWhenOpen() { }

	// RVA: 0x294A444 Offset: 0x294A444 VA: 0x294A444
	private void DoRestore() { }

	// RVA: 0x294AEA8 Offset: 0x294AEA8 VA: 0x294AEA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x294AFC0 Offset: 0x294AFC0 VA: 0x294AFC0
	private UITable2.IUITable2Item <InitTable2Templates>b__19_0() { }

	[CompilerGenerated]
	// RVA: 0x294B074 Offset: 0x294B074 VA: 0x294B074
	private UITable2.IUITable2Item <InitTable2Templates>b__19_1() { }

	[CompilerGenerated]
	// RVA: 0x294B128 Offset: 0x294B128 VA: 0x294B128
	private void <BindScrollView>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x294B270 Offset: 0x294B270 VA: 0x294B270
	private void <BindScrollView>b__25_1() { }

	[CompilerGenerated]
	// RVA: 0x294B3C8 Offset: 0x294B3C8 VA: 0x294B3C8
	private void <BindScrollView>b__25_2() { }

	// RVA: 0x294B44C Offset: 0x294B44C VA: 0x294B44C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x294B454 Offset: 0x294B454 VA: 0x294B454
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TemplateType // TypeDefIndex: 18906
{

	// Fields
	public int value__; // 0x0
	public const UIUGCCenterRankController.TemplateType RankItem = 0;
	public const UIUGCCenterRankController.TemplateType RankPlaceholder = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18907
{

	// Fields
	public static readonly UIUGCCenterRankController.<>c <>9; // 0x0
	public static Comparison<WorkshopLeaderboardConfigDesc> <>9__16_0; // 0x8

	// Methods

	// RVA: 0x294B45C Offset: 0x294B45C VA: 0x294B45C
	private static void .cctor() { }

	// RVA: 0x294B4C0 Offset: 0x294B4C0 VA: 0x294B4C0
	public void .ctor() { }

	// RVA: 0x294B4C8 Offset: 0x294B4C8 VA: 0x294B4C8
	internal int <InitRankData>b__16_0(WorkshopLeaderboardConfigDesc a, WorkshopLeaderboardConfigDesc b) { }
}
