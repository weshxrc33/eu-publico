// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDebugConsoleToggleSlider : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16450
{

	// Fields
	private UIDebugConsoleToggleSliderView m_View; // 0xB0
	private UIDebugConsoleToggleSlider.Data m_Data; // 0xB8
	public UIDebugConsoleToggleSlider.OnRunCmd OnRunCmdHandler; // 0xC0

	// Methods

	// RVA: 0x1DA30A4 Offset: 0x1DA30A4 VA: 0x1DA30A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DA3148 Offset: 0x1DA3148 VA: 0x1DA3148 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DA33D4 Offset: 0x1DA33D4 VA: 0x1DA33D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1DA3430 Offset: 0x1DA3430 VA: 0x1DA3430 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1DA363C Offset: 0x1DA363C VA: 0x1DA363C Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1DA36CC Offset: 0x1DA36CC VA: 0x1DA36CC Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1DA3740 Offset: 0x1DA3740 VA: 0x1DA3740
	private void RunCmd() { }

	// RVA: 0x1DA3818 Offset: 0x1DA3818 VA: 0x1DA3818
	private void RunNewCmd() { }

	// RVA: 0x1DA38C8 Offset: 0x1DA38C8 VA: 0x1DA38C8
	public void OnToggleValueChange() { }

	// RVA: 0x1DA3920 Offset: 0x1DA3920 VA: 0x1DA3920
	public void OnSliderChange() { }

	// RVA: 0x1DA3980 Offset: 0x1DA3980 VA: 0x1DA3980
	public void .ctor() { }

	// RVA: 0x1DA3A08 Offset: 0x1DA3A08 VA: 0x1DA3A08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DA3A10 Offset: 0x1DA3A10 VA: 0x1DA3A10
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16448
{

	// Fields
	public string name; // 0x10
	public string cmd; // 0x18
	public bool defaultToggleValue; // 0x20
	public float defaultSliderValue; // 0x24
	public string defaultDisplayValue; // 0x28
	public UIDebugConsoleToggleSlider.Data.NewCmd OnNewCmdHandler; // 0x30

	// Methods

	// RVA: 0x1DA3A18 Offset: 0x1DA3A18 VA: 0x1DA3A18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class NewCmd : MulticastDelegate // TypeDefIndex: 16447
{

	// Methods

	// RVA: 0x1DA3A88 Offset: 0x1DA3A88 VA: 0x1DA3A88
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DA3B28 Offset: 0x1DA3B28 VA: 0x1DA3B28 Slot: 13
	public virtual float Invoke();

	// RVA: 0x1DA3B3C Offset: 0x1DA3B3C VA: 0x1DA3B3C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1DA3B94 Offset: 0x1DA3B94 VA: 0x1DA3B94 Slot: 15
	public virtual float EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16449
{

	// Methods

	// RVA: 0x1DA3C7C Offset: 0x1DA3C7C VA: 0x1DA3C7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DA3D38 Offset: 0x1DA3D38 VA: 0x1DA3D38 Slot: 13
	public virtual void Invoke(string cmd, bool toggleValue, float sliderValue, Component component);

	// RVA: 0x1DA3D4C Offset: 0x1DA3D4C VA: 0x1DA3D4C Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, bool toggleValue, float sliderValue, Component component, AsyncCallback callback, object object);

	// RVA: 0x1DA3E44 Offset: 0x1DA3E44 VA: 0x1DA3E44 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
