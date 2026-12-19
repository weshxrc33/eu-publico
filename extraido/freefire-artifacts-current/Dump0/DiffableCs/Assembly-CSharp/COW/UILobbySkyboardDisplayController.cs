// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbySkyboardDisplayController : UINavigationController, IEasyList // TypeDefIndex: 16890
{

	// Fields
	private UILobbySkyboardDisplayView m_View; // 0x128
	private UIModelSkyboardDisplay m_Model; // 0x130
	private UIModelCollection m_ModelCollection; // 0x138
	private uint m_CurrentSkateboardId; // 0x140
	private bool isTipsFollowGrid; // 0x144
	private static int SKATEBOARDITEMCOUNT; // 0x0
	private float m_SkateboardDisplayItemHeight; // 0x148
	private float m_CellSpacing; // 0x14C
	private List<SkyboardDisplayItemData> m_skyboardDisplayList; // 0x150
	private UICommonGuideController m_GuideController; // 0x158

	// Methods

	// RVA: 0x1F8E320 Offset: 0x1F8E320 VA: 0x1F8E320
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F8E3CC Offset: 0x1F8E3CC VA: 0x1F8E3CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F8E9D8 Offset: 0x1F8E9D8 VA: 0x1F8E9D8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F8EBD8 Offset: 0x1F8EBD8 VA: 0x1F8EBD8
	private void OnAutoRotateClicked() { }

	// RVA: 0x1F8EE70 Offset: 0x1F8EE70 VA: 0x1F8EE70 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1F8F558 Offset: 0x1F8F558 VA: 0x1F8F558 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1F8F688 Offset: 0x1F8F688 VA: 0x1F8F688
	private void OnGotoShopButtonClick() { }

	// RVA: 0x1F8F82C Offset: 0x1F8F82C VA: 0x1F8F82C
	private void OnRemoveButtonClicked() { }

	// RVA: 0x1F8F0C8 Offset: 0x1F8F0C8 VA: 0x1F8F0C8
	private void SetSkateboardShow() { }

	// RVA: 0x1F8FA9C Offset: 0x1F8FA9C VA: 0x1F8FA9C Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x1F8FCE0 Offset: 0x1F8FCE0 VA: 0x1F8FCE0
	private void ChangeSkyboard(UiHdChangeLobbySkyboardContext ctx) { }

	// RVA: 0x1F90084 Offset: 0x1F90084 VA: 0x1F90084
	private void OnCameraMoveEnd(int data) { }

	// RVA: 0x1F90350 Offset: 0x1F90350 VA: 0x1F90350 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1F9044C Offset: 0x1F9044C VA: 0x1F9044C Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1F904BC Offset: 0x1F904BC VA: 0x1F904BC
	public void .ctor() { }

	// RVA: 0x1F90574 Offset: 0x1F90574 VA: 0x1F90574
	private static void .cctor() { }

	// RVA: 0x1F905C4 Offset: 0x1F905C4 VA: 0x1F905C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F905CC Offset: 0x1F905CC VA: 0x1F905CC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1F905D4 Offset: 0x1F905D4 VA: 0x1F905D4
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1F905DC Offset: 0x1F905DC VA: 0x1F905DC
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1F905E4 Offset: 0x1F905E4 VA: 0x1F905E4
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16889
{

	// Fields
	public static readonly UILobbySkyboardDisplayController.<>c <>9; // 0x0
	public static Comparison<SkyboardDisplayItemData> <>9__18_0; // 0x8

	// Methods

	// RVA: 0x1F905EC Offset: 0x1F905EC VA: 0x1F905EC
	private static void .cctor() { }

	// RVA: 0x1F90650 Offset: 0x1F90650 VA: 0x1F90650
	public void .ctor() { }

	// RVA: 0x1F90658 Offset: 0x1F90658 VA: 0x1F90658
	internal int <SetSkateboardShow>b__18_0(SkyboardDisplayItemData a, SkyboardDisplayItemData b) { }
}
