// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AnimationConfigData : CSVBaseData // TypeDefIndex: 38772
{

	// Fields
	private static Dictionary<int, int> sGenID; // 0x0
	private static Dictionary<int, AnimationConfigData> hashToData; // 0x8
	public AnimationID AnimID; // 0x10
	public string AnimIDName; // 0x18
	public string TargetStateName; // 0x20
	public int TargetStateNameHash; // 0x28
	public float TransitionDuration; // 0x2C
	public bool NeedWaitForFinished; // 0x30
	public float EndCutTime; // 0x34
	public bool ToDefault; // 0x38
	public AnimationID FinishedID; // 0x3C
	public bool NeedDynamicLoad; // 0x40
	public string[] ResourceName; // 0x48
	public float IKWeight; // 0x50
	public int LayerIndex; // 0x54
	public string FinishedName; // 0x58

	// Methods

	// RVA: 0x71491C4 Offset: 0x71491C4 VA: 0x71491C4
	private static int GetNextID(int layerIndex) { }

	// RVA: 0x71492F4 Offset: 0x71492F4 VA: 0x71492F4
	public static void OnCleanup() { }

	// RVA: 0x7149398 Offset: 0x7149398 VA: 0x7149398
	public static AnimationConfigData GetFinishConfigData(int hash) { }

	// RVA: 0x7149458 Offset: 0x7149458 VA: 0x7149458 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x7149460 Offset: 0x7149460 VA: 0x7149460
	private AnimationID GetAnimationID(string from, int layer) { }

	// RVA: 0x71497FC Offset: 0x71497FC VA: 0x71497FC Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x7149A0C Offset: 0x7149A0C VA: 0x7149A0C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x7149D18 Offset: 0x7149D18 VA: 0x7149D18
	public void .ctor() { }

	// RVA: 0x7149E2C Offset: 0x7149E2C VA: 0x7149E2C
	private static void .cctor() { }
}
