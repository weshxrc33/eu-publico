// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[RequireComponent]
public class EnvWeatherController : MonoBehaviour // TypeDefIndex: 334
{

	// Fields
	private static EnvWeatherController _instance; // 0x0
	public const string DefaultWeatherName = "Default";
	public static string PCWeatherName; // 0x8
	public List<string> weatherEventNames; // 0x20
	public List<EnvWeatherPreset> weatherPresets; // 0x28
	public EnvWeatherPreset defaultPreset; // 0x30
	[CompilerGenerated]
	private EnvWeatherPreset <currentPreset>k__BackingField; // 0x38
	[CompilerGenerated]
	private EnvWeatherPreset <targetPreset>k__BackingField; // 0x40
	private EnvWeatherPreset outsideEnvZonePreset; // 0x48
	private bool m_isRestoringOutsidePreset; // 0x50
	public bool sunRotate; // 0x51
	private bool hasSound; // 0x52
	private bool soundChanged; // 0x53
	private bool footstepsSoundUpdated; // 0x54
	[CompilerGenerated]
	private EnvWeatherController.OnWeatherChanged onWeatherChanged; // 0x58
	public List<Material> waterMaterials; // 0x60
	private Light mainLight; // 0x68
	private LensFlare lensFlare; // 0x70
	private Material skyboxMaterial; // 0x78
	private Material runtimeSkyboxMaterial; // 0x80
	private GameObject effectHolder; // 0x88
	private Transform camTrans; // 0x90
	private bool m_zoneInRoom; // 0x98
	private bool m_playerInRoom; // 0x99
	private bool m_playerUnderShelter; // 0x9A
	private float m_shelterCheckTime; // 0x9C
	private JNHPMNJDKEN m_Tmpinfo; // 0xA0
	private const float shelterCheckInterval = 0.333;
	public List<ParticleSystem> particles; // 0xA8
	private List<float> particleEmissionRates; // 0xB0
	private readonly List<EnvWeatherController.EnvWeatherEffectStats> m_WeatherEffectStats; // 0xB8
	private Dictionary<Material, int> m_lightObjectsMatCount; // 0xC0
	private AudioResource currentAudio; // 0xC8
	private List<ResourceID> m_footStepSounds; // 0xD0
	private Shader skyboxShader; // 0xD8
	private Shader skyboxBlendedShader; // 0xE0
	private bool m_UseUGCSkyboxFogShaders; // 0xE8
	private readonly Dictionary<Shader, Shader> m_UGCSkyboxFogShaders; // 0xF0
	private IEnumerator weatherTweener; // 0xF8
	private bool isWeatherTweenerDone; // 0x100
	private int defalutFogStartDistance; // 0x104
	private int defalutFogEndDistance; // 0x108
	private int currentWeatherID; // 0x10C
	private float tweenWeatherDuration; // 0x110
	private float changeWeatherDuration; // 0x114
	private GameObject effectKeeper; // 0x118
	private static readonly int m_CloudBlendPropertyID; // 0x10
	private static readonly int m_WaterFogColorID; // 0x14
	private static readonly int m_SkyFogColorID; // 0x18
	private static readonly int m_SkyFogBlendID; // 0x1C
	private static readonly int m_FarWaterColorID; // 0x20
	private const string m_FarWaterShaderName = "BRMobile/FarWater";
	private bool m_Islerp; // 0x120
	private HashSet<EnvWeatherZone> m_EnvWeatherZones; // 0x128
	private List<EnvWeatherZone> m_EnvWeatherZonesToUnRegister; // 0x130
	private bool m_isWeatherProtected; // 0x138
	private EnvWeatherPreset m_protectedWeather; // 0x140
	private EnvWeatherPreset m_pendingProtectedWeather; // 0x148
	private bool m_IsZoneBlend; // 0x150
	private bool m_savedLensFlareEnabled; // 0x151
	private bool m_lensFlareSuppressed; // 0x152

	// Properties
	public static EnvWeatherController instance { get; set; }
	public EnvWeatherPreset currentPreset { get; set; }
	public EnvWeatherPreset targetPreset { get; set; }
	public Material OriginSkyboxMaterial { get; }
	public Material ActiveSkyboxMaterial { get; }
	public List<ResourceID> footStepSounds { get; }

	// Methods

