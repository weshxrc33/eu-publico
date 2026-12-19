// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Animation/AnimatorInfo.h")]
[RequiredByNativeCode]
public struct AnimatorStateInfo // TypeDefIndex: 43807
{

	// Fields
	private int m_Name; // 0x0
	private int m_Path; // 0x4
	private int m_FullPath; // 0x8
	private float m_NormalizedTime; // 0xC
	private float m_Length; // 0x10
	private float m_Speed; // 0x14
	private float m_SpeedMultiplier; // 0x18
	private int m_Tag; // 0x1C
	private int m_Loop; // 0x20

	// Properties
	public int fullPathHash { get; }
	public int shortNameHash { get; }
	public float normalizedTime { get; }
	public float length { get; }
	public float speed { get; }
	public float speedMultiplier { get; }
	public bool loop { get; }

	// Methods

	// RVA: 0x8D1C4A8 Offset: 0x8D1C4A8 VA: 0x8D1C4A8
	public bool IsName(string name) { }

	// RVA: 0x8D1C658 Offset: 0x8D1C658 VA: 0x8D1C658
	public int get_fullPathHash() { }

	// RVA: 0x8D1C668 Offset: 0x8D1C668 VA: 0x8D1C668
	public int get_shortNameHash() { }

	// RVA: 0x8D1C678 Offset: 0x8D1C678 VA: 0x8D1C678
	public float get_normalizedTime() { }

	// RVA: 0x8D1C688 Offset: 0x8D1C688 VA: 0x8D1C688
	public float get_length() { }

	// RVA: 0x8D1C698 Offset: 0x8D1C698 VA: 0x8D1C698
	public float get_speed() { }

	// RVA: 0x8D1C6A8 Offset: 0x8D1C6A8 VA: 0x8D1C6A8
	public float get_speedMultiplier() { }

	// RVA: 0x8D1C6B8 Offset: 0x8D1C6B8 VA: 0x8D1C6B8
	public bool get_loop() { }
}
