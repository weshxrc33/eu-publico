// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VFXCreateHelper : MonoBehaviour // TypeDefIndex: 32152
{

	// Fields
	public bool InvokeOnEnableDisable; // 0x20
	public string ResID; // 0x28
	public Transform VFXContainer; // 0x30
	public bool AsynLoad; // 0x38
	public bool UsingPool; // 0x39
	[CompilerGenerated]
	private bool <ParentBeforeAsyncPoolEnable>k__BackingField; // 0x3A
	public bool AsyncInstantiate; // 0x3B
	public bool BudgetedInstantiation; // 0x3C
	[CompilerGenerated]
	private PoolCreationScheduler <CreationScheduler>k__BackingField; // 0x40
	public bool KeepInstanceWhenHidden; // 0x48
	public Func<float> CreationDeadline; // 0x50
	public Action<VFXCreateHelper> OnVFXCreated; // 0x58
	public Func<bool> CanCreateVFX; // 0x60
	private GameObject m_CreatedVFX; // 0x68
	private uint m_CurWaitingAsyncResultTicket; // 0x70
	private uint m_InstantAsyncGeneration; // 0x74
	private bool m_InstantAsyncPending; // 0x78
	private ResourceID m_CachedResourceID; // 0x7C
	private ResourceID m_ResourceID; // 0x80
	private bool m_ForceShow; // 0x84
	private UIWidget m_EffectDepthReferenceWidget; // 0x88
	private bool m_EffectDepthLogPending; // 0x90
	private int m_EffectDepthLogReadyFrame; // 0x94

	// Properties
	public bool ParentBeforeAsyncPoolEnable { get; set; }
	public PoolCreationScheduler CreationScheduler { get; set; }
	private bool ShouldAsyncInstantiate { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x552DE28 Offset: 0x552DE28 VA: 0x552DE28
	public bool get_ParentBeforeAsyncPoolEnable() { }

	[CompilerGenerated]
	// RVA: 0x552DE30 Offset: 0x552DE30 VA: 0x552DE30
	public void set_ParentBeforeAsyncPoolEnable(bool value) { }

	[CompilerGenerated]
	// RVA: 0x552DE38 Offset: 0x552DE38 VA: 0x552DE38
	public PoolCreationScheduler get_CreationScheduler() { }

	[CompilerGenerated]
	// RVA: 0x552DE40 Offset: 0x552DE40 VA: 0x552DE40
	public void set_CreationScheduler(PoolCreationScheduler value) { }

	// RVA: 0x552DE48 Offset: 0x552DE48 VA: 0x552DE48
	private bool get_ShouldAsyncInstantiate() { }

	// RVA: 0x552DF24 Offset: 0x552DF24 VA: 0x552DF24
	internal static bool IsAdminAbusePlayerUIFX(ResourceID resourceID) { }

	// RVA: 0x552E0FC Offset: 0x552E0FC VA: 0x552E0FC
	internal static string GetAdminAbusePlayerUIFXName(ResourceID resourceID) { }

	// RVA: 0x552E388 Offset: 0x552E388 VA: 0x552E388
	private void LogAdminAbuseUIFX(string stage, string detail) { }

	// RVA: 0x552E938 Offset: 0x552E938 VA: 0x552E938
	private void OnEnable() { }

	// RVA: 0x552FEC8 Offset: 0x552FEC8 VA: 0x552FEC8
	private void OnDisable() { }

	// RVA: 0x552FFB0 Offset: 0x552FFB0 VA: 0x552FFB0
	public void SetResourceId(ResourceID resId) { }

	// RVA: 0x5530160 Offset: 0x5530160 VA: 0x5530160
	public void ForceDestroyVFX() { }

	// RVA: 0x55303B8 Offset: 0x55303B8 VA: 0x55303B8
	public void SetForceShow(bool forceShow) { }

	// RVA: 0x5530420 Offset: 0x5530420 VA: 0x5530420
	public void SetUIEffectDepthBefore(UIWidget widget) { }

	// RVA: 0x5530518 Offset: 0x5530518 VA: 0x5530518
	private void DisableUIEffectDepth() { }

	// RVA: 0x5530664 Offset: 0x5530664 VA: 0x5530664
	private void ApplyUIEffectDepth() { }

	// RVA: 0x5530A48 Offset: 0x5530A48 VA: 0x5530A48
	private void LateUpdate() { }

	// RVA: 0x552E9B4 Offset: 0x552E9B4 VA: 0x552E9B4
	public void SetActive(bool show) { }

	// RVA: 0x55318F8 Offset: 0x55318F8 VA: 0x55318F8
	private static void ReleaseRejectedVFX(ResourceID resourceID, bool pooled, Object instance) { }

	// RVA: 0x5531A64 Offset: 0x5531A64 VA: 0x5531A64
	private void OnValidatedVFXLoaded(uint generation, ResourceID resourceID, bool pooled, uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x5531C50 Offset: 0x5531C50 VA: 0x5531C50
	private void OnVFXLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x5531518 Offset: 0x5531518 VA: 0x5531518
	private void StartInstantAsync(GameObject prefab) { }

	// RVA: 0x55327E4 Offset: 0x55327E4 VA: 0x55327E4
	private void OnInstantAsyncCompleted(uint generation, GameObject instance) { }

	// RVA: 0x5532160 Offset: 0x5532160 VA: 0x5532160
	private void ApplyVFXTransformAndActive() { }

	// RVA: 0x5532B58 Offset: 0x5532B58 VA: 0x5532B58
	private void OnDestroy() { }

	// RVA: 0x5532DA0 Offset: 0x5532DA0 VA: 0x5532DA0
	public bool CheckVFXCreated() { }

	// RVA: 0x5532E54 Offset: 0x5532E54 VA: 0x5532E54
	public ParticleSystem[] GetCreatedVFXParticleSystems() { }

	// RVA: 0x5532F40 Offset: 0x5532F40 VA: 0x5532F40
	public Renderer[] GetCreatedVFXRenderers() { }

	// RVA: 0x553302C Offset: 0x553302C VA: 0x553302C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 32149
{

	// Fields
	public VFXCreateHelper <>4__this; // 0x10
	public bool completed; // 0x18
	public uint generation; // 0x1C
	public ResourceID resourceID; // 0x20
	public bool pooled; // 0x24

	// Methods

	// RVA: 0x5531510 Offset: 0x5531510 VA: 0x5531510
	public void .ctor() { }

	// RVA: 0x55330A8 Offset: 0x55330A8 VA: 0x55330A8
	internal void <SetActive>b__0(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x55330E0 Offset: 0x55330E0 VA: 0x55330E0
	internal bool <SetActive>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 32150
{

	// Fields
	public GameObject prefab; // 0x10
	public VFXCreateHelper <>4__this; // 0x18
	public uint generation; // 0x20

	// Methods

	// RVA: 0x55327DC Offset: 0x55327DC VA: 0x55327DC
	public void .ctor() { }

	// RVA: 0x5533240 Offset: 0x5533240 VA: 0x5533240
	internal void <StartInstantAsync>b__0(Action finished) { }

	// RVA: 0x5533464 Offset: 0x5533464 VA: 0x5533464
	internal bool <StartInstantAsync>b__1() { }

	// RVA: 0x55335D8 Offset: 0x55335D8 VA: 0x55335D8
	internal void <StartInstantAsync>b__2() { }

	// RVA: 0x55336A0 Offset: 0x55336A0 VA: 0x55336A0
	internal void <StartInstantAsync>b__3(GameObject instance) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_1 // TypeDefIndex: 32151
{

	// Fields
	public Action finished; // 0x10
	public VFXCreateHelper.<>c__DisplayClass47_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x553345C Offset: 0x553345C VA: 0x553345C
	public void .ctor() { }

	// RVA: 0x55336C4 Offset: 0x55336C4 VA: 0x55336C4
	internal void <StartInstantAsync>b__4(GameObject instance) { }
}
