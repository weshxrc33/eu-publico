// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AnimationDynamicUGCData : CSVBaseData // TypeDefIndex: 38775
{

	// Fields
	public string AniConName; // 0x10
	public Dictionary<string, string> AniClipDic; // 0x18
	private string[] AniClipDicStr; // 0x20

	// Methods

	// RVA: 0x714A688 Offset: 0x714A688 VA: 0x714A688 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x714A690 Offset: 0x714A690 VA: 0x714A690 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x714A7A4 Offset: 0x714A7A4 VA: 0x714A7A4
	private void ParseAniClip() { }

	// RVA: 0x714A904 Offset: 0x714A904 VA: 0x714A904
	public void .ctor() { }
}
