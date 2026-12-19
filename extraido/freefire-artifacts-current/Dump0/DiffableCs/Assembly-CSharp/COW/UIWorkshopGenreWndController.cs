// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopGenreWndController : UIPopupWindowController // TypeDefIndex: 23914
{

	// Fields
	private UIWorkshopGenreWndView m_View; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	public Action<WorkshopGenreID> OnGenreIDChanged; // 0x100
	private SceneEditSlotInfo m_SlotInfo; // 0x108
	private List<WorkshopGenreID> m_DataList; // 0x110
	private int m_SelectedIndex; // 0x118

	// Properties
	public int SelectedIndex { get; }

	// Methods

	// RVA: 0x41D4360 Offset: 0x41D4360 VA: 0x41D4360
	public int get_SelectedIndex() { }

	// RVA: 0x41D43C0 Offset: 0x41D43C0 VA: 0x41D43C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x41D4474 Offset: 0x41D4474 VA: 0x41D4474 Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x41D44FC Offset: 0x41D44FC VA: 0x41D44FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41D47B0 Offset: 0x41D47B0 VA: 0x41D47B0
	private void InitView() { }

	// RVA: 0x41D4B18 Offset: 0x41D4B18 VA: 0x41D4B18
	public void RefreshViewData(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x41D4A80 Offset: 0x41D4A80 VA: 0x41D4A80
	private void RefreshBtn(bool selected) { }

	// RVA: 0x41D4EBC Offset: 0x41D4EBC VA: 0x41D4EBC
	private WorkshopGenreID GetSelectedData() { }

	// RVA: 0x41D4FDC Offset: 0x41D4FDC VA: 0x41D4FDC
	private void OnConfirmBtnClick() { }

	// RVA: 0x41D4C7C Offset: 0x41D4C7C VA: 0x41D4C7C
	public void OnItemSelected(int index) { }

	// RVA: 0x41D5124 Offset: 0x41D5124 VA: 0x41D5124
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x41D51B8 Offset: 0x41D51B8 VA: 0x41D51B8
	private UITable2.IUITable2Item <InitView>b__12_0() { }

	[CompilerGenerated]
	// RVA: 0x41D526C Offset: 0x41D526C VA: 0x41D526C
	private bool <RefreshViewData>b__13_0(WorkshopGenreID e) { }

	// RVA: 0x41D52B0 Offset: 0x41D52B0 VA: 0x41D52B0
	public string <>iFixBaseProxy_CustomTitle() { }

	// RVA: 0x41D52FC Offset: 0x41D52FC VA: 0x41D52FC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUIType // TypeDefIndex: 23913
{

	// Fields
	public int value__; // 0x0
	public const UIWorkshopGenreWndController.EUIType Genre = 0;
}
