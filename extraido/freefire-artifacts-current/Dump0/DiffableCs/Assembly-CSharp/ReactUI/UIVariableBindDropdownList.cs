// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
public class UIVariableBindDropdownList : UIEventBind // TypeDefIndex: 2500
{

	// Fields
	[VariableName]
	[SerializeField()]
	private string paramBinds; // 0x68
	[SerializeField]
	[VariableName]
	private string paramCurrentSelected; // 0x70
	[VariableName]
	[SerializeField]
	private string paramShowDropDwon; // 0x78
	private UIVariable m_bindVariable; // 0x80
	private UIVariable m_curSelVariable; // 0x88
	private UIVariable m_showDropDownVariable; // 0x90
	[EventName]
	[SerializeField]
	private string eventOnSelectName; // 0x98
	private SignalDelegateList m_delegateList; // 0xA0
	private List<object> m_allItemData; // 0xA8
	public UIButton BtnShowDropdown; // 0xB0
	public GameObject DropdownPanel; // 0xB8
	public GameObject CurrentItem; // 0xC0
	public GameObject ItemTemplate; // 0xC8
	public UISprite SVBG; // 0xD0
	public UIScrollView ScrollView; // 0xD8
	public UIGrid ItemGrid; // 0xE0
	private bool IsShowing; // 0xE8
	private List<GameObject> m_itemObjects; // 0xF0
	private UIClickMask m_ClickMask; // 0xF8
	private UIWidget m_Widget; // 0x100
	private ValueData m_ValueData; // 0x108

	// Properties
	public Transform Transform { get; }
	public Vector2 Size { get; }
	public UIWidget Widget { get; }
	public ValueData ValueData { get; set; }

	// Methods

	// RVA: 0x231E8E8 Offset: 0x231E8E8 VA: 0x231E8E8 Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x231ECF0 Offset: 0x231ECF0 VA: 0x231ECF0 Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x231EF14 Offset: 0x231EF14 VA: 0x231EF14
	private SignalDelegateList GetDelegateList() { }

	// RVA: 0x231EF6C Offset: 0x231EF6C VA: 0x231EF6C Slot: 10
	protected override void RefreshBind() { }

	// RVA: 0x231EF70 Offset: 0x231EF70 VA: 0x231EF70
	private void RefreshList() { }

	// RVA: 0x231E590 Offset: 0x231E590 VA: 0x231E590
	public int GetCurrentSelectIndex() { }

	// RVA: 0x231F244 Offset: 0x231F244 VA: 0x231F244
	private void HideDropPanel() { }

	// RVA: 0x231F5B0 Offset: 0x231F5B0 VA: 0x231F5B0
	private void RefreshSelect() { }

	// RVA: 0x231F7FC Offset: 0x231F7FC VA: 0x231F7FC
	private void OnVariableInit() { }

	// RVA: 0x231EF74 Offset: 0x231EF74 VA: 0x231EF74
	private void RefreshListInfinite() { }

	// RVA: 0x231FCCC Offset: 0x231FCCC VA: 0x231FCCC
	public Transform get_Transform() { }

	// RVA: 0x231FCD4 Offset: 0x231FCD4 VA: 0x231FCD4
	public Vector2 get_Size() { }

	// RVA: 0x231FD10 Offset: 0x231FD10 VA: 0x231FD10
	public UIWidget get_Widget() { }

	// RVA: 0x231FD18 Offset: 0x231FD18 VA: 0x231FD18
	public ValueData get_ValueData() { }

	// RVA: 0x231FD20 Offset: 0x231FD20 VA: 0x231FD20
	public void set_ValueData(ValueData value) { }

	// RVA: 0x231FD2C Offset: 0x231FD2C VA: 0x231FD2C
	private void Awake() { }

	// RVA: 0x231FEBC Offset: 0x231FEBC VA: 0x231FEBC
	private void Start() { }

	// RVA: 0x231FEC0 Offset: 0x231FEC0 VA: 0x231FEC0
	private void OnDestroy() { }

	// RVA: 0x231F800 Offset: 0x231F800 VA: 0x231F800
	public void BuildDropdownUI() { }

	// RVA: 0x231F2D4 Offset: 0x231F2D4 VA: 0x231F2D4
	private void ShowOptsData() { }

	// RVA: 0x231F544 Offset: 0x231F544 VA: 0x231F544
	private void HideDropDownItems() { }

	// RVA: 0x231E660 Offset: 0x231E660 VA: 0x231E660
	public void OnSelectItem(int dataIndex) { }

	// RVA: 0x231FF08 Offset: 0x231FF08 VA: 0x231FF08
	private void SetHLItem() { }

	// RVA: 0x231FF54 Offset: 0x231FF54 VA: 0x231FF54
	public void SetValue(string value) { }

	// RVA: 0x231FF04 Offset: 0x231FF04 VA: 0x231FF04
	private void UpdateWidgetSize() { }

	// RVA: 0x231FF58 Offset: 0x231FF58 VA: 0x231FF58
	public void .ctor() { }
}
