// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCCustomLevelObjectEditorSetting // TypeDefIndex: 32948
{

	// Methods

	// RVA: 0x57B3284 Offset: 0x57B3284 VA: 0x57B3284
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SettingData // TypeDefIndex: 32946
{

	// Fields
	public List<UGCCustomLevelObjectEditorSetting.PrefabData> Prefabs; // 0x10
	internal Dictionary<string, UGCCustomLevelObjectEditorSetting.PrefabData> m_PrefabMapping; // 0x18

	// Methods

	// RVA: 0x57AFCB0 Offset: 0x57AFCB0 VA: 0x57AFCB0
	public bool FromJsonData() { }

	// RVA: 0x57AFFF8 Offset: 0x57AFFF8 VA: 0x57AFFF8
	public bool TryGetPrefabData(string prefabUUID, out UGCCustomLevelObjectEditorSetting.PrefabData prefabData) { }

	// RVA: 0x57B3538 Offset: 0x57B3538 VA: 0x57B3538
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PrefabData // TypeDefIndex: 32947
{

	// Fields
	public string PrefabName; // 0x10
	public string PrefabUUID; // 0x18
	public string ItemTipsLocKey; // 0x20
	public int Cost; // 0x28
	public JsonData SelectionRange; // 0x30
	public JsonData SelectionCenter; // 0x38
	public string IconResID; // 0x40
	public string EntityType; // 0x48
	public JsonData EntityData; // 0x50
	public int Numlimit; // 0x58
	public string IconUrl; // 0x60
	public int OptionID; // 0x68
	public bool AllowBatchCombine; // 0x6C
	private long m_ComponentID; // 0x70
	private Vector3 m_SelectionRange; // 0x78
	private Vector3 m_SelectionCenter; // 0x84

	// Methods

	// RVA: 0x57B328C Offset: 0x57B328C VA: 0x57B328C
	public bool FromJsonData(UGCCustomLevelObjectEditorSetting.SettingData context) { }

	// RVA: 0x57B3864 Offset: 0x57B3864 VA: 0x57B3864
	public bool TryGetSelectionRange(out Vector3 selectionRange) { }

	// RVA: 0x57B35C4 Offset: 0x57B35C4 VA: 0x57B35C4
	private bool BuildSelectionRange() { }

	// RVA: 0x57B3C40 Offset: 0x57B3C40 VA: 0x57B3C40
	public bool TryGetSelectionCenter(out Vector3 selectionCenter) { }

	// RVA: 0x57B3714 Offset: 0x57B3714 VA: 0x57B3714
	private bool BuildSelectionCenter() { }

	// RVA: 0x57B38E4 Offset: 0x57B38E4 VA: 0x57B38E4
	private bool BuildVector3(JsonData jsonData, out Vector3 result) { }

	// RVA: 0x57B3CC0 Offset: 0x57B3CC0 VA: 0x57B3CC0
	public void .ctor() { }
}
