// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudObGlobalEventPollController : UIBaseController // TypeDefIndex: 21733
{

	// Fields
	private UIHudObGlobalEventPollView m_View; // 0xB0
	private JCCHEOPPPIP m_GameEventMgr; // 0xB8
	private List<UIHudObGlobalEventPanelController.GlobalEventItem> m_OpenedCheckBox; // 0xC0
	private List<UIHudObGlobalEventPollController.GlobalEventToggleItem> m_OpenedToggleBtns; // 0xC8
	private List<UIHudObGlobalEventPollController.PollResultItem> m_OpenedPollResults; // 0xD0
	private List<byte> m_EventIdListSelected; // 0xD8

	// Methods

	// RVA: 0x373EE24 Offset: 0x373EE24 VA: 0x373EE24
	public static ResourceID GetResourceID() { }

	// RVA: 0x373EED0 Offset: 0x373EED0 VA: 0x373EED0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x373F3DC Offset: 0x373F3DC VA: 0x373F3DC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x373F284 Offset: 0x373F284 VA: 0x373F284
	private void SetUIData() { }

	// RVA: 0x373FD3C Offset: 0x373FD3C VA: 0x373FD3C
	public void SetPollData() { }

	// RVA: 0x37413A0 Offset: 0x37413A0 VA: 0x37413A0
	private void OnEventCheckBoxClick(object obj, int idx) { }

	// RVA: 0x3741588 Offset: 0x3741588 VA: 0x3741588
	private void OnEventToggleClick(object obj, int idx) { }

	// RVA: 0x37412E8 Offset: 0x37412E8 VA: 0x37412E8
	private void RefreshConfirmBtn() { }

	// RVA: 0x373F4A0 Offset: 0x373F4A0 VA: 0x373F4A0
	public void SetResultData() { }

	// RVA: 0x3741718 Offset: 0x3741718 VA: 0x3741718
	private void OnPollNtf() { }

	// RVA: 0x3741778 Offset: 0x3741778 VA: 0x3741778
	private void OnConfirm() { }

	// RVA: 0x3741A20 Offset: 0x3741A20 VA: 0x3741A20
	private void OnClose() { }

	// RVA: 0x3741A94 Offset: 0x3741A94 VA: 0x3741A94
	public void .ctor() { }

	// RVA: 0x3741C40 Offset: 0x3741C40 VA: 0x3741C40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3741C48 Offset: 0x3741C48 VA: 0x3741C48
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PollResultItem // TypeDefIndex: 21730
{

	// Fields
	public UILabel eventName; // 0x10
	public UILabel eventRatio; // 0x18
	public UILabel eventCount; // 0x20
	public UIProgressBar progressBar; // 0x28
	public GameObject item; // 0x30

	// Methods

	// RVA: 0x3741710 Offset: 0x3741710 VA: 0x3741710
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GlobalEventToggleItem // TypeDefIndex: 21731
{

	// Fields
	public uint eventID; // 0x10
	public UILabel name; // 0x18
	public UIToggleButton toggle; // 0x20

	// Methods

	// RVA: 0x37412E0 Offset: 0x37412E0 VA: 0x37412E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21732
{

	// Fields
	public static readonly UIHudObGlobalEventPollController.<>c <>9; // 0x0
	public static Predicate<EventDelegate> <>9__12_0; // 0x8
	public static Predicate<EventDelegate> <>9__12_1; // 0x10
	public static Comparison<FKDJNPKIJOK> <>9__16_0; // 0x18

	// Methods

	// RVA: 0x3741C50 Offset: 0x3741C50 VA: 0x3741C50
	private static void .cctor() { }

	// RVA: 0x3741CB4 Offset: 0x3741CB4 VA: 0x3741CB4
	public void .ctor() { }

	// RVA: 0x3741CBC Offset: 0x3741CBC VA: 0x3741CBC
	internal bool <SetPollData>b__12_0(EventDelegate d) { }

	// RVA: 0x3741D14 Offset: 0x3741D14 VA: 0x3741D14
	internal bool <SetPollData>b__12_1(EventDelegate d) { }

	// RVA: 0x3741D6C Offset: 0x3741D6C VA: 0x3741D6C
	internal int <SetResultData>b__16_0(FKDJNPKIJOK a, FKDJNPKIJOK b) { }
}
