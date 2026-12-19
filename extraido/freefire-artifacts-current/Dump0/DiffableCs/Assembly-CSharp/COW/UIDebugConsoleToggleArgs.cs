// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDebugConsoleToggleArgs : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16446
{

	// Fields
	private UIDebugConsoleToggleArgsView m_View; // 0xB0
	private UIDebugConsoleToggleArgs.Data m_Data; // 0xB8
	public UIDebugConsoleToggleArgs.OnRunCmd OnRunCmdHandler; // 0xC0

	// Methods

	// RVA: 0x1DA2614 Offset: 0x1DA2614 VA: 0x1DA2614
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DA26B8 Offset: 0x1DA26B8 VA: 0x1DA26B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DA2948 Offset: 0x1DA2948 VA: 0x1DA2948 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1DA2B58 Offset: 0x1DA2B58 VA: 0x1DA2B58 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1DA2BE8 Offset: 0x1DA2BE8 VA: 0x1DA2BE8 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1DA2C5C Offset: 0x1DA2C5C VA: 0x1DA2C5C
	public void OnToggleValueChange() { }

	// RVA: 0x1DA2E18 Offset: 0x1DA2E18 VA: 0x1DA2E18
	public void OnArg0Submit() { }

	// RVA: 0x1DA2CB4 Offset: 0x1DA2CB4 VA: 0x1DA2CB4
	private void RunCmd() { }

	// RVA: 0x1DA2E70 Offset: 0x1DA2E70 VA: 0x1DA2E70
	public void .ctor() { }

	// RVA: 0x1DA2EF8 Offset: 0x1DA2EF8 VA: 0x1DA2EF8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16444
{

	// Fields
	public int index; // 0x10
	public string name; // 0x18
	public string cmd; // 0x20
	public bool defaultValue; // 0x28
	public string arg0Name; // 0x30
	public string arg0Values; // 0x38

	// Methods

	// RVA: 0x1DA2F00 Offset: 0x1DA2F00 VA: 0x1DA2F00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16445
{

	// Methods

	// RVA: 0x1D9EF50 Offset: 0x1D9EF50 VA: 0x1D9EF50
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DA2FB4 Offset: 0x1DA2FB4 VA: 0x1DA2FB4 Slot: 13
	public virtual void Invoke(string cmd, bool togglevalue, object[] args);

	// RVA: 0x1DA2FC8 Offset: 0x1DA2FC8 VA: 0x1DA2FC8 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, bool togglevalue, object[] args, AsyncCallback callback, object object);

	// RVA: 0x1DA3098 Offset: 0x1DA3098 VA: 0x1DA3098 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
