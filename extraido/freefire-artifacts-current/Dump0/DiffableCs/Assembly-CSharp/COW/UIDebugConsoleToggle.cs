// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDebugConsoleToggle : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16443
{

	// Fields
	private UIDebugConsoleToggleView m_View; // 0xB0
	private UIDebugConsoleToggle.Data m_Data; // 0xB8
	public UIDebugConsoleToggle.OnRunCmd OnRunCmdHandler; // 0xC0

	// Methods

	// RVA: 0x1DA1BDC Offset: 0x1DA1BDC VA: 0x1DA1BDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DA1C80 Offset: 0x1DA1C80 VA: 0x1DA1C80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DA1EAC Offset: 0x1DA1EAC VA: 0x1DA1EAC Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1DA213C Offset: 0x1DA213C VA: 0x1DA213C Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1DA21CC Offset: 0x1DA21CC VA: 0x1DA21CC Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1DA2240 Offset: 0x1DA2240 VA: 0x1DA2240
	public void OnToggleValueChange() { }

	// RVA: 0x1DA2308 Offset: 0x1DA2308 VA: 0x1DA2308
	public void .ctor() { }

	// RVA: 0x1DA2390 Offset: 0x1DA2390 VA: 0x1DA2390
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16441
{

	// Fields
	public string name; // 0x10
	public string cmd; // 0x18
	public bool defaultValue; // 0x20

	// Methods

	// RVA: 0x1DA2398 Offset: 0x1DA2398 VA: 0x1DA2398
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16442
{

	// Methods

	// RVA: 0x1DA2474 Offset: 0x1DA2474 VA: 0x1DA2474
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DA2530 Offset: 0x1DA2530 VA: 0x1DA2530 Slot: 13
	public virtual void Invoke(string cmd, bool toggleValue);

	// RVA: 0x1DA2544 Offset: 0x1DA2544 VA: 0x1DA2544 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, bool toggleValue, AsyncCallback callback, object object);

	// RVA: 0x1DA2608 Offset: 0x1DA2608 VA: 0x1DA2608 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
