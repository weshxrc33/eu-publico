// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIDebugConsoleCommandItem1Popup : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16404
{

	// Fields
	private UIDebugConsoleCommandItem1PopupView m_View; // 0xB0
	private UIDebugConsoleCommandItem1Popup.Data m_Data; // 0xB8
	private UIPopMenuSmallControler m_Arg1Popup; // 0xC0
	private UIPopMenuSmallControler m_Arg2Popup; // 0xC8
	private string m_CurArg1Value; // 0xD0
	private string m_CurArg2Value; // 0xD8
	public UIDebugConsoleCommandItem1Popup.OnRunCmd OnRunCmdHandler; // 0xE0
	public UIDebugConsoleCommandItem1Popup.OnRunCmd OnRunCmdSpHandler; // 0xE8
	public static int panelGroupDepth; // 0x0

	// Methods

	// RVA: 0x1D971FC Offset: 0x1D971FC VA: 0x1D971FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D972A0 Offset: 0x1D972A0 VA: 0x1D972A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D9752C Offset: 0x1D9752C VA: 0x1D9752C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1D98010 Offset: 0x1D98010 VA: 0x1D98010 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1D980A0 Offset: 0x1D980A0 VA: 0x1D980A0 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1D98114 Offset: 0x1D98114 VA: 0x1D98114
	private void OnArg1PopupClick() { }

	// RVA: 0x1D98564 Offset: 0x1D98564 VA: 0x1D98564
	private void UpdateArg1Type(object targetArg1Type) { }

	// RVA: 0x1D98644 Offset: 0x1D98644 VA: 0x1D98644
	private void OnArg2PopupClick() { }

	// RVA: 0x1D98A94 Offset: 0x1D98A94 VA: 0x1D98A94
	private void UpdateArg2Type(object targetArg2Type) { }

	// RVA: 0x1D98B74 Offset: 0x1D98B74 VA: 0x1D98B74
	private void GetInputValue() { }

	// RVA: 0x1D98CD0 Offset: 0x1D98CD0 VA: 0x1D98CD0
	private void OnCmdClick() { }

	// RVA: 0x1D98D7C Offset: 0x1D98D7C VA: 0x1D98D7C
	private void OnCmdSpClick() { }

	// RVA: 0x1D98E28 Offset: 0x1D98E28 VA: 0x1D98E28
	public void .ctor() { }

	// RVA: 0x1D98EB0 Offset: 0x1D98EB0 VA: 0x1D98EB0
	private static void .cctor() { }

	// RVA: 0x1D98F00 Offset: 0x1D98F00 VA: 0x1D98F00
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ArgContainerType // TypeDefIndex: 16401
{

	// Fields
	public int value__; // 0x0
	public const UIDebugConsoleCommandItem1Popup.ArgContainerType None = 0;
	public const UIDebugConsoleCommandItem1Popup.ArgContainerType Input = 1;
	public const UIDebugConsoleCommandItem1Popup.ArgContainerType Popup = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16402
{

	// Fields
	public string cmd; // 0x10
	public string cmdSp; // 0x18
	public string arg1Name; // 0x20
	public UIDebugConsoleCommandItem1Popup.ArgContainerType arg1Container; // 0x28
	public UIDebugConsoleCommandItem1Popup.ArgContainerType arg2Container; // 0x2C
	public string defaultValue1; // 0x30
	public string defaultValue2; // 0x38
	public Dictionary<string, string> arg1ValueMap; // 0x40
	public Dictionary<string, string> arg2ValueMap; // 0x48
	public bool showBg; // 0x50
	public bool adjustDepthOnShow; // 0x51

	// Methods

	// RVA: 0x1D98F08 Offset: 0x1D98F08 VA: 0x1D98F08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16403
{

	// Methods

	// RVA: 0x1D990AC Offset: 0x1D990AC VA: 0x1D990AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D99168 Offset: 0x1D99168 VA: 0x1D99168 Slot: 13
	public virtual void Invoke(string cmd, string arg1, string arg2);

	// RVA: 0x1D9917C Offset: 0x1D9917C VA: 0x1D9917C Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, string arg1, string arg2, AsyncCallback callback, object object);

	// RVA: 0x1D991D8 Offset: 0x1D991D8 VA: 0x1D991D8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
