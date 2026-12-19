// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class TutorialShowControlManager : SingletonModule<TutorialShowControlManager> // TypeDefIndex: 25071
{

	// Fields
	private CSVAsyncDataMap<uint, TutorialShowControlConfigData> m_DictShowControl; // 0x18
	private CSVAsyncDataMap<uint, TutorialSoundConfigData> m_DictSound; // 0x20

	// Methods

	// RVA: 0x4598ECC Offset: 0x4598ECC VA: 0x4598ECC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x45991E8 Offset: 0x45991E8 VA: 0x45991E8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x459929C Offset: 0x459929C VA: 0x459929C
	public TutorialShowControlConfigData GetTutorialShowControlByID(uint id) { }

	// RVA: 0x4599360 Offset: 0x4599360 VA: 0x4599360
	public TutorialSoundConfigData GetTutorialSoundDataBySoundID(uint id) { }

	// RVA: 0x4599424 Offset: 0x4599424 VA: 0x4599424
	public ResourceID GetTutorialSoundID(uint stepID, int voiceIndex) { }

	// RVA: 0x4599848 Offset: 0x4599848 VA: 0x4599848
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25070
{

	// Fields
	public static readonly TutorialShowControlManager.<>c <>9; // 0x0
	public static Func<TutorialShowControlConfigData, uint> <>9__2_0; // 0x8
	public static Func<TutorialSoundConfigData, uint> <>9__2_1; // 0x10

	// Methods

	// RVA: 0x45998A0 Offset: 0x45998A0 VA: 0x45998A0
	private static void .cctor() { }

	// RVA: 0x4599904 Offset: 0x4599904 VA: 0x4599904
	public void .ctor() { }

	// RVA: 0x459990C Offset: 0x459990C VA: 0x459990C
	internal uint <OnInit>b__2_0(TutorialShowControlConfigData value) { }

	// RVA: 0x4599928 Offset: 0x4599928 VA: 0x4599928
	internal uint <OnInit>b__2_1(TutorialSoundConfigData value) { }
}
