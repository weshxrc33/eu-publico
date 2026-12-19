// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameModeGameplayAffixDetailsDropdownController : UIBaseController // TypeDefIndex: 16768
{

	// Fields
	private const float m_EnterFromPreviewVfxDurationSecs = 5;
	private bool m_Collapsed; // 0xAA
	private NDBAPALGBFN m_GameMode; // 0xAC
	private JAOINJHFCPM m_MatchMode; // 0xB0
	private uint m_ProtectLabelCarouselDelayCall; // 0xB4
	private UIGameModeGameplayAffixDetailsDropdownView m_View; // 0xB8
	private VisualInstanceHolder m_EnterFromPreviewVfxHolder; // 0xC0
	private readonly List<UIGameModeGameplayAffixDetailsDropdownItemController> m_DropdownItems; // 0xC8

	// Methods

	// RVA: 0x1F28D5C Offset: 0x1F28D5C VA: 0x1F28D5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F28E08 Offset: 0x1F28E08 VA: 0x1F28E08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F294A4 Offset: 0x1F294A4 VA: 0x1F294A4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F295E0 Offset: 0x1F295E0 VA: 0x1F295E0
	private IFixTimeCarouselItem CarouselItemControllerGenerator(Transform carouselContainer) { }

	// RVA: 0x1F296C0 Offset: 0x1F296C0 VA: 0x1F296C0
	private void CollapseExpandDropdownInternal(bool collapse) { }

	// RVA: 0x1F28FA8 Offset: 0x1F28FA8 VA: 0x1F28FA8
	private void SetupDefaultState() { }

	// RVA: 0x1F299A4 Offset: 0x1F299A4 VA: 0x1F299A4
	private void SetProgressView() { }

	// RVA: 0x1F29A00 Offset: 0x1F29A00 VA: 0x1F29A00
	private void RefreshProgressView() { }

	// RVA: 0x1F29214 Offset: 0x1F29214 VA: 0x1F29214
	private void PrepareFixTimeCarousel() { }

	// RVA: 0x1F29AE4 Offset: 0x1F29AE4 VA: 0x1F29AE4
	private void PlayFixTimeCarousel(GameplayAffixEventData gameplayAffixEventData) { }

	// RVA: 0x1F29E84 Offset: 0x1F29E84 VA: 0x1F29E84
	private void RefreshTimeRange(GameplayAffixEventData gameplayAffixEventData) { }

	// RVA: 0x1F298DC Offset: 0x1F298DC VA: 0x1F298DC
	private void RefreshScrollViewDragRegion() { }

	// RVA: 0x1F2A0DC Offset: 0x1F2A0DC VA: 0x1F2A0DC
	private void Repopulate(GameplayAffixEventData gameplayAffixEventData) { }

	// RVA: 0x1F2A5F0 Offset: 0x1F2A5F0 VA: 0x1F2A5F0
	private void RefreshContentInternal() { }

	// RVA: 0x1F2955C Offset: 0x1F2955C VA: 0x1F2955C
	private void ReleaseAllVfxInstances() { }

	// RVA: 0x1F2AAA0 Offset: 0x1F2AAA0 VA: 0x1F2AAA0
	public void TryStopProtectLabelCarousel() { }

	// RVA: 0x1F2AB5C Offset: 0x1F2AB5C VA: 0x1F2AB5C
	private void StartProtectLabelCarouselTween(TweenPosition target1, TweenPosition target2, Transform pos1, Transform pos2, Transform pos3) { }

	// RVA: 0x1F2A8A4 Offset: 0x1F2A8A4 VA: 0x1F2A8A4
	private void RefreshProtectLabelCarousel() { }

	// RVA: 0x1F2934C Offset: 0x1F2934C VA: 0x1F2934C
	private void AddEventDelegates() { }

	// RVA: 0x1F2AD3C Offset: 0x1F2AD3C VA: 0x1F2AD3C
	private void OnScrollViewDragRegionBtnClick() { }

	// RVA: 0x1F2AEC0 Offset: 0x1F2AEC0 VA: 0x1F2AEC0
	private void OnDropdownBtnClick() { }

	// RVA: 0x1F2AF2C Offset: 0x1F2AF2C VA: 0x1F2AF2C
	public void AdjustPanelDepthWithBase(int dropdownBaseDepth) { }

	// RVA: 0x1F2B00C Offset: 0x1F2B00C VA: 0x1F2B00C
	public void SetViewData(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x1F2B0F8 Offset: 0x1F2B0F8 VA: 0x1F2B0F8
	public void RefreshContent() { }

	// RVA: 0x1F2B158 Offset: 0x1F2B158 VA: 0x1F2B158
	public void CollapseDropdown() { }

	// RVA: 0x1F2B1BC Offset: 0x1F2B1BC VA: 0x1F2B1BC
	public void PlayEnterFromPreviewEffect() { }

	// RVA: 0x1F2B360 Offset: 0x1F2B360 VA: 0x1F2B360
	public void .ctor() { }

	// RVA: 0x1F2B418 Offset: 0x1F2B418 VA: 0x1F2B418
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F2B420 Offset: 0x1F2B420 VA: 0x1F2B420
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 16767
{

	// Fields
	public bool flag; // 0x10
	public TweenPosition target1; // 0x18
	public Transform pos2; // 0x20
	public Transform pos1; // 0x28
	public TweenPosition target2; // 0x30
	public Transform pos3; // 0x38

	// Methods

	// RVA: 0x1F2AD34 Offset: 0x1F2AD34 VA: 0x1F2AD34
	public void .ctor() { }

	// RVA: 0x1F2B428 Offset: 0x1F2B428 VA: 0x1F2B428
	internal void <StartProtectLabelCarouselTween>b__0() { }
}
