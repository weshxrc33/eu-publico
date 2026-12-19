// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class UMARecipeBase : ScriptableObject // TypeDefIndex: 674
{

	// Fields
	protected UMAData.UMARecipe umaRecipe; // 0x18
	protected bool cached; // 0x20

	// Methods

	//  Slot: 4
	public abstract void Load(UMAData.UMARecipe umaRecipe, UMAContext context);

	//  Slot: 5
	public abstract void Save(UMAData.UMARecipe umaRecipe, UMAContext context);

	// RVA: 0x62B5800 Offset: 0x62B5800 VA: 0x62B5800
	public UMAData.UMARecipe GetCachedRecipe(UMAContext context) { }

	// RVA: 0x62B4E58 Offset: 0x62B4E58 VA: 0x62B4E58
	protected void .ctor() { }
}
