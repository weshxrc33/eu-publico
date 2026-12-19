// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(fileName = "weatherPreset", menuName = "Weather Preset")]
public class EnvWeatherPreset : ScriptableObject // TypeDefIndex: 339
{

	// Fields
	public EnvSkybox skybox; // 0x18
	public EnvGlobalSetting setting; // 0x20
	public EnvWeatherEffect effect; // 0x28
	public EnvWeatherSound sound; // 0x30

	// Methods

	// RVA: 0x1FE9F64 Offset: 0x1FE9F64 VA: 0x1FE9F64
	public EnvWeatherPreset Clone() { }

	// RVA: 0x1FEA138 Offset: 0x1FEA138 VA: 0x1FEA138
	public void CopyTo(EnvWeatherPreset to) { }

	// RVA: 0x1FEA130 Offset: 0x1FEA130 VA: 0x1FEA130
	public void .ctor() { }
}
