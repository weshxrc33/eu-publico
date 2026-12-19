// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2FlashStoreBtnController : UIBaseController // TypeDefIndex: 17504
{

	// Fields
	private const string FLASH_STORE_ACTIVITY_ENTRANCE_DISPLAYED_KEY = "FlashStore{0}_EntranceDisplayed_{1}";
	private const string AWARD_TIPS_BUBBLE_DISPLAYED_KEY = "FlashStore{0}_AwardTipsDisplayed_{1}";
	private const string NEW_ACTIVITY_BUBBLE_DISPLAYED_KEY = "FlashStore{0}_NewActivityBubbleDisplayed_{1}";
	private const string HAS_FINISHED_ACTIVITY_BUBBLE_KEY = "T_35_LC_FLASHSTORE_BUBBLE2";
	private const string NEW_FLASH_STORE_ACTIVITY_BUBBLE_KEY = "T_35_LC_FLASHSTORE_BUBBLE1";
	private Coroutine m_HideIntroBubbleCoroutine; // 0xB0
	private UIFlashStoreLobbyEntranceView m_View; // 0xB8
	private UIModelLobbyEventBubble m_UIModelLobbyEventBubble; // 0xC0
	private uint m_FlashStoreActivityID; // 0xC8
	private bool m_IsAwardBubbleDisplaying; // 0xCC
	private UILobbyV2FlashStoreBtnController.EntranceLocation m_EntranceLocation; // 0xD0

	// Properties
	private bool IsReady { get; }

	// Methods

	// RVA: 0x22D2598 Offset: 0x22D2598 VA: 0x22D2598
	private bool get_IsReady() { }

	// RVA: 0x22D2600 Offset: 0x22D2600 VA: 0x22D2600
	public static ResourceID GetResourceID() { }

	// RVA: 0x22D26AC Offset: 0x22D26AC VA: 0x22D26AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22D293C Offset: 0x22D293C VA: 0x22D293C
	private void SetupDefaultState() { }

	// RVA: 0x22D2A5C Offset: 0x22D2A5C VA: 0x22D2A5C
	private void SetCDNIcon() { }

	// RVA: 0x22D2DD8 Offset: 0x22D2DD8 VA: 0x22D2DD8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x22D2E58 Offset: 0x22D2E58 VA: 0x22D2E58
	public void SetViewData(uint flashStoreActivityID, int entranceLocation) { }

	// RVA: 0x22D2F34 Offset: 0x22D2F34 VA: 0x22D2F34
	private void RefreshCountdownLabel() { }

	// RVA: 0x22D335C Offset: 0x22D335C VA: 0x22D335C
	private void OnFlashStoreBtnClick() { }

	// RVA: 0x22D36A8 Offset: 0x22D36A8 VA: 0x22D36A8
	private void SetCurrentFlashStoreActivityBubbleDisplayedIfShown() { }

	// RVA: 0x22D3530 Offset: 0x22D3530 VA: 0x22D3530
	private void SetCurrentFlashStoreActivityDisplayed() { }

	// RVA: 0x22D3A44 Offset: 0x22D3A44 VA: 0x22D3A44
	public void ResetTipsContainer(bool isShow) { }

	// RVA: 0x22D3AC0 Offset: 0x22D3AC0 VA: 0x22D3AC0
	public void ResetIntorGroup() { }

	// RVA: 0x22D3B48 Offset: 0x22D3B48 VA: 0x22D3B48
	public bool RefreshIntroBubble() { }

	// RVA: 0x22D4284 Offset: 0x22D4284 VA: 0x22D4284
	private bool IsAwardBubbleDisplayedToday() { }

	// RVA: 0x22D4054 Offset: 0x22D4054 VA: 0x22D4054
	private bool IsCurrentFlashStoreActivityBubbleDisplayed() { }

	// RVA: 0x22D3838 Offset: 0x22D3838 VA: 0x22D3838
	private void SetAwardTipsDisplayedTodayIfShown() { }

	// RVA: 0x22D41CC Offset: 0x22D41CC VA: 0x22D41CC
	private void StartHideIntroBubbleCoroutine(float duration) { }

	[IteratorStateMachine]
	// RVA: 0x22D448C Offset: 0x22D448C VA: 0x22D448C
	private IEnumerator HideIntroBubbleCoroutine(float duration) { }

	// RVA: 0x22D3150 Offset: 0x22D3150 VA: 0x22D3150
	private void RefreshTips() { }

	// RVA: 0x22D4550 Offset: 0x22D4550 VA: 0x22D4550
	private bool IsCurrentFlashStoreActivityDisplayed() { }

	// RVA: 0x22D46D0 Offset: 0x22D46D0 VA: 0x22D46D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x22D4758 Offset: 0x22D4758 VA: 0x22D4758
	private void <SetCDNIcon>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x22D4784 Offset: 0x22D4784 VA: 0x22D4784
	private void <RefreshCountdownLabel>b__20_0() { }

	// RVA: 0x22D4870 Offset: 0x22D4870 VA: 0x22D4870
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22D4878 Offset: 0x22D4878 VA: 0x22D4878
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EntranceLocation // TypeDefIndex: 17502
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2FlashStoreBtnController.EntranceLocation None = 0;
	public const UILobbyV2FlashStoreBtnController.EntranceLocation BigEvent = 2;
	public const UILobbyV2FlashStoreBtnController.EntranceLocation RevBtn = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HideIntroBubbleCoroutine>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17503
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float duration; // 0x20
	public UILobbyV2FlashStoreBtnController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22D4880 Offset: 0x22D4880 VA: 0x22D4880
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22D48AC Offset: 0x22D48AC VA: 0x22D48AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22D48B0 Offset: 0x22D48B0 VA: 0x22D48B0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22D49D0 Offset: 0x22D49D0 VA: 0x22D49D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22D49D8 Offset: 0x22D49D8 VA: 0x22D49D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22D4A18 Offset: 0x22D4A18 VA: 0x22D4A18 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
