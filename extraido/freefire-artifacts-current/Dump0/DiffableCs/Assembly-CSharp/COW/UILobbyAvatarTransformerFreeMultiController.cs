// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyAvatarTransformerFreeMultiController : UILobbyAvatarTransformerBaseController // TypeDefIndex: 22533
{

	// Fields
	private UILobbyAvatarTransformerFreeMultiView m_View; // 0xE0
	private EAvatarModelIngameType m_TransformerType; // 0xE8

	// Methods

	// RVA: 0x3B4B6C8 Offset: 0x3B4B6C8 VA: 0x3B4B6C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B4B77C Offset: 0x3B4B77C VA: 0x3B4B77C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B4B940 Offset: 0x3B4B940 VA: 0x3B4B940 Slot: 62
	protected override EAvatarModelIngameType GetUITransformType() { }

	// RVA: 0x3B4B9A0 Offset: 0x3B4B9A0 VA: 0x3B4B9A0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3B4BA60 Offset: 0x3B4BA60 VA: 0x3B4BA60 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B4BAC4 Offset: 0x3B4BAC4 VA: 0x3B4BAC4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B4B3A0 Offset: 0x3B4B3A0 VA: 0x3B4B3A0
	public void SetIconRotation(float rotateValue) { }

	// RVA: 0x3B4BB28 Offset: 0x3B4BB28 VA: 0x3B4BB28
	protected void SetRotation(Transform slotTransform, float rotateValue) { }

	// RVA: 0x3B4B338 Offset: 0x3B4B338 VA: 0x3B4B338
	public void SetTransformerType(EAvatarModelIngameType type) { }

	// RVA: 0x3B4BBCC Offset: 0x3B4BBCC VA: 0x3B4BBCC Slot: 60
	protected override void RefreshTransformerSprite() { }

	// RVA: 0x3B4BCF0 Offset: 0x3B4BCF0 VA: 0x3B4BCF0 Slot: 61
	protected override void RefreshTransformerVFX() { }

	// RVA: 0x3B4BDF0 Offset: 0x3B4BDF0 VA: 0x3B4BDF0
	public void .ctor() { }

	// RVA: 0x3B4BE78 Offset: 0x3B4BE78 VA: 0x3B4BE78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B4BE7C Offset: 0x3B4BE7C VA: 0x3B4BE7C
	public EAvatarModelIngameType <>iFixBaseProxy_GetUITransformType() { }

	// RVA: 0x3B4BED8 Offset: 0x3B4BED8 VA: 0x3B4BED8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3B4BEE0 Offset: 0x3B4BEE0 VA: 0x3B4BEE0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3B4BEE8 Offset: 0x3B4BEE8 VA: 0x3B4BEE8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3B4BEF0 Offset: 0x3B4BEF0 VA: 0x3B4BEF0
	public void <>iFixBaseProxy_RefreshTransformerSprite() { }

	// RVA: 0x3B4BEF4 Offset: 0x3B4BEF4 VA: 0x3B4BEF4
	public void <>iFixBaseProxy_RefreshTransformerVFX() { }
}
