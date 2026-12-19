// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDebugConsoleCommandItem1 : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16400
{

	// Fields
	private UIDebugConsoleCommandItem1View m_View; // 0xB0
	private UIDebugConsoleCommandItem1.Data m_Data; // 0xB8
	public UIDebugConsoleCommandItem1.OnRunCmd OnRunCmdHandler; // 0xC0

	// Methods

	// RVA: 0x1D96794 Offset: 0x1D96794 VA: 0x1D96794
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D96838 Offset: 0x1D96838 VA: 0x1D96838 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D96AC4 Offset: 0x1D96AC4 VA: 0x1D96AC4 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1D96CAC Offset: 0x1D96CAC VA: 0x1D96CAC Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1D96D3C Offset: 0x1D96D3C VA: 0x1D96D3C Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1D96DB0 Offset: 0x1D96DB0 VA: 0x1D96DB0
	private void OnCmdClick() { }

	// RVA: 0x1D96E50 Offset: 0x1D96E50 VA: 0x1D96E50
	private void OnArg1Change() { }

	// RVA: 0x1D96F40 Offset: 0x1D96F40 VA: 0x1D96F40
	public void .ctor() { }

	// RVA: 0x1D96FC8 Offset: 0x1D96FC8 VA: 0x1D96FC8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16398
{

	// Fields
	public string name; // 0x10
	public string cmd; // 0x18
	public string argName; // 0x20
	public string argValue; // 0x28
	public string arg1ValueChangeCmd; // 0x30

	// Methods

	// RVA: 0x1D96FD0 Offset: 0x1D96FD0 VA: 0x1D96FD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16399
{

	// Methods

	// RVA: 0x1D970C4 Offset: 0x1D970C4 VA: 0x1D970C4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D97180 Offset: 0x1D97180 VA: 0x1D97180 Slot: 13
	public virtual void Invoke(string cmd, string arg);

	// RVA: 0x1D97194 Offset: 0x1D97194 VA: 0x1D97194 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, string arg, AsyncCallback callback, object object);

	// RVA: 0x1D971F0 Offset: 0x1D971F0 VA: 0x1D971F0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
