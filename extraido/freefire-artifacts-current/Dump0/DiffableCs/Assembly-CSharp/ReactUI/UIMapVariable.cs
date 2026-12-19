// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[Serializable]
public sealed class UIMapVariable // TypeDefIndex: 2488
{

	// Fields
	[SerializeField]
	private int srcVarIdx; // 0x10
	[SerializeField]
	private UIVariable outVariable; // 0x18
	[SerializeField]
	public List<UIMapVariable.MapKV> map; // 0x20
	private UIVariable srcVariable; // 0x28

	// Properties
	public UIVariable OutVariable { get; }
	public bool IsValid { get; }
	public UIVariableType SrcType { get; }

	// Methods

	// RVA: 0x231A120 Offset: 0x231A120 VA: 0x231A120
	public UIVariable get_OutVariable() { }

	// RVA: 0x231A128 Offset: 0x231A128 VA: 0x231A128
	public bool get_IsValid() { }

	// RVA: 0x231A168 Offset: 0x231A168 VA: 0x231A168
	public void .ctor() { }

	// RVA: 0x231A1FC Offset: 0x231A1FC VA: 0x231A1FC
	public void SetSrcVariable(UIVariableTable variableTable, int srcIdx) { }

	// RVA: 0x231A204 Offset: 0x231A204 VA: 0x231A204
	public void Init(UIVariableTable variableTable) { }

	// RVA: 0x231A32C Offset: 0x231A32C VA: 0x231A32C
	public void BindEvent() { }

	// RVA: 0x231A634 Offset: 0x231A634 VA: 0x231A634
	public void UnBindEvent() { }

	// RVA: 0x231A93C Offset: 0x231A93C VA: 0x231A93C
	public void UpdateValues() { }

	// RVA: 0x231B19C Offset: 0x231B19C VA: 0x231B19C
	private void MapSrcValueBoolean(bool srcVal) { }

	// RVA: 0x231B3AC Offset: 0x231B3AC VA: 0x231B3AC
	private void MapSrcValueInt(int srcVal) { }

	// RVA: 0x231B578 Offset: 0x231B578 VA: 0x231B578
	private void MapSrcValueFloat(float srcVal) { }

	// RVA: 0x231B858 Offset: 0x231B858 VA: 0x231B858
	private void MapSrcValueString(string srcVal) { }

	// RVA: 0x231AFC8 Offset: 0x231AFC8 VA: 0x231AFC8
	private void SetOutVariable(UIMapVariable.MapKV _map) { }

	// RVA: 0x231BC24 Offset: 0x231BC24 VA: 0x231BC24
	public UIVariableType get_SrcType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MapKV // TypeDefIndex: 2487
{

	// Fields
	[SerializeField]
	public bool BoolKey; // 0x10
	[SerializeField]
	public bool BoolValue; // 0x11
	[SerializeField]
	public int IntKey; // 0x14
	[SerializeField]
	public int IntValue; // 0x18
	[SerializeField]
	public float FloatKey; // 0x1C
	[SerializeField]
	public float FloatValue; // 0x20
	[SerializeField]
	public string StringKey; // 0x28
	[SerializeField]
	public string StringValue; // 0x30

	// Methods

	// RVA: 0x231BC3C Offset: 0x231BC3C VA: 0x231BC3C
	public void .ctor() { }
}
