// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudObGlobalEventPanelController : UIBaseController // TypeDefIndex: 21729
{

	// Fields
	private const string JumpHeight = "JumpHeight";
	private const string JumpHeightOne = "JumpHeightOne";
	private const string JumpHeightTwo = "JumpHeightTwo";
	private const string MovementSpeed = "MovementSpeed";
	private const string MovementSpeedOne = "MovementSpeedOne";
	private const string MovementSpeedTwo = "MovementSpeedTwo";
	private const string MovementSpeedThree = "MovementSpeedThree";
	private UIHudObGlobalEventPanelView m_View; // 0xB0
	private int[] m_PollDurationOptions; // 0xB8
	private int[] m_PollEventCountOptions; // 0xC0
	private List<byte> m_EventIdListSelected; // 0xC8
	private List<UICheckboxButton> m_CheckBoxList; // 0xD0
	private bool isCD; // 0xD8
	private UITimeLabelHelper m_TimeHelper; // 0xE0
	private JCCHEOPPPIP m_EventManager; // 0xE8
	private UIDetailTipsInGameController m_DetailTips; // 0xF0

	// Methods

	// RVA: 0x373AD94 Offset: 0x373AD94 VA: 0x373AD94
	public static ResourceID GetResourceID() { }

	// RVA: 0x373AE40 Offset: 0x373AE40 VA: 0x373AE40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x373C514 Offset: 0x373C514 VA: 0x373C514 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x373B470 Offset: 0x373B470 VA: 0x373B470
	private void SetUIData() { }

	// RVA: 0x373CB70 Offset: 0x373CB70 VA: 0x373CB70
	private void SetJumpAndMove(RoomOBEventData oBEventData) { }

	// RVA: 0x373D194 Offset: 0x373D194 VA: 0x373D194
	private void OnJumpSelectCallback(UIToggleButton selectButton) { }

	// RVA: 0x373D388 Offset: 0x373D388 VA: 0x373D388
	private void OnJumpUnSelectCallback(UIToggleButton selectButton) { }

	// RVA: 0x373D510 Offset: 0x373D510 VA: 0x373D510
	private void OnMoveSelectCallback(UIToggleButton selectButton) { }

	// RVA: 0x373D7B0 Offset: 0x373D7B0 VA: 0x373D7B0
	private void OnMoveUnSelectCallback(UIToggleButton selectButton) { }

	// RVA: 0x373C8B4 Offset: 0x373C8B4 VA: 0x373C8B4
	private void OnJumpCheckClick() { }

	// RVA: 0x373C9F8 Offset: 0x373C9F8 VA: 0x373C9F8
	private void OnMoveCheckClick() { }

	// RVA: 0x373D9E4 Offset: 0x373D9E4 VA: 0x373D9E4
	private void Update() { }

	// RVA: 0x373DDF4 Offset: 0x373DDF4 VA: 0x373DDF4
	private void OnEventCheckBoxClick(object obj, int idx) { }

	// RVA: 0x373D0B8 Offset: 0x373D0B8 VA: 0x373D0B8
	private void RefreshConfirmBtn() { }

	// RVA: 0x373C64C Offset: 0x373C64C VA: 0x373C64C
	private void OnPollCheckBoxClick() { }

	// RVA: 0x373E138 Offset: 0x373E138 VA: 0x373E138
	private void OnSingleToggleClick() { }

	// RVA: 0x373E1FC Offset: 0x373E1FC VA: 0x373E1FC
	private void OnMultipleToggleClick() { }

	// RVA: 0x373E2C0 Offset: 0x373E2C0 VA: 0x373E2C0
	private void OnConfirm() { }

	// RVA: 0x373E048 Offset: 0x373E048 VA: 0x373E048
	private int GetMaxCheckableEventCount() { }

	// RVA: 0x373DA80 Offset: 0x373DA80 VA: 0x373DA80
	private void RefreshCD() { }

	// RVA: 0x373E760 Offset: 0x373E760 VA: 0x373E760
	private void OnCDEndNtf() { }

	// RVA: 0x373E7C0 Offset: 0x373E7C0 VA: 0x373E7C0
	private void OnClose() { }

	// RVA: 0x373E834 Offset: 0x373E834 VA: 0x373E834
	private void OnTipsClick() { }

	// RVA: 0x373EC28 Offset: 0x373EC28 VA: 0x373EC28
	public void .ctor() { }

	// RVA: 0x373ED34 Offset: 0x373ED34 VA: 0x373ED34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x373ED3C Offset: 0x373ED3C VA: 0x373ED3C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GlobalEventItem // TypeDefIndex: 21727
{

	// Fields
	public byte eventID; // 0x10
	public UILabel name; // 0x18
	public UICheckboxButton checkBox; // 0x20

	// Methods

	// RVA: 0x373D070 Offset: 0x373D070 VA: 0x373D070
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21728
{

	// Fields
	public static readonly UIHudObGlobalEventPanelController.<>c <>9; // 0x0
	public static Predicate<int> <>9__20_0; // 0x8

	// Methods

	// RVA: 0x373ED44 Offset: 0x373ED44 VA: 0x373ED44
	private static void .cctor() { }

	// RVA: 0x373EDA8 Offset: 0x373EDA8 VA: 0x373EDA8
	public void .ctor() { }

	// RVA: 0x373EDB0 Offset: 0x373EDB0 VA: 0x373EDB0
	internal bool <SetUIData>b__20_0(int m) { }
}
