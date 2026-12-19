// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameModeMapPickWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20992
{

	// Fields
	private UIGameModeMapPickWndView m_View; // 0xF0
	private List<MapModeData> m_Selected; // 0xF8
	private uint m_GameMode; // 0x100
	private uint m_MatchMode; // 0x104
	private UIModelMapOpeningInfo m_ModelMap; // 0x108
	private List<UIGameModeMapPickItemController> m_PickItemCtrls; // 0x110
	private UIModelCSLadderMatch m_ModelCsLadder; // 0x118
	private UIModelLadderMatch UIModelLadderMatch; // 0x120
	private bool showRpOrLabel; // 0x128
	private float RP; // 0x12C
	private List<MapModeData> MapDate; // 0x130

	// Methods

	// RVA: 0x3361AC0 Offset: 0x3361AC0 VA: 0x3361AC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3361B6C Offset: 0x3361B6C VA: 0x3361B6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3362040 Offset: 0x3362040 VA: 0x3362040 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x33620CC Offset: 0x33620CC VA: 0x33620CC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x336265C Offset: 0x336265C VA: 0x336265C
	public void SetData(List<MapModeData> data) { }

	// RVA: 0x3362240 Offset: 0x3362240 VA: 0x3362240
	private void RefreshSelete() { }

	// RVA: 0x33616E4 Offset: 0x33616E4 VA: 0x33616E4
	public bool CanCancel() { }

	// RVA: 0x33637E0 Offset: 0x33637E0 VA: 0x33637E0
	private void OnClickConfirm() { }

	// RVA: 0x3363B34 Offset: 0x3363B34 VA: 0x3363B34
	private void OnMultiMapBonusClicked() { }

	// RVA: 0x33635C4 Offset: 0x33635C4 VA: 0x33635C4
	private void SaveMaps() { }

	// RVA: 0x3363EB8 Offset: 0x3363EB8 VA: 0x3363EB8
	private void OnClickSelectAll() { }

	// RVA: 0x3364350 Offset: 0x3364350 VA: 0x3364350
	private void OnItemSelect(UiGameModeMapItemSelectContext ctx) { }

	// RVA: 0x3363070 Offset: 0x3363070 VA: 0x3363070
	private void RefreshAllPickTick() { }

	// RVA: 0x336411C Offset: 0x336411C VA: 0x336411C
	private bool IsPickAll() { }

	// RVA: 0x3364618 Offset: 0x3364618 VA: 0x3364618
	public void .ctor() { }

	// RVA: 0x3364620 Offset: 0x3364620 VA: 0x3364620
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20990
{

	// Fields
	public static readonly UIGameModeMapPickWndController.<>c <>9; // 0x0
	public static Converter<MapModeData, uint> <>9__18_0; // 0x8

	// Methods

	// RVA: 0x3364628 Offset: 0x3364628 VA: 0x3364628
	private static void .cctor() { }

	// RVA: 0x336468C Offset: 0x336468C VA: 0x336468C
	public void .ctor() { }

	// RVA: 0x3364694 Offset: 0x3364694 VA: 0x3364694
	internal uint <OnClickConfirm>b__18_0(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 20991
{

	// Fields
	public MapModeData mapData; // 0x10

	// Methods

	// RVA: 0x3364610 Offset: 0x3364610 VA: 0x3364610
	public void .ctor() { }

	// RVA: 0x33646AC Offset: 0x33646AC VA: 0x33646AC
	internal bool <RefreshAllPickTick>b__0(MapModeData x) { }
}
