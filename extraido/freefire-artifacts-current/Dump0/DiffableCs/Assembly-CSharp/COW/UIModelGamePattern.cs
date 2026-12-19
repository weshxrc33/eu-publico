// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelGamePattern : UIBaseModel // TypeDefIndex: 26061
{

	// Fields
	private readonly Dictionary<uint, GamePatternConfigDesc> m_DicGamePatternToGamePatternConfigDesc; // 0x20
	private readonly List<GamePatternConfigDesc> m_ListPatternReady; // 0x28

	// Methods

	// RVA: 0x48E7FF4 Offset: 0x48E7FF4 VA: 0x48E7FF4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x48E8054 Offset: 0x48E8054 VA: 0x48E8054 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x48E8108 Offset: 0x48E8108 VA: 0x48E8108
	public void ProcessGamePattern(List<GamePatternConfigDesc> gamePatternConfigs) { }

	// RVA: 0x48E8314 Offset: 0x48E8314 VA: 0x48E8314
	public GamePatternConfigDesc GetGamePatternData(uint gamePatternID) { }

	// RVA: 0x48E83D0 Offset: 0x48E83D0 VA: 0x48E83D0
	public bool HasMatchGamePattern(uint matchModeID, uint gameModeID, out uint gamePattern) { }

	// RVA: 0x48E8C84 Offset: 0x48E8C84 VA: 0x48E8C84
	public string GetGamePatternTitle(uint gamePattern) { }

	// RVA: 0x48E8DA8 Offset: 0x48E8DA8 VA: 0x48E8DA8
	public void .ctor() { }

	// RVA: 0x48E8E88 Offset: 0x48E8E88 VA: 0x48E8E88
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 26060
{

	// Fields
	public uint gameModeID; // 0x10
	public Predicate<MMRInfo> <>9__0; // 0x18

	// Methods

	// RVA: 0x48E8C3C Offset: 0x48E8C3C VA: 0x48E8C3C
	public void .ctor() { }

	// RVA: 0x48E8E90 Offset: 0x48E8E90 VA: 0x48E8E90
	internal bool <HasMatchGamePattern>b__0(MMRInfo x) { }
}
