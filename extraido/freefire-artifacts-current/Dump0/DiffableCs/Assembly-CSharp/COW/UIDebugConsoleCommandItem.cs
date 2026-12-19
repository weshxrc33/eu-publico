// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDebugConsoleCommandItem : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16397
{

	// Fields
	private UIDebugConsoleCommandItemView m_View; // 0xB0
	private UIDebugConsoleCommandItem.Data m_Data; // 0xB8
	public UIDebugConsoleCommandItem.OnRunCmd OnRunCmdHandler; // 0xC0

	// Methods

	// RVA: 0x1D95E6C Offset: 0x1D95E6C VA: 0x1D95E6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D95F10 Offset: 0x1D95F10 VA: 0x1D95F10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D9613C Offset: 0x1D9613C VA: 0x1D9613C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1D963A0 Offset: 0x1D963A0 VA: 0x1D963A0 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1D96430 Offset: 0x1D96430 VA: 0x1D96430 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1D962F0 Offset: 0x1D962F0 VA: 0x1D962F0
	public void ChangeNameColor(bool enable) { }

	// RVA: 0x1D964A4 Offset: 0x1D964A4 VA: 0x1D964A4
	private void OnCmdClick() { }

	// RVA: 0x1D96524 Offset: 0x1D96524 VA: 0x1D96524
	public void .ctor() { }

	// RVA: 0x1D965AC Offset: 0x1D965AC VA: 0x1D965AC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 16395
{

	// Fields
	public string name; // 0x10
	public string cmd; // 0x18
	public bool changeNameColor; // 0x20

	// Methods

	// RVA: 0x1D965B4 Offset: 0x1D965B4 VA: 0x1D965B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRunCmd : MulticastDelegate // TypeDefIndex: 16396
{

	// Methods

	// RVA: 0x1D96670 Offset: 0x1D96670 VA: 0x1D96670
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D96724 Offset: 0x1D96724 VA: 0x1D96724 Slot: 13
	public virtual void Invoke(string cmd);

	// RVA: 0x1D96738 Offset: 0x1D96738 VA: 0x1D96738 Slot: 14
	public virtual IAsyncResult BeginInvoke(string cmd, AsyncCallback callback, object object);

	// RVA: 0x1D96788 Offset: 0x1D96788 VA: 0x1D96788 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
