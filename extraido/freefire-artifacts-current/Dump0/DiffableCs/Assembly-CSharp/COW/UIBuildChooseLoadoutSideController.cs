// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildChooseLoadoutSideController : UIBaseChooseLoadoutPopupWindowController // TypeDefIndex: 19930
{

	// Fields
	private UICommonGuideController m_GuideController; // 0x280
	private UIBuildChooseLoadoutSideView m_View; // 0x288
	private const float CSBP_TOP_OFFSET = 42;
	private const float CSBP_BOTTOM_OFFSET = 36;
	private Vector3 m_OriginalLoadoutPanelNewPosition; // 0x290
	private Vector3 m_OriginalLoadoutNameLabelPosition; // 0x29C
	private Vector3 m_OriginalBgPosition; // 0x2A8
	private int m_OriginalBgHeight; // 0x2B4
	private Vector3 m_OriginalContainerBGPosition; // 0x2B8
	private int m_OriginalContainerBGHeight; // 0x2C4
	private Vector3 m_OriginalCDNTextureTutorialsPosition; // 0x2C8
	private UICommonGuideController m_GuideCtrl; // 0x2D8
	private uint m_DelayShowGuideId; // 0x2E0
	private float m_DelayShowGuideTime; // 0x2E4
	private int m_GuideAvatarLoadoutStep; // 0x2E8
	private int m_GuidePetLoadoutStep; // 0x2EC
	private bool m_ForbidEsc; // 0x2F0

	// Properties
	public bool ForbidEsc { get; set; }

	// Methods

	// RVA: 0x2E4EC50 Offset: 0x2E4EC50 VA: 0x2E4EC50
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E4ECFC Offset: 0x2E4ECFC VA: 0x2E4ECFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E4EF0C Offset: 0x2E4EF0C VA: 0x2E4EF0C
	public void RefreshLoadoutAndStyle() { }

	// RVA: 0x2E4F504 Offset: 0x2E4F504 VA: 0x2E4F504 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2E4F5D4 Offset: 0x2E4F5D4 VA: 0x2E4F5D4 Slot: 14
	protected override void Awake() { }

	// RVA: 0x2E4F644 Offset: 0x2E4F644 VA: 0x2E4F644 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x2E4F77C Offset: 0x2E4F77C VA: 0x2E4F77C Slot: 80
	protected override void InitView() { }

	// RVA: 0x2E50160 Offset: 0x2E50160 VA: 0x2E50160 Slot: 81
	protected override void InitV1ViewWhenV2Open() { }

	// RVA: 0x2E50394 Offset: 0x2E50394 VA: 0x2E50394 Slot: 87
	protected override void OnSelectLoadout(int itemIdx) { }

	// RVA: 0x2E5044C Offset: 0x2E5044C VA: 0x2E5044C Slot: 82
	protected override void RefreshLoadout() { }

	// RVA: 0x2E506DC Offset: 0x2E506DC VA: 0x2E506DC Slot: 88
	protected override UIBaseChooseLoadoutItemController GetItemController() { }

	// RVA: 0x2E507C8 Offset: 0x2E507C8 VA: 0x2E507C8 Slot: 85
	protected override void InitLoadoutV2Ctrl() { }

	// RVA: 0x2E4F6AC Offset: 0x2E4F6AC VA: 0x2E4F6AC
	private void BuildCloseSide() { }

	// RVA: 0x2E4EE6C Offset: 0x2E4EE6C VA: 0x2E4EE6C
	private void InitGuide() { }

	// RVA: 0x2E508C0 Offset: 0x2E508C0 VA: 0x2E508C0
	private void StartGuide() { }

	// RVA: 0x2E5050C Offset: 0x2E5050C VA: 0x2E5050C
	private void DelayShowGuide() { }

	// RVA: 0x2E50FE4 Offset: 0x2E50FE4 VA: 0x2E50FE4
	private void TryShowNewLoadoutTutorial() { }

	// RVA: 0x2E513F8 Offset: 0x2E513F8 VA: 0x2E513F8
	private void OnCheckLoadoutV2Guide(uint step) { }

	// RVA: 0x2E50E10 Offset: 0x2E50E10 VA: 0x2E50E10
	private void ChangeForbidEscState(bool isForbid) { }

	// RVA: 0x2E51648 Offset: 0x2E51648 VA: 0x2E51648 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x2E516A8 Offset: 0x2E516A8 VA: 0x2E516A8
	public bool get_ForbidEsc() { }

	// RVA: 0x2E51708 Offset: 0x2E51708 VA: 0x2E51708
	public void set_ForbidEsc(bool value) { }

	// RVA: 0x2E4FCD4 Offset: 0x2E4FCD4 VA: 0x2E4FCD4
	private void SaveOriginalLayout() { }

	// RVA: 0x2E4EF9C Offset: 0x2E4EF9C VA: 0x2E4EF9C
	private void ApplyCSBPLayout() { }

	// RVA: 0x2E51180 Offset: 0x2E51180 VA: 0x2E51180
	public void ShowFirstLoadoutItemTutorial() { }

	// RVA: 0x2E51770 Offset: 0x2E51770 VA: 0x2E51770
	public void HideFirstLoadoutItemTutorial() { }

	// RVA: 0x2E51944 Offset: 0x2E51944 VA: 0x2E51944
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2E51A1C Offset: 0x2E51A1C VA: 0x2E51A1C
	private void <StartGuide>b__31_0() { }

	[CompilerGenerated]
	// RVA: 0x2E51A24 Offset: 0x2E51A24 VA: 0x2E51A24
	private void <DelayShowGuide>b__32_0() { }

	// RVA: 0x2E51A48 Offset: 0x2E51A48 VA: 0x2E51A48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E51A50 Offset: 0x2E51A50 VA: 0x2E51A50
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2E51A58 Offset: 0x2E51A58 VA: 0x2E51A58
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x2E51A60 Offset: 0x2E51A60 VA: 0x2E51A60
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x2E51A68 Offset: 0x2E51A68 VA: 0x2E51A68
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x2E51A70 Offset: 0x2E51A70 VA: 0x2E51A70
	public void <>iFixBaseProxy_InitV1ViewWhenV2Open() { }

	// RVA: 0x2E51A78 Offset: 0x2E51A78 VA: 0x2E51A78
	public void <>iFixBaseProxy_OnSelectLoadout(int P0) { }

	// RVA: 0x2E51A80 Offset: 0x2E51A80 VA: 0x2E51A80
	public void <>iFixBaseProxy_RefreshLoadout() { }

	// RVA: 0x2E51A88 Offset: 0x2E51A88 VA: 0x2E51A88
	public UIBaseChooseLoadoutItemController <>iFixBaseProxy_GetItemController() { }

	// RVA: 0x2E51A90 Offset: 0x2E51A90 VA: 0x2E51A90
	public void <>iFixBaseProxy_InitLoadoutV2Ctrl() { }

	// RVA: 0x2E51A98 Offset: 0x2E51A98 VA: 0x2E51A98
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
