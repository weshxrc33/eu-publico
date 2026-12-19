// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudRiftPassagePosMarkController : UIBaseController // TypeDefIndex: 21942
{

	// Fields
	private const float TransitEffectDuration = 1;
	private const string PendingIconSpriteName = "RandomAffix_Icon_RiftPassage1";
	private const string ActiveIconSpriteName = "RandomAffix_Icon_RiftPassage2";
	private UIHudRiftPassagePosMarkView m_View; // 0xB0
	private bool m_Activated; // 0xB8
	private uint m_TransitEffectCall; // 0xBC

	// Methods

	// RVA: 0x3892008 Offset: 0x3892008 VA: 0x3892008
	public static ResourceID GetResourceID() { }

	// RVA: 0x38920B4 Offset: 0x38920B4 VA: 0x38920B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3892250 Offset: 0x3892250 VA: 0x3892250 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38923D4 Offset: 0x38923D4 VA: 0x38923D4
	public void SetInfo(bool activated) { }

	// RVA: 0x38924E0 Offset: 0x38924E0 VA: 0x38924E0
	public void PlayTransitEffect() { }

	// RVA: 0x38922C4 Offset: 0x38922C4 VA: 0x38922C4
	public void StopTransitEffect() { }

	// RVA: 0x389263C Offset: 0x389263C VA: 0x389263C
	public void .ctor() { }

	// RVA: 0x38926C4 Offset: 0x38926C4 VA: 0x38926C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38926CC Offset: 0x38926CC VA: 0x38926CC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
