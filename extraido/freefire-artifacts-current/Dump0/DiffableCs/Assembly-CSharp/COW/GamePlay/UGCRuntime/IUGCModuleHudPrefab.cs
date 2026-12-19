// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCModuleHudPrefab : IUGCModule // TypeDefIndex: 38398
{

	// Methods

	//  Slot: 0
	public abstract void RemoveCustomHudOrWidgetEntity(string entityID);

	//  Slot: 1
	public abstract string FindHudWidgetEntity(string hudEntityID, string widgetFileID);

	//  Slot: 2
	public abstract string FindHudWidgetEntityByString(string hudEntityID, string hudPrefabID, string widgetNameOrPath);

	//  Slot: 3
	public abstract void SetHudSizeProp(string entityID, int propID, int itemValue);

	//  Slot: 4
	public abstract int GetHudSizeProp(string entityID, int propID);

	//  Slot: 5
	public abstract string[] GetChildren(string entityID);

	//  Slot: 6
	public abstract string GetParent(string entityID);

	//  Slot: 7
	public abstract string CloneEntity(string entityID);

	//  Slot: 8
	public abstract void SetParent(string childEntityID, string parentEntityID, bool keepWordPos);

	//  Slot: 9
	public abstract void SetAccountID(string entityID, string value);

	//  Slot: 10
	public abstract string GetAccountID(string entityID);
}
