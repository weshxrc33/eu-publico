// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class UMATransform // TypeDefIndex: 1153
{

	// Fields
	public Vector3 position; // 0x10
	public Quaternion rotation; // 0x1C
	public Vector3 scale; // 0x2C
	public string name; // 0x38
	public int hash; // 0x40
	public int parent; // 0x44
	public static UMATransform.UMATransformComparer TransformComparer; // 0x0

	// Methods

	// RVA: 0x1AC50D0 Offset: 0x1AC50D0 VA: 0x1AC50D0
	public void .ctor() { }

	// RVA: 0x1AC50D8 Offset: 0x1AC50D8 VA: 0x1AC50D8
	public void .ctor(Transform transform, int nameHash, int parentHash) { }

	// RVA: 0x1AC5170 Offset: 0x1AC5170 VA: 0x1AC5170
	public UMATransform Duplicate() { }

	// RVA: 0x1AC5224 Offset: 0x1AC5224 VA: 0x1AC5224
	public void Assign(UMATransform other) { }

	// RVA: 0x1AC5294 Offset: 0x1AC5294 VA: 0x1AC5294
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UMATransformComparer : IComparer<UMATransform> // TypeDefIndex: 1152
{

	// Methods

	// RVA: 0x1AC531C Offset: 0x1AC531C VA: 0x1AC531C Slot: 4
	public int Compare(UMATransform x, UMATransform y) { }

	// RVA: 0x1AC5314 Offset: 0x1AC5314 VA: 0x1AC5314
	public void .ctor() { }
}
