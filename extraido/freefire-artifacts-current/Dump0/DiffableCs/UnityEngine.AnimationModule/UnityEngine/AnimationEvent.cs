// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
[Serializable]
public sealed class AnimationEvent // TypeDefIndex: 43795
{

	// Fields
	internal float m_Time; // 0x10
	internal string m_FunctionName; // 0x18
	internal string m_StringParameter; // 0x20
	internal Object m_ObjectReferenceParameter; // 0x28
	internal float m_FloatParameter; // 0x30
	internal int m_IntParameter; // 0x34
	internal int m_MessageOptions; // 0x38
	internal AnimationEventSource m_Source; // 0x3C
	internal AnimationState m_StateSender; // 0x40
	internal AnimatorStateInfo m_AnimatorStateInfo; // 0x48
	internal AnimatorClipInfo m_AnimatorClipInfo; // 0x6C

	// Properties
	public string stringParameter { get; set; }
	public float floatParameter { get; set; }
	public int intParameter { get; set; }
	public Object objectReferenceParameter { get; set; }
	public string functionName { get; set; }
	public float time { get; set; }
	public SendMessageOptions messageOptions { set; }
	public bool isFiredByAnimator { get; }
	public AnimatorClipInfo animatorClipInfo { get; }

	// Methods

	// RVA: 0x8D1B150 Offset: 0x8D1B150 VA: 0x8D1B150
	public void .ctor() { }

	// RVA: 0x8D1B1EC Offset: 0x8D1B1EC VA: 0x8D1B1EC
	public string get_stringParameter() { }

	// RVA: 0x8D1B1F4 Offset: 0x8D1B1F4 VA: 0x8D1B1F4
	public void set_stringParameter(string value) { }

	// RVA: 0x8D1B1FC Offset: 0x8D1B1FC VA: 0x8D1B1FC
	public float get_floatParameter() { }

	// RVA: 0x8D1B204 Offset: 0x8D1B204 VA: 0x8D1B204
	public void set_floatParameter(float value) { }

	// RVA: 0x8D1B20C Offset: 0x8D1B20C VA: 0x8D1B20C
	public int get_intParameter() { }

	// RVA: 0x8D1B214 Offset: 0x8D1B214 VA: 0x8D1B214
	public void set_intParameter(int value) { }

	// RVA: 0x8D1B21C Offset: 0x8D1B21C VA: 0x8D1B21C
	public Object get_objectReferenceParameter() { }

	// RVA: 0x8D1B224 Offset: 0x8D1B224 VA: 0x8D1B224
	public void set_objectReferenceParameter(Object value) { }

	// RVA: 0x8D1B22C Offset: 0x8D1B22C VA: 0x8D1B22C
	public string get_functionName() { }

	// RVA: 0x8D1B234 Offset: 0x8D1B234 VA: 0x8D1B234
	public void set_functionName(string value) { }

	// RVA: 0x8D1B23C Offset: 0x8D1B23C VA: 0x8D1B23C
	public float get_time() { }

	// RVA: 0x8D1B244 Offset: 0x8D1B244 VA: 0x8D1B244
	public void set_time(float value) { }

	// RVA: 0x8D1B24C Offset: 0x8D1B24C VA: 0x8D1B24C
	public void set_messageOptions(SendMessageOptions value) { }

	// RVA: 0x8D1B254 Offset: 0x8D1B254 VA: 0x8D1B254
	public bool get_isFiredByAnimator() { }

	// RVA: 0x8D1B264 Offset: 0x8D1B264 VA: 0x8D1B264
	public AnimatorClipInfo get_animatorClipInfo() { }
}