	// RVA: 0x1FDD274 Offset: 0x1FDD274 VA: 0x1FDD274
	public static EnvWeatherController get_instance() { }

	// RVA: 0x1FDD2F0 Offset: 0x1FDD2F0 VA: 0x1FDD2F0
	private static void set_instance(EnvWeatherController value) { }

	[CompilerGenerated]
	// RVA: 0x1FDD35C Offset: 0x1FDD35C VA: 0x1FDD35C
	public EnvWeatherPreset get_currentPreset() { }

	[CompilerGenerated]
	// RVA: 0x1FDD364 Offset: 0x1FDD364 VA: 0x1FDD364
	private void set_currentPreset(EnvWeatherPreset value) { }

	[CompilerGenerated]
	// RVA: 0x1FDD36C Offset: 0x1FDD36C VA: 0x1FDD36C
	public EnvWeatherPreset get_targetPreset() { }

	[CompilerGenerated]
	// RVA: 0x1FDD374 Offset: 0x1FDD374 VA: 0x1FDD374
	private void set_targetPreset(EnvWeatherPreset value) { }

	[CompilerGenerated]
	// RVA: 0x1FDD37C Offset: 0x1FDD37C VA: 0x1FDD37C
	public void add_onWeatherChanged(EnvWeatherController.OnWeatherChanged value) { }

	[CompilerGenerated]
	// RVA: 0x1FDD420 Offset: 0x1FDD420 VA: 0x1FDD420
	public void remove_onWeatherChanged(EnvWeatherController.OnWeatherChanged value) { }

	// RVA: 0x1FDD4C4 Offset: 0x1FDD4C4 VA: 0x1FDD4C4
	public Material get_OriginSkyboxMaterial() { }

	// RVA: 0x1FDD4CC Offset: 0x1FDD4CC VA: 0x1FDD4CC
	public Material get_ActiveSkyboxMaterial() { }

	// RVA: 0x1FDD550 Offset: 0x1FDD550 VA: 0x1FDD550
	public List<ResourceID> get_footStepSounds() { }

	// RVA: 0x1FDD558 Offset: 0x1FDD558 VA: 0x1FDD558
	private void Awake() { }

	// RVA: 0x1FDD96C Offset: 0x1FDD96C VA: 0x1FDD96C
	private void OnEnable() { }

	// RVA: 0x1FDD970 Offset: 0x1FDD970 VA: 0x1FDD970
	private void OnDisable() { }

	// RVA: 0x1FDE380 Offset: 0x1FDE380 VA: 0x1FDE380
	private void Start() { }

	// RVA: 0x1FDE518 Offset: 0x1FDE518 VA: 0x1FDE518
	private void OnDestroy() { }

	// RVA: 0x1FDE98C Offset: 0x1FDE98C VA: 0x1FDE98C
	private void Update() { }

	// RVA: 0x1FDF194 Offset: 0x1FDF194 VA: 0x1FDF194
	private void ChangeNextWeather() { }

	// RVA: 0x1FDF388 Offset: 0x1FDF388 VA: 0x1FDF388
	private GameObject GetResourceByName(string name) { }

	// RVA: 0x1FDEB10 Offset: 0x1FDEB10 VA: 0x1FDEB10
	private bool UnderShelterCheck(Player player, bool playerInRoom) { }

	// RVA: 0x1FDED48 Offset: 0x1FDED48 VA: 0x1FDED48
	private void UpdateEffectTransform(Transform followTrans, bool playerUnderShelter) { }

	// RVA: 0x1FDF098 Offset: 0x1FDF098 VA: 0x1FDF098
	private void UpdateAudio(bool playerInRoom) { }

	// RVA: 0x1FDF790 Offset: 0x1FDF790 VA: 0x1FDF790
	public EnvWeatherPreset GetGlobalWeatherPreset() { }

	// RVA: 0x1FDF7C8 Offset: 0x1FDF7C8 VA: 0x1FDF7C8
	public void SetZoneInRoom(bool zoneInRoom) { }

	[IteratorStateMachine]
	// RVA: 0x1FDF7D0 Offset: 0x1FDF7D0 VA: 0x1FDF7D0
	public IEnumerator TweenWeather(EnvWeatherPreset preset, float duration) { }

