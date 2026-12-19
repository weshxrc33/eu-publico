// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIBigEventMissionSpecialBaseItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 14769
{

	// Fields
	protected UILabel LabelDescription; // 0xB0
	protected GameObject ClaimedGo; // 0xB8
	protected UILabel LabelProcess; // 0xC0
	protected GameObject GotoBtnGo; // 0xC8
	protected UIButton GotoBtn; // 0xD0
	protected Transform ItemGrid; // 0xD8
	protected BigEventSpecialMissionData m_MissionData; // 0xE0
	protected UIStandardItemMiniController m_RewardItemCtrl; // 0xE8
	protected readonly string SPECIAL_BR_LOC; // 0xF0
	protected readonly string SPECIAL_CS_LOC; // 0xF8
	protected readonly string SPECIAL_LW_LOC; // 0x100

	// Methods

	// RVA: 0x1716D84 Offset: 0x1716D84 VA: 0x1716D84
	public static ResourceID GetResourceID() { }

	//  Slot: 59
	protected abstract ELimitedEvent.EventID GetBigEventID();

	// RVA: 0x1716E28 Offset: 0x1716E28 VA: 0x1716E28 Slot: 60
	protected virtual UIModelBigEvent.EBigEventEntranceID GetEntranceID() { }

	// RVA: 0x1716E80 Offset: 0x1716E80 VA: 0x1716E80 Slot: 61
	protected virtual string GetSpecialMissionBRLocKey() { }

	// RVA: 0x1716ED8 Offset: 0x1716ED8 VA: 0x1716ED8 Slot: 62
	protected virtual string GetSpecialMissionCSLocKey() { }

	// RVA: 0x1716F30 Offset: 0x1716F30 VA: 0x1716F30 Slot: 63
	protected virtual string GetSpecialMissionLWLocKey() { }

	// RVA: 0x1716F88 Offset: 0x1716F88 VA: 0x1716F88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17170E4 Offset: 0x17170E4 VA: 0x17170E4 Slot: 64
	protected virtual void OnClickGotoBtn() { }

	// RVA: 0x1717200 Offset: 0x1717200 VA: 0x1717200 Slot: 65
	protected virtual void LogClick(string posfix) { }

	// RVA: 0x17173D8 Offset: 0x17173D8 VA: 0x17173D8 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1717564 Offset: 0x1717564 VA: 0x1717564 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x17175F4 Offset: 0x17175F4 VA: 0x17175F4 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1717684 Offset: 0x1717684 VA: 0x1717684 Slot: 66
	protected virtual void RefreshView() { }

	// RVA: 0x1717C60 Offset: 0x1717C60 VA: 0x1717C60 Slot: 67
	protected virtual UIStandardItemMiniController OpenRewardItemController(Transform parent) { }

	// RVA: 0x1717D38 Offset: 0x1717D38 VA: 0x1717D38
	protected void .ctor() { }

	// RVA: 0x1717E14 Offset: 0x1717E14 VA: 0x1717E14
	public void <>iFixBaseProxy_OnUIInit() { }
}
