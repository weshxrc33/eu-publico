// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSPeakTournamentHallOfFameTabItemController : UIStandardTabItemRemakeController, IUIModelDataChangeObserver // TypeDefIndex: 17248
{

	// Fields
	private UICSPeakTournamentHallOfFameTabItemViewExt m_ViewExt; // 0x178
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x180
	private uint m_CurrentTabSeasonID; // 0x188

	// Methods

	// RVA: 0x216D37C Offset: 0x216D37C VA: 0x216D37C
	public static ResourceID GetResourceID() { }

	// RVA: 0x216D430 Offset: 0x216D430 VA: 0x216D430 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x216D544 Offset: 0x216D544 VA: 0x216D544 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x216D684 Offset: 0x216D684 VA: 0x216D684 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x216D7A0 Offset: 0x216D7A0 VA: 0x216D7A0 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x216D804 Offset: 0x216D804 VA: 0x216D804 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x216D868 Offset: 0x216D868 VA: 0x216D868 Slot: 75
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x216DC5C Offset: 0x216DC5C VA: 0x216DC5C Slot: 76
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x216DCE8 Offset: 0x216DCE8 VA: 0x216DCE8
	public void .ctor() { }

	// RVA: 0x216DD70 Offset: 0x216DD70 VA: 0x216DD70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x216DD78 Offset: 0x216DD78 VA: 0x216DD78
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x216DD80 Offset: 0x216DD80 VA: 0x216DD80
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x216DD88 Offset: 0x216DD88 VA: 0x216DD88
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x216DD90 Offset: 0x216DD90 VA: 0x216DD90
	public void <>iFixBaseProxy_OnUIDestory() { }
}
