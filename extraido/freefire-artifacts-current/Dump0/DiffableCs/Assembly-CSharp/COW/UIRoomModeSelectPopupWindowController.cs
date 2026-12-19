// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomModeSelectPopupWindowController : UIPopupWindowController, IEasyList // TypeDefIndex: 23328
{

	// Fields
	private UIRoomModeSelectPopupWindowView m_View; // 0xF0
	private List<UIRoomModeSelectPopupItemController> m_GroupModes; // 0xF8
	private UIWidget m_PasswordWidget; // 0x100
	private UIWidget m_SimulatorWidget; // 0x108
	private List<string> m_PasswordIDs; // 0x110
	private List<string> m_SimulatorIDs; // 0x118
	private List<string> m_PasswordAllIDs; // 0x120
	private List<string> m_SimulatorAllIDs; // 0x128
	private List<MultiPopMenuListData> m_PopMenuListPasswords; // 0x130
	private List<MultiPopMenuListData> m_PopMenuListSimulators; // 0x138
	private static bool[] m_LastSelectGameModes; // 0x0
	private static int m_LastSelectPasswordIndex; // 0x8
	private static int m_LastSelectSimulatorIndex; // 0xC

	// Methods

	// RVA: 0x3F20408 Offset: 0x3F20408 VA: 0x3F20408
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F204B4 Offset: 0x3F204B4 VA: 0x3F204B4
	public static void ClearSavedData() { }

	// RVA: 0x3F20658 Offset: 0x3F20658 VA: 0x3F20658 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3F206C8 Offset: 0x3F206C8 VA: 0x3F206C8 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3F207A8 Offset: 0x3F207A8 VA: 0x3F207A8
	public void OnCountDownStarted() { }

	// RVA: 0x3F2082C Offset: 0x3F2082C VA: 0x3F2082C
	public void OnCountDownUpdate(string countDownTxt) { }

	// RVA: 0x3F208A8 Offset: 0x3F208A8 VA: 0x3F208A8
	public void OnCountDownFinished() { }

	// RVA: 0x3F20970 Offset: 0x3F20970 VA: 0x3F20970 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F215AC Offset: 0x3F215AC VA: 0x3F215AC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F2181C Offset: 0x3F2181C VA: 0x3F2181C
	private void UpdateGroupMode() { }

	// RVA: 0x3F21954 Offset: 0x3F21954 VA: 0x3F21954
	public void OnClickPassword() { }

	// RVA: 0x3F2143C Offset: 0x3F2143C VA: 0x3F2143C
	private void UpdatePasswordView() { }

	// RVA: 0x3F21BAC Offset: 0x3F21BAC VA: 0x3F21BAC
	public void OnClickSimulator() { }

	// RVA: 0x3F214F4 Offset: 0x3F214F4 VA: 0x3F214F4
	private void UpdateSimulatorView() { }

	// RVA: 0x3F21E04 Offset: 0x3F21E04 VA: 0x3F21E04
	private void OnClickApplyBtn() { }

	// RVA: 0x3F21E70 Offset: 0x3F21E70 VA: 0x3F21E70
	public void .ctor() { }

	// RVA: 0x3F2235C Offset: 0x3F2235C VA: 0x3F2235C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3F223E4 Offset: 0x3F223E4 VA: 0x3F223E4
	private void <OnClickPassword>b__23_0(List<string> ids) { }

	[CompilerGenerated]
	// RVA: 0x3F22410 Offset: 0x3F22410 VA: 0x3F22410
	private void <OnClickSimulator>b__25_0(List<string> ids) { }

	// RVA: 0x3F2243C Offset: 0x3F2243C VA: 0x3F2243C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F22444 Offset: 0x3F22444 VA: 0x3F22444
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
