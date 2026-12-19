// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAutoQuickChatV2Controller : UIBaseController // TypeDefIndex: 21119
{

	// Fields
	private UIHudAutoQuickChatV2View m_View; // 0xB0
	private IngameQuickChatV2Manager m_Manager; // 0xB8
	private InGameQuickChatV2 m_LastTriggeredConfig; // 0xC0
	private uint m_AutoHideCallId; // 0xC8
	private float m_TriggerStartTime; // 0xCC
	private float m_TriggerDuration; // 0xD0
	private Vector3 m_TargetPosition; // 0xD4
	private bool m_HasTargetPosition; // 0xE0

	// Properties
	private UIHudQuickChatV2ComboController m_ComboCtrl { get; }

	// Methods

	// RVA: 0x33F49D0 Offset: 0x33F49D0 VA: 0x33F49D0
	private UIHudQuickChatV2ComboController get_m_ComboCtrl() { }

	// RVA: 0x33F4AEC Offset: 0x33F4AEC VA: 0x33F4AEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x33F4BA0 Offset: 0x33F4BA0 VA: 0x33F4BA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33F4E90 Offset: 0x33F4E90 VA: 0x33F4E90 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x33F508C Offset: 0x33F508C VA: 0x33F508C
	private void Update() { }

	// RVA: 0x33F5254 Offset: 0x33F5254 VA: 0x33F5254
	private void UpdateContent() { }

	// RVA: 0x33F54F8 Offset: 0x33F54F8 VA: 0x33F54F8
	private string GetSmartBubbleText() { }

	// RVA: 0x33F5734 Offset: 0x33F5734 VA: 0x33F5734
	private bool CheckCanTrigger(InGameQuickChatV2Message msgData) { }

	// RVA: 0x33F5844 Offset: 0x33F5844 VA: 0x33F5844
	private void SetTriggerData(InGameQuickChatV2Message msgData) { }

	// RVA: 0x33F50EC Offset: 0x33F50EC VA: 0x33F50EC
	private void UpdateCountdown() { }

	// RVA: 0x33F59D4 Offset: 0x33F59D4 VA: 0x33F59D4
	private void OnSendChatBtnClick() { }

	// RVA: 0x33F5ABC Offset: 0x33F5ABC VA: 0x33F5ABC
	public void TryShowByTriggerData(InGameQuickChatV2Message msgdata) { }

	// RVA: 0x33F5E2C Offset: 0x33F5E2C VA: 0x33F5E2C
	private void NotifyComboBeforeHide() { }

	// RVA: 0x33F5F18 Offset: 0x33F5F18 VA: 0x33F5F18 Slot: 39
	public override void Show() { }

	// RVA: 0x33F6018 Offset: 0x33F6018 VA: 0x33F6018 Slot: 40
	public override void Hide() { }

	// RVA: 0x33F5CF0 Offset: 0x33F5CF0 VA: 0x33F5CF0
	private void ScheduleAutoHide() { }

	// RVA: 0x33F4FD0 Offset: 0x33F4FD0 VA: 0x33F4FD0
	private void CancelAutoHide() { }

	// RVA: 0x33F608C Offset: 0x33F608C VA: 0x33F608C
	private void OnDismissBubble(uint configId) { }

	// RVA: 0x33F6128 Offset: 0x33F6128 VA: 0x33F6128 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x33F618C Offset: 0x33F618C VA: 0x33F618C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x33F6248 Offset: 0x33F6248 VA: 0x33F6248
	private void <ScheduleAutoHide>b__24_0() { }

	// RVA: 0x33F627C Offset: 0x33F627C VA: 0x33F627C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33F6284 Offset: 0x33F6284 VA: 0x33F6284
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x33F628C Offset: 0x33F628C VA: 0x33F628C
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x33F6294 Offset: 0x33F6294 VA: 0x33F6294
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x33F629C Offset: 0x33F629C VA: 0x33F629C
	public void <>iFixBaseProxy_OnUIClose() { }
}
