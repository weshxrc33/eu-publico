// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VibrationInfo : CSVBaseData // TypeDefIndex: 12020
{

	// Fields
	public int ID; // 0x10
	public long[] OldPattern; // 0x18
	public long[] Timings; // 0x20
	public int[] Amplitudes; // 0x28
	public int IosVibrateID; // 0x30

	// Methods

	// RVA: 0x5199500 Offset: 0x5199500 VA: 0x5199500 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519955C Offset: 0x519955C VA: 0x519955C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x51995B4 Offset: 0x51995B4 VA: 0x51995B4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x5199888 Offset: 0x5199888 VA: 0x5199888
	public void .ctor() { }

	// RVA: 0x5199910 Offset: 0x5199910 VA: 0x5199910
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519995C Offset: 0x519995C VA: 0x519995C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5199964 Offset: 0x5199964 VA: 0x5199964
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
