// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind ItemList")]
public sealed class UIVariableBindItemList : UIEventBind, IEasyList // TypeDefIndex: 2510
{

	// Fields
	[SerializeField]
	[VariableName]
	private string paramBinds; // 0x68
	[VariableName]
	[SerializeField()]
	private string paramCurrentSelected; // 0x70
	[SerializeField]
	private GameObject itemTemplate; // 0x78
	private UIVariable m_bindVariable; // 0x80
	private UIVariable m_curSelVariable; // 0x88
	[SerializeField]
	[EventName]
	private string eventOnSelectName; // 0x90
	private SignalDelegateList m_delegateList; // 0x98
	private List<UIBindItemListItemController> m_cacheItemControllers; // 0xA0
	private List<object> m_allItemData; // 0xA8
	private UIEasyList m_easyList; // 0xB0

	// Methods

	// RVA: 0x23249B4 Offset: 0x23249B4 VA: 0x23249B4 Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x2324D08 Offset: 0x2324D08 VA: 0x2324D08 Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x2324FD0 Offset: 0x2324FD0 VA: 0x2324FD0
	private SignalDelegateList GetDelegateList() { }

	// RVA: 0x2325028 Offset: 0x2325028 VA: 0x2325028 Slot: 10
	protected override void RefreshBind() { }

	// RVA: 0x232502C Offset: 0x232502C VA: 0x232502C
	private void RefreshList() { }

	// RVA: 0x23253D8 Offset: 0x23253D8 VA: 0x23253D8
	private void OnVariableInit() { }

	// RVA: 0x23253DC Offset: 0x23253DC VA: 0x23253DC
	private void ScrollToCurSel() { }

	// RVA: 0x23246A4 Offset: 0x23246A4 VA: 0x23246A4
	public void OnSelectItem(int dataIndex) { }

	// RVA: 0x23254D0 Offset: 0x23254D0 VA: 0x23254D0 Slot: 11
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2325658 Offset: 0x2325658 VA: 0x2325658 Slot: 12
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2325030 Offset: 0x2325030 VA: 0x2325030
	private void RefreshListInfinite() { }

	// RVA: 0x23257BC Offset: 0x23257BC VA: 0x23257BC
	private void Awake() { }

	// RVA: 0x2325900 Offset: 0x2325900 VA: 0x2325900
	public void .ctor() { }
}
