// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
public class SceneExtensionInfoExtData : MonoBehaviour // TypeDefIndex: 835
{

	// Fields
	public bool version2018; // 0x20
	public int lightmapNum; // 0x24
	public List<LightmapAreaInfo> areaLightmaps; // 0x28
	public string replaceLabel; // 0x30
	public int lightMapOffset; // 0x38
	public int lightMapLength; // 0x3C
	public int lightMapTotal; // 0x40
	private bool init; // 0x44
	private bool skipFile; // 0x45
	private const float shadowOnlyScale = 0.01;

	// Methods

	// RVA: 0x6FC319C Offset: 0x6FC319C VA: 0x6FC319C
	private void Start() { }

	// RVA: 0x6FC3950 Offset: 0x6FC3950 VA: 0x6FC3950
	public void RefreshLightmapNum() { }

	// RVA: 0x6FC2068 Offset: 0x6FC2068 VA: 0x6FC2068
	public void MergeToMainScene(bool forceUpdate = false) { }

	// RVA: 0x6FC3ABC Offset: 0x6FC3ABC VA: 0x6FC3ABC
	public void RemoveFromMainScene(bool forceUpdate = false) { }

	// RVA: 0x6FC36BC Offset: 0x6FC36BC VA: 0x6FC36BC
	private void initReplaceSceneLightMapInfo() { }

	// RVA: 0x6FC323C Offset: 0x6FC323C VA: 0x6FC323C
	private void initReplaceSceneLightMapNoInStreamerTexture() { }

	// RVA: 0x6FC3AC0 Offset: 0x6FC3AC0 VA: 0x6FC3AC0
	private void initLMSettingForOverlay() { }

	// RVA: 0x6FC3E44 Offset: 0x6FC3E44 VA: 0x6FC3E44
	public void .ctor() { }
}
