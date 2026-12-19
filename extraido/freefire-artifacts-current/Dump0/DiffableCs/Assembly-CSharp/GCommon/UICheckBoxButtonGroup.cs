// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UICheckBoxButtonGroup : MonoBehaviour // TypeDefIndex: 39344
{

	// Fields
	public UICheckboxButton[] checkBoxButtons; // 0x20
	public UICheckBoxButtonGroup.OnItemCheck OnItemCheckCallback; // 0x28
	private int m_MaxCheckBoxOnCount; // 0x30
	private int checkBoxOnCount; // 0x34

	// Properties
	public int MaxCheckBoxOnCount { get; set; }

	// Methods

	// RVA: 0x72DB4D4 Offset: 0x72DB4D4 VA: 0x72DB4D4
	public int get_MaxCheckBoxOnCount() { }

	// RVA: 0x72DB4DC Offset: 0x72DB4DC VA: 0x72DB4DC
	public void set_MaxCheckBoxOnCount(int value) { }

	// RVA: 0x72DB5E4 Offset: 0x72DB5E4 VA: 0x72DB5E4
	private void Awake() { }

	// RVA: 0x72DB614 Offset: 0x72DB614 VA: 0x72DB614 Slot: 4
	protected virtual void OnAwake() { }

	// RVA: 0x72DB750 Offset: 0x72DB750 VA: 0x72DB750
	public void ResetAllCheckBoxButton() { }

	// RVA: 0x72DB97C Offset: 0x72DB97C VA: 0x72DB97C Slot: 5
	public virtual void OnCheckBoxButton(UICheckboxButton selectedButton) { }

	// RVA: 0x72DB8B4 Offset: 0x72DB8B4 VA: 0x72DB8B4
	public void RebindButtons() { }

	// RVA: 0x72DB518 Offset: 0x72DB518 VA: 0x72DB518
	public void SetcheckBoxButtonEnable(bool enable) { }

	// RVA: 0x72DBB80 Offset: 0x72DBB80 VA: 0x72DBB80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnItemCheck : MulticastDelegate // TypeDefIndex: 39343
{

	// Methods

	// RVA: 0x72DBE00 Offset: 0x72DBE00 VA: 0x72DBE00
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72DBF24 Offset: 0x72DBF24 VA: 0x72DBF24 Slot: 13
	public virtual void Invoke(UICheckboxButton checkbox);

	// RVA: 0x72DBF38 Offset: 0x72DBF38 VA: 0x72DBF38 Slot: 14
	public virtual IAsyncResult BeginInvoke(UICheckboxButton checkbox, AsyncCallback callback, object object);

	// RVA: 0x72DBF88 Offset: 0x72DBF88 VA: 0x72DBF88 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
