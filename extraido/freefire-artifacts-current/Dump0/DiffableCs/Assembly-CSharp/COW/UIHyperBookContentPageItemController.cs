// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHyperBookContentPageItemController : UIBaseController // TypeDefIndex: 17075
{

	// Fields
	private const string COMMON_PAGE_COLLECTION_BG_NAME = "FF_UI_HyperBook_Frame";
	private const string HIDDEN_PAGE_COLLECTION_BG_NAME = "FF_UI_HyperBook_Frame_Hidden";
	private const string HIDDEN_PAGE_BUBBLE_NAME = "T_36_JH_WS_PRICELIMIT";
	private const string COMMON_PAGE_LABEL_COLOR_STR = "#A5EFFF";
	private const string GRAY_PAGE_LABEL_COLOR_STR = "#939393";
	private const string HIDDEN_PAGE_LABEL_COLOR_STR = "#D15E26";
	private const float COLLECTION_BG_WITH_MASK_ALPHA = 0.4;
	private const float COLLECTION_BG_NORMAL_ALPHA = 1;
	private const float PROGRESS_BAR_UPDATE_DURATION = 0.7;
	private static readonly Vector2Int WEAPON_SPRITE_SIZE; // 0x0
	private static readonly Vector3 WEAPON_SPRITE_EULER_ANGLES; // 0x8
	private uint m_BookID; // 0xAC
	private int m_PageIdx; // 0xB0
	private float m_ProgressBarTargetValue; // 0xB4
	private Color m_CommonPageLabelColor; // 0xB8
	private Color m_GrayPageLabelColor; // 0xC8
	private Color m_HiddenPageLabelColor; // 0xD8
	private Coroutine m_ProgressBarValueUpdateCoroutine; // 0xE8
	private CollectionBookItemDesc m_PageItemDesc; // 0xF0
	private UIHyperBookContentPageItemView m_View; // 0xF8
	private HyperBookHiddenPageData m_HiddenPageData; // 0x100
	private bool m_IsBigReward; // 0x108

	// Properties
	private bool IsSetup { get; }
	private bool IsBigReward { get; set; }
	private bool IsProgressBarShown { get; }

	// Methods

	// RVA: 0x2086088 Offset: 0x2086088 VA: 0x2086088
	private bool get_IsSetup() { }

	// RVA: 0x2086108 Offset: 0x2086108 VA: 0x2086108
	private void set_IsBigReward(bool value) { }

	// RVA: 0x20861D4 Offset: 0x20861D4 VA: 0x20861D4
	private bool get_IsBigReward() { }

	// RVA: 0x2086234 Offset: 0x2086234 VA: 0x2086234
	private bool get_IsProgressBarShown() { }

	// RVA: 0x208635C Offset: 0x208635C VA: 0x208635C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2086408 Offset: 0x2086408 VA: 0x2086408 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2086A8C Offset: 0x2086A8C VA: 0x2086A8C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2086798 Offset: 0x2086798 VA: 0x2086798
	private void SetupDefaultState() { }

	// RVA: 0x20869A0 Offset: 0x20869A0 VA: 0x20869A0
	private void SetupItemView() { }

	// RVA: 0x2086B24 Offset: 0x2086B24 VA: 0x2086B24
	private void LoadStaticContent() { }

	// RVA: 0x2086E7C Offset: 0x2086E7C VA: 0x2086E7C
	private void RefreshDynamicContent(bool playAnim = false) { }

	// RVA: 0x20882B4 Offset: 0x20882B4 VA: 0x20882B4
	private void OnSelectBtnClick() { }

	// RVA: 0x2086694 Offset: 0x2086694 VA: 0x2086694
	private void AddEventDelegate() { }

	// RVA: 0x20888F0 Offset: 0x20888F0 VA: 0x20888F0
	private CollectionBookItemDesc GetPageItemDesc() { }

	// RVA: 0x20875EC Offset: 0x20875EC VA: 0x20875EC
	private float GetPageItemProgressValue() { }

	// RVA: 0x2087CA4 Offset: 0x2087CA4 VA: 0x2087CA4
	private Color GetPageIdxLabelColor(bool lightColor) { }

	// RVA: 0x2088A90 Offset: 0x2088A90 VA: 0x2088A90
	private void SetProgressBarValueInternal(float value) { }

	[IteratorStateMachine]
	// RVA: 0x2088BB0 Offset: 0x2088BB0 VA: 0x2088BB0
	private IEnumerator PlayProgressVarValueUpdateCoroutine(float value) { }

	// RVA: 0x20878AC Offset: 0x20878AC VA: 0x20878AC
	private void SetProgressBarValueIfShown(float value, bool playAnim) { }

	// RVA: 0x20865B0 Offset: 0x20865B0 VA: 0x20865B0
	private void PrepareColor() { }

	// RVA: 0x2087004 Offset: 0x2087004 VA: 0x2087004
	private void RefreshCollectionIcon() { }

	// RVA: 0x2087398 Offset: 0x2087398 VA: 0x2087398
	private bool IsMaskNeedShow() { }

	// RVA: 0x2088078 Offset: 0x2088078 VA: 0x2088078
	private bool IsHeadBubbleNeedShow() { }

	// RVA: 0x2087D94 Offset: 0x2087D94 VA: 0x2087D94
	private bool IsTipsNeedShow() { }

	// RVA: 0x2087AC4 Offset: 0x2087AC4 VA: 0x2087AC4
	private bool IsLabelColorLight() { }

	// RVA: 0x207F604 Offset: 0x207F604 VA: 0x207F604
	public void RefreshContent() { }

	// RVA: 0x207F668 Offset: 0x207F668 VA: 0x207F668
	public void SetViewData(uint bookID, int pageIdx) { }

	// RVA: 0x2082AA0 Offset: 0x2082AA0 VA: 0x2082AA0
	public void OnSelect() { }

	// RVA: 0x20829F0 Offset: 0x20829F0 VA: 0x20829F0
	public void OnCancelSelect() { }

	// RVA: 0x2088CA4 Offset: 0x2088CA4 VA: 0x2088CA4
	private void NeedShowGuide() { }

	// RVA: 0x208904C Offset: 0x208904C VA: 0x208904C
	public void .ctor() { }

	// RVA: 0x20890E4 Offset: 0x20890E4 VA: 0x20890E4
	private static void .cctor() { }

	// RVA: 0x208914C Offset: 0x208914C VA: 0x208914C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2089154 Offset: 0x2089154 VA: 0x2089154
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressVarValueUpdateCoroutine>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17074
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHyperBookContentPageItemController <>4__this; // 0x20
	public float value; // 0x28
	private float <pass>5__2; // 0x2C
	private float <baseValue>5__3; // 0x30
	private float <deltaValue>5__4; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2088C78 Offset: 0x2088C78 VA: 0x2088C78
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x208915C Offset: 0x208915C VA: 0x208915C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2089160 Offset: 0x2089160 VA: 0x2089160 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2089270 Offset: 0x2089270 VA: 0x2089270 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2089278 Offset: 0x2089278 VA: 0x2089278 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x20892B8 Offset: 0x20892B8 VA: 0x20892B8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
