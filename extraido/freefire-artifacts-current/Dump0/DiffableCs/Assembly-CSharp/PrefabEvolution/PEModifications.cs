// Dll : Assembly-CSharp.dll
// Namespace: PrefabEvolution
[Serializable]
public class PEModifications // TypeDefIndex: 1294
{

	// Fields
	public List<PEModifications.PropertyData> Modificated; // 0x10
	public List<PEModifications.HierarchyData> NonPrefabObjects; // 0x18
	public List<PEModifications.ComponentsData> NonPrefabComponents; // 0x20
	public List<int> RemovedObjects; // 0x28
	public List<PEModifications.HierarchyData> TransformParentChanges; // 0x30

	// Methods

	// RVA: 0x1DD29F4 Offset: 0x1DD29F4 VA: 0x1DD29F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PropertyData // TypeDefIndex: 1291
{

	// Fields
	public Object Object; // 0x10
	public int ObjeckLink; // 0x18
	public string PropertyPath; // 0x20
	public PEModifications.PropertyData.PropertyMode Mode; // 0x28
	public object UserData; // 0x30

	// Methods

	// RVA: 0x1DD2B04 Offset: 0x1DD2B04 VA: 0x1DD2B04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PropertyMode // TypeDefIndex: 1290
{

	// Fields
	public int value__; // 0x0
	public const PEModifications.PropertyData.PropertyMode Default = 0;
	public const PEModifications.PropertyData.PropertyMode Keep = 1;
	public const PEModifications.PropertyData.PropertyMode Ignore = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class HierarchyData // TypeDefIndex: 1292
{

	// Fields
	public Transform child; // 0x10
	public Transform parent; // 0x18

	// Methods

	// RVA: 0x1DD2B0C Offset: 0x1DD2B0C VA: 0x1DD2B0C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ComponentsData // TypeDefIndex: 1293
{

	// Fields
	public Component child; // 0x10
	public GameObject parent; // 0x18

	// Methods

	// RVA: 0x1DD2B14 Offset: 0x1DD2B14 VA: 0x1DD2B14
	public void .ctor() { }
}
