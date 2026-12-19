// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SoundIDDataManager : SingletonModule<SoundIDDataManager> // TypeDefIndex: 25054
{

	// Fields
	private CSVAsyncDataMap<uint, SoundIDData> m_SoundSettings; // 0x18

	// Methods

	// RVA: 0x4590840 Offset: 0x4590840 VA: 0x4590840 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x45908DC Offset: 0x45908DC VA: 0x45908DC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x45909E4 Offset: 0x45909E4 VA: 0x45909E4
	public SoundIDData FindSoundIDDataByResourceID(ResourceID sound) { }

	// RVA: 0x4590AC8 Offset: 0x4590AC8 VA: 0x4590AC8
	public void .ctor() { }
}
