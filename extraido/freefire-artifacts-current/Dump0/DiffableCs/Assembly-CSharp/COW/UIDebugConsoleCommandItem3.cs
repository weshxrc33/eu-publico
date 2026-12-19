// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIDebugConsoleCommandItem3 : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16413
{

	// Fields
	private UIDebugConsoleCommandItem3View m_View; // 0xB0
	private UIDebugConsoleCommandItem3.Data m_Data; // 0xB8
	private string m_CurArgValue; // 0xC0
	public UIDebugConsoleCommandItem3.OnRunCmd OnRunCmdHandler; // 0xC8

	// Methods

	// RVA: 0x1D9B740 Offset: 0x1D9B740 VA: 0x1D9B740
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D9B7E4 Offset: 0x1D9B7E4 VA: 0x1D9B7E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D9BA10 Offset: 0x1D9BA10 VA: 0x1D9BA10 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1D9BC14 Offset: 0x1D9BC14 VA: 0x1D9BC14 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1D9BCA4 Offset: 0x1D9BCA4 VA: 0x1D9BCA4 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1D9BD18 Offset: 0x1D9BD18 VA: 0x1D9BD18
	private void OnCmdClick() { }

	// RVA: 0x1D9BDCC Offset: 0x1D9BDCC VA: 0x1D9BDCC
	public void .ctor() { }

	// RVA: 0x1D9BE54 Offset: 0x1D9BE54 VA: 0x1D9BE54
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16411
{

	// Fields
	public string cmd; // 0x10
	public string argName; // 0x18
	public string defaultValue; // 0x20

	// Methods

	// RVA: 0x1D9BE5C Offset: 0x1D9BE5C VA: 0x1D9BE5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16412
{

	// Methods

	// RVA: 0x1D9BF50 Offset: 0x1D9BF50 VA: 0x1D9BF50
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D9C00C Offset: 0x1D9C00C VA: 0x1D9C00C Slot: 13
	public virtual void Invoke(string cmd, string arg);

	// RVA: 0x1D9C020 Offset: 0x1D9C020 VA: 0x1D9C020 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, string arg, AsyncCallback callback, object object);

	// RVA: 0x1D9C07C Offset: 0x1D9C07C VA: 0x1D9C07C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
