// Dll : Assembly-CSharp.dll
// Namespace: 
public class UMAContext : MonoBehaviour // TypeDefIndex: 669
{

	// Fields
	public DynamicCharacterSystemBase dynamicCharacterSystem; // 0x20
	public static UMAContext Instance; // 0x0
	public RaceLibraryBase raceLibrary; // 0x28
	public SlotLibraryBase slotLibrary; // 0x30
	public OverlayLibraryBase overlayLibrary; // 0x38

	// Methods

	// RVA: 0x62B4F10 Offset: 0x62B4F10 VA: 0x62B4F10 Slot: 4
	public virtual void Start() { }

	// RVA: 0x62B2198 Offset: 0x62B2198 VA: 0x62B2198 Slot: 5
	public virtual void OnDestroy() { }

	// RVA: 0x62B515C Offset: 0x62B515C VA: 0x62B515C
	public void ValidateDictionaries() { }

	// RVA: 0x62B51DC Offset: 0x62B51DC VA: 0x62B51DC Slot: 6
	public virtual RaceData GetRace(string name) { }

	// RVA: 0x62B521C Offset: 0x62B521C VA: 0x62B521C
	public RaceData GetRace(int nameHash) { }

	// RVA: 0x62B525C Offset: 0x62B525C VA: 0x62B525C Slot: 7
	public virtual SlotData InstantiateSlot(string name) { }

	// RVA: 0x62B529C Offset: 0x62B529C VA: 0x62B529C Slot: 8
	public virtual SlotData InstantiateSlot(int nameHash) { }

	// RVA: 0x62B52DC Offset: 0x62B52DC VA: 0x62B52DC
	public SlotData InstantiateSlot(string name, List<OverlayData> overlayList) { }

	// RVA: 0x62B532C Offset: 0x62B532C VA: 0x62B532C
	public SlotData InstantiateSlot(int nameHash, List<OverlayData> overlayList) { }

	// RVA: 0x62B537C Offset: 0x62B537C VA: 0x62B537C Slot: 9
	public virtual OverlayData InstantiateOverlay(string name) { }

	// RVA: 0x62B53BC Offset: 0x62B53BC VA: 0x62B53BC Slot: 10
	public virtual OverlayData InstantiateOverlay(int nameHash) { }

	// RVA: 0x62B53FC Offset: 0x62B53FC VA: 0x62B53FC
	public OverlayData InstantiateOverlay(string name, Color color) { }

	// RVA: 0x62B546C Offset: 0x62B546C VA: 0x62B546C
	public OverlayData InstantiateOverlay(int nameHash, Color color) { }

	// RVA: 0x62A8120 Offset: 0x62A8120 VA: 0x62A8120
	public static UMAContext FindInstance() { }

	// RVA: 0x62B2FD4 Offset: 0x62B2FD4 VA: 0x62B2FD4
	public void .ctor() { }
}
