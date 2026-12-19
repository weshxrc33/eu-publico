// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[Serializable]
public struct ResourceID : IEquatable<ResourceID> // TypeDefIndex: 39241
{

	// Fields
	private readonly uint m_Value; // 0x0
	public static readonly ResourceID INVALID; // 0x0

	// Properties
	public bool IsValid { get; }
	public string Name { get; }

	// Methods

	// RVA: 0x729C248 Offset: 0x729C248 VA: 0x729C248
	private void .ctor(uint value) { }

	// RVA: 0x729C258 Offset: 0x729C258 VA: 0x729C258
	public static uint op_Implicit(ResourceID id) { }

	// RVA: 0x729C25C Offset: 0x729C25C VA: 0x729C25C
	public static ResourceID op_Implicit(uint value) { }

	// RVA: 0x7298C34 Offset: 0x7298C34 VA: 0x7298C34
	public static bool op_Equality(ResourceID a, ResourceID b) { }

	// RVA: 0x729C260 Offset: 0x729C260 VA: 0x729C260
	public static bool op_Inequality(ResourceID a, ResourceID b) { }

	// RVA: 0x7296108 Offset: 0x7296108 VA: 0x7296108 Slot: 3
	public override string ToString() { }

	// RVA: 0x729C298 Offset: 0x729C298 VA: 0x729C298 Slot: 4
	public bool Equals(ResourceID other) { }

	// RVA: 0x729C2B8 Offset: 0x729C2B8 VA: 0x729C2B8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x729C3D8 Offset: 0x729C3D8 VA: 0x729C3D8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x729C430 Offset: 0x729C430 VA: 0x729C430
	public bool get_IsValid() { }

	// RVA: 0x729C458 Offset: 0x729C458 VA: 0x729C458
	public string get_Name() { }

	// RVA: 0x729C4B0 Offset: 0x729C4B0 VA: 0x729C4B0
	private static void .cctor() { }
}
