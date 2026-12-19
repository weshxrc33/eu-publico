// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDebugConsoleCommandItem3ArgController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16416
{

	// Fields
	private UIDebugConsoleCommandItem3ArgView m_View; // 0xB0
	private UIDebugConsoleCommandItem3ArgController.Data m_Data; // 0xB8
	public UIDebugConsoleCommandItem3ArgController.OnRunCmd OnRunCmdHandler; // 0xC0

	// Methods

	// RVA: 0x1D9C088 Offset: 0x1D9C088 VA: 0x1D9C088
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D9C12C Offset: 0x1D9C12C VA: 0x1D9C12C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D9C460 Offset: 0x1D9C460 VA: 0x1D9C460 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1D9C4F0 Offset: 0x1D9C4F0 VA: 0x1D9C4F0 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1D9C768 Offset: 0x1D9C768 VA: 0x1D9C768 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1D9C7DC Offset: 0x1D9C7DC VA: 0x1D9C7DC
	private void OnCmdClick() { }

	// RVA: 0x1D9C8DC Offset: 0x1D9C8DC VA: 0x1D9C8DC
	private void OnArg1Change() { }

	// RVA: 0x1D9CA2C Offset: 0x1D9CA2C VA: 0x1D9CA2C
	private void OnArg2Change() { }

	// RVA: 0x1D9CB7C Offset: 0x1D9CB7C VA: 0x1D9CB7C
	private void OnArg3Change() { }

	// RVA: 0x1D9CCCC Offset: 0x1D9CCCC VA: 0x1D9CCCC
	public void .ctor() { }

	// RVA: 0x1D9CD54 Offset: 0x1D9CD54 VA: 0x1D9CD54
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16414
{

	// Fields
	public string name; // 0x10
	public string cmd; // 0x18
	public string arg1Name; // 0x20
	public string arg2Name; // 0x28
	public string arg3Name; // 0x30
	public string arg1Value; // 0x38
	public string arg2Value; // 0x40
	public string arg3Value; // 0x48
	public string arg1ValueChangeCmd; // 0x50
	public string arg2ValueChangeCmd; // 0x58
	public string arg3ValueChangeCmd; // 0x60

	// Methods

	// RVA: 0x1D9CD5C Offset: 0x1D9CD5C VA: 0x1D9CD5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16415
{

	// Methods

	// RVA: 0x1D9CF34 Offset: 0x1D9CF34 VA: 0x1D9CF34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D9CFF0 Offset: 0x1D9CFF0 VA: 0x1D9CFF0 Slot: 13
	public virtual void Invoke(string cmd, string arg1, string arg2, string arg3);

	// RVA: 0x1D9D004 Offset: 0x1D9D004 VA: 0x1D9D004 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, string arg1, string arg2, string arg3, AsyncCallback callback, object object);

	// RVA: 0x1D9D064 Offset: 0x1D9D064 VA: 0x1D9D064 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
