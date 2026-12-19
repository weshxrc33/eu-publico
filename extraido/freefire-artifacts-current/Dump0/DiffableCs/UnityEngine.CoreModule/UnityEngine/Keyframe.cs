// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
public struct Keyframe // TypeDefIndex: 42207
{

	// Fields
	private float m_Time; // 0x0
	private float m_Value; // 0x4
	private float m_InTangent; // 0x8
	private float m_OutTangent; // 0xC
	private int m_WeightedMode; // 0x10
	private float m_InWeight; // 0x14
	private float m_OutWeight; // 0x18

	// Properties
	public float time { get; set; }
	public float value { get; set; }
	public float inTangent { get; set; }
	public float outTangent { get; set; }
	public float inWeight { get; set; }
	public float outWeight { get; set; }
	public WeightedMode weightedMode { get; set; }

	// Methods

	// RVA: 0x8D3E9E0 Offset: 0x8D3E9E0 VA: 0x8D3E9E0
	public void .ctor(float time, float value) { }

	// RVA: 0x8D3EA00 Offset: 0x8D3EA00 VA: 0x8D3EA00
	public void .ctor(float time, float value, float inTangent, float outTangent) { }

	// RVA: 0x8D3EA28 Offset: 0x8D3EA28 VA: 0x8D3EA28
	public void .ctor(float time, float value, float inTangent, float outTangent, float inWeight, float outWeight) { }

	// RVA: 0x8D3EA58 Offset: 0x8D3EA58 VA: 0x8D3EA58
	public float get_time() { }

	// RVA: 0x8D3EA68 Offset: 0x8D3EA68 VA: 0x8D3EA68
	public void set_time(float value) { }

	// RVA: 0x8D3EA78 Offset: 0x8D3EA78 VA: 0x8D3EA78
	public float get_value() { }

	// RVA: 0x8D3EA88 Offset: 0x8D3EA88 VA: 0x8D3EA88
	public void set_value(float value) { }

	// RVA: 0x8D3EA98 Offset: 0x8D3EA98 VA: 0x8D3EA98
	public float get_inTangent() { }

	// RVA: 0x8D3EAA8 Offset: 0x8D3EAA8 VA: 0x8D3EAA8
	public void set_inTangent(float value) { }

	// RVA: 0x8D3EAB8 Offset: 0x8D3EAB8 VA: 0x8D3EAB8
	public float get_outTangent() { }

	// RVA: 0x8D3EAC8 Offset: 0x8D3EAC8 VA: 0x8D3EAC8
	public void set_outTangent(float value) { }

	// RVA: 0x8D3EAD8 Offset: 0x8D3EAD8 VA: 0x8D3EAD8
	public float get_inWeight() { }

	// RVA: 0x8D3EAE8 Offset: 0x8D3EAE8 VA: 0x8D3EAE8
	public void set_inWeight(float value) { }

	// RVA: 0x8D3EAF8 Offset: 0x8D3EAF8 VA: 0x8D3EAF8
	public float get_outWeight() { }

	// RVA: 0x8D3EB08 Offset: 0x8D3EB08 VA: 0x8D3EB08
	public void set_outWeight(float value) { }

	// RVA: 0x8D3EB18 Offset: 0x8D3EB18 VA: 0x8D3EB18
	public WeightedMode get_weightedMode() { }

	// RVA: 0x8D3EB28 Offset: 0x8D3EB28 VA: 0x8D3EB28
	public void set_weightedMode(WeightedMode value) { }
}
