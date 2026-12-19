// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudRouletteChatController : UIBaseController // TypeDefIndex: 21959
{

	// Fields
	private static float MaxMoveDis; // 0x0
	private static float CancelRadius; // 0x4
	private static float CancelRadiusSquare; // 0x8
	private UIHudRouletteChatView m_View; // 0xB0
	private List<UIHudRouletteItem> m_ItemList; // 0xB8
	private UIHudRouletteItem m_SelectItem; // 0xC0
	private int m_SelectIndex; // 0xC8
	private UIModelQuickMessage m_QuickMsgModel; // 0xD0
	private float m_FixedRatio; // 0xD8
	private bool m_ShowedServerData; // 0xDC
	private bool m_ShowedDefaultData; // 0xDD

	// Methods

	// RVA: 0x389BD94 Offset: 0x389BD94 VA: 0x389BD94
	public static ResourceID GetResourceID() { }

	// RVA: 0x389BE40 Offset: 0x389BE40 VA: 0x389BE40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x389C038 Offset: 0x389C038 VA: 0x389C038 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x389C6E0 Offset: 0x389C6E0 VA: 0x389C6E0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x389C778 Offset: 0x389C778 VA: 0x389C778 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x389C7DC Offset: 0x389C7DC VA: 0x389C7DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x389C5A4 Offset: 0x389C5A4 VA: 0x389C5A4
	private void RefreshMsg() { }

	// RVA: 0x389C840 Offset: 0x389C840 VA: 0x389C840
	private void SetMsgs() { }

	// RVA: 0x389CA5C Offset: 0x389CA5C VA: 0x389CA5C
	private void PlayAnimation(bool flag) { }

	// RVA: 0x389CADC Offset: 0x389CADC VA: 0x389CADC
	public void SetViewData(Vector3 curDirection, bool isShow, bool globalStop) { }

	// RVA: 0x389D0F4 Offset: 0x389D0F4 VA: 0x389D0F4 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x389D2EC Offset: 0x389D2EC VA: 0x389D2EC
	public void .ctor() { }

	// RVA: 0x389D384 Offset: 0x389D384 VA: 0x389D384
	private static void .cctor() { }

	// RVA: 0x389D3E4 Offset: 0x389D3E4 VA: 0x389D3E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x389D3EC Offset: 0x389D3EC VA: 0x389D3EC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x389D3F4 Offset: 0x389D3F4 VA: 0x389D3F4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x389D3FC Offset: 0x389D3FC VA: 0x389D3FC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x389D404 Offset: 0x389D404 VA: 0x389D404
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21958
{

	// Fields
	public static readonly UIHudRouletteChatController.<>c <>9; // 0x0
	public static Action <>9__21_0; // 0x8
	public static Action <>9__21_1; // 0x10

	// Methods

	// RVA: 0x389D40C Offset: 0x389D40C VA: 0x389D40C
	private static void .cctor() { }

	// RVA: 0x389D470 Offset: 0x389D470 VA: 0x389D470
	public void .ctor() { }

	// RVA: 0x389D478 Offset: 0x389D478 VA: 0x389D478
	internal void <SetControllerCursorEvent>b__21_0() { }

	// RVA: 0x389D4D0 Offset: 0x389D4D0 VA: 0x389D4D0
	internal void <SetControllerCursorEvent>b__21_1() { }
}
