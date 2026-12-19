// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SensiPresetHelper // TypeDefIndex: 19122
{

	// Fields
	public const int PlatFormType = 3;
	public const int SensiSettingNum = 7;
	public Dictionary<int, List<float>> AndroidResetPresets; // 0x10
	public Dictionary<int, List<float>> IOSResetPresets; // 0x18
	public Dictionary<int, List<float>> GooglePCResetPresets; // 0x20

	// Methods

	// RVA: 0x2A48658 Offset: 0x2A48658 VA: 0x2A48658
	public void .ctor() { }

	// RVA: 0x2A49C7C Offset: 0x2A49C7C VA: 0x2A49C7C
	public void InitResetData() { }

	// RVA: 0x2A49EAC Offset: 0x2A49EAC VA: 0x2A49EAC
	public List<float> GetCurrentPreset() { }

	// RVA: 0x2A48ECC Offset: 0x2A48ECC VA: 0x2A48ECC
	public List<float> GetDefualtSensiPresetSettingByType(int presetType) { }

	// RVA: 0x2A49CDC Offset: 0x2A49CDC VA: 0x2A49CDC
	private void InitResetPresets() { }

	// RVA: 0x2A49FD0 Offset: 0x2A49FD0 VA: 0x2A49FD0
	private List<float> InitPreset(string strValue) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PresetType // TypeDefIndex: 19121
{

	// Fields
	public int value__; // 0x0
	public const SensiPresetHelper.PresetType Medium = 0;
	public const SensiPresetHelper.PresetType High = 1;
}
