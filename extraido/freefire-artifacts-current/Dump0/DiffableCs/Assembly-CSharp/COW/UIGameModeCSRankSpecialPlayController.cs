// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameModeCSRankSpecialPlayController : UIBaseController, IUIModelDataChangeObserver, IGuideQueueContainer // TypeDefIndex: 20977
{

	// Fields
	private UIGameModeCSRankSpecialPlayView m_View; // 0xB0
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xB8
	private UIModelLadderMatch m_ModelLadderMatch; // 0xC0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC8
	private SpecialModeOpeningInfoDesc m_Desc; // 0xD0
	private GuideQueue m_GuideQueue; // 0xD8
	private const string CSSpecialMatchPlayerPrefKey1 = "CSSpecialGuide_1";
	private bool m_Collapsed; // 0xE0
	private uint m_ProtectTimes; // 0xE4
	private bool m_IsSelected; // 0xE8
	private bool m_IsSelectedOri; // 0xE9
	private uint m_DalayCall; // 0xEC
	private readonly List<UIGameModeGameplayAffixDetailsDropdownItemController> m_DropdownItems; // 0xF0

	// Methods

	// RVA: 0x334C0B0 Offset: 0x334C0B0 VA: 0x334C0B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x334C15C Offset: 0x334C15C VA: 0x334C15C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x334C80C Offset: 0x334C80C VA: 0x334C80C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x334C8EC Offset: 0x334C8EC VA: 0x334C8EC
	private void OnDisable() { }

	// RVA: 0x33499A4 Offset: 0x33499A4 VA: 0x33499A4
	public void SetData(SpecialModeOpeningInfoDesc desc) { }

	// RVA: 0x33487A4 Offset: 0x33487A4 VA: 0x33487A4
	public void AdjustPanelDepthWithBase(int dropdownBaseDepth) { }

	// RVA: 0x3348EEC Offset: 0x3348EEC VA: 0x3348EEC
	public void CollapseDropdown() { }

	// RVA: 0x334C3C4 Offset: 0x334C3C4 VA: 0x334C3C4
	private void SetupDefaultState() { }

	// RVA: 0x334CA88 Offset: 0x334CA88 VA: 0x334CA88
	private void RefreshUI() { }

	// RVA: 0x334CE38 Offset: 0x334CE38 VA: 0x334CE38
	private void RefreshSelectToggleState(bool displayNoInteract) { }

	// RVA: 0x334CF60 Offset: 0x334CF60 VA: 0x334CF60
	private void UpdateDropdownBtnWithDisplayState(bool displayNoInteract) { }

	// RVA: 0x334D060 Offset: 0x334D060 VA: 0x334D060
	private void RepopulateDropdownItems() { }

	// RVA: 0x334D7F0 Offset: 0x334D7F0 VA: 0x334D7F0
	private void StartTween(TweenPosition target1, TweenPosition target2, Transform pos1, Transform pos2, Transform pos3) { }

	// RVA: 0x334D9D0 Offset: 0x334D9D0 VA: 0x334D9D0
	private void RefreshProtectTimes() { }

	// RVA: 0x334DD84 Offset: 0x334DD84 VA: 0x334DD84
	private void RefreshScrollViewDragRegion() { }

	// RVA: 0x334CCB0 Offset: 0x334CCB0 VA: 0x334CCB0
	private void CollapseExpandDropdownInternal(bool collapse) { }

	// RVA: 0x334DE4C Offset: 0x334DE4C VA: 0x334DE4C
	private void SpecialPlayBtnClick() { }

	// RVA: 0x334DF0C Offset: 0x334DF0C VA: 0x334DF0C
	private void OnDropdownBtnClick() { }

	// RVA: 0x334DF78 Offset: 0x334DF78 VA: 0x334DF78
	private void OnScrollViewDragRegionBtnClick() { }

	// RVA: 0x334C614 Offset: 0x334C614 VA: 0x334C614
	private void AddEventDelegates() { }

	// RVA: 0x334E194 Offset: 0x334E194 VA: 0x334E194 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x334E220 Offset: 0x334E220 VA: 0x334E220 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x334D668 Offset: 0x334D668 VA: 0x334D668
	private void StartGuide() { }

	// RVA: 0x334E328 Offset: 0x334E328 VA: 0x334E328 Slot: 58
	public bool IsAvailable() { }

	// RVA: 0x334E404 Offset: 0x334E404 VA: 0x334E404 Slot: 59
	public bool IsStepAvailable(string stepKey, out UIWidget targetWidget, out UIButton finishButton) { }

	// RVA: 0x334E520 Offset: 0x334E520 VA: 0x334E520 Slot: 60
	public GameObject GetGuideMask() { }

	// RVA: 0x334E590 Offset: 0x334E590 VA: 0x334E590 Slot: 61
	public UICommonGuideController OpenGuideController(string stepKey) { }

	// RVA: 0x334E680 Offset: 0x334E680 VA: 0x334E680
	public void .ctor() { }

	// RVA: 0x334E738 Offset: 0x334E738 VA: 0x334E738
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x334E740 Offset: 0x334E740 VA: 0x334E740
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 20976
{

	// Fields
	public bool flag; // 0x10
	public TweenPosition target1; // 0x18
	public Transform pos2; // 0x20
	public Transform pos1; // 0x28
	public TweenPosition target2; // 0x30
	public Transform pos3; // 0x38

	// Methods

	// RVA: 0x334D9C8 Offset: 0x334D9C8 VA: 0x334D9C8
	public void .ctor() { }

	// RVA: 0x334E748 Offset: 0x334E748 VA: 0x334E748
	internal void <StartTween>b__0() { }
}