	// RVA: 0x1FDF898 Offset: 0x1FDF898 VA: 0x1FDF898
	private void TriggerWeatherChangedEvent() { }

	// RVA: 0x1FDF9E4 Offset: 0x1FDF9E4 VA: 0x1FDF9E4
	public void TriggerWeatherChangedEvent(string presetName) { }

	// RVA: 0x1FDFB00 Offset: 0x1FDFB00 VA: 0x1FDFB00
	public void UpdateWeatherParameters(EnvWeatherPreset preset) { }

	// RVA: 0x1FE151C Offset: 0x1FE151C VA: 0x1FE151C
	public void SetUGCSkyboxFogShaders(bool enabled) { }

	// RVA: 0x1FE0850 Offset: 0x1FE0850 VA: 0x1FE0850
	private Material GetWritableSkyboxMaterial() { }

	// RVA: 0x1FE0B5C Offset: 0x1FE0B5C VA: 0x1FE0B5C
	private Shader GetSkyboxShader(Shader shader) { }

	// RVA: 0x1FE10EC Offset: 0x1FE10EC VA: 0x1FE10EC
	private void EnsureFogShaderCompatibility() { }

	// RVA: 0x1FE11B4 Offset: 0x1FE11B4 VA: 0x1FE11B4
	private void ApplySkyFogBlend(Color fogColor, float blend) { }

	// RVA: 0x1FE1164 Offset: 0x1FE1164 VA: 0x1FE1164
	private static float CalcSkyFogBlend(EnvGlobalSetting setting) { }

	// RVA: 0x1FE1080 Offset: 0x1FE1080 VA: 0x1FE1080
	private void ChangeFogDistance(int start, int end) { }

	// RVA: 0x1FE1674 Offset: 0x1FE1674 VA: 0x1FE1674
	public void SetWeather(EnvWeatherPreset preset, bool force = false, bool changeEnvSound = true) { }

	// RVA: 0x1FDDA28 Offset: 0x1FDDA28 VA: 0x1FDDA28
	private void SetWeatherInternal(EnvWeatherPreset preset, bool force = false, bool changeEnvSound = true) { }

	// RVA: 0x1FDF518 Offset: 0x1FDF518 VA: 0x1FDF518
	private bool PlayEnvSound(string soundLoopName, float volume) { }

	// RVA: 0x1FE1E4C Offset: 0x1FE1E4C VA: 0x1FE1E4C
	private void StopCurrentEnvSound() { }

	// RVA: 0x1FE1C30 Offset: 0x1FE1C30 VA: 0x1FE1C30
	private void UpdateFootstepsSound(EnvWeatherSound soundpreset) { }

	// RVA: 0x1FE1F48 Offset: 0x1FE1F48 VA: 0x1FE1F48
	private bool IsSkyboxTheSame(EnvSkybox lhs, EnvSkybox rhs) { }

	// RVA: 0x1FE201C Offset: 0x1FE201C VA: 0x1FE201C
	public EnvSkybox GetWeatherSkybox() { }

	// RVA: 0x1FE22A0 Offset: 0x1FE22A0 VA: 0x1FE22A0
	public EnvGlobalSetting GetWeatherGlobalSetting() { }

	// RVA: 0x1FE295C Offset: 0x1FE295C VA: 0x1FE295C
	private static bool IsFarWaterMaterial(Material mat) { }

	// RVA: 0x1FE1428 Offset: 0x1FE1428 VA: 0x1FE1428
	private static void SetFarWaterColor(Material mat, Color farWaterColor) { }

	// RVA: 0x1FE2A88 Offset: 0x1FE2A88 VA: 0x1FE2A88
	private void LerpGlobalSetting(EnvGlobalSetting previousSetting, EnvGlobalSetting targetSetting, float ratio) { }

	// RVA: 0x1FE1B3C Offset: 0x1FE1B3C VA: 0x1FE1B3C
	public float GetEmissionRate(ParticleSystem sys) { }

	// RVA: 0x1FE2FF4 Offset: 0x1FE2FF4 VA: 0x1FE2FF4
	public void SetEmissionRate(ParticleSystem sys, float emissionRate) { }

	// RVA: 0x1FE3070 Offset: 0x1FE3070 VA: 0x1FE3070
	private void UpdateAllWeatherEffectAlpha(float ratio) { }

