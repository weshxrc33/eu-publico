// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLevelParamsHelper // TypeDefIndex: 32776
{

	// Fields
	private UGCLevelParamsHelper.UGCLevelParams m_LevelParams; // 0x10
	private Dictionary<uint, UGCRoomParamsItem> m_RoomParamsConfig; // 0x18
	private UGCRuntime m_Runtime; // 0x20

	// Methods

	// RVA: 0x5743F7C Offset: 0x5743F7C VA: 0x5743F7C
	public void .ctor() { }

	// RVA: 0x5743F84 Offset: 0x5743F84 VA: 0x5743F84
	public UGCLevelParamsHelper Init(UGCRuntime runtime, bool applyToGeneralModeSetting) { }

	// RVA: 0x57440A4 Offset: 0x57440A4 VA: 0x57440A4
	private void LoadRoomParams() { }

	// RVA: 0x5744C64 Offset: 0x5744C64 VA: 0x5744C64
	public void OverrideFromMetaModeSettings(JDHHJPKPEFN modeData) { }

	// RVA: 0x5744580 Offset: 0x5744580 VA: 0x5744580
	private void SetRoomParamToGeneralModeSetting() { }

	// RVA: 0x57452DC Offset: 0x57452DC VA: 0x57452DC
	public bool HasLevelParams(string key) { }

	// RVA: 0x5745138 Offset: 0x5745138 VA: 0x5745138
	public bool GetLevelParamsBool(string key) { }

	// RVA: 0x5745200 Offset: 0x5745200 VA: 0x5745200
	public int GetLevelParamsInt(string key) { }

	// RVA: 0x5745470 Offset: 0x5745470 VA: 0x5745470
	public float GetLevelParamsFloat(string key) { }

	// RVA: 0x5745554 Offset: 0x5745554 VA: 0x5745554
	public Vector3 GetLevelParamsVector3(string key) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Obsolete]
public class UGCLevelParams // TypeDefIndex: 32775
{

	// Fields
	public Dictionary<string, bool> paramsBool; // 0x10
	public Dictionary<string, int> paramsInt; // 0x18
	public Dictionary<string, float> paramsFloat; // 0x20
	public Dictionary<string, string> paramsString; // 0x28
	public Dictionary<string, Vector3> paramVector3; // 0x30

	// Methods

	// RVA: 0x5744A90 Offset: 0x5744A90 VA: 0x5744A90
	public void .ctor() { }
}
