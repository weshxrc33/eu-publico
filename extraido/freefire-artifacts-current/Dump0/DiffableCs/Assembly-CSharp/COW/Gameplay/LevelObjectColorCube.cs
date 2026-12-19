// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class LevelObjectColorCube : BaseLevelObject, IReusableObjectOwner // TypeDefIndex: 32712
{

	// Fields
	private LevelObjectColorCube.LevelObjectColorConfig config; // 0x138
	private GameObject m_model; // 0x140
	private GameObject m_model_vfx_root; // 0x148
	private uint m_loadModelTicket; // 0x150
	private uint m_loadVFXTicket; // 0x154
	private CommonParticleEffect m_onceVfx; // 0x158

	// Methods

	// RVA: 0x56DFF74 Offset: 0x56DFF74 VA: 0x56DFF74 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x56DFFFC Offset: 0x56DFFFC VA: 0x56DFFFC Slot: 73
	public override void SyncAction(object[] param) { }

	// RVA: 0x56E0444 Offset: 0x56E0444 VA: 0x56E0444
	private void LoadModel() { }

	// RVA: 0x56E05E4 Offset: 0x56E05E4 VA: 0x56E05E4
	private void OnModelLoaded(uint ticket, bool success, Object obj) { }

	// RVA: 0x56E0834 Offset: 0x56E0834 VA: 0x56E0834
	private void LoadVFX() { }

	// RVA: 0x56E0A58 Offset: 0x56E0A58 VA: 0x56E0A58
	public void PlayOnceVFX() { }

	// RVA: 0x56E0DA4 Offset: 0x56E0DA4 VA: 0x56E0DA4
	private void OnVFXLoaded(uint ticket, bool success, Object obj) { }

	// RVA: 0x56E0EB8 Offset: 0x56E0EB8 VA: 0x56E0EB8 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x56E1198 Offset: 0x56E1198 VA: 0x56E1198 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x56E1274 Offset: 0x56E1274 VA: 0x56E1274 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x56E10DC Offset: 0x56E10DC VA: 0x56E10DC
	private void CancelLoad(ref uint ticket) { }

	// RVA: 0x56E12F4 Offset: 0x56E12F4 VA: 0x56E12F4 Slot: 89
	public void OnReusableObjectRecycled(ResourceID rID, GameObject obj) { }

	// RVA: 0x56E1434 Offset: 0x56E1434 VA: 0x56E1434
	public void .ctor() { }

	// RVA: 0x56E14CC Offset: 0x56E14CC VA: 0x56E14CC
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x56E14D4 Offset: 0x56E14D4 VA: 0x56E14D4
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x56E14DC Offset: 0x56E14DC VA: 0x56E14DC
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x56E14E4 Offset: 0x56E14E4 VA: 0x56E14E4
	public void <>iFixBaseProxy_OnOnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LevelObjectColorConfig // TypeDefIndex: 32711
{

	// Fields
	public float RotationSpeedBegin; // 0x10
	public float CubeSpeedDecimal; // 0x14
	public string VFX; // 0x18
	public string VFXDAY; // 0x20
	[CompilerGenerated]
	private float <RotationPeriod>k__BackingField; // 0x28
	[CompilerGenerated]
	private ResourceID <VFXResource>k__BackingField; // 0x2C

	// Properties
	public float RotationPeriod { get; set; }
	public ResourceID VFXResource { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x56E14EC Offset: 0x56E14EC VA: 0x56E14EC
	public float get_RotationPeriod() { }

	[CompilerGenerated]
	// RVA: 0x56E14F4 Offset: 0x56E14F4 VA: 0x56E14F4
	public void set_RotationPeriod(float value) { }

	[CompilerGenerated]
	// RVA: 0x56E14FC Offset: 0x56E14FC VA: 0x56E14FC
	public ResourceID get_VFXResource() { }

	[CompilerGenerated]
	// RVA: 0x56E1504 Offset: 0x56E1504 VA: 0x56E1504
	public void set_VFXResource(ResourceID value) { }

	// RVA: 0x56E0210 Offset: 0x56E0210 VA: 0x56E0210
	public void Init(int curDay = 1) { }

	// RVA: 0x56E14B8 Offset: 0x56E14B8 VA: 0x56E14B8
	public void .ctor() { }
}
