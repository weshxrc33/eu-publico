// Dll : Assembly-CSharp.dll
// Namespace: PrefabEvolution
[AddComponentMenu("")]
[SelectionBase]
public class PEPrefabScript : MonoBehaviour, ISerializationCallbackReceiver // TypeDefIndex: 1297
{

	// Fields
	[HideInInspector]
	public PEExposedProperties Properties; // 0x20
	[HideInInspector]
	public PELinkage Links; // 0x28
	[HideInInspector]
	public PEModifications Modifications; // 0x30
	public string ParentPrefabGUID; // 0x38
	public string PrefabGUID; // 0x40
	private PEPrefabScript.PrefabInternalData _prefabInternalData; // 0x48
	[CompilerGenerated]
	private Action OnBuildModifications; // 0x50

	// Properties
	public GameObject ParentPrefab { get; set; }
	public GameObject Prefab { get; set; }

	// Methods

	// RVA: 0x1DCEA00 Offset: 0x1DCEA00 VA: 0x1DCEA00
	public GameObject get_ParentPrefab() { }

	// RVA: 0x1DD2B1C Offset: 0x1DD2B1C VA: 0x1DD2B1C
	public void set_ParentPrefab(GameObject value) { }

	// RVA: 0x1DD2BC0 Offset: 0x1DD2BC0 VA: 0x1DD2BC0
	public GameObject get_Prefab() { }

	// RVA: 0x1DD2C30 Offset: 0x1DD2C30 VA: 0x1DD2C30
	public void set_Prefab(GameObject value) { }

	// RVA: 0x1DD2CD4 Offset: 0x1DD2CD4 VA: 0x1DD2CD4
	private void OnValidate() { }

	[CompilerGenerated]
	// RVA: 0x1DD2D50 Offset: 0x1DD2D50 VA: 0x1DD2D50
	public void add_OnBuildModifications(Action value) { }

	[CompilerGenerated]
	// RVA: 0x1DD2DF4 Offset: 0x1DD2DF4 VA: 0x1DD2DF4
	public void remove_OnBuildModifications(Action value) { }

	// RVA: 0x1DD2E98 Offset: 0x1DD2E98 VA: 0x1DD2E98
	public void InvokeOnBuildModifications() { }

	// RVA: 0x1DD2EB4 Offset: 0x1DD2EB4 VA: 0x1DD2EB4 Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x1DD2EB8 Offset: 0x1DD2EB8 VA: 0x1DD2EB8 Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x1DD2EBC Offset: 0x1DD2EBC VA: 0x1DD2EBC
	private void ClearInternalData() { }

	// RVA: 0x1DCDECC Offset: 0x1DCDECC VA: 0x1DCDECC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class EditorBridge // TypeDefIndex: 1295
{

	// Fields
	public static Action<PEPrefabScript> OnValidate; // 0x0
	public static Func<GameObject, string> GetAssetGuid; // 0x8
	public static Func<string, GameObject> GetAssetByGuid; // 0x10
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PrefabInternalData // TypeDefIndex: 1296
{

	// Fields
	private readonly PEExposedProperties Properties; // 0x10
	private readonly PELinkage Links; // 0x18
	private readonly PEModifications Modifications; // 0x20
	private readonly string ParentPrefabGUID; // 0x28
	private readonly string PrefabGUID; // 0x30

	// Methods

	// RVA: 0x1DD2F54 Offset: 0x1DD2F54 VA: 0x1DD2F54
	public void .ctor(PEPrefabScript script) { }

	// RVA: 0x1DD2FD0 Offset: 0x1DD2FD0 VA: 0x1DD2FD0
	public void Fill(PEPrefabScript script) { }
}
