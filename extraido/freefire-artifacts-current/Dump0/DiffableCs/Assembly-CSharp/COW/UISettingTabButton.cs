// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISettingTabButton // TypeDefIndex: 23469
{

	// Fields
	private UIToggleButton Button; // 0x10
	private SettingPageType ToggleType; // 0x18
	private UISettingTabButton.ClickCallback m_Callback; // 0x20

	// Methods

	// RVA: 0x3FD2324 Offset: 0x3FD2324 VA: 0x3FD2324
	public void .ctor(UIToggleButton button, SettingPageType type, UISettingTabButton.ClickCallback callback) { }

	// RVA: 0x3FD2428 Offset: 0x3FD2428 VA: 0x3FD2428
	public void Unbind() { }

	// RVA: 0x3FD2584 Offset: 0x3FD2584 VA: 0x3FD2584
	private void OnButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ClickCallback : MulticastDelegate // TypeDefIndex: 23468
{

	// Methods

	// RVA: 0x3FD2668 Offset: 0x3FD2668 VA: 0x3FD2668
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x3FD270C Offset: 0x3FD270C VA: 0x3FD270C Slot: 13
	public virtual void Invoke(SettingPageType pageType);

	// RVA: 0x3FD2720 Offset: 0x3FD2720 VA: 0x3FD2720 Slot: 14
	public virtual IAsyncResult BeginInvoke(SettingPageType pageType, AsyncCallback callback, object object);

	// RVA: 0x3FD27DC Offset: 0x3FD27DC VA: 0x3FD27DC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
