// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AnimationBlendConfigData : CSVBaseData // TypeDefIndex: 38774
{

	// Fields
	public long TransitionID; // 0x10
	public bool UseFixedDuration; // 0x18
	public float TransitionDuration; // 0x1C
	private AnimationBlendConfigData.AnimationBlendConfigDataContext context; // 0x20

	// Methods

	// RVA: 0x7149F18 Offset: 0x7149F18 VA: 0x7149F18 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x7149F24 Offset: 0x7149F24 VA: 0x7149F24 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x714A0E8 Offset: 0x714A0E8 VA: 0x714A0E8 Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x714A52C Offset: 0x714A52C VA: 0x714A52C
	public static long MakeTransitionID(AnimationID fadeOutAnim, AnimationID fadeInAnim) { }

	// RVA: 0x714A5F8 Offset: 0x714A5F8 VA: 0x714A5F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AnimationBlendConfigDataContext // TypeDefIndex: 38773
{

	// Fields
	public string fadeOutAnimName; // 0x10
	public string fadeInAnimName; // 0x18

	// Methods

	// RVA: 0x714A0E0 Offset: 0x714A0E0 VA: 0x714A0E0
	public void .ctor() { }
}
