// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VerticleViewDataManager : SingletonModule<VerticleViewDataManager> // TypeDefIndex: 11590
{

	// Fields
	private Dictionary<int, InGameVerticleViewRoleData> m_RoleDict; // 0x18
	private Dictionary<uint, VerticleViewBuffData> m_BuffDict; // 0x20

	// Methods

	// RVA: 0x4B42AC8 Offset: 0x4B42AC8 VA: 0x4B42AC8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4B42B50 Offset: 0x4B42B50 VA: 0x4B42B50 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4B42FE4 Offset: 0x4B42FE4 VA: 0x4B42FE4
	public InGameVerticleViewRoleData GetRoleDataById(int roleId) { }

	// RVA: 0x4B430A0 Offset: 0x4B430A0 VA: 0x4B430A0
	public VerticleViewBuffData GetBuffDataById(uint buffId) { }

	// RVA: 0x4B4315C Offset: 0x4B4315C VA: 0x4B4315C
	public List<int> GetRoleIds() { }

	// RVA: 0x4B43200 Offset: 0x4B43200 VA: 0x4B43200
	public void .ctor() { }
}
