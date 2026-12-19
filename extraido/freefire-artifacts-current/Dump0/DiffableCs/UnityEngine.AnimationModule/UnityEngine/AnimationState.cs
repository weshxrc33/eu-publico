// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Animation/AnimationState.h")]
[UsedByNativeCode]
public sealed class AnimationState : TrackedReference // TypeDefIndex: 43794
{

	// Properties
	public bool enabled { set; }
	public float weight { set; }
	public WrapMode wrapMode { get; set; }
	public float time { get; set; }
	public float normalizedTime { get; set; }
	public float speed { get; set; }
	public float length { get; }
	public int layer { set; }
	public AnimationClip clip { get; }
	public string name { get; }

	// Methods

	// RVA: 0x8D1AC70 Offset: 0x8D1AC70 VA: 0x8D1AC70
	public void set_enabled(bool value) { }

	// RVA: 0x8D1ACD4 Offset: 0x8D1ACD4 VA: 0x8D1ACD4
	public void set_weight(float value) { }

	// RVA: 0x8D1AD38 Offset: 0x8D1AD38 VA: 0x8D1AD38
	public WrapMode get_wrapMode() { }

	// RVA: 0x8D1AD88 Offset: 0x8D1AD88 VA: 0x8D1AD88
	public void set_wrapMode(WrapMode value) { }

	// RVA: 0x8D1ADEC Offset: 0x8D1ADEC VA: 0x8D1ADEC
	public float get_time() { }

	// RVA: 0x8D1AE3C Offset: 0x8D1AE3C VA: 0x8D1AE3C
	public void set_time(float value) { }

	// RVA: 0x8D1AEA0 Offset: 0x8D1AEA0 VA: 0x8D1AEA0
	public float get_normalizedTime() { }

	// RVA: 0x8D1AEF0 Offset: 0x8D1AEF0 VA: 0x8D1AEF0
	public void set_normalizedTime(float value) { }

	// RVA: 0x8D1AF54 Offset: 0x8D1AF54 VA: 0x8D1AF54
	public float get_speed() { }

	// RVA: 0x8D1AFA4 Offset: 0x8D1AFA4 VA: 0x8D1AFA4
	public void set_speed(float value) { }

	// RVA: 0x8D1B008 Offset: 0x8D1B008 VA: 0x8D1B008
	public float get_length() { }

	// RVA: 0x8D1B058 Offset: 0x8D1B058 VA: 0x8D1B058
	public void set_layer(int value) { }

	// RVA: 0x8D1A770 Offset: 0x8D1A770 VA: 0x8D1A770
	public AnimationClip get_clip() { }

	// RVA: 0x8D1B0BC Offset: 0x8D1B0BC VA: 0x8D1B0BC
	public string get_name() { }

	// RVA: 0x8D1B10C Offset: 0x8D1B10C VA: 0x8D1B10C
	public void .ctor() { }
}
