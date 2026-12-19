// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWL26_GPCommonTipsController : UIBaseController, IScheduledNotification // TypeDefIndex: 24076
{

	// Fields
	private const string InAnimationName = "UIFX_HudWL26_GPCommonTips_In";
	private const string OutAnimationName = "UIFX_HudWL26_GPCommonTips_Out";
	private UIHudWL26_GPCommonTipsView m_View; // 0xB0
	private VisualInstanceHolder m_UIFXHolder; // 0xB8
	private const int m_CommonTipsUIFXReferenceWidth = 510;
	private int m_DefaultIconRightAnchorOffset; // 0xC0
	private string m_BroadcastKey; // 0xC8
	private float m_OutAnimationLength; // 0xD0
	private bool m_IsPlaying; // 0xD4
	private bool m_HasPlayedOutAnimation; // 0xD5

	// Methods

	// RVA: 0x426DDFC Offset: 0x426DDFC VA: 0x426DDFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x426DEB0 Offset: 0x426DEB0 VA: 0x426DEB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x426E0C4 Offset: 0x426E0C4 VA: 0x426E0C4
	private void SetupDefaultState() { }

	// RVA: 0x426E284 Offset: 0x426E284 VA: 0x426E284 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x426E354 Offset: 0x426E354 VA: 0x426E354 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x426E8F8 Offset: 0x426E8F8 VA: 0x426E8F8
	private void Update() { }

	// RVA: 0x426E64C Offset: 0x426E64C VA: 0x426E64C
	private void PlayUIFX(ResourceID uiFXResID) { }

	// RVA: 0x426E200 Offset: 0x426E200 VA: 0x426E200
	private void ReleaseUIFX() { }

	// RVA: 0x426EA24 Offset: 0x426EA24 VA: 0x426EA24 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x426EB00 Offset: 0x426EB00 VA: 0x426EB00
	public void .ctor() { }

	// RVA: 0x426EB88 Offset: 0x426EB88 VA: 0x426EB88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x426EB90 Offset: 0x426EB90 VA: 0x426EB90
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
