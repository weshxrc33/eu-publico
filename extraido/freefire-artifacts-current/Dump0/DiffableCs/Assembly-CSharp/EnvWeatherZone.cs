// Dll : Assembly-CSharp.dll
// Namespace: 
public class EnvWeatherZone : MonoBehaviour // TypeDefIndex: 340
{

	// Fields
	public float InsideRadius; // 0x20
	public float LerpDistance; // 0x24
	public EnvWeatherPreset Weather; // 0x28
	[CompilerGenerated]
	private ResourceID <WeatherResourceOnEnter>k__BackingField; // 0x30
	private bool m_TriedLoadingWeatherOnEnter; // 0x34
	public bool NeedFadeWithTime; // 0x35
	public float FadeTotalTime; // 0x38
	public Action OnFadeOut; // 0x40
	public Action<float, float> OnBlendRatioChanged; // 0x48
	private float m_LastBlendRatio; // 0x50
	public bool ChangeWaterImmediately; // 0x54
	private float m_FadeCurTime; // 0x58
	private bool m_IsFadeIn; // 0x5C

	// Properties
	private ResourceID WeatherResourceOnEnter { get; set; }
	internal bool CanApplyWeather { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1FEA2A8 Offset: 0x1FEA2A8 VA: 0x1FEA2A8
	private ResourceID get_WeatherResourceOnEnter() { }

	[CompilerGenerated]
	// RVA: 0x1FEA2B0 Offset: 0x1FEA2B0 VA: 0x1FEA2B0
	internal void set_WeatherResourceOnEnter(ResourceID value) { }

	// RVA: 0x1FE67B0 Offset: 0x1FE67B0 VA: 0x1FE67B0
	internal bool get_CanApplyWeather() { }

	// RVA: 0x1FEA2B8 Offset: 0x1FEA2B8 VA: 0x1FEA2B8
	public void InitSize(float insideRadius, float lerpDistance) { }

	// RVA: 0x1FEA2C0 Offset: 0x1FEA2C0 VA: 0x1FEA2C0
	public void InitWeatherRes(ResourceID resourceID) { }

	// RVA: 0x1FE7810 Offset: 0x1FE7810 VA: 0x1FE7810
	internal bool EnsureWeatherOnEnter() { }

	// RVA: 0x1FEA40C Offset: 0x1FEA40C VA: 0x1FEA40C
	public void RegisterToWeatherController() { }

	// RVA: 0x1FEA8BC Offset: 0x1FEA8BC VA: 0x1FEA8BC
	public void UnRegisterFromWeatherController(float durationSecs) { }

	// RVA: 0x1FE76E4 Offset: 0x1FE76E4 VA: 0x1FE76E4
	public bool IsTargetPositionInZone(Vector3 position, out float lerpRatio, out float distance) { }

	// RVA: 0x1FEA6DC Offset: 0x1FEA6DC VA: 0x1FEA6DC
	public void StartFadeIn() { }

	// RVA: 0x1FEAB88 Offset: 0x1FEAB88 VA: 0x1FEAB88
	public void StartFadeOut() { }

	// RVA: 0x1FE80E8 Offset: 0x1FE80E8 VA: 0x1FE80E8
	public bool UpdateFadeInTime() { }

	// RVA: 0x1FEAC3C Offset: 0x1FEAC3C VA: 0x1FEAC3C
	public bool IsFadeIn() { }

	// RVA: 0x1FE821C Offset: 0x1FE821C VA: 0x1FE821C
	public void UnRegister() { }

	// RVA: 0x1FE7C2C Offset: 0x1FE7C2C VA: 0x1FE7C2C
	public void NotifyBlendRatioChanged(float blendRatio, float distanceToZoneCenter) { }

	// RVA: 0x1FE7B50 Offset: 0x1FE7B50 VA: 0x1FE7B50
	public float GetFadeRatio() { }

	// RVA: 0x1FEAC44 Offset: 0x1FEAC44 VA: 0x1FEAC44
	private void Start() { }

	// RVA: 0x1FEAC48 Offset: 0x1FEAC48 VA: 0x1FEAC48
	private void OnDestroy() { }

	// RVA: 0x1FEACE0 Offset: 0x1FEACE0 VA: 0x1FEACE0
	public void .ctor() { }
}
