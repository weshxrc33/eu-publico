// Dll : Assembly-CSharp.dll
// Namespace: UMACharacterSystem
public class DynamicCharacterSystemBase : MonoBehaviour // TypeDefIndex: 1063
{

	// Methods

	// RVA: 0x18B1368 Offset: 0x18B1368 VA: 0x18B1368 Slot: 4
	public virtual void Awake() { }

	// RVA: 0x18B136C Offset: 0x18B136C VA: 0x18B136C Slot: 5
	public virtual void OnEnable() { }

	// RVA: 0x18B1370 Offset: 0x18B1370 VA: 0x18B1370 Slot: 6
	public virtual void Start() { }

	// RVA: 0x18B1374 Offset: 0x18B1374 VA: 0x18B1374 Slot: 7
	public virtual void Refresh(bool forceUpdateRaceLibrary = true, string bundleToGather = "") { }

	// RVA: 0x18B1378 Offset: 0x18B1378 VA: 0x18B1378 Slot: 8
	public virtual void Update() { }

	// RVA: 0x18B137C Offset: 0x18B137C VA: 0x18B137C Slot: 9
	public virtual void Init() { }

	// RVA: 0x18B1380 Offset: 0x18B1380 VA: 0x18B1380 Slot: 10
	public virtual UMARecipeBase GetBaseRecipe(int filename, bool dynamicallyAdd = true) { }

	// RVA: 0x18B1388 Offset: 0x18B1388 VA: 0x18B1388 Slot: 11
	public virtual List<string> GetRecipeNamesForRaceSlot(string race, string slot) { }

	// RVA: 0x18B1390 Offset: 0x18B1390 VA: 0x18B1390 Slot: 12
	public virtual List<UMARecipeBase> GetRecipesForRaceSlot(string race, string slot) { }

	// RVA: 0x18B1398 Offset: 0x18B1398 VA: 0x18B1398 Slot: 13
	public virtual bool CheckRecipeAvailability(string recipeName) { }

	// RVA: 0x18B11C8 Offset: 0x18B11C8 VA: 0x18B11C8
	public void .ctor() { }
}
