// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTutorialMainTaskGuideController : UIBaseController // TypeDefIndex: 22172
{

	// Fields
	private UIHudTutorialMainTaskGuideView m_View; // 0xB0
	private Animator m_Animator; // 0xB8
	private uint m_delayCallID; // 0xC0

	// Methods

	// RVA: 0x3991A94 Offset: 0x3991A94 VA: 0x3991A94
	public static ResourceID GetResourceID() { }

	// RVA: 0x3991B40 Offset: 0x3991B40 VA: 0x3991B40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3991D30 Offset: 0x3991D30 VA: 0x3991D30
	public void SetContent(string content, UIHudTutorialMainTaskGuideController.TutorialMainGuideType guideType = 0) { }

	// RVA: 0x3991F50 Offset: 0x3991F50 VA: 0x3991F50
	public void DelayHide(float f = 3) { }

	// RVA: 0x39920B0 Offset: 0x39920B0 VA: 0x39920B0
	public void PlayAnim() { }

	// RVA: 0x3992140 Offset: 0x3992140 VA: 0x3992140
	public void .ctor() { }

	// RVA: 0x39921C8 Offset: 0x39921C8 VA: 0x39921C8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TutorialMainGuideType // TypeDefIndex: 22171
{

	// Fields
	public int value__; // 0x0
	public const UIHudTutorialMainTaskGuideController.TutorialMainGuideType Normal = 0;
	public const UIHudTutorialMainTaskGuideController.TutorialMainGuideType HippoCrisisSearchBox = 1;
	public const UIHudTutorialMainTaskGuideController.TutorialMainGuideType HippoCrisisKillEnemy = 2;
	public const UIHudTutorialMainTaskGuideController.TutorialMainGuideType HippoCrisisRetreat = 3;
}
