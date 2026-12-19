// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
public class CinemachineBlend // TypeDefIndex: 1464
{

	// Fields
	[CompilerGenerated]
	private ICinemachineCamera <CamA>k__BackingField; // 0x10
	[CompilerGenerated]
	private ICinemachineCamera <CamB>k__BackingField; // 0x18
	[CompilerGenerated]
	private AnimationCurve <BlendCurve>k__BackingField; // 0x20
	[CompilerGenerated]
	private float <TimeInBlend>k__BackingField; // 0x28
	[CompilerGenerated]
	private float <Duration>k__BackingField; // 0x2C

	// Properties
	public ICinemachineCamera CamA { get; set; }
	public ICinemachineCamera CamB { get; set; }
	public AnimationCurve BlendCurve { get; set; }
	public float TimeInBlend { get; set; }
	public float BlendWeight { get; }
	public bool IsValid { get; }
	public float Duration { get; set; }
	public bool IsComplete { get; }
	public string Description { get; }
	public CameraState State { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x20F31B0 Offset: 0x20F31B0 VA: 0x20F31B0
	public ICinemachineCamera get_CamA() { }

	[CompilerGenerated]
	// RVA: 0x20F31B8 Offset: 0x20F31B8 VA: 0x20F31B8
	public void set_CamA(ICinemachineCamera value) { }

	[CompilerGenerated]
	// RVA: 0x20F31C0 Offset: 0x20F31C0 VA: 0x20F31C0
	public ICinemachineCamera get_CamB() { }

	[CompilerGenerated]
	// RVA: 0x20F31C8 Offset: 0x20F31C8 VA: 0x20F31C8
	public void set_CamB(ICinemachineCamera value) { }

	[CompilerGenerated]
	// RVA: 0x20F31D0 Offset: 0x20F31D0 VA: 0x20F31D0
	public AnimationCurve get_BlendCurve() { }

	[CompilerGenerated]
	// RVA: 0x20F31D8 Offset: 0x20F31D8 VA: 0x20F31D8
	public void set_BlendCurve(AnimationCurve value) { }

	[CompilerGenerated]
	// RVA: 0x20F31E0 Offset: 0x20F31E0 VA: 0x20F31E0
	public float get_TimeInBlend() { }

	[CompilerGenerated]
	// RVA: 0x20F31E8 Offset: 0x20F31E8 VA: 0x20F31E8
	public void set_TimeInBlend(float value) { }

	// RVA: 0x20F31F0 Offset: 0x20F31F0 VA: 0x20F31F0
	public float get_BlendWeight() { }

	// RVA: 0x20F32AC Offset: 0x20F32AC VA: 0x20F32AC
	public bool get_IsValid() { }

	[CompilerGenerated]
	// RVA: 0x20F341C Offset: 0x20F341C VA: 0x20F341C
	public float get_Duration() { }

	[CompilerGenerated]
	// RVA: 0x20F3424 Offset: 0x20F3424 VA: 0x20F3424
	public void set_Duration(float value) { }

	// RVA: 0x20F3280 Offset: 0x20F3280 VA: 0x20F3280
	public bool get_IsComplete() { }

	// RVA: 0x20F342C Offset: 0x20F342C VA: 0x20F342C
	public string get_Description() { }

	// RVA: 0x20F3A8C Offset: 0x20F3A8C VA: 0x20F3A8C
	public bool Uses(ICinemachineCamera cam) { }

	// RVA: 0x20F3BA4 Offset: 0x20F3BA4 VA: 0x20F3BA4
	public void .ctor(ICinemachineCamera a, ICinemachineCamera b, AnimationCurve curve, float duration, float t) { }

	// RVA: 0x20F3C20 Offset: 0x20F3C20 VA: 0x20F3C20
	public void UpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20F3EBC Offset: 0x20F3EBC VA: 0x20F3EBC
	public CameraState get_State() { }
}
