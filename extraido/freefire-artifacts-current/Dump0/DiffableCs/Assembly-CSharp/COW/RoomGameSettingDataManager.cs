// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomGameSettingDataManager : SingletonModule<RoomGameSettingDataManager> // TypeDefIndex: 25024
{

	// Fields
	private Dictionary<uint, List<uint>> m_ModeSettings; // 0x18
	private List<uint> m_CommonSettingList; // 0x20

	// Methods

	// RVA: 0x45846EC Offset: 0x45846EC VA: 0x45846EC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4584BF0 Offset: 0x4584BF0 VA: 0x4584BF0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4584C4C Offset: 0x4584C4C VA: 0x4584C4C
	public List<uint> GetGameSettingListByGameMode(uint gameMode) { }

	// RVA: 0x4584D2C Offset: 0x4584D2C VA: 0x4584D2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25023
{

	// Fields
	public static readonly RoomGameSettingDataManager.<>c <>9; // 0x0
	public static Predicate<RoomGameSettingData> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x4584D84 Offset: 0x4584D84 VA: 0x4584D84
	private static void .cctor() { }

	// RVA: 0x4584DE8 Offset: 0x4584DE8 VA: 0x4584DE8
	public void .ctor() { }

	// RVA: 0x4584DF0 Offset: 0x4584DF0 VA: 0x4584DF0
	internal bool <OnInit>b__2_0(RoomGameSettingData d) { }
}
