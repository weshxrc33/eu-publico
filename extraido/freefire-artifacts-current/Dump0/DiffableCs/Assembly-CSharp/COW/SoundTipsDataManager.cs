// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SoundTipsDataManager : SingletonModule<SoundTipsDataManager> // TypeDefIndex: 25056
{

	// Fields
	private Dictionary<int, SoundTipsData> m_SoundTipsDict; // 0x18

	// Methods

	// RVA: 0x4590B20 Offset: 0x4590B20 VA: 0x4590B20 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4590D88 Offset: 0x4590D88 VA: 0x4590D88 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4590E4C Offset: 0x4590E4C VA: 0x4590E4C
	public SoundTipsData FindAchievementDataByID(int id) { }

	// RVA: 0x4590F2C Offset: 0x4590F2C VA: 0x4590F2C
	public void .ctor() { }
}
