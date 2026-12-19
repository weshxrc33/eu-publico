// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Lean.Touch
public class LeanSnapshot // TypeDefIndex: 42100
{

	// Fields
	public float Age; // 0x10
	public Vector2 ScreenPosition; // 0x14
	public static List<LeanSnapshot> InactiveSnapshots; // 0x0

	// Methods

	// RVA: 0x1477800 Offset: 0x1477800 VA: 0x1477800
	public Vector3 GetWorldPosition(float distance, Camera camera) { }

	// RVA: 0x1475910 Offset: 0x1475910 VA: 0x1475910
	public static LeanSnapshot Pop() { }

	// RVA: 0x14746C4 Offset: 0x14746C4 VA: 0x14746C4
	public static bool TryGetScreenPosition(List<LeanSnapshot> snapshots, float targetAge, ref Vector2 screenPosition) { }

	// RVA: 0x14779CC Offset: 0x14779CC VA: 0x14779CC
	public static bool TryGetSnapshot(List<LeanSnapshot> snapshots, int index, ref float age, ref Vector2 screenPosition) { }

	// RVA: 0x14778EC Offset: 0x14778EC VA: 0x14778EC
	public static int GetLowerIndex(List<LeanSnapshot> snapshots, float targetAge) { }

	// RVA: 0x14778E4 Offset: 0x14778E4 VA: 0x14778E4
	public void .ctor() { }

	// RVA: 0x1477A78 Offset: 0x1477A78 VA: 0x1477A78
	private static void .cctor() { }
}
