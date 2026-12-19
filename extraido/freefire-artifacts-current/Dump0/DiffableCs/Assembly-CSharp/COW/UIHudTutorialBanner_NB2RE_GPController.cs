// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTutorialBanner_NB2RE_GPController : UIBaseController // TypeDefIndex: 14664
{

	// Fields
	private const string AnimIn = "UIHudTutotialBannerAnimIn_NB2RE_GP";
	private const string AnimOut = "UIHudTutotialBannerAnimOut_NB2RE_GP";
	private const float AnimInHoldSeconds = 5;
	private const float AnimOutSeconds = 0.3;
	private UIHudTutorialBanner_NB2RE_GPView m_View; // 0xB0
	private uint m_DelayCallID; // 0xB8

	// Methods

	// RVA: 0x167F208 Offset: 0x167F208 VA: 0x167F208
	public static ResourceID GetResourceID() { }

	// RVA: 0x167F2AC Offset: 0x167F2AC VA: 0x167F2AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x167F440 Offset: 0x167F440 VA: 0x167F440
	public void ShowTip(string icon, string bgDeco, string label, string desc) { }

	// RVA: 0x167F710 Offset: 0x167F710 VA: 0x167F710
	private void PlayOut() { }

	// RVA: 0x167F918 Offset: 0x167F918 VA: 0x167F918
	private void HideBanner() { }

	// RVA: 0x167F9F4 Offset: 0x167F9F4 VA: 0x167F9F4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x167FAA8 Offset: 0x167FAA8 VA: 0x167FAA8
	public void .ctor() { }

	// RVA: 0x167FB30 Offset: 0x167FB30 VA: 0x167FB30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x167FB38 Offset: 0x167FB38 VA: 0x167FB38
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
