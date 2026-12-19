// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDebugConsoleCommandButton : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16394
{

	// Fields
	private UIDebugConsoleCommandBtnView m_View; // 0xB0
	private UIDebugConsoleCommandButton.Data m_Data; // 0xB8
	private Color clickedColor; // 0xC0
	private bool hasClicked; // 0xD0
	public UIDebugConsoleCommandButton.OnRunCmd OnRunCmdHandler; // 0xD8

	// Methods

	// RVA: 0x1D95028 Offset: 0x1D95028 VA: 0x1D95028
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D950CC Offset: 0x1D950CC VA: 0x1D950CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D95494 Offset: 0x1D95494 VA: 0x1D95494 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D955AC Offset: 0x1D955AC VA: 0x1D955AC
	public UIDebugConsoleCommandButton.Data GetData() { }

	// RVA: 0x1D95604 Offset: 0x1D95604 VA: 0x1D95604
	public void SetData(UIDebugConsoleCommandButton.Data data) { }

	// RVA: 0x1D956A0 Offset: 0x1D956A0 VA: 0x1D956A0 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1D95840 Offset: 0x1D95840 VA: 0x1D95840 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1D958D0 Offset: 0x1D958D0 VA: 0x1D958D0 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1D95944 Offset: 0x1D95944 VA: 0x1D95944
	public void UpdateColor() { }

	// RVA: 0x1D95A3C Offset: 0x1D95A3C VA: 0x1D95A3C
	public void UpdateClickedState() { }

	// RVA: 0x1D95A9C Offset: 0x1D95A9C VA: 0x1D95A9C
	public void SetClickedState(bool state) { }

	// RVA: 0x1D95AFC Offset: 0x1D95AFC VA: 0x1D95AFC
	private void OnCmdClick() { }

	// RVA: 0x1D9539C Offset: 0x1D9539C VA: 0x1D9539C
	private void OnShowDebugUI() { }

	// RVA: 0x1D95BDC Offset: 0x1D95BDC VA: 0x1D95BDC
	public void .ctor() { }

	// RVA: 0x1D95C7C Offset: 0x1D95C7C VA: 0x1D95C7C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D95C84 Offset: 0x1D95C84 VA: 0x1D95C84
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16392
{

	// Fields
	public string name; // 0x10
	public string cmd; // 0x18
	public bool needChangeColor; // 0x20

	// Methods

	// RVA: 0x1D95C8C Offset: 0x1D95C8C VA: 0x1D95C8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16393
{

	// Methods

	// RVA: 0x1D95D48 Offset: 0x1D95D48 VA: 0x1D95D48
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D95DFC Offset: 0x1D95DFC VA: 0x1D95DFC Slot: 13
	public virtual void Invoke(string cmd);

	// RVA: 0x1D95E10 Offset: 0x1D95E10 VA: 0x1D95E10 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, AsyncCallback callback, object object);

	// RVA: 0x1D95E60 Offset: 0x1D95E60 VA: 0x1D95E60 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