	// RVA: 0x1FE32B4 Offset: 0x1FE32B4 VA: 0x1FE32B4
	private void OnRecvWeatherChanged(WeatherChangedContext ctx) { }

	// RVA: 0x1FE32D4 Offset: 0x1FE32D4 VA: 0x1FE32D4
	private void OnRecvWeatherShow(object[] param) { }

	// RVA: 0x1FE347C Offset: 0x1FE347C VA: 0x1FE347C
	public void TriggerWeatherEvent(string weatherName, float duration) { }

	// RVA: 0x1FDF274 Offset: 0x1FDF274 VA: 0x1FDF274
	public void TriggerWeatherEvent(int weatherIndex, float duration) { }

	// RVA: 0x1FE3538 Offset: 0x1FE3538 VA: 0x1FE3538
	public void TriggerWeatherEvent(EnvWeatherPreset tarWeatherPreset, float duration) { }

	// RVA: 0x1FE3368 Offset: 0x1FE3368 VA: 0x1FE3368
	public void ShowWeatherEvent(int weatherIndex) { }

	// RVA: 0x1FE3994 Offset: 0x1FE3994 VA: 0x1FE3994
	public void ReplaceWeatherPreset(List<EnvWeatherPreset> list, int index = -1) { }

	// RVA: 0x1FE3CD8 Offset: 0x1FE3CD8 VA: 0x1FE3CD8
	public bool IsWeatherIsExited(string weatherName) { }

	// RVA: 0x1FE3D3C Offset: 0x1FE3D3C VA: 0x1FE3D3C
	public void AddNewWeather(EnvWeatherPreset weather, string name) { }

	// RVA: 0x1FE3F60 Offset: 0x1FE3F60 VA: 0x1FE3F60
	public void RegisterLuminousObjectMaterial(Material material) { }

	// RVA: 0x1FE41AC Offset: 0x1FE41AC VA: 0x1FE41AC
	public void UnregisterLuminousObjectMaterial(Material material) { }

	// RVA: 0x1FE1268 Offset: 0x1FE1268 VA: 0x1FE1268
	private void SetLuminousObjectValue(EnvGlobalSetting setting) { }

	// RVA: 0x1FE43D8 Offset: 0x1FE43D8 VA: 0x1FE43D8
	private void LerpLuminousObjectSetting(EnvGlobalSetting previousSetting, EnvGlobalSetting targetSetting, float ratio) { }

	// RVA: 0x1FE45DC Offset: 0x1FE45DC VA: 0x1FE45DC
	private void LerpWeatherParam(float ratio, bool changeWaterImmediately = false) { }

	// RVA: 0x1FE5004 Offset: 0x1FE5004 VA: 0x1FE5004
	private void BeforeLerp(EnvWeatherPreset preset, bool changeEnvSound, bool changeWaterImmediately = false, EnvWeatherPreset beforehandPreset) { }

	// RVA: 0x1FE5E2C Offset: 0x1FE5E2C VA: 0x1FE5E2C
	private void AfterLerp() { }

	// RVA: 0x1FE6530 Offset: 0x1FE6530 VA: 0x1FE6530
	private void ClearTempParamAfterLerp() { }

	// RVA: 0x1FE6538 Offset: 0x1FE6538 VA: 0x1FE6538
	public void UnRegisterEnvWeatherZone(EnvWeatherZone zone, float durationSecs) { }

	// RVA: 0x1FE6B98 Offset: 0x1FE6B98 VA: 0x1FE6B98
	public void RegisterEnvWeatherZone(EnvWeatherZone zone) { }

	// RVA: 0x1FE6BFC Offset: 0x1FE6BFC VA: 0x1FE6BFC
	private void FixedUpdate() { }

	// RVA: 0x1FE7128 Offset: 0x1FE7128 VA: 0x1FE7128
	private void TryToFindWeatherZonePlayerEnter() { }

	// RVA: 0x1FE6C20 Offset: 0x1FE6C20 VA: 0x1FE6C20
	private void UpdateZoneFade() { }

	// RVA: 0x1FE689C Offset: 0x1FE689C VA: 0x1FE689C
	private bool IsTrackedPlayerInAnyWeatherZones() { }

