// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public abstract class AtlasAssetBase : ScriptableObject // TypeDefIndex: 41935
{

	// Properties
	public abstract Material PrimaryMaterial { get; }
	public abstract IEnumerable<Material> Materials { get; }
	public abstract int MaterialCount { get; }
	public abstract bool IsLoaded { get; }

	// Methods

	//  Slot: 4
	public abstract Material get_PrimaryMaterial();

	//  Slot: 5
	public abstract IEnumerable<Material> get_Materials();

	//  Slot: 6
	public abstract int get_MaterialCount();

	//  Slot: 7
	public abstract bool get_IsLoaded();

	//  Slot: 8
	public abstract void Clear();

	//  Slot: 9
	public abstract Atlas GetAtlas();

	// RVA: 0x143C17C Offset: 0x143C17C VA: 0x143C17C
	protected void .ctor() { }
}
