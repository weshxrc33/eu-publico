// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDebugConsoleCommandItem2 : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16407
{

	// Fields
	private UIDebugConsoleCommandItem2View m_View; // 0xB0
	private UIDebugConsoleCommandItem2.Data m_Data; // 0xB8
	public UIDebugConsoleCommandItem2.OnRunCmd OnRunCmdHandler; // 0xC0

	// Methods

	// RVA: 0x1D991E4 Offset: 0x1D991E4 VA: 0x1D991E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D99288 Offset: 0x1D99288 VA: 0x1D99288 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D99568 Offset: 0x1D99568 VA: 0x1D99568 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1D99798 Offset: 0x1D99798 VA: 0x1D99798 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1D99828 Offset: 0x1D99828 VA: 0x1D99828
	public void SetTheArg1Visible(bool visible) { }

	// RVA: 0x1D998A8 Offset: 0x1D998A8 VA: 0x1D998A8
	public void SetTheArg2Visible(bool visible) { }

	// RVA: 0x1D99928 Offset: 0x1D99928 VA: 0x1D99928 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1D9999C Offset: 0x1D9999C VA: 0x1D9999C
	private void OnCmdClick() { }

	// RVA: 0x1D99A6C Offset: 0x1D99A6C VA: 0x1D99A6C
	private void OnArg1Change() { }

	// RVA: 0x1D99B8C Offset: 0x1D99B8C VA: 0x1D99B8C
	private void OnArg2Change() { }

	// RVA: 0x1D99CAC Offset: 0x1D99CAC VA: 0x1D99CAC
	public void .ctor() { }

	// RVA: 0x1D99D34 Offset: 0x1D99D34 VA: 0x1D99D34
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16405
{

	// Fields
	public string name; // 0x10
	public string cmd; // 0x18
	public string arg1Name; // 0x20
	public string arg2Name; // 0x28
	public string arg1Value; // 0x30
	public string arg2Value; // 0x38
	public string arg1ValueChangeCmd; // 0x40
	public string arg2ValueChangeCmd; // 0x48

	// Methods

	// RVA: 0x1D99D3C Offset: 0x1D99D3C VA: 0x1D99D3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16406
{

	// Methods

	// RVA: 0x1D99ED0 Offset: 0x1D99ED0 VA: 0x1D99ED0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D99F8C Offset: 0x1D99F8C VA: 0x1D99F8C Slot: 13
	public virtual void Invoke(string cmd, string arg1, string arg2);

	// RVA: 0x1D99FA0 Offset: 0x1D99FA0 VA: 0x1D99FA0 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, string arg1, string arg2, AsyncCallback callback, object object);

	// RVA: 0x1D99FFC Offset: 0x1D99FFC VA: 0x1D99FFC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
