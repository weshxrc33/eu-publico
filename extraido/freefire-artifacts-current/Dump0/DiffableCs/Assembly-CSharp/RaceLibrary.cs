// Dll : Assembly-CSharp.dll
// Namespace: 
public class RaceLibrary : RaceLibraryBase // TypeDefIndex: 658
{

	// Fields
	[SerializeField]
	protected RaceData[] raceElementList; // 0x20
	private Dictionary<string, RaceData> raceDictionary; // 0x28

	// Methods

	// RVA: 0x62B3778 Offset: 0x62B3778 VA: 0x62B3778
	private void Awake() { }

	// RVA: 0x62B37A8 Offset: 0x62B37A8 VA: 0x62B37A8 Slot: 9
	public override void ValidateDictionary() { }

	// RVA: 0x62B385C Offset: 0x62B385C VA: 0x62B385C Slot: 8
	public override void UpdateDictionary() { }

	// RVA: 0x62A8544 Offset: 0x62A8544 VA: 0x62A8544 Slot: 4
	public override void AddRace(RaceData race) { }

	// RVA: 0x62A897C Offset: 0x62A897C VA: 0x62A897C Slot: 5
	public override RaceData GetRace(string raceName) { }

	// RVA: 0x62A8B58 Offset: 0x62A8B58 VA: 0x62A8B58 Slot: 6
	public override RaceData GetRace(int raceHash) { }

	// RVA: 0x62B3A2C Offset: 0x62B3A2C VA: 0x62B3A2C Slot: 7
	public override RaceData[] GetAllRaces() { }

	// RVA: 0x62A9114 Offset: 0x62A9114 VA: 0x62A9114
	public void .ctor() { }
}
