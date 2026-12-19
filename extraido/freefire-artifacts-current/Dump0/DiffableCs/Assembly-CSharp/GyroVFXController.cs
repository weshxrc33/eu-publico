// Dll : Assembly-CSharp.dll
// Namespace: 
public class GyroVFXController : MonoBehaviour // TypeDefIndex: 475
{

	// Fields
	public float lerpSharpness; // 0x20
	[Range(-1, 1)]
	public float offsetX; // 0x24
	[Range(-1, 1)]
	public float offsetY; // 0x28
	public bool useRotation; // 0x2C
	public float rotationSpeed; // 0x30
	public bool usePosition; // 0x34
	public bool useSwingPos; // 0x35
	public float positionSpeedX; // 0x38
	public float positionSpeedY; // 0x3C
	public float posSpringSharpness; // 0x40
	private Vector3 positionTemp; // 0x44
	public bool useAnim; // 0x50
	public bool useSwingAnim; // 0x51
	public bool animByHorizontal; // 0x52
	public float animSpeed; // 0x54
	public float animDefaultSampleTime; // 0x58
	private float curAnimSampleTime; // 0x5C
	public float animSpringSharpness; // 0x60
	public Animation anim; // 0x68
	public float animMaxSampleTime; // 0x70
	public bool useAlpha; // 0x74
	public float alphaSpeedX; // 0x78
	public float alphaSpeedY; // 0x7C
	private float alphaTemp; // 0x80
	public List<Renderer> rendererList; // 0x88
	public List<AnimatedAlpha> animatedAlphaList; // 0x90
	public bool useTrigger; // 0x98
	public float triggerRange; // 0x9C
	public float triggerTime; // 0xA0
	private float triggerTimer; // 0xA4
	public Animator triggerAnimator; // 0xA8
	private bool triggerActived; // 0xB0
	private bool triggerActivedTemp; // 0xB1
	private Vector2 ratio; // 0xB4
	private Vector2 deltaRatio; // 0xBC
	private MaterialPropertyBlock mpb; // 0xC8
	private int _ColorAlphaBrightnessContrast_ID; // 0xD0
	private bool m_Inited; // 0xD4
	private bool m_GyroEnabled; // 0xD5
	[CompilerGenerated]
	private bool <IgnoreLobbyGyroSetting>k__BackingField; // 0xD6
	private LobbyWeatherEffectController.MainColor m_MainColor; // 0xD8
	private LobbyWeatherEffectController m_LobbyWeatherEffectController; // 0xE0
	public bool controlAvatar; // 0xE8
	private UIAvatarWindowController m_AvatarWindowCtrl; // 0xF0

	// Properties
	public bool IgnoreLobbyGyroSetting { get; set; }
	private UIAvatarWindowController AvatarWindowCtrl { get; }
	public float CurrentAnimSampleTime { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3541CD0 Offset: 0x3541CD0 VA: 0x3541CD0
	public bool get_IgnoreLobbyGyroSetting() { }

	[CompilerGenerated]
	// RVA: 0x3541CD8 Offset: 0x3541CD8 VA: 0x3541CD8
	public void set_IgnoreLobbyGyroSetting(bool value) { }

	// RVA: 0x3541CE0 Offset: 0x3541CE0 VA: 0x3541CE0
	private UIAvatarWindowController get_AvatarWindowCtrl() { }

	// RVA: 0x3541E18 Offset: 0x3541E18 VA: 0x3541E18
	private void Awake() { }

	// RVA: 0x3541F2C Offset: 0x3541F2C VA: 0x3541F2C
	private bool CanUseGyroscope() { }

	// RVA: 0x3541FB8 Offset: 0x3541FB8 VA: 0x3541FB8
	public void Init() { }

	// RVA: 0x35420D0 Offset: 0x35420D0 VA: 0x35420D0
	private void OnEnable() { }

	// RVA: 0x3542188 Offset: 0x3542188 VA: 0x3542188
	private void LateUpdate() { }

	// RVA: 0x3543490 Offset: 0x3543490 VA: 0x3543490
	private Vector3 CalcPosByMappingCamera(Camera originCam, Camera mappingCam, Vector3 originPos, Vector3 currentPos, Vector3 mappingOffset, float lerpVal) { }

	// RVA: 0x3542FFC Offset: 0x3542FFC VA: 0x3542FFC
	private static Vector2 ReadInputRatio() { }

	// RVA: 0x3543864 Offset: 0x3543864 VA: 0x3543864
	public float get_CurrentAnimSampleTime() { }

	// RVA: 0x354386C Offset: 0x354386C VA: 0x354386C
	public bool TryGetAnimTargetSampleTime(out float sampleTime) { }

	// RVA: 0x3543698 Offset: 0x3543698 VA: 0x3543698
	public void SampleAnimation(float normalizedTime) { }

	// RVA: 0x3543960 Offset: 0x3543960 VA: 0x3543960
	public void RebindAnimation() { }

	// RVA: 0x3543AEC Offset: 0x3543AEC VA: 0x3543AEC
	public void ResetGyro() { }

	// RVA: 0x354412C Offset: 0x354412C VA: 0x354412C
	private void OnDisable() { }

	// RVA: 0x3544130 Offset: 0x3544130 VA: 0x3544130
	private void ResumeGyroCam() { }

	// RVA: 0x35441EC Offset: 0x35441EC VA: 0x35441EC
	public void Pause() { }

	// RVA: 0x35441F4 Offset: 0x35441F4 VA: 0x35441F4
	public void Resume() { }

	// RVA: 0x35442BC Offset: 0x35442BC VA: 0x35442BC
	public Vector3 GetAvatarPosByMappingGyroOffset(Vector3 originPos) { }

	// RVA: 0x35444A4 Offset: 0x35444A4 VA: 0x35444A4
	public void .ctor() { }
}
