// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ChampionshipChannelDataManager : SingletonModule<ChampionshipChannelDataManager> // TypeDefIndex: 24762
{

	// Fields
	private ChampionshipChannelData m_DefaultChannel; // 0x18
	private List<ChampionshipChannelData> m_ChannelList; // 0x20

	// Properties
	public ChampionshipChannelData DefaultChannel { get; }

	// Methods

	// RVA: 0x44DB210 Offset: 0x44DB210 VA: 0x44DB210
	public ChampionshipChannelData get_DefaultChannel() { }

	// RVA: 0x44DB268 Offset: 0x44DB268 VA: 0x44DB268 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44DB2D0 Offset: 0x44DB2D0 VA: 0x44DB2D0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44DB4D8 Offset: 0x44DB4D8 VA: 0x44DB4D8
	public ChampionshipChannelData GetChannelDataByID(int channelID) { }

	// RVA: 0x44DB5F8 Offset: 0x44DB5F8 VA: 0x44DB5F8
	public List<ChampionshipChannelData> GetChannelList() { }

	// RVA: 0x44DB650 Offset: 0x44DB650 VA: 0x44DB650
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24760
{

	// Fields
	public static readonly ChampionshipChannelDataManager.<>c <>9; // 0x0
	public static Predicate<ChampionshipChannelData> <>9__5_0; // 0x8

	// Methods

	// RVA: 0x44DB6A8 Offset: 0x44DB6A8 VA: 0x44DB6A8
	private static void .cctor() { }

	// RVA: 0x44DB70C Offset: 0x44DB70C VA: 0x44DB70C
	public void .ctor() { }

	// RVA: 0x44DB714 Offset: 0x44DB714 VA: 0x44DB714
	internal bool <OnInit>b__5_0(ChampionshipChannelData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 24761
{

	// Fields
	public int channelID; // 0x10

	// Methods

	// RVA: 0x44DB5F0 Offset: 0x44DB5F0 VA: 0x44DB5F0
	public void .ctor() { }

	// RVA: 0x44DB7A0 Offset: 0x44DB7A0 VA: 0x44DB7A0
	internal bool <GetChannelDataByID>b__0(ChampionshipChannelData e) { }
}
