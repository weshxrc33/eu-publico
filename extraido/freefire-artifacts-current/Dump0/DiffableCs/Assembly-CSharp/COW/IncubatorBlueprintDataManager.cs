// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IncubatorBlueprintDataManager : SingletonModule<IncubatorBlueprintDataManager> // TypeDefIndex: 11544
{

	// Fields
	private readonly Dictionary<uint, IncubatorBlueprintData> m_IncubatorBlueprintDataDict; // 0x18

	// Methods

	// RVA: 0x49C3D10 Offset: 0x49C3D10 VA: 0x49C3D10 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x49C3D98 Offset: 0x49C3D98 VA: 0x49C3D98 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x49C3FE8 Offset: 0x49C3FE8 VA: 0x49C3FE8
	public bool IsItemBelongsToIncubator(uint bluePrintItemID) { }

	// RVA: 0x49C4088 Offset: 0x49C4088 VA: 0x49C4088
	public bool IsComposeIconNeedModification(uint bluePrintItemID) { }

	// RVA: 0x49C4158 Offset: 0x49C4158 VA: 0x49C4158
	public ResourceID GetComposeIconRes(uint bluePrintItemID) { }

	// RVA: 0x49C42C0 Offset: 0x49C42C0 VA: 0x49C42C0
	public void .ctor() { }
}
