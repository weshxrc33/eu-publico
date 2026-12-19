// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudUAVHPController : UIHudNameBaseController // TypeDefIndex: 32234
{

	// Fields
	private UIHudUAVHPView m_View; // 0x108
	private uint m_BindUAVId; // 0x110
	private float m_RaycastTime; // 0x114

	// Properties
	public uint BindUAVId { get; }

	// Methods

	// RVA: 0x55A41B4 Offset: 0x55A41B4 VA: 0x55A41B4
	public uint get_BindUAVId() { }

	// RVA: 0x55A420C Offset: 0x55A420C VA: 0x55A420C
	public static ResourceID GetResourceID() { }

	// RVA: 0x55A42C0 Offset: 0x55A42C0 VA: 0x55A42C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55A44A4 Offset: 0x55A44A4 VA: 0x55A44A4 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x55A4504 Offset: 0x55A4504 VA: 0x55A4504 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x55A4564 Offset: 0x55A4564 VA: 0x55A4564
	private LevelUAV GetBoundUAV() { }

	// RVA: 0x55A466C Offset: 0x55A466C VA: 0x55A466C
	private bool TryGetValidUAV(out LevelUAV uav) { }

	// RVA: 0x55A476C Offset: 0x55A476C VA: 0x55A476C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x55A48A0 Offset: 0x55A48A0 VA: 0x55A48A0
	public void BindUAV(uint uavId) { }

	// RVA: 0x55A4F2C Offset: 0x55A4F2C VA: 0x55A4F2C
	public void UnBindUAV() { }

	// RVA: 0x55A4FE4 Offset: 0x55A4FE4 VA: 0x55A4FE4 Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x55A4A70 Offset: 0x55A4A70 VA: 0x55A4A70
	private void UpdateUAVHP(LevelUAV uav) { }

	// RVA: 0x55A4988 Offset: 0x55A4988 VA: 0x55A4988
	private void RecycleHudUAVHP() { }

	// RVA: 0x55A5090 Offset: 0x55A5090 VA: 0x55A5090
	public void .ctor() { }

	// RVA: 0x55A5098 Offset: 0x55A5098 VA: 0x55A5098
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55A50A0 Offset: 0x55A50A0 VA: 0x55A50A0
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x55A50A8 Offset: 0x55A50A8 VA: 0x55A50A8
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x55A50B0 Offset: 0x55A50B0 VA: 0x55A50B0
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x55A50B8 Offset: 0x55A50B8 VA: 0x55A50B8
	public void <>iFixBaseProxy_UpdateNamePosition() { }
}
