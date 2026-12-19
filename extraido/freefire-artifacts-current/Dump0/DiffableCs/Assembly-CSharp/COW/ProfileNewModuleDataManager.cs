// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ProfileNewModuleDataManager : SingletonModule<ProfileNewModuleDataManager> // TypeDefIndex: 24981
{

	// Fields
	private CSVAsyncDataMap<uint, ProfileNewModuleData> m_Dict; // 0x18

	// Methods

	// RVA: 0x4576C28 Offset: 0x4576C28 VA: 0x4576C28 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4576D30 Offset: 0x4576D30 VA: 0x4576D30 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4576DCC Offset: 0x4576DCC VA: 0x4576DCC Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x4576E2C Offset: 0x4576E2C VA: 0x4576E2C
	public ProfileNewModuleData GetProfileNewModuleDataById(uint id) { }

	// RVA: 0x4576EF8 Offset: 0x4576EF8 VA: 0x4576EF8
	public void .ctor() { }

	// RVA: 0x4576FA0 Offset: 0x4576FA0 VA: 0x4576FA0
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
