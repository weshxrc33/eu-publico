// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SceneGraphicConfigData : SingletonModule<SceneGraphicConfigData> // TypeDefIndex: 11869
{

	// Fields
	private Dictionary<string, SceneGraphicConfigItem> m_SceneConfigDic; // 0x18

	// Methods

	// RVA: 0x5010D34 Offset: 0x5010D34 VA: 0x5010D34 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x50115FC Offset: 0x50115FC VA: 0x50115FC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x5010D8C Offset: 0x5010D8C VA: 0x5010D8C
	private void LoadDataFromConfig() { }

	// RVA: 0x5011684 Offset: 0x5011684 VA: 0x5011684
	public SceneGraphicConfigItem GetSceneGraphicConfig(string sceneName) { }

	// RVA: 0x5011748 Offset: 0x5011748 VA: 0x5011748
	public void .ctor() { }
}
