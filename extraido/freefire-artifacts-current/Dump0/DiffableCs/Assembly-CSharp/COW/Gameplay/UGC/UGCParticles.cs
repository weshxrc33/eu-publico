// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCParticles : MonoBehaviour // TypeDefIndex: 33003
{

	// Fields
	private GameObject m_GO; // 0x20
	private GameObject m_Particles; // 0x28
	private ParticleSystem m_ParticleSystem; // 0x30
	private UGCResParticles m_ResParticles; // 0x38
	private string m_UGCEntityID; // 0x40
	private UGCPlayableRepItem m_PlayableRep; // 0x48
	private UGCLoopableRepItem m_LoopableRep; // 0x50
	private bool m_OriLoop; // 0x58
	private bool m_Playing; // 0x59
	private bool m_Reset; // 0x5A
	private bool m_UpdatePlay; // 0x5B
	private bool m_UpdateFlag; // 0x5C
	private bool m_UpdateLoop; // 0x5D
	private UGCParticles.EPlayState m_State; // 0x60
	private float m_Duration; // 0x64
	private float m_PlayTime; // 0x68
	private int m_PlayCount; // 0x6C
	private bool m_Loop; // 0x70
	private bool m_OldLoop; // 0x71
	private UGCLogicEntity m_Entity; // 0x78
	private UGCEntityRepDataItem m_ElapsedPercentageRepItem; // 0x80
	private UGCParticlesRepItem m_ParticlesRep; // 0x88
	private object[] m_EventArgs; // 0x90
	private bool m_IsDestroyed; // 0x98
	private UGCParticlesUpdateSystem m_UpdateSystem; // 0xA0

	// Properties
	public bool IsRendererOnly { get; }
	private bool HasParticleResource { get; }

	// Methods

	// RVA: 0x57EE790 Offset: 0x57EE790 VA: 0x57EE790
	public bool get_IsRendererOnly() { }

	// RVA: 0x57EE7FC Offset: 0x57EE7FC VA: 0x57EE7FC
	public static UGCParticles Create(GameObject go, string entityID) { }

	// RVA: 0x57EE988 Offset: 0x57EE988 VA: 0x57EE988
	private void Init() { }

	// RVA: 0x57EF628 Offset: 0x57EF628 VA: 0x57EF628
	public void OnDestory() { }

	// RVA: 0x57EF800 Offset: 0x57EF800 VA: 0x57EF800
	private void RemoveChangeNotify() { }

	// RVA: 0x57EFB6C Offset: 0x57EFB6C VA: 0x57EFB6C
	public void LoadResource(string resUUID) { }

	// RVA: 0x57EFA64 Offset: 0x57EFA64 VA: 0x57EFA64
	private void ReleaseCurrentResParticles() { }

	// RVA: 0x57EFC8C Offset: 0x57EFC8C VA: 0x57EFC8C
	private void ResParticlesChanged(UGCResource res) { }

	// RVA: 0x57EFD70 Offset: 0x57EFD70 VA: 0x57EFD70
	private void RefreshParticleSystem() { }

	// RVA: 0x57F2000 Offset: 0x57F2000 VA: 0x57F2000
	private bool get_HasParticleResource() { }

	// RVA: 0x57F20E4 Offset: 0x57F20E4 VA: 0x57F20E4
	private static float NormalizeParticleScale(float scale) { }

	// RVA: 0x57F216C Offset: 0x57F216C VA: 0x57F216C
	private static float ScaleParticleValue(float value, float scale) { }

	// RVA: 0x57F15D0 Offset: 0x57F15D0 VA: 0x57F15D0
	private void OnEmissionCountScaleChange(float scale) { }

	// RVA: 0x57F1780 Offset: 0x57F1780 VA: 0x57F1780
	private void OnEmissionRateScaleChange(float scale) { }

	// RVA: 0x57F18E8 Offset: 0x57F18E8 VA: 0x57F18E8
	private void OnParticleSpeedScaleChange(float scale) { }

	// RVA: 0x57F2254 Offset: 0x57F2254 VA: 0x57F2254
	public void EmitParticles(int count) { }

	// RVA: 0x57F236C Offset: 0x57F236C VA: 0x57F236C
	private void OnShapeTextureChanged(UGCResource res) { }

	// RVA: 0x57F24E0 Offset: 0x57F24E0 VA: 0x57F24E0
	private void OnShapeMeshChanged(UGCResource res) { }

	// RVA: 0x57F2654 Offset: 0x57F2654 VA: 0x57F2654
	private void OnRenderMaterialChanged(UGCResource res) { }

	// RVA: 0x57F281C Offset: 0x57F281C VA: 0x57F281C
	private void OnRenderMeshChanged(UGCResource res) { }

	// RVA: 0x57EF25C Offset: 0x57EF25C VA: 0x57EF25C
	private void RefreshVisibility() { }

	// RVA: 0x57F29E4 Offset: 0x57F29E4 VA: 0x57F29E4
	private void OnPlayingChange(bool value) { }

	// RVA: 0x57F2B60 Offset: 0x57F2B60 VA: 0x57F2B60
	private void OnFlagChange(int value) { }

	// RVA: 0x57F2C9C Offset: 0x57F2C9C VA: 0x57F2C9C
	private void OnRendererOnlyChange(bool value) { }

	// RVA: 0x57EF084 Offset: 0x57EF084 VA: 0x57EF084
	private void RefreshUpdateDriverRegistration(bool rendererOnly) { }

	// RVA: 0x57EF774 Offset: 0x57EF774 VA: 0x57EF774
	private void UnregisterUpdateDriver() { }

	// RVA: 0x57F2D9C Offset: 0x57F2D9C VA: 0x57F2D9C
	private void OnLoopTypeChange(int value) { }

	// RVA: 0x57F2EB4 Offset: 0x57F2EB4 VA: 0x57F2EB4
	private void OnEnable() { }

	// RVA: 0x57F31BC Offset: 0x57F31BC VA: 0x57F31BC
	private void OnDisable() { }

	// RVA: 0x57F33C4 Offset: 0x57F33C4 VA: 0x57F33C4
	public void UpdateVisual(float deltaTime) { }

	// RVA: 0x57F395C Offset: 0x57F395C VA: 0x57F395C
	public void UpdateRendererOnlyState() { }

	// RVA: 0x57F3A0C Offset: 0x57F3A0C VA: 0x57F3A0C
	private void ApplyRendererOnlyLoopState() { }

	// RVA: 0x57F2AD4 Offset: 0x57F2AD4 VA: 0x57F2AD4
	private void RequestRendererOnlyStateUpdate() { }

	// RVA: 0x57F32C8 Offset: 0x57F32C8 VA: 0x57F32C8
	private void DispatchPlayableEvent(long eventType, object[] eventArgs) { }

	// RVA: 0x57F3478 Offset: 0x57F3478 VA: 0x57F3478
	private void DispatchLoopAndEndEvent(float deltaTime) { }

	// RVA: 0x57F2FF8 Offset: 0x57F2FF8 VA: 0x57F2FF8
	private void SetElapsedPercentage(float value) { }

	// RVA: 0x57F3B2C Offset: 0x57F3B2C VA: 0x57F3B2C
	private void SetPlayablePlaying(bool value) { }

	// RVA: 0x57F3724 Offset: 0x57F3724 VA: 0x57F3724
	private void UpdateState() { }

	// RVA: 0x57F1AE0 Offset: 0x57F1AE0 VA: 0x57F1AE0
	private bool IsNonZero(float value) { }

	// RVA: 0x57F1C8C Offset: 0x57F1C8C VA: 0x57F1C8C
	private bool HasCurve(List<BFDOCIMDPPJ> curve) { }

	// RVA: 0x57F1528 Offset: 0x57F1528 VA: 0x57F1528
	private Vector2 GetConstantMinMax(float value, float random) { }

	// RVA: 0x57F1D40 Offset: 0x57F1D40 VA: 0x57F1D40
	private AnimationCurve GetAnimationCurve(float multiplier, List<BFDOCIMDPPJ> list) { }

	// RVA: 0x57F1B58 Offset: 0x57F1B58 VA: 0x57F1B58
	private ParticleSystem.MinMaxCurve GetMinMaxCurve(float value, float random, List<BFDOCIMDPPJ> list) { }

	// RVA: 0x57F3C14 Offset: 0x57F3C14 VA: 0x57F3C14
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x57F3C84 Offset: 0x57F3C84 VA: 0x57F3C84
	private void <LoadResource>b__32_0(bool succ, UGCResParticles resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPlayState // TypeDefIndex: 33002
{

	// Fields
	public int value__; // 0x0
	public const UGCParticles.EPlayState None = 0;
	public const UGCParticles.EPlayState Play = 1;
	public const UGCParticles.EPlayState Stop = 2;
	public const UGCParticles.EPlayState Pause = 3;
	public const UGCParticles.EPlayState PauseAndReset = 4;
}
