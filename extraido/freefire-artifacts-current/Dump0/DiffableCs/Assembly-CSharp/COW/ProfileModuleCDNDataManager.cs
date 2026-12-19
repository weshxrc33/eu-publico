// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ProfileModuleCDNDataManager : SingletonModule<ProfileModuleCDNDataManager> // TypeDefIndex: 24980
{

	// Fields
	private CSVAsyncDataMap<uint, ProfileModuleCDNData> m_Dict; // 0x18
	private const uint BASE_PRIME_LEVEL_INDEX = 8;

	// Methods

	// RVA: 0x4576684 Offset: 0x4576684 VA: 0x4576684 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x457678C Offset: 0x457678C VA: 0x457678C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4576828 Offset: 0x4576828 VA: 0x4576828 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x4576888 Offset: 0x4576888 VA: 0x4576888
	public ProfileModuleCDNData GetPrimeCDNDataByLevel(uint level) { }

	// RVA: 0x45769C0 Offset: 0x45769C0 VA: 0x45769C0
	public ProfileModuleCDNData GetRoleCDNDataByLevel(uint level) { }

	// RVA: 0x45768F4 Offset: 0x45768F4 VA: 0x45768F4
	public ProfileModuleCDNData GetProfileModuleCDNDataByType(uint type) { }

	// RVA: 0x4576B20 Offset: 0x4576B20 VA: 0x4576B20
	public void .ctor() { }

	// RVA: 0x4576BC8 Offset: 0x4576BC8 VA: 0x4576BC8
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
