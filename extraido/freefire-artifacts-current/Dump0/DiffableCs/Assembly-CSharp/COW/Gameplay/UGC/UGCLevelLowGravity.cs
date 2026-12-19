// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLevelLowGravity : BaseLevelObject // TypeDefIndex: 32767
{

	// Fields
	public MeshRenderer meshrenderer; // 0x138
	public List<MeshRenderer> vfxRenderList; // 0x140
	private UGCLowGravityRepItem m_UGCLowGravityRepItem; // 0x148

	// Methods

	// RVA: 0x57099D8 Offset: 0x57099D8 VA: 0x57099D8
	public void SetModelVisible(bool visble) { }

	// RVA: 0x5709ACC Offset: 0x5709ACC VA: 0x5709ACC Slot: 57
	public override void OnUGCEntityCreated(string entityID, string archTypeID) { }

	// RVA: 0x5709BBC Offset: 0x5709BBC VA: 0x5709BBC
	public void SetEntityID() { }

	// RVA: 0x5709D54 Offset: 0x5709D54 VA: 0x5709D54
	private void OnShowOrHideChangeEvent(bool newValue) { }

	// RVA: 0x5709DC0 Offset: 0x5709DC0 VA: 0x5709DC0 Slot: 64
	public override bool CreateDynamicallyForUGC(string entityID) { }

	// RVA: 0x5709E38 Offset: 0x5709E38 VA: 0x5709E38 Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x570A024 Offset: 0x570A024 VA: 0x570A024 Slot: 86
	public override void OnCameraCullingMaskChanged() { }

	// RVA: 0x570A204 Offset: 0x570A204 VA: 0x570A204
	private void ShowVFX() { }

	// RVA: 0x570A2E0 Offset: 0x570A2E0 VA: 0x570A2E0 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x570A368 Offset: 0x570A368 VA: 0x570A368
	public void .ctor() { }

	// RVA: 0x570A370 Offset: 0x570A370 VA: 0x570A370
	public void <>iFixBaseProxy_OnUGCEntityCreated(string P0, string P1) { }

	// RVA: 0x570A378 Offset: 0x570A378 VA: 0x570A378
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x570A380 Offset: 0x570A380 VA: 0x570A380
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }

	// RVA: 0x570A388 Offset: 0x570A388 VA: 0x570A388
	public void <>iFixBaseProxy_OnCameraCullingMaskChanged() { }
}
