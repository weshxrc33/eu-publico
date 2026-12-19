// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class OfficialKolHudDataManager : SingletonModule<OfficialKolHudDataManager> // TypeDefIndex: 24951
{

	// Fields
	public string OfficialName; // 0x18
	public ulong OfficialAccountId; // 0x20
	public uint OfficialHudIndex; // 0x28
	public string OfficialHudTitle; // 0x30
	public string OfficialHudDesc; // 0x38
	public List<uint> OfficialHudTagList; // 0x40
	public List<uint> FilterTagList; // 0x48
	public string OfficialHudSetting; // 0x50
	public bool LoadKolHudData; // 0x58

	// Methods

	// RVA: 0x456BCEC Offset: 0x456BCEC VA: 0x456BCEC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x456BF9C Offset: 0x456BF9C VA: 0x456BF9C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x456BD80 Offset: 0x456BD80 VA: 0x456BD80
	private void LoadOfficialKolHudData() { }

	// RVA: 0x456C0A8 Offset: 0x456C0A8 VA: 0x456C0A8
	private void LoadDataFromJsonData(JsonData JObjRoot) { }

	// RVA: 0x456C6FC Offset: 0x456C6FC VA: 0x456C6FC
	public void .ctor() { }
}
