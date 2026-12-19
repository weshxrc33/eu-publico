// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class SpecialCharacterVoiceConfigDataManager : SingletonModule<SpecialCharacterVoiceConfigDataManager> // TypeDefIndex: 25057
{

	// Fields
	private Dictionary<uint, List<SpecialCharacterVoiceConfigData>> m_Dict; // 0x18

	// Methods

	// RVA: 0x4590FD4 Offset: 0x4590FD4 VA: 0x4590FD4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x459144C Offset: 0x459144C VA: 0x459144C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x45914DC Offset: 0x45914DC VA: 0x45914DC
	public List<SpecialCharacterVoiceConfigData> GetConfigDataListByCharacterID(uint characterID) { }

	// RVA: 0x45915A0 Offset: 0x45915A0 VA: 0x45915A0
	public void .ctor() { }
}
