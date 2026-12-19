// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelGameBonusEvent : UIBaseModel // TypeDefIndex: 26058
{

	// Fields
	private CSGetGameBonusEventDescRes m_Desc; // 0x20
	private const int AllGroupMode = -1;
	private const int AllGameMode = 0;
	private const int AllMatchMode = 0;
	private const int AllMapID = 0;
	public const int PropID_BonusEventDescRespond = 2;

	// Methods

	// RVA: 0x48E5F88 Offset: 0x48E5F88 VA: 0x48E5F88 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x48E6008 Offset: 0x48E6008 VA: 0x48E6008
	public void ProcessDescData(CSGetGameBonusEventDescRes desc) { }

	// RVA: 0x48E6070 Offset: 0x48E6070 VA: 0x48E6070
	public bool IsInDoubleBonusPeriod(uint matchMode, uint gameMode, uint mapID, MHDHIJFMCHE groupMode, out GameBonusEventDesc eventDesc, out ulong startTime, out ulong endTime) { }

	// RVA: 0x48E63B4 Offset: 0x48E63B4 VA: 0x48E63B4
	public bool IsConditionMatch(GameBonusEventDesc desc, uint matchMode, uint gameMode, uint mapID, MHDHIJFMCHE groupMode) { }

	// RVA: 0x48E64C0 Offset: 0x48E64C0 VA: 0x48E64C0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x48E6520 Offset: 0x48E6520 VA: 0x48E6520
	public string GetBonusEventInfo(MapModeData mapModeData, MHDHIJFMCHE groupMode, out List<ResourceID> spriteList) { }

	// RVA: 0x48E7030 Offset: 0x48E7030 VA: 0x48E7030
	public GameBonusEventDesc GetGameBonusEventDesc(uint matchMode, uint gameMode, uint mapID, MHDHIJFMCHE groupMode, ulong timeStamp) { }

	// RVA: 0x48E72C8 Offset: 0x48E72C8 VA: 0x48E72C8
	public void .ctor() { }

	// RVA: 0x48E72D0 Offset: 0x48E72D0 VA: 0x48E72D0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 26056
{

	// Fields
	public UIModelGameBonusEvent <>4__this; // 0x10
	public uint matchMode; // 0x18
	public uint gameMode; // 0x1C
	public uint mapID; // 0x20
	public MHDHIJFMCHE groupMode; // 0x24

	// Methods

	// RVA: 0x48E72C0 Offset: 0x48E72C0 VA: 0x48E72C0
	public void .ctor() { }

	// RVA: 0x48E72D8 Offset: 0x48E72D8 VA: 0x48E72D8
	internal bool <GetGameBonusEventDesc>b__0(GameBonusEventDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 26057
{

	// Fields
	public UIModelGameBonusEvent <>4__this; // 0x10
	public uint matchMode; // 0x18
	public uint gameMode; // 0x1C
	public uint mapID; // 0x20
	public MHDHIJFMCHE groupMode; // 0x24

	// Methods

	// RVA: 0x48E636C Offset: 0x48E636C VA: 0x48E636C
	public void .ctor() { }

	// RVA: 0x48E72FC Offset: 0x48E72FC VA: 0x48E72FC
	internal bool <IsInDoubleBonusPeriod>b__0(GameBonusEventDesc e) { }
}