	// RVA: 0x1FE7C98 Offset: 0x1FE7C98 VA: 0x1FE7C98
	private void UpdateZoneWeather(bool needLerp, float ratio, EnvWeatherZone targetZone) { }

	// RVA: 0x1FE83BC Offset: 0x1FE83BC VA: 0x1FE83BC
	private void LerpByRatio(float ratio, bool changeWaterImmediately = false) { }

	// RVA: 0x1FE83C0 Offset: 0x1FE83C0 VA: 0x1FE83C0
	public static void DynamicAddInstance() { }

	// RVA: 0x1FE8B98 Offset: 0x1FE8B98 VA: 0x1FE8B98
	private void RegisterWater() { }

	// RVA: 0x1FE8CA4 Offset: 0x1FE8CA4 VA: 0x1FE8CA4
	public void SetProtectedWeather(string weatherName, bool force = false, float duration = 0) { }

	// RVA: 0x1FE8CA8 Offset: 0x1FE8CA8 VA: 0x1FE8CA8
	public bool TrySetProtectedWeather(string weatherName, bool force = false, float duration = 0) { }

	// RVA: 0x1FE90B8 Offset: 0x1FE90B8 VA: 0x1FE90B8
	public void ClearWeatherProtection() { }

	// RVA: 0x1FE9190 Offset: 0x1FE9190 VA: 0x1FE9190
	public EnvWeatherPreset GetPendingProtectedWeather() { }

	// RVA: 0x1FE9198 Offset: 0x1FE9198 VA: 0x1FE9198
	public bool IsWeatherProtected() { }

	// RVA: 0x1FE91A0 Offset: 0x1FE91A0 VA: 0x1FE91A0
	public EnvWeatherPreset GetProtectedWeather() { }

	// RVA: 0x1FE1920 Offset: 0x1FE1920 VA: 0x1FE1920
	private bool ShouldBlockWeatherChange(EnvWeatherPreset targetPreset) { }

	// RVA: 0x1FE1A8C Offset: 0x1FE1A8C VA: 0x1FE1A8C
	private void RecordPendingProtectedWeather(EnvWeatherPreset preset) { }

	// RVA: 0x1FE91BC Offset: 0x1FE91BC VA: 0x1FE91BC
	public void SuppressLensFlare() { }

	// RVA: 0x1FE92A0 Offset: 0x1FE92A0 VA: 0x1FE92A0
	public void RestoreLensFlare() { }

	// RVA: 0x1FE9370 Offset: 0x1FE9370 VA: 0x1FE9370
	public void .ctor() { }

	// RVA: 0x1FE96C4 Offset: 0x1FE96C4 VA: 0x1FE96C4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EnvWeatherEffectStats // TypeDefIndex: 331
{

	// Fields
	public readonly Material Material; // 0x10
	public readonly float DefaultAlpha; // 0x18

	// Methods

	// RVA: 0x1FE1B90 Offset: 0x1FE1B90 VA: 0x1FE1B90
	public void .ctor(Material mat) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnWeatherChanged : MulticastDelegate // TypeDefIndex: 332
{

	// Methods

	// RVA: 0x1FE98D4 Offset: 0x1FE98D4 VA: 0x1FE98D4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1FE9988 Offset: 0x1FE9988 VA: 0x1FE9988 Slot: 13
	public virtual void Invoke(string weatherName);

	// RVA: 0x1FE999C Offset: 0x1FE999C VA: 0x1FE999C Slot: 14
	public virtual IAsyncResult BeginInvoke(string weatherName, AsyncCallback callback, object object);

	// RVA: 0x1FE99EC Offset: 0x1FE99EC VA: 0x1FE99EC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TweenWeather>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 333
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public EnvWeatherController <>4__this; // 0x20
	public EnvWeatherPreset preset; // 0x28
	public float duration; // 0x30
	private float <tweenTime>5__2; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1FDF86C Offset: 0x1FDF86C VA: 0x1FDF86C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1FE99F8 Offset: 0x1FE99F8 VA: 0x1FE99F8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1FE99FC Offset: 0x1FE99FC VA: 0x1FE99FC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1FE9D2C Offset: 0x1FE9D2C VA: 0x1FE9D2C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1FE9D34 Offset: 0x1FE9D34 VA: 0x1FE9D34 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1FE9D74 Offset: 0x1FE9D74 VA: 0x1FE9D74 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
