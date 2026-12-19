// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2LocalActivityController : UIBaseController // TypeDefIndex: 17537
{

	// Fields
	private UILobbyV2LocalActivityView m_View; // 0xB0
	private UICountDownController m_LocalActivityCountDownCtrl; // 0xB8
	private string m_OpenUrl; // 0xC0
	private LocalEventEntranceDesc m_EntranceDesc; // 0xC8
	private UITipsNormalController m_TipV2Ctrl; // 0xD0
	private UIModelActivity m_ModelActivity; // 0xD8
	private uint m_TipTypeValue; // 0xE0

	// Methods

	// RVA: 0x22FF6C0 Offset: 0x22FF6C0 VA: 0x22FF6C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x22FF76C Offset: 0x22FF76C VA: 0x22FF76C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22FF9F8 Offset: 0x22FF9F8 VA: 0x22FF9F8
	public void SetDataAndView(LocalEventEntranceDesc EntranceDesc) { }

	// RVA: 0x22FFB2C Offset: 0x22FFB2C VA: 0x22FFB2C
	private void RefreshLocalActivityCountDown() { }

	// RVA: 0x22FFDD8 Offset: 0x22FFDD8 VA: 0x22FFDD8
	private void RefreshV2RedPoint() { }

	// RVA: 0x2300194 Offset: 0x2300194 VA: 0x2300194 Slot: 56
	protected virtual bool ShowV2GiftIcon() { }

	// RVA: 0x23001F0 Offset: 0x23001F0 VA: 0x23001F0 Slot: 57
	protected virtual bool ShowV2RedPoint() { }

	// RVA: 0x2300264 Offset: 0x2300264 VA: 0x2300264 Slot: 58
	public virtual bool IsShowRedPointTip() { }

	// RVA: 0x23002D8 Offset: 0x23002D8 VA: 0x23002D8
	public void ResetCountdownContainer(bool isShow) { }

	// RVA: 0x2300360 Offset: 0x2300360 VA: 0x2300360
	private void GotoLocalActivity() { }

	// RVA: 0x2300474 Offset: 0x2300474 VA: 0x2300474 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23004D8 Offset: 0x23004D8 VA: 0x23004D8
	public void .ctor() { }

	// RVA: 0x2300560 Offset: 0x2300560 VA: 0x2300560
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2300568 Offset: 0x2300568 VA: 0x2300568
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17536
{

	// Fields
	public static readonly UILobbyV2LocalActivityController.<>c <>9; // 0x0
	public static OnFinished <>9__10_0; // 0x8

	// Methods

	// RVA: 0x2300570 Offset: 0x2300570 VA: 0x2300570
	private static void .cctor() { }

	// RVA: 0x23005D4 Offset: 0x23005D4 VA: 0x23005D4
	public void .ctor() { }

	// RVA: 0x23005DC Offset: 0x23005DC VA: 0x23005DC
	internal void <RefreshLocalActivityCountDown>b__10_0() { }
}
