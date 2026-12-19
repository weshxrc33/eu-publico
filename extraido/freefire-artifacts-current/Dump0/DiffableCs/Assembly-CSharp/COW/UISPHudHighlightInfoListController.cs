// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISPHudHighlightInfoListController : UIBaseController // TypeDefIndex: 23496
{

	// Fields
	private UISPHudHighlightInfoListView m_View; // 0xB0
	private UIModelSpectator m_ModelSpectator; // 0xB8
	private ReplayManager m_ReplayManager; // 0xC0
	private bool m_IsVisible; // 0xC8
	private bool m_IsDataInitialized; // 0xC9
	private UIPopMenuSmallControler m_HighlightTypeFilterMenu; // 0xD0
	private EHighLightPlayType m_CurrentFilterType; // 0xD8
	private Dictionary<ulong, UISPHudHighlightPlayerInfoController> m_PlayerCtrls; // 0xE0
	private Dictionary<ulong, List<UISPHudHighlightPlayItemController>> m_PlayerHighlightCtrls; // 0xE8
	private Dictionary<ulong, bool> m_PlayerExpandState; // 0xF0
	private UISPHudHighlightPlayItemController m_PlayingHighlightCtrl; // 0xF8

	// Methods

	// RVA: 0x3FE802C Offset: 0x3FE802C VA: 0x3FE802C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FE80E0 Offset: 0x3FE80E0 VA: 0x3FE80E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FE86C4 Offset: 0x3FE86C4 VA: 0x3FE86C4
	private void OnPlayerHighlightOver(bool isOver) { }

	// RVA: 0x3FE8460 Offset: 0x3FE8460 VA: 0x3FE8460
	private void InitFilterMenu() { }

	// RVA: 0x3FE88D0 Offset: 0x3FE88D0 VA: 0x3FE88D0
	private void GenerateFilterMenuData() { }

	// RVA: 0x3FE9060 Offset: 0x3FE9060 VA: 0x3FE9060
	private void OnFilterTypeSelected(object data) { }

	// RVA: 0x3FE9594 Offset: 0x3FE9594 VA: 0x3FE9594
	private string GetFilterTypeText(EHighLightPlayType type) { }

	// RVA: 0x3FE97A8 Offset: 0x3FE97A8 VA: 0x3FE97A8
	private void OnCloseClick() { }

	// RVA: 0x3FE992C Offset: 0x3FE992C VA: 0x3FE992C
	private void OnOpenHighlightInfoList() { }

	// RVA: 0x3FE980C Offset: 0x3FE980C VA: 0x3FE980C
	public void ShowPanel(bool show) { }

	// RVA: 0x3FE9C58 Offset: 0x3FE9C58 VA: 0x3FE9C58
	private void InitializeHighlightData() { }

	// RVA: 0x3FEA8E0 Offset: 0x3FEA8E0 VA: 0x3FEA8E0
	private bool HasAnyHighlightEvents(PlayerHighlightInfo playerHighlight) { }

	// RVA: 0x3FEAC5C Offset: 0x3FEAC5C VA: 0x3FEAC5C
	private void CreatePlayerHighlightCtrls(Transform container, ulong userID, PlayerHighlightInfo playerHighlight, List<UISPHudHighlightPlayItemController> targetList) { }

	// RVA: 0x3FEB3A4 Offset: 0x3FEB3A4 VA: 0x3FEB3A4
	private int GetHighlightKillCount(PlayerHighlightInfo playerHighlight, EHighLightPlayType type) { }

	// RVA: 0x3FEB774 Offset: 0x3FEB774 VA: 0x3FEB774
	public void OnPlayerExpandToggle(ulong userID) { }

	// RVA: 0x3FEB9AC Offset: 0x3FEB9AC VA: 0x3FEB9AC
	private void RefreshPlayerHighlights(ulong userID) { }

	// RVA: 0x3FE91CC Offset: 0x3FE91CC VA: 0x3FE91CC
	public void FilterHighlightType(EHighLightPlayType filterType) { }

	// RVA: 0x3FEBCD4 Offset: 0x3FEBCD4 VA: 0x3FEBCD4
	public void OnHighlightItemClick(ulong userID, EHighLightPlayType highlightType, UISPHudHighlightPlayItemController clickedCtrl) { }

	// RVA: 0x3FE9998 Offset: 0x3FE9998 VA: 0x3FE9998
	private void RefreshAllPlayingState() { }

	// RVA: 0x3FEBE80 Offset: 0x3FEBE80 VA: 0x3FEBE80
	public void .ctor() { }

	// RVA: 0x3FEBFE0 Offset: 0x3FEBFE0 VA: 0x3FEBFE0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23495
{

	// Fields
	public static readonly UISPHudHighlightInfoListController.<>c <>9; // 0x0
	public static Func<byte, byte> <>9__21_0; // 0x8

	// Methods

	// RVA: 0x3FEBFE8 Offset: 0x3FEBFE8 VA: 0x3FEBFE8
	private static void .cctor() { }

	// RVA: 0x3FEC04C Offset: 0x3FEC04C VA: 0x3FEC04C
	public void .ctor() { }

	// RVA: 0x3FEC054 Offset: 0x3FEC054 VA: 0x3FEC054
	internal byte <InitializeHighlightData>b__21_0(byte t) { }
}
