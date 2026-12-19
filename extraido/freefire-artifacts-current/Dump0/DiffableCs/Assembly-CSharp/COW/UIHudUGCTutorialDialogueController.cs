// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCTutorialDialogueController : UIBaseController // TypeDefIndex: 18828
{

	// Fields
	private UIHudUGCTutorialDialogueView m_View; // 0xB0
	private TypewriterEffect m_TypewriterEffect; // 0xB8
	private Action m_OnLineComplete; // 0xC0
	private bool m_IsTyping; // 0xC8
	private bool m_TypewriterRegistered; // 0xC9
	private bool m_MaskClickRegistered; // 0xCA
	private bool m_IsInDelay; // 0xCB
	private string m_PendingContent; // 0xD0
	private uint m_DelayCallId; // 0xD8
	private const float CHARS_PER_SECOND = 30;
	public const int DIALOGUE_PANEL_DEPTH = 985;

	// Methods

	// RVA: 0x2909978 Offset: 0x2909978 VA: 0x2909978
	public static ResourceID GetResourceID() { }

	// RVA: 0x2909A2C Offset: 0x2909A2C VA: 0x2909A2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x290A0B4 Offset: 0x290A0B4 VA: 0x290A0B4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x290A880 Offset: 0x290A880 VA: 0x290A880
	public void ShowDialogue(string speaker, string content, Action onLineComplete) { }

	// RVA: 0x290AD84 Offset: 0x290AD84 VA: 0x290AD84
	private int TryConsumeDelayDialogue() { }

	// RVA: 0x290B0C0 Offset: 0x290B0C0 VA: 0x290B0C0
	private void StartContentDelay(string content, int delaySeconds) { }

	// RVA: 0x290B8A8 Offset: 0x290B8A8 VA: 0x290B8A8
	private void OnDialogueDelayFinished() { }

	// RVA: 0x290A174 Offset: 0x290A174 VA: 0x290A174
	private void CancelDelayCall() { }

	// RVA: 0x290B444 Offset: 0x290B444 VA: 0x290B444
	private void EnsureContentVisible() { }

	// RVA: 0x290B550 Offset: 0x290B550 VA: 0x290B550
	private void StartTypewriter(string content) { }

	// RVA: 0x290BA24 Offset: 0x290BA24 VA: 0x290BA24
	public void HideDialogue() { }

	// RVA: 0x290BBA0 Offset: 0x290BBA0 VA: 0x290BBA0
	private void OnClickMaskBG() { }

	// RVA: 0x290B9C4 Offset: 0x290B9C4 VA: 0x290B9C4
	private void OnTypewriterFinished() { }

	// RVA: 0x290AA6C Offset: 0x290AA6C VA: 0x290AA6C
	private void SetVisible(bool visible) { }

	// RVA: 0x2909BBC Offset: 0x2909BBC VA: 0x2909BBC
	private void InitComponents() { }

	// RVA: 0x290BCD4 Offset: 0x290BCD4 VA: 0x290BCD4
	private void ApplyPanelDepth(int depth) { }

	// RVA: 0x290A35C Offset: 0x290A35C VA: 0x290A35C
	private void UnregisterTypewriter() { }

	// RVA: 0x290A5E0 Offset: 0x290A5E0 VA: 0x290A5E0
	private void UnregisterMaskClick() { }

	// RVA: 0x290BEFC Offset: 0x290BEFC VA: 0x290BEFC Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x290BFB8 Offset: 0x290BFB8 VA: 0x290BFB8
	public void .ctor() { }

	// RVA: 0x290C040 Offset: 0x290C040 VA: 0x290C040
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x290C048 Offset: 0x290C048 VA: 0x290C048
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x290C050 Offset: 0x290C050 VA: 0x290C050
	public ResourceID <>iFixBaseProxy_GetResID() { }
}
