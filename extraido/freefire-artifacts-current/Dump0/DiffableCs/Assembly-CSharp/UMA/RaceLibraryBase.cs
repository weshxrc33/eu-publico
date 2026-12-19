// Dll : Assembly-CSharp.dll
// Namespace: UMA
public abstract class RaceLibraryBase : MonoBehaviour // TypeDefIndex: 1093
{

	// Methods

	//  Slot: 4
	public abstract void AddRace(RaceData race);

	//  Slot: 5
	public abstract RaceData GetRace(string raceName);

	//  Slot: 6
	public abstract RaceData GetRace(int raceHash);

	//  Slot: 7
	public abstract RaceData[] GetAllRaces();

	//  Slot: 8
	public abstract void UpdateDictionary();

	//  Slot: 9
	public abstract void ValidateDictionary();

	// RVA: 0x18BA594 Offset: 0x18BA594 VA: 0x18BA594
	protected void .ctor() { }
}
