// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISightReskinCommonController : UIBaseController // TypeDefIndex: 23484
{

	// Fields
	private UISightReskinCommonView m_View; // 0xB0
	private float m_HeightScale; // 0xB8
	private Vector3 m_DefaultRootScale; // 0xBC
	private Vector3 m_DefaultUIFXRootScale; // 0xC8
	private GameObject m_OpeningVFXObject; // 0xD8
	private ResourceID m_LoadedOpeningVFXResId; // 0xE0
	private GameObject m_SightVFXObject; // 0xE8
	private ResourceID m_LoadedSightVFXResId; // 0xF0

	// Methods

	// RVA: 0x3FE2C54 Offset: 0x3FE2C54 VA: 0x3FE2C54
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FE2D08 Offset: 0x3FE2D08 VA: 0x3FE2D08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FE3068 Offset: 0x3FE3068 VA: 0x3FE3068 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FE31AC Offset: 0x3FE31AC VA: 0x3FE31AC
	public void SetData(uint weaponSkinId, uint scopeAttachmentId, bool useSpecialSightReskin = true, bool useEvoGunPreviewScale = false) { }

	// RVA: 0x3FE34D8 Offset: 0x3FE34D8 VA: 0x3FE34D8
	private void RefreshRootScale(uint scopeAttachmentId, bool useEvoGunPreviewScale) { }

	// RVA: 0x3FE3670 Offset: 0x3FE3670 VA: 0x3FE3670
	private void ReplayRootAnimation() { }

	// RVA: 0x3FE3788 Offset: 0x3FE3788 VA: 0x3FE3788
	private void RefreshVFXSlot(ResourceID newResId, ref GameObject slotObject, ref ResourceID slotResId) { }

	// RVA: 0x3FE3A78 Offset: 0x3FE3A78 VA: 0x3FE3A78
	private void ClearVFXSlot(ref GameObject slotObject, ref ResourceID slotResId) { }

	// RVA: 0x3FE3134 Offset: 0x3FE3134 VA: 0x3FE3134
	private void ClearAllVFX() { }

	// RVA: 0x3FE3C38 Offset: 0x3FE3C38 VA: 0x3FE3C38
	public void .ctor() { }

	// RVA: 0x3FE3D58 Offset: 0x3FE3D58 VA: 0x3FE3D58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FE3D60 Offset: 0x3FE3D60 VA: 0x3FE3D60
	public void <>iFixBaseProxy_OnUIDestory() { }
}
