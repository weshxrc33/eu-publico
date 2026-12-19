// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAvatarTransformerFreeMultiController : UIHudAvatarTransformerBaseController // TypeDefIndex: 24447
{

	// Fields
	private UIHudAvatarTransformerFreeMultiView m_View; // 0xE0
	private EAvatarModelIngameType m_TransformerType; // 0xE8

	// Methods

	// RVA: 0x43BCA10 Offset: 0x43BCA10 VA: 0x43BCA10
	public static ResourceID GetResourceID() { }

	// RVA: 0x43BCAC4 Offset: 0x43BCAC4 VA: 0x43BCAC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x43BCC88 Offset: 0x43BCC88 VA: 0x43BCC88 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x43BC020 Offset: 0x43BC020 VA: 0x43BC020
	public void SetIconRotation(float rotateValue) { }

	// RVA: 0x43BCD48 Offset: 0x43BCD48 VA: 0x43BCD48
	protected void SetRotation(Transform slotTransform, float rotateValue) { }

	// RVA: 0x43BBFB8 Offset: 0x43BBFB8 VA: 0x43BBFB8
	public void SetTransformerType(EAvatarModelIngameType type) { }

	// RVA: 0x43BCDEC Offset: 0x43BCDEC VA: 0x43BCDEC Slot: 61
	protected override EAvatarModelIngameType GetTargetTransformType(EAvatarModelIngameType currentTransformType) { }

	// RVA: 0x43BCF70 Offset: 0x43BCF70 VA: 0x43BCF70 Slot: 58
	protected override void RefreshTransformerSprite() { }

	// RVA: 0x43BD094 Offset: 0x43BD094 VA: 0x43BD094 Slot: 59
	protected override void RefreshTransformerVFX() { }

	// RVA: 0x43BD1E8 Offset: 0x43BD1E8 VA: 0x43BD1E8
	public void .ctor() { }

	// RVA: 0x43BD270 Offset: 0x43BD270 VA: 0x43BD270
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x43BD274 Offset: 0x43BD274 VA: 0x43BD274
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x43BD27C Offset: 0x43BD27C VA: 0x43BD27C
	public EAvatarModelIngameType <>iFixBaseProxy_GetTargetTransformType(EAvatarModelIngameType P0) { }

	// RVA: 0x43BD2E0 Offset: 0x43BD2E0 VA: 0x43BD2E0
	public void <>iFixBaseProxy_RefreshTransformerSprite() { }

	// RVA: 0x43BD2E4 Offset: 0x43BD2E4 VA: 0x43BD2E4
	public void <>iFixBaseProxy_RefreshTransformerVFX() { }
}
