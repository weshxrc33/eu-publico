// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_GlobalProgress_MissionPopupWndController : UIBigEvent_Template_MissionPopupWndBaseController // TypeDefIndex: 14801
{

	// Fields
	private UIBigEvent_GlobalProgress_MissionPopupWndView m_View; // 0x188
	protected UIModelActivity m_UIModelModelActivity; // 0x190
	private List<UIBaseController> m_ListControllers; // 0x198
	private List<UIBigEvent_GlobalProgress_Mission2Data> m_MissionDescList; // 0x1A0
	private uint m_CloseDelayCallID; // 0x1A8
	private int m_UseAsyncCnt; // 0x1AC
	private bool waitCreateMission; // 0x1B0
	private Queue<UIBigEvent_GlobalProgress_Mission2Data> m_CreateMissionDescList; // 0x1B8

	// Properties
	protected override UICommonRewardWndController.WndStyleEnum WndStyle { get; }

	// Methods

	// RVA: 0x173F450 Offset: 0x173F450 VA: 0x173F450
	public static ResourceID GetResourceID() { }

	// RVA: 0x173F4F4 Offset: 0x173F4F4 VA: 0x173F4F4 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x173F54C Offset: 0x173F54C VA: 0x173F54C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x173FCD8 Offset: 0x173FCD8 VA: 0x173FCD8
	protected void OnClickCloseBtn() { }

	// RVA: 0x173FF00 Offset: 0x173FF00 VA: 0x173FF00 Slot: 87
	protected override void OnClickAllClaimedBtn() { }

	// RVA: 0x17407BC Offset: 0x17407BC VA: 0x17407BC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1740930 Offset: 0x1740930 VA: 0x1740930 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x174121C Offset: 0x174121C VA: 0x174121C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1740B68 Offset: 0x1740B68 VA: 0x1740B68
	private void SetWndImageStyle() { }

	// RVA: 0x174134C Offset: 0x174134C VA: 0x174134C Slot: 86
	protected override UIBigEvent_Template_MissionItemBaseController GenerateMissionItemController(Transform parent) { }

	// RVA: 0x1741424 Offset: 0x1741424 VA: 0x1741424 Slot: 85
	protected override UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x174147C Offset: 0x174147C VA: 0x174147C Slot: 89
	public override EBigEventTemplateType GetTemplateType() { }

	// RVA: 0x17414D4 Offset: 0x17414D4 VA: 0x17414D4 Slot: 88
	protected override void ReloadMissionList() { }

	// RVA: 0x1741D88 Offset: 0x1741D88 VA: 0x1741D88
	private int Mission2CompareTo(UIBigEvent_GlobalProgress_Mission2Data x, UIBigEvent_GlobalProgress_Mission2Data y) { }

	// RVA: 0x1741E08 Offset: 0x1741E08 VA: 0x1741E08
	private void Update() { }

	// RVA: 0x17420C8 Offset: 0x17420C8 VA: 0x17420C8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x17421B8 Offset: 0x17421B8 VA: 0x17421B8
	private void <OnClickCloseBtn>b__8_0() { }

	[CompilerGenerated]
	// RVA: 0x17421C4 Offset: 0x17421C4 VA: 0x17421C4
	private void <SetWndImageStyle>b__13_0() { }

	// RVA: 0x174225C Offset: 0x174225C VA: 0x174225C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1742264 Offset: 0x1742264 VA: 0x1742264
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1742268 Offset: 0x1742268 VA: 0x1742268
	public void <>iFixBaseProxy_OnClickAllClaimedBtn() { }

	// RVA: 0x1742814 Offset: 0x1742814 VA: 0x1742814
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1742818 Offset: 0x1742818 VA: 0x1742818
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x174281C Offset: 0x174281C VA: 0x174281C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1742824 Offset: 0x1742824 VA: 0x1742824
	public UIBigEvent_Template_MissionItemBaseController <>iFixBaseProxy_GenerateMissionItemController(Transform P0) { }

	// RVA: 0x1742900 Offset: 0x1742900 VA: 0x1742900
	public UICommonRewardWndController.WndStyleEnum <>iFixBaseProxy_get_WndStyle() { }

	// RVA: 0x17429A8 Offset: 0x17429A8 VA: 0x17429A8
	public EBigEventTemplateType <>iFixBaseProxy_GetTemplateType() { }

	// RVA: 0x1742A50 Offset: 0x1742A50 VA: 0x1742A50
	public void <>iFixBaseProxy_ReloadMissionList() { }
}
