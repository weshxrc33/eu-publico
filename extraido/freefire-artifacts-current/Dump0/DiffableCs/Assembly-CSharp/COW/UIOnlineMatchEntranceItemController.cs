// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOnlineMatchEntranceItemController : UIBaseController // TypeDefIndex: 16191
{

	// Fields
	private UIChampionshipEntranceItemView m_View; // 0xB0
	private bool m_OpenDetailedInfo; // 0xB8
	private Vector3 SHOWDETAILENDPOS; // 0xBC
	private Vector3 MOVELEFTENDPOS; // 0xC8
	private Vector3 MOVERIGHTENDPOS; // 0xD4
	public readonly string[] m_DayInWeekKey; // 0xE0
	private int m_Index; // 0xE8
	private float m_MoveAnimDuration; // 0xEC

	// Properties
	public int Index { get; set; }

	// Methods

	// RVA: 0x1C7BC04 Offset: 0x1C7BC04 VA: 0x1C7BC04
	public int get_Index() { }

	// RVA: 0x1C7BC5C Offset: 0x1C7BC5C VA: 0x1C7BC5C
	public void set_Index(int value) { }

	// RVA: 0x1C7BCBC Offset: 0x1C7BCBC VA: 0x1C7BCBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C7BD60 Offset: 0x1C7BD60 VA: 0x1C7BD60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C7C0A0 Offset: 0x1C7C0A0 VA: 0x1C7C0A0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C7C1B8 Offset: 0x1C7C1B8 VA: 0x1C7C1B8
	private void AnimationEventHandler(string data) { }

	// RVA: 0x1C7C2B4 Offset: 0x1C7C2B4 VA: 0x1C7C2B4 Slot: 56
	protected virtual void OnEntranceAnimFinish() { }

	// RVA: 0x1C7C308 Offset: 0x1C7C308 VA: 0x1C7C308
	public void OpenDetailedInfo() { }

	// RVA: 0x1C7C844 Offset: 0x1C7C844 VA: 0x1C7C844
	public void CloseDetailedInfo() { }

	// RVA: 0x1C7C484 Offset: 0x1C7C484 VA: 0x1C7C484
	public void SwitchDetailedInfo(bool openDetailedInfo) { }

	// RVA: 0x1C7C9C0 Offset: 0x1C7C9C0 VA: 0x1C7C9C0
	private void OnShowDetailAnimFinish() { }

	// RVA: 0x1C7CC54 Offset: 0x1C7CC54 VA: 0x1C7CC54
	public void PlayMoveLeftAnim(bool forward) { }

	// RVA: 0x1C7CCFC Offset: 0x1C7CCFC VA: 0x1C7CCFC
	public void PlayMoveRightAnim(bool forward) { }

	// RVA: 0x1C7CDAC Offset: 0x1C7CDAC VA: 0x1C7CDAC Slot: 57
	public virtual long GetEntranceOpenTime() { }

	// RVA: 0x1C7CE04 Offset: 0x1C7CE04 VA: 0x1C7CE04 Slot: 58
	public virtual long GetSeasonStartTime() { }

	// RVA: 0x1C7CE5C Offset: 0x1C7CE5C VA: 0x1C7CE5C Slot: 59
	public virtual int GetPriority() { }

	// RVA: 0x1C7CEB0 Offset: 0x1C7CEB0 VA: 0x1C7CEB0 Slot: 60
	public virtual int GetMatchType() { }

	// RVA: 0x1C7CF04 Offset: 0x1C7CF04 VA: 0x1C7CF04
	public void OnReposition() { }

	// RVA: 0x1C7CF88 Offset: 0x1C7CF88 VA: 0x1C7CF88
	public void .ctor() { }

	// RVA: 0x1C7D1C4 Offset: 0x1C7D1C4 VA: 0x1C7D1C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C7D1CC Offset: 0x1C7D1CC VA: 0x1C7D1CC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
