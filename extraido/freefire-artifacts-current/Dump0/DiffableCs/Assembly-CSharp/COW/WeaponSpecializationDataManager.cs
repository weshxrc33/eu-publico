// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSpecializationDataManager : SingletonModule<WeaponSpecializationDataManager> // TypeDefIndex: 12051
{

	// Fields
	private readonly List<WeaponSpecializationConfig> m_Configs; // 0x18

	// Properties
	public IEnumerable<WeaponSpecializationConfig> Configs { get; }

	// Methods

	// RVA: 0x51A2E3C Offset: 0x51A2E3C VA: 0x51A2E3C
	public IEnumerable<WeaponSpecializationConfig> get_Configs() { }

	// RVA: 0x51A2E94 Offset: 0x51A2E94 VA: 0x51A2E94 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x51A319C Offset: 0x51A319C VA: 0x51A319C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x51A3244 Offset: 0x51A3244 VA: 0x51A3244
	public void .ctor() { }
}
