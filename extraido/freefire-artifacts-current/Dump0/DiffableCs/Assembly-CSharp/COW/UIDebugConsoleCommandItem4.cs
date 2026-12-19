// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDebugConsoleCommandItem4 : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16419
{

	// Fields
	private UIDebugConsoleCommandItem4View m_View; // 0xB0
	private UIPopMenuSmallControler m_PopMenu; // 0xB8
	private UIDebugConsoleCommandItem4.Data m_Data; // 0xC0
	private string m_CurValue; // 0xC8
	public UIDebugConsoleCommandItem4.OnRunCmd OnRunCmdHandler; // 0xD0

	// Methods

	// RVA: 0x1D9D070 Offset: 0x1D9D070 VA: 0x1D9D070
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D9D114 Offset: 0x1D9D114 VA: 0x1D9D114 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D9D420 Offset: 0x1D9D420 VA: 0x1D9D420 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1D9D968 Offset: 0x1D9D968 VA: 0x1D9D968 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1D9D9F8 Offset: 0x1D9D9F8 VA: 0x1D9D9F8 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1D9DA6C Offset: 0x1D9DA6C VA: 0x1D9DA6C
	private void OnPopupClick() { }

	// RVA: 0x1D9DBE4 Offset: 0x1D9DBE4 VA: 0x1D9DBE4
	private void UpdateArg1Type(object targetArg1Type) { }

	// RVA: 0x1D9DCC4 Offset: 0x1D9DCC4 VA: 0x1D9DCC4
	private void OnCmdClick() { }

	// RVA: 0x1D9DED4 Offset: 0x1D9DED4 VA: 0x1D9DED4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D9DF5C Offset: 0x1D9DF5C VA: 0x1D9DF5C
	private PopMenuData <OnPopupClick>b__12_0(string item) { }

	// RVA: 0x1D9E05C Offset: 0x1D9E05C VA: 0x1D9E05C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16417
{

	// Fields
	public string name; // 0x10
	public string cmd; // 0x18
	public string arg1Name; // 0x20
	public string arg2Name; // 0x28
	public string arg3Name; // 0x30
	public string arg4Name; // 0x38
	public string arg1Value; // 0x40
	public string arg2Value; // 0x48
	public string arg3Value; // 0x50
	public string arg4Value; // 0x58
	public Dictionary<string, uint> popMenuMap; // 0x60

	// Methods

	// RVA: 0x1D9E064 Offset: 0x1D9E064 VA: 0x1D9E064
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16418
{

	// Methods

	// RVA: 0x1D9E280 Offset: 0x1D9E280 VA: 0x1D9E280
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D9E33C Offset: 0x1D9E33C VA: 0x1D9E33C Slot: 13
	public virtual void Invoke(string cmd, string arg1, string arg2, string arg3, string arg4);

	// RVA: 0x1D9E350 Offset: 0x1D9E350 VA: 0x1D9E350 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, string arg1, string arg2, string arg3, string arg4, AsyncCallback callback, object object);

	// RVA: 0x1D9E3B0 Offset: 0x1D9E3B0 VA: 0x1D9E3B0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
