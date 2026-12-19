// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class OverlayLibraryBase : MonoBehaviour // TypeDefIndex: 670
{

	// Methods

	//  Slot: 4
	public abstract void AddOverlayAsset(OverlayDataAsset overlay);

	//  Slot: 5
	public abstract OverlayData InstantiateOverlay(string name);

	//  Slot: 6
	public abstract OverlayData InstantiateOverlay(int nameHash);

	//  Slot: 7
	public abstract OverlayData InstantiateOverlay(string name, Color color);

	//  Slot: 8
	public abstract OverlayData InstantiateOverlay(int nameHash, Color color);

	//  Slot: 9
	public abstract OverlayDataAsset[] GetAllOverlayAssets();

	//  Slot: 10
	public abstract void UpdateDictionary();

	//  Slot: 11
	public abstract void ValidateDictionary();

	// RVA: 0x62B3770 Offset: 0x62B3770 VA: 0x62B3770
	protected void .ctor() { }
}
