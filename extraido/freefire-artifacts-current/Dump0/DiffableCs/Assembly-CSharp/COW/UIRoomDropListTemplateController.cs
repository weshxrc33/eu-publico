// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomDropListTemplateController : UIBaseController // TypeDefIndex: 23302
{

	// Fields
	private UIRoomDropListTemplateView m_View; // 0xB0
	private UIRoomDropListTemplateController.OnDropBtnClick m_OnDropBtnClickCallback; // 0xB8
	private UIPopMenuSmallControler m_PopMenuSmallControler; // 0xC0
	private int m_BaseDepth; // 0xC8
	[CompilerGenerated]
	private UIModelCustomRoom.ECustomRoomGameSetting <SettingEnum>k__BackingField; // 0xCC

	// Properties
	public UIModelCustomRoom.ECustomRoomGameSetting SettingEnum { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3F037B0 Offset: 0x3F037B0 VA: 0x3F037B0
	public UIModelCustomRoom.ECustomRoomGameSetting get_SettingEnum() { }

	[CompilerGenerated]
	// RVA: 0x3F037B8 Offset: 0x3F037B8 VA: 0x3F037B8
	private void set_SettingEnum(UIModelCustomRoom.ECustomRoomGameSetting value) { }

	// RVA: 0x3F037C0 Offset: 0x3F037C0 VA: 0x3F037C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F0386C Offset: 0x3F0386C VA: 0x3F0386C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F03B00 Offset: 0x3F03B00 VA: 0x3F03B00 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F03B74 Offset: 0x3F03B74 VA: 0x3F03B74
	public void SetDropListInfoAndDefault(string labelTxt, UIRoomDropListTemplateController.OnDropBtnClick callback, string text, float maxCnt = 4.5) { }

	// RVA: 0x3F03D98 Offset: 0x3F03D98 VA: 0x3F03D98
	public void SetDropListInfo(string labelTxt, UIRoomDropListTemplateController.OnDropBtnClick callback, float maxCnt = 4.5, float popMenuOffset = 346, int popMenuWidth = 260, UIModelCustomRoom.ECustomRoomGameSetting setting = 0, PopUpStyle style = 1) { }

	// RVA: 0x3F04334 Offset: 0x3F04334 VA: 0x3F04334
	public void SetEnabled(bool enabled) { }

	// RVA: 0x3F04418 Offset: 0x3F04418 VA: 0x3F04418
	public void SetDropListDepth(int depth) { }

	// RVA: 0x3F044A4 Offset: 0x3F044A4 VA: 0x3F044A4
	public void SetSelectedText(string txt) { }

	// RVA: -1 Offset: -1 Slot: 23
	protected override T OpenChildController<T>(Transform parent, Vector3 localPosition, EUIAnchor anchor = 0, bool noCache = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E7B84 Offset: 0x79E7B84 VA: 0x79E7B84
	|-UIRoomDropListTemplateController.OpenChildController<object>
	*/

	// RVA: 0x3F045CC Offset: 0x3F045CC VA: 0x3F045CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F04654 Offset: 0x3F04654 VA: 0x3F04654
	private void <SetDropListInfoAndDefault>b__12_0() { }

	[CompilerGenerated]
	// RVA: 0x3F046B4 Offset: 0x3F046B4 VA: 0x3F046B4
	private void <SetDropListInfo>b__13_0() { }

	// RVA: 0x3F04714 Offset: 0x3F04714 VA: 0x3F04714
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F0471C Offset: 0x3F0471C VA: 0x3F0471C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnDropBtnClick : MulticastDelegate // TypeDefIndex: 23301
{

	// Methods

	// RVA: 0x3F04784 Offset: 0x3F04784 VA: 0x3F04784
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x3F04824 Offset: 0x3F04824 VA: 0x3F04824 Slot: 13
	public virtual List<PopMenuData> Invoke();

	// RVA: 0x3F04838 Offset: 0x3F04838 VA: 0x3F04838 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x3F04890 Offset: 0x3F04890 VA: 0x3F04890 Slot: 15
	public virtual List<PopMenuData> EndInvoke(IAsyncResult result);
}
