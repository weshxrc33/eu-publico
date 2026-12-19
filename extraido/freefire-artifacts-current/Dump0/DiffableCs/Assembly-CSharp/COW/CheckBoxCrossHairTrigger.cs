// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class CheckBoxCrossHairTrigger : SpawnObjectCrossHairTrigger // TypeDefIndex: 13688
{

	// Fields
	protected bool m_ExceedMaxAngle; // 0x70
	public bool m_AgainstWater; // 0x71
	protected int m_LayerMask; // 0x74
	public bool ChangeColor; // 0x78
	public Color UnavailableColor; // 0x7C
	private Color m_NormalColor; // 0x8C
	private Material[] m_Materials; // 0xA0
	private bool m_Active; // 0xA8
	private Collider[] m_Colliders; // 0xB0
	private float BoxY; // 0xB8

	// Methods

	// RVA: 0x65EB220 Offset: 0x65EB220 VA: 0x65EB220 Slot: 4
	protected override void OnEnable() { }

	// RVA: 0x65EB2DC Offset: 0x65EB2DC VA: 0x65EB2DC Slot: 13
	protected virtual void SetLayerMask() { }

	// RVA: 0x65EB5E8 Offset: 0x65EB5E8 VA: 0x65EB5E8 Slot: 7
	public override bool HasAgainstEntities() { }

	// RVA: 0x65EBC14 Offset: 0x65EBC14 VA: 0x65EBC14 Slot: 8
	public override void UpdateOffYWithDeg(float deg) { }

	// RVA: 0x65EBCE0 Offset: 0x65EBCE0 VA: 0x65EBCE0 Slot: 14
	protected virtual void CheckUpdateOff(float deg, float checkDeg) { }

	// RVA: 0x65EBE2C Offset: 0x65EBE2C VA: 0x65EBE2C Slot: 9
	public override bool NeedUpdateOffY() { }

	// RVA: 0x65EBE84 Offset: 0x65EBE84 VA: 0x65EBE84
	private void Awake() { }

	// RVA: 0x65EC124 Offset: 0x65EC124 VA: 0x65EC124
	private void AddMaterials(Renderer renderer, List<Material> materialList) { }

	// RVA: 0x65EC240 Offset: 0x65EC240 VA: 0x65EC240 Slot: 10
	public override void TryChangeColor(bool valid) { }

	// RVA: 0x65EC33C Offset: 0x65EC33C VA: 0x65EC33C Slot: 12
	public override bool ActiveStateChange(bool value) { }

	// RVA: 0x65EC3A4 Offset: 0x65EC3A4 VA: 0x65EC3A4 Slot: 11
	public override bool NeedChangeActive(bool value) { }

	// RVA: 0x65EC408 Offset: 0x65EC408 VA: 0x65EC408
	public void .ctor() { }

	// RVA: 0x65EC41C Offset: 0x65EC41C VA: 0x65EC41C
	public void <>iFixBaseProxy_OnEnable() { }

	// RVA: 0x65EC424 Offset: 0x65EC424 VA: 0x65EC424
	public bool <>iFixBaseProxy_HasAgainstEntities() { }

	// RVA: 0x65EC42C Offset: 0x65EC42C VA: 0x65EC42C
	public void <>iFixBaseProxy_UpdateOffYWithDeg(float P0) { }

	// RVA: 0x65EC434 Offset: 0x65EC434 VA: 0x65EC434
	public bool <>iFixBaseProxy_NeedUpdateOffY() { }

	// RVA: 0x65EC43C Offset: 0x65EC43C VA: 0x65EC43C
	public void <>iFixBaseProxy_TryChangeColor(bool P0) { }

	// RVA: 0x65EC444 Offset: 0x65EC444 VA: 0x65EC444
	public bool <>iFixBaseProxy_ActiveStateChange(bool P0) { }

	// RVA: 0x65EC44C Offset: 0x65EC44C VA: 0x65EC44C
	public bool <>iFixBaseProxy_NeedChangeActive(bool P0) { }
}
