// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public struct AnimationID : IEquatable<AnimationID> // TypeDefIndex: 38777
{

	// Fields
	private readonly int m_Value; // 0x0
	public static readonly AnimationID INVALID; // 0x0

	// Methods

	// RVA: 0x714B54C Offset: 0x714B54C VA: 0x714B54C
	private void .ctor(int value) { }

	// RVA: 0x714B55C Offset: 0x714B55C VA: 0x714B55C
	public static int op_Implicit(AnimationID id) { }

	// RVA: 0x71497F8 Offset: 0x71497F8 VA: 0x71497F8
	public static AnimationID op_Implicit(int value) { }

	// RVA: 0x714B560 Offset: 0x714B560 VA: 0x714B560
	public static bool op_Equality(AnimationID a, AnimationID b) { }

	// RVA: 0x7149A00 Offset: 0x7149A00 VA: 0x7149A00
	public static bool op_Inequality(AnimationID a, AnimationID b) { }

	// RVA: 0x714B56C Offset: 0x714B56C VA: 0x714B56C Slot: 3
	public override string ToString() { }

	// RVA: 0x714B5C4 Offset: 0x714B5C4 VA: 0x714B5C4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x714B6E4 Offset: 0x714B6E4 VA: 0x714B6E4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x714B73C Offset: 0x714B73C VA: 0x714B73C
	public int GetLayerIndex() { }

	// RVA: 0x714B764 Offset: 0x714B764 VA: 0x714B764
	public int GetID() { }

	// RVA: 0x7149754 Offset: 0x7149754 VA: 0x7149754
	public static int MakeAnimationID(int id, int layerIndex = 0) { }

	// RVA: 0x714B78C Offset: 0x714B78C VA: 0x714B78C Slot: 4
	public bool Equals(AnimationID other) { }

	// RVA: 0x714B7AC Offset: 0x714B7AC VA: 0x714B7AC
	private static void .cctor() { }
}
