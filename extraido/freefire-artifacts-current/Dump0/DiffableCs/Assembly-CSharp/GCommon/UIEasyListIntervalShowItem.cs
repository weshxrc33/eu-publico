// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIEasyListIntervalShowItem : MonoBehaviour // TypeDefIndex: 38619
{

	// Fields
	protected UIEasyListItemController m_EasyListItemCtrl; // 0x20
	public Func<int> CurPlayingIndex; // 0x28
	public GameObject Item; // 0x30
	private bool m_Played; // 0x38
	private int m_LastIndex; // 0x3C
	private bool m_UseNewShow; // 0x40
	private UIEasyListIntervalShowHelper m_ParentController; // 0x48

	// Properties
	protected UIEasyListItemController EasyListItemCtrl { get; }
	private int CtrlRealIndex { get; }
	protected UIEasyListIntervalShowHelper ParentController { get; }

	// Methods

	// RVA: 0x70E94DC Offset: 0x70E94DC VA: 0x70E94DC
	protected UIEasyListItemController get_EasyListItemCtrl() { }

	// RVA: 0x70EA644 Offset: 0x70EA644 VA: 0x70EA644
	private int get_CtrlRealIndex() { }

	// RVA: 0x70E96F4 Offset: 0x70E96F4 VA: 0x70E96F4
	protected UIEasyListIntervalShowHelper get_ParentController() { }

	// RVA: 0x70EA70C Offset: 0x70EA70C VA: 0x70EA70C
	private void Update() { }

	// RVA: 0x70EA3E0 Offset: 0x70EA3E0 VA: 0x70EA3E0
	public void SetNewShow() { }

	// RVA: 0x70E9C84 Offset: 0x70E9C84 VA: 0x70E9C84
	public void NewShow() { }

	// RVA: 0x70EAAD4 Offset: 0x70EAAD4 VA: 0x70EAAD4
	private void PlayExtraAction(int index) { }

	// RVA: 0x70EAB94 Offset: 0x70EAB94 VA: 0x70EAB94 Slot: 4
	public virtual void HideItem() { }

	// RVA: 0x70EAC50 Offset: 0x70EAC50 VA: 0x70EAC50 Slot: 5
	public virtual void ShowItem() { }

	// RVA: 0x70E98B4 Offset: 0x70E98B4 VA: 0x70E98B4
	public void .ctor() { }
}
