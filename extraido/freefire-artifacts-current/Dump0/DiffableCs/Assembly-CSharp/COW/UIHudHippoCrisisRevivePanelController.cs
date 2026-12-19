// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisisRevivePanelController : UIBaseController // TypeDefIndex: 24064
{

	// Fields
	private static int REQUEST_REVIVE_COOL_DOWN_M_SEC; // 0x0
	private static Color BG_ENABLE_COLOR; // 0x4
	private static Color LABEL_ENABLE_COLOR; // 0x14
	private static Color BG_DISABLE_COLOR; // 0x24
	private static Color LABEL_DISABLE_COLOR; // 0x34
	private static int PHASE_PREPARE_COUNT_DOWN_M_SEC; // 0x44
	private UIHudHippoCrisisRevivePanelView m_View; // 0xB0
	private StringBuilder m_CoolDownStrBuilder; // 0xB8
	private int m_LastRequestClickTimeMS; // 0xC0
	private UIHudHippoCrisisRevivePanelController.EHippoCrisisReviveBtnState m_CurReviveBtnState; // 0xC4

	// Methods

	// RVA: 0x42642EC Offset: 0x42642EC VA: 0x42642EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x4264398 Offset: 0x4264398 VA: 0x4264398 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4264AA0 Offset: 0x4264AA0 VA: 0x4264AA0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4264BC0 Offset: 0x4264BC0 VA: 0x4264BC0
	private void Update() { }

	// RVA: 0x4264EB0 Offset: 0x4264EB0 VA: 0x4264EB0
	private void OnQuitRevive(uint playerId) { }

	// RVA: 0x42646E4 Offset: 0x42646E4 VA: 0x42646E4
	private void RefreshState(bool isForce = false) { }

	// RVA: 0x4264C44 Offset: 0x4264C44 VA: 0x4264C44
	private void RefreshCountDownLabel() { }

	// RVA: 0x4264FE4 Offset: 0x4264FE4 VA: 0x4264FE4
	private void OnPlayerReviveCountChanged() { }

	// RVA: 0x4265048 Offset: 0x4265048 VA: 0x4265048
	private void OnRequestReviveClick() { }

	// RVA: 0x42652D8 Offset: 0x42652D8 VA: 0x42652D8
	public void .ctor() { }

	// RVA: 0x4265360 Offset: 0x4265360 VA: 0x4265360
	private static void .cctor() { }

	// RVA: 0x4265434 Offset: 0x4265434 VA: 0x4265434
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x426543C Offset: 0x426543C VA: 0x426543C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EHippoCrisisReviveBtnState // TypeDefIndex: 24063
{

	// Fields
	public int value__; // 0x0
	public const UIHudHippoCrisisRevivePanelController.EHippoCrisisReviveBtnState CAN_REQUEST = 0;
	public const UIHudHippoCrisisRevivePanelController.EHippoCrisisReviveBtnState IN_REQUEST_COOLDOWN = 1;
	public const UIHudHippoCrisisRevivePanelController.EHippoCrisisReviveBtnState CAN_NOT_REQUEST = 2;
}
