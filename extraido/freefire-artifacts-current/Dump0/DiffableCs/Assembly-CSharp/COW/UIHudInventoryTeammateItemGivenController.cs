// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryTeammateItemGivenController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21543
{

	// Fields
	private UIHudInventoryTeammateItemGivenView m_View; // 0xB0
	private List<UIInventoryTeammateItemGiven> m_TeammatesList; // 0xB8
	private Dictionary<HMGPJFPFGNN, UIInventoryTeammateItemGiven> m_TeammatesDic; // 0xC0
	private UIModelMatch m_ModelMatch; // 0xC8
	private float m_ItemHeight; // 0xD0
	private float m_DisSqr; // 0xD4
	private HMGPJFPFGNN m_CurHoverPlayerID; // 0xD8
	private UIItem m_CurUIItem; // 0xF0
	private uint m_CurTickCnt; // 0xF8
	private const uint TICK_INTERVAL = 4;
	private uint m_TutorialDelayCallID; // 0xFC
	private bool m_HasTutorialTriggered; // 0x100

	// Methods

	// RVA: 0x362E424 Offset: 0x362E424 VA: 0x362E424
	public static ResourceID GetResourceID() { }

	// RVA: 0x362E4D0 Offset: 0x362E4D0 VA: 0x362E4D0
	public static bool KillCamDontDestroy() { }

	// RVA: 0x362E51C Offset: 0x362E51C VA: 0x362E51C Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x362E57C Offset: 0x362E57C VA: 0x362E57C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x362E6F8 Offset: 0x362E6F8 VA: 0x362E6F8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x362F248 Offset: 0x362F248 VA: 0x362F248 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x362F5D0 Offset: 0x362F5D0 VA: 0x362F5D0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x362ECB8 Offset: 0x362ECB8 VA: 0x362ECB8
	private void OnTeammateAdd(MatchTeam.FFHIKBLJNPL info) { }

	// RVA: 0x362FFF8 Offset: 0x362FFF8 VA: 0x362FFF8
	private void OnTeammateInfoSync(UiSyncteaminfoContext ctx) { }

	// RVA: 0x3630274 Offset: 0x3630274 VA: 0x3630274
	private void OnDragDropHover(UiInventoryDragdropContainerHoverContext data) { }

	// RVA: 0x3630394 Offset: 0x3630394 VA: 0x3630394
	public void OnInventoryDragAndDrop(UiInventoryitemdragdropContext ctx) { }

	// RVA: 0x362FE10 Offset: 0x362FE10 VA: 0x362FE10
	private void RepositionByTeamIndex() { }

	// RVA: 0x3630430 Offset: 0x3630430 VA: 0x3630430 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x36306BC Offset: 0x36306BC VA: 0x36306BC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3630748 Offset: 0x3630748 VA: 0x3630748
	private void ShowTutorial(UIWidget widget) { }

	// RVA: 0x362F514 Offset: 0x362F514 VA: 0x362F514
	private void HideTutorialNode() { }

	// RVA: 0x3630A08 Offset: 0x3630A08 VA: 0x3630A08
	private void Update() { }

	// RVA: 0x362F668 Offset: 0x362F668 VA: 0x362F668
	private void UpdateTeammateState() { }

	// RVA: 0x3630B58 Offset: 0x3630B58 VA: 0x3630B58
	public void .ctor() { }

	// RVA: 0x3630C64 Offset: 0x3630C64 VA: 0x3630C64
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x3630C6C Offset: 0x3630C6C VA: 0x3630C6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3630C74 Offset: 0x3630C74 VA: 0x3630C74
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3630C7C Offset: 0x3630C7C VA: 0x3630C7C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3630C84 Offset: 0x3630C84 VA: 0x3630C84
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21542
{

	// Fields
	public static readonly UIHudInventoryTeammateItemGivenController.<>c <>9; // 0x0
	public static Comparison<UIInventoryTeammateItemGiven> <>9__23_0; // 0x8
	public static Action<UIInventoryTeammateItemGiven> <>9__29_0; // 0x10

	// Methods

	// RVA: 0x3630C8C Offset: 0x3630C8C VA: 0x3630C8C
	private static void .cctor() { }

	// RVA: 0x3630CF0 Offset: 0x3630CF0 VA: 0x3630CF0
	public void .ctor() { }

	// RVA: 0x3630CF8 Offset: 0x3630CF8 VA: 0x3630CF8
	internal int <RepositionByTeamIndex>b__23_0(UIInventoryTeammateItemGiven a, UIInventoryTeammateItemGiven b) { }

	// RVA: 0x3630D24 Offset: 0x3630D24 VA: 0x3630D24
	internal void <UpdateTeammateState>b__29_0(UIInventoryTeammateItemGiven e) { }
}
