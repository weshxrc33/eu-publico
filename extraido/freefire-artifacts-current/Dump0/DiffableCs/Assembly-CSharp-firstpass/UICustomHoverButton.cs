// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class UICustomHoverButton : UIButton // TypeDefIndex: 41532
{

	// Fields
	private Action<bool> m_OnHover; // 0x128
	private Action<bool> m_OnStartHover; // 0x130

	// Methods

	// RVA: 0x13DF8C4 Offset: 0x13DF8C4 VA: 0x13DF8C4
	public void SetHoverAction(Action<bool> action) { }

	// RVA: 0x13DF8D0 Offset: 0x13DF8D0 VA: 0x13DF8D0
	public void SetOnStartHoverAction(Action<bool> action) { }

	// RVA: 0x13DF8DC Offset: 0x13DF8DC VA: 0x13DF8DC Slot: 8
	protected override void OnInit() { }

	// RVA: 0x13DF9D4 Offset: 0x13DF9D4 VA: 0x13DF9D4
	protected void OnItemPresses(GameObject go, bool isPressed) { }

	// RVA: 0x13DF9F8 Offset: 0x13DF9F8 VA: 0x13DF9F8
	protected void OnItemHover(GameObject go, bool isOnHover) { }

	// RVA: 0x13DFA1C Offset: 0x13DFA1C VA: 0x13DFA1C
	public void .ctor() { }
}
