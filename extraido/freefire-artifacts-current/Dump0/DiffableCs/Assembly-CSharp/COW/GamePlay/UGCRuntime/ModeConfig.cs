// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class ModeConfig : IModeConfig // TypeDefIndex: 38526
{

	// Fields
	private Dictionary<string, bool> boolConfigTable; // 0x10
	private Dictionary<string, int> intConfigTable; // 0x18
	private Dictionary<string, float> floatConfigTable; // 0x20
	private Dictionary<string, string> stringConfigTable; // 0x28

	// Methods

	// RVA: 0x70331A8 Offset: 0x70331A8 VA: 0x70331A8
	public void .ctor() { }

	// RVA: 0x7033838 Offset: 0x7033838 VA: 0x7033838
	public ModeConfig Create() { }

	// RVA: 0x7033208 Offset: 0x7033208 VA: 0x7033208
	public bool Load(string path) { }

	// RVA: 0x7033898 Offset: 0x7033898 VA: 0x7033898 Slot: 4
	public bool GetBool(string key, bool defaultValue) { }

	// RVA: 0x703396C Offset: 0x703396C VA: 0x703396C Slot: 5
	public int GetInt(string key, int defaultValue) { }

	// RVA: 0x7033A44 Offset: 0x7033A44 VA: 0x7033A44 Slot: 6
	public float GetFloat(string key, float defaultValue) { }

	// RVA: 0x7033B28 Offset: 0x7033B28 VA: 0x7033B28 Slot: 7
	public string GetString(string key, string defaultValue) { }

	// RVA: 0x7033C00 Offset: 0x7033C00 VA: 0x7033C00
	public void ForUnittestSetInt(string key, int targetValue) { }

	// RVA: 0x7033D08 Offset: 0x7033D08 VA: 0x7033D08
	public void ForUnittestSetBool(string key, bool targetValue) { }
}
