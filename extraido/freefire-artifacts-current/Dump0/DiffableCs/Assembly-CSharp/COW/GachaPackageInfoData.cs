// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GachaPackageInfoData : GachaInfoDataBase // TypeDefIndex: 25126
{

	// Fields
	private const string MULTY_BUY_LEVEL_KEY = "GACHA_{0}_MULTY_BUY_LEVEL_{1}";
	[CompilerGenerated]
	private int <MultiDrawLevel>k__BackingField; // 0x80

	// Properties
	public int MultiDrawLevel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45B8D00 Offset: 0x45B8D00 VA: 0x45B8D00
	public int get_MultiDrawLevel() { }

	[CompilerGenerated]
	// RVA: 0x45B8D08 Offset: 0x45B8D08 VA: 0x45B8D08
	private void set_MultiDrawLevel(int value) { }

	// RVA: 0x45B8D10 Offset: 0x45B8D10 VA: 0x45B8D10
	public void ProcessDescData(GachaDesc gachaRes) { }

	// RVA: 0x45B9210 Offset: 0x45B9210 VA: 0x45B9210
	private void ProcessSuperGrandPrizeInfo() { }

	// RVA: 0x45B928C Offset: 0x45B928C VA: 0x45B928C Slot: 6
	protected virtual void ProcessSuperGrandPrize() { }

	// RVA: 0x45B9758 Offset: 0x45B9758 VA: 0x45B9758 Slot: 7
	protected virtual void OnProcessDescData(GachaDesc gachaRes) { }

	// RVA: 0x45B9A8C Offset: 0x45B9A8C VA: 0x45B9A8C
	public void AddMultiDrawLevel() { }

	// RVA: 0x45B9C40 Offset: 0x45B9C40 VA: 0x45B9C40
	public void SetMultiDrawLevel(int level, bool persist = true) { }

	// RVA: 0x45B97B8 Offset: 0x45B97B8 VA: 0x45B97B8
	private void RestoreMultiDrawLevel() { }

	// RVA: 0x45B9E08 Offset: 0x45B9E08 VA: 0x45B9E08 Slot: 8
	public virtual void OnProcessSpecialDesc(GachaSpDescData spDesc) { }

	// RVA: 0x45B9E64 Offset: 0x45B9E64 VA: 0x45B9E64
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x45B9E6C Offset: 0x45B9E6C VA: 0x45B9E6C
	private bool <ProcessSuperGrandPrize>b__7_0(GachaShowItem x) { }
}
