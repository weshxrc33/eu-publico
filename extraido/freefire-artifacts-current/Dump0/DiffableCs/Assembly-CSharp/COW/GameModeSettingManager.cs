// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class GameModeSettingManager : SingletonModule<GameModeSettingManager> // TypeDefIndex: 12833
{

	// Fields
	private GameModeSetting m_DefaultGameSetting; // 0x18
	private Dictionary<ulong, GameModeSetting> m_GameModeSettings; // 0x20
	private Dictionary<ulong, GameModeSetting> m_GameModeSettingsBackup; // 0x28

	// Methods

	// RVA: 0x59847B8 Offset: 0x59847B8 VA: 0x59847B8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x5984AE4 Offset: 0x5984AE4 VA: 0x5984AE4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x5984B38 Offset: 0x5984B38 VA: 0x5984B38
	public GameModeSetting GetModeSetting(uint map_id, uint mode_id) { }

	// RVA: 0x5984E8C Offset: 0x5984E8C VA: 0x5984E8C
	private ulong GetModeSettingKey(uint map_id, uint mode_id) { }

	// RVA: 0x59848EC Offset: 0x59848EC VA: 0x59848EC
	private GameModeSetting LoadModeSetting(ResourceID resID, GameModeSetting defaultSetting) { }

	// RVA: 0x5985934 Offset: 0x5985934 VA: 0x5985934
	public bool GetIsHeadShotOnly() { }

	// RVA: 0x5985A30 Offset: 0x5985A30 VA: 0x5985A30
	public void OverwriteKeyValueList(List<CSVBaseData> datas) { }

	// RVA: 0x5984F14 Offset: 0x5984F14 VA: 0x5984F14
	private void PostSetGameModeSetting(GameModeSetting setting) { }

	// RVA: 0x5985CC8 Offset: 0x5985CC8 VA: 0x5985CC8
	public void CleanOverwriteKeyValues() { }

	// RVA: 0x5985F34 Offset: 0x5985F34 VA: 0x5985F34
	public void .ctor() { }
}
