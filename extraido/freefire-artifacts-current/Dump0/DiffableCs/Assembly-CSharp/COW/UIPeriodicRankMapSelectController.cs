// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPeriodicRankMapSelectController : UIBaseController, IEasyList // TypeDefIndex: 22951
{

	// Fields
	private UIPeriodicRankMapSelectView m_View; // 0xB0
	private UIModelPeriodicLadderMatch m_Model; // 0xB8
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xC0
	private uint m_CurrentSelectConfigID; // 0xC8
	private bool m_IsForceRandom; // 0xCC
	private uint m_CurrentSeasonGameMode; // 0xD0
	private string m_RankKey; // 0xD8
	private List<UICommonGuideController> m_GuideController; // 0xE0
	private Dictionary<uint, bool> m_PeriodicMapSelectDict; // 0xE8
	private List<uint> m_AnimDelayCalls; // 0xF0

	// Methods

	// RVA: 0x3D404D8 Offset: 0x3D404D8 VA: 0x3D404D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D40584 Offset: 0x3D40584 VA: 0x3D40584 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D409CC Offset: 0x3D409CC VA: 0x3D409CC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D40B90 Offset: 0x3D40B90 VA: 0x3D40B90
	public void SetViewData() { }

	// RVA: 0x3D41764 Offset: 0x3D41764 VA: 0x3D41764
	private void ShowMapItemAnim() { }

	// RVA: 0x3D41E10 Offset: 0x3D41E10 VA: 0x3D41E10
	private void ClearDelayCalls() { }

	// RVA: 0x3D41F5C Offset: 0x3D41F5C VA: 0x3D41F5C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3D421E0 Offset: 0x3D421E0 VA: 0x3D421E0
	private void OnPeriodicLadderMapSelectChanged(UiPeriodicLadderMapSelectChangedContext param) { }

	// RVA: 0x3D42300 Offset: 0x3D42300 VA: 0x3D42300
	private void OnPeriodicLadderMapSelectRefresh() { }

	// RVA: 0x3D41284 Offset: 0x3D41284 VA: 0x3D41284
	private void DataChanged() { }

	// RVA: 0x3D4104C Offset: 0x3D4104C VA: 0x3D4104C
	private void RefreshList(List<MapOpeningInfo> mapList, bool keep_page = false) { }

	// RVA: 0x3D42508 Offset: 0x3D42508 VA: 0x3D42508 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3D425E8 Offset: 0x3D425E8 VA: 0x3D425E8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3D42658 Offset: 0x3D42658 VA: 0x3D42658
	private void OnConfirmButtonClick() { }

	// RVA: 0x3D429C0 Offset: 0x3D429C0 VA: 0x3D429C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D42B20 Offset: 0x3D42B20 VA: 0x3D42B20
	private void <ShowMapItemAnim>b__14_1() { }

	[CompilerGenerated]
	// RVA: 0x3D42B4C Offset: 0x3D42B4C VA: 0x3D42B4C
	private void <OnVisibilityChanged>b__16_0() { }

	// RVA: 0x3D42BE8 Offset: 0x3D42BE8 VA: 0x3D42BE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D42BF0 Offset: 0x3D42BF0 VA: 0x3D42BF0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D42BF8 Offset: 0x3D42BF8 VA: 0x3D42BF8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22949
{

	// Fields
	public static readonly UIPeriodicRankMapSelectController.<>c <>9; // 0x0
	public static Comparison<UIPeriodicRankMapSelectItemController> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x3D42C00 Offset: 0x3D42C00 VA: 0x3D42C00
	private static void .cctor() { }

	// RVA: 0x3D42C64 Offset: 0x3D42C64 VA: 0x3D42C64
	public void .ctor() { }

	// RVA: 0x3D42C6C Offset: 0x3D42C6C VA: 0x3D42C6C
	internal int <ShowMapItemAnim>b__14_0(UIPeriodicRankMapSelectItemController x, UIPeriodicRankMapSelectItemController y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 22950
{

	// Fields
	public UIPeriodicRankMapSelectItemController item; // 0x10

	// Methods

	// RVA: 0x3D41DC8 Offset: 0x3D41DC8 VA: 0x3D41DC8
	public void .ctor() { }

	// RVA: 0x3D42CA8 Offset: 0x3D42CA8 VA: 0x3D42CA8
	internal void <ShowMapItemAnim>b__2() { }
}
