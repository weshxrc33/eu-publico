// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModeEditData // TypeDefIndex: 25168
{

	// Fields
	public IModeEditComponentData ComponentData; // 0x10
	public bool IsReady; // 0x18
	public UIModeEditData.EntranceInfoData EntranceInfo; // 0x20
	public UIModeEditData.EditDataContext Context; // 0x28

	// Methods

	// RVA: 0x45D2BF4 Offset: 0x45D2BF4 VA: 0x45D2BF4
	public bool FromJsonData(ModeVariables contextVariables, JsonData jsonData) { }

	// RVA: 0x45D3C3C Offset: 0x45D3C3C VA: 0x45D3C3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EntranceInfoData // TypeDefIndex: 25166
{

	// Fields
	public string iconUrl; // 0x10
	public ModeVariableBinding offsetX; // 0x18
	public ModeVariableBinding offsetY; // 0x20
	public ModeVariableBinding width; // 0x28
	public ModeVariableBinding height; // 0x30

	// Methods

	// RVA: 0x45D3A48 Offset: 0x45D3A48 VA: 0x45D3A48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EditDataContext // TypeDefIndex: 25167
{

	// Fields
	public List<IModeEditComponentData> SettingPanelComponentData; // 0x10
	public ModeVariables Variables; // 0x18
	public bool NeedUIMappingForLevelObject; // 0x20
	public Dictionary<string, IModeEditComponentData> BindVariablesUIMapping; // 0x28

	// Methods

	// RVA: 0x45D2FD8 Offset: 0x45D2FD8 VA: 0x45D2FD8
	public void .ctor() { }
}
