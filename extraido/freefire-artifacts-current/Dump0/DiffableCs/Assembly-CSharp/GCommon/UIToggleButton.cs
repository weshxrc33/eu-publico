// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIToggleButton : UIButton // TypeDefIndex: 39404
{

	// Fields
	public GameObject SelectedObject; // 0x128
	public GameObject UnSelectedObject; // 0x130
	public bool IsDefault; // 0x138
	public UIToggleButton.SwitchType Switch; // 0x13C
	private bool m_IsSelected; // 0x140
	private bool m_Inited; // 0x141
	private bool m_AutoInvokeOnSelect; // 0x142
	private int m_IndexInGroup; // 0x144
	public UIToggleButton.OnSelectDelgate onSelect; // 0x148
	private UIWidget m_SelectWidget; // 0x150
	private bool m_SelectEnable; // 0x158
	private UIWidget m_UnselectWidget; // 0x160
	private Func<bool> SelectPreCheck; // 0x168

	// Properties
	private UIWidget SelectWidget { get; }
	private UIWidget UnselectWidget { get; }
	public bool IsSelected { get; set; }
	public int IndexInGroup { get; set; }

	// Methods

	// RVA: 0x72F81AC Offset: 0x72F81AC VA: 0x72F81AC
	private UIWidget get_SelectWidget() { }

	// RVA: 0x72F837C Offset: 0x72F837C VA: 0x72F837C
	private UIWidget get_UnselectWidget() { }

	// RVA: 0x72F854C Offset: 0x72F854C VA: 0x72F854C
	public bool get_IsSelected() { }

	// RVA: 0x72F8554 Offset: 0x72F8554 VA: 0x72F8554
	public void set_IsSelected(bool value) { }

	// RVA: 0x72F865C Offset: 0x72F865C VA: 0x72F865C
	public int get_IndexInGroup() { }

	// RVA: 0x72F8664 Offset: 0x72F8664 VA: 0x72F8664
	public void set_IndexInGroup(int value) { }

	// RVA: 0x72F866C Offset: 0x72F866C VA: 0x72F866C
	private void Awake() { }

	// RVA: 0x72F872C Offset: 0x72F872C VA: 0x72F872C Slot: 9
	protected override void OnEnable() { }

	// RVA: 0x72F85F0 Offset: 0x72F85F0 VA: 0x72F85F0
	private void OnToggleSelected() { }

	// RVA: 0x72F87C4 Offset: 0x72F87C4 VA: 0x72F87C4
	public void RefreshButtonStates() { }

	// RVA: 0x72F8B0C Offset: 0x72F8B0C VA: 0x72F8B0C
	public void SetButtonSelectEnable(bool enable) { }

	// RVA: 0x72F8B14 Offset: 0x72F8B14 VA: 0x72F8B14
	public void SetbuttonSelectPreCheck(Func<bool> func) { }

	// RVA: 0x72F8B20 Offset: 0x72F8B20 VA: 0x72F8B20
	public void ToggleAutoInvoke(bool value) { }

	// RVA: 0x72F8B28 Offset: 0x72F8B28 VA: 0x72F8B28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SwitchType // TypeDefIndex: 39402
{

	// Fields
	public int value__; // 0x0
	public const UIToggleButton.SwitchType Alpha = 0;
	public const UIToggleButton.SwitchType Active = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[HideInInspector]
public sealed class OnSelectDelgate : MulticastDelegate // TypeDefIndex: 39403
{

	// Methods

	// RVA: 0x72F8DB4 Offset: 0x72F8DB4 VA: 0x72F8DB4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72F8ED8 Offset: 0x72F8ED8 VA: 0x72F8ED8 Slot: 13
	public virtual void Invoke(UIToggleButton button);

	// RVA: 0x72F8EEC Offset: 0x72F8EEC VA: 0x72F8EEC Slot: 14
	public virtual IAsyncResult BeginInvoke(UIToggleButton button, AsyncCallback callback, object object);

	// RVA: 0x72F8F3C Offset: 0x72F8F3C VA: 0x72F8F3C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
