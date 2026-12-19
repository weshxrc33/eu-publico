// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TrainingShootingGameData : IJsonGameData // TypeDefIndex: 11944
{

	// Fields
	public TrainingShootingGameData.Level level_L; // 0x10
	public TrainingShootingGameData.Level level_M; // 0x18
	public TrainingShootingGameData.Level level_H; // 0x20

	// Methods

	// RVA: 0x50D49D0 Offset: 0x50D49D0 VA: 0x50D49D0 Slot: 4
	public void LoadDataFromJsonData(JSONNode jObject) { }

	// RVA: 0x50D4FF4 Offset: 0x50D4FF4 VA: 0x50D4FF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Level // TypeDefIndex: 11943
{

	// Fields
	public int id; // 0x10
	public int hp; // 0x14
	public float duration; // 0x18
	public uint count; // 0x1C
	public uint vest; // 0x20
	public string name; // 0x28
	public float interval; // 0x30
	public uint moveType; // 0x34
	public float[] moveTime; // 0x38
	public float[] moveStopTime; // 0x40

	// Methods

	// RVA: 0x50D4B80 Offset: 0x50D4B80 VA: 0x50D4B80
	public void .ctor(JSONNode jsonNode) { }
}
