// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDebugConsoleCommandItem2Popup : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16410
{

	// Fields
	private UIDebugConsoleCommandItem2PopupView m_View; // 0xB0
	private UIDebugConsoleCommandItem2Popup.Data m_Data; // 0xB8
	private UIPopMenuSmallControler m_Arg1Popup; // 0xC0
	private UIPopMenuSmallControler m_Arg2Popup; // 0xC8
	private string m_CurArg1Value; // 0xD0
	private string m_CurArg2Value; // 0xD8
	public UIDebugConsoleCommandItem2Popup.OnRunCmd OnRunCmdHandler; // 0xE0

	// Methods

	// RVA: 0x1D9A008 Offset: 0x1D9A008 VA: 0x1D9A008
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D9A0AC Offset: 0x1D9A0AC VA: 0x1D9A0AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D9A2D8 Offset: 0x1D9A2D8 VA: 0x1D9A2D8 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1D9A998 Offset: 0x1D9A998 VA: 0x1D9A998 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1D9AA28 Offset: 0x1D9AA28 VA: 0x1D9AA28 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1D9AA9C Offset: 0x1D9AA9C VA: 0x1D9AA9C
	public void UpdateCurPopMenus(List<string> list) { }

	// RVA: 0x1D9ABFC Offset: 0x1D9ABFC VA: 0x1D9ABFC
	private void OnArg1PopupClick() { }

	// RVA: 0x1D9AD74 Offset: 0x1D9AD74 VA: 0x1D9AD74
	private void UpdateArg1Type(object targetArg1Type) { }

	// RVA: 0x1D9AE54 Offset: 0x1D9AE54 VA: 0x1D9AE54
	private void OnArg2PopupClick() { }

	// RVA: 0x1D9AFE4 Offset: 0x1D9AFE4 VA: 0x1D9AFE4
	private void UpdateArg2Type(object targetArg2Type) { }

	// RVA: 0x1D9B0C4 Offset: 0x1D9B0C4 VA: 0x1D9B0C4
	private void OnCmdClick() { }

	// RVA: 0x1D9B148 Offset: 0x1D9B148 VA: 0x1D9B148
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D9B1D0 Offset: 0x1D9B1D0 VA: 0x1D9B1D0
	private PopMenuData <OnArg1PopupClick>b__15_0(string item) { }

	[CompilerGenerated]
	// RVA: 0x1D9B310 Offset: 0x1D9B310 VA: 0x1D9B310
	private PopMenuData <OnArg2PopupClick>b__17_0(string item) { }

	// RVA: 0x1D9B450 Offset: 0x1D9B450 VA: 0x1D9B450
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16408
{

	// Fields
	public string name; // 0x10
	public string cmd; // 0x18
	public string arg1Name; // 0x20
	public string arg2Name; // 0x28
	public Dictionary<string, List<string>> argValueMap; // 0x30
	public string arg1InitValue; // 0x38
	public string arg2InitValue; // 0x40
	public PopUpStyle style; // 0x48
	public Action pop2ClickedAction; // 0x50
	public int depth; // 0x58

	// Methods

	// RVA: 0x1D9B458 Offset: 0x1D9B458 VA: 0x1D9B458
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16409
{

	// Methods

	// RVA: 0x1D9B608 Offset: 0x1D9B608 VA: 0x1D9B608
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D9B6C4 Offset: 0x1D9B6C4 VA: 0x1D9B6C4 Slot: 13
	public virtual void Invoke(string cmd, string arg1, string arg2);

	// RVA: 0x1D9B6D8 Offset: 0x1D9B6D8 VA: 0x1D9B6D8 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, string arg1, string arg2, AsyncCallback callback, object object);

	// RVA: 0x1D9B734 Offset: 0x1D9B734 VA: 0x1D9B734 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
