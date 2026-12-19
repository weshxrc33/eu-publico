// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class LevelUGCCustomizeTrigger : BaseAutoGenIDLevelObject, OMGMDMOGEMB // TypeDefIndex: 32750
{

	// Fields
	private UGCEntityRepItem m_EntityRepItem; // 0x138
	private bool m_bShowVFX; // 0x140
	public GameObject EditOnlyModel; // 0x148

	// Properties
	public bool BShowVfx { get; }

	// Methods

	// RVA: 0x57006C8 Offset: 0x57006C8 VA: 0x57006C8
	public bool get_BShowVfx() { }

	// RVA: 0x5700728 Offset: 0x5700728 VA: 0x5700728 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x57007B0 Offset: 0x57007B0 VA: 0x57007B0 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x5700A04 Offset: 0x5700A04 VA: 0x5700A04 Slot: 58
	protected override void SetRigidbody4ClientEntity(string entityID, string archTypeID) { }

	// RVA: 0x5700AE0 Offset: 0x5700AE0 VA: 0x5700AE0
	private void OnTriggerEnter(Collider other) { }

	// RVA: 0x5700DD4 Offset: 0x5700DD4 VA: 0x5700DD4
	private void OnTriggerExit(Collider other) { }

	// RVA: 0x57010C8 Offset: 0x57010C8 VA: 0x57010C8
	public void SetModelVisible(bool visble) { }

	// RVA: 0x570086C Offset: 0x570086C VA: 0x570086C
	public void SetEntityID() { }

	// RVA: 0x57011B4 Offset: 0x57011B4 VA: 0x57011B4 Slot: 73
	public override void SyncAction(object[] param) { }

	// RVA: 0x57012A4 Offset: 0x57012A4 VA: 0x57012A4
	private void DoUgcLevelObjectDel() { }

	// RVA: 0x570139C Offset: 0x570139C VA: 0x570139C Slot: 90
	public void ProcessTriggerColliderInCrossHairState() { }

	// RVA: 0x5701490 Offset: 0x5701490 VA: 0x5701490
	private void OnEnableChangeEvent(bool newValue) { }

	// RVA: 0x570150C Offset: 0x570150C VA: 0x570150C Slot: 92
	public virtual void ShowVfx(bool show) { }

	// RVA: 0x5701574 Offset: 0x5701574 VA: 0x5701574 Slot: 64
	public override bool CreateDynamicallyForUGC(string entityID) { }

	// RVA: 0x5701608 Offset: 0x5701608 VA: 0x5701608
	public void .ctor() { }

	// RVA: 0x5701618 Offset: 0x5701618 VA: 0x5701618
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x5701620 Offset: 0x5701620 VA: 0x5701620
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x5701628 Offset: 0x5701628 VA: 0x5701628
	public void <>iFixBaseProxy_SetRigidbody4ClientEntity(string P0, string P1) { }

	// RVA: 0x5701630 Offset: 0x5701630 VA: 0x5701630
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x5701638 Offset: 0x5701638 VA: 0x5701638
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }
}
