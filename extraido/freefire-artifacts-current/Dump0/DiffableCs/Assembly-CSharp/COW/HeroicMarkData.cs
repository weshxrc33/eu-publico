// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HeroicMarkData : CSVBaseData // TypeDefIndex: 11516
{

	// Fields
	public static readonly uint LEVEL_NUMBER; // 0x0
	private string GradientTypeTop; // 0x10
	private string GradientTypeBottom; // 0x18
	private string Effect; // 0x20
	private string Effect2; // 0x28
	private string MasterGradientTypeTop; // 0x30
	private string MasterGradientTypeBottom; // 0x38
	private string MasterEffect; // 0x40
	private string MasterEffect2; // 0x48
	private HeroicMarkNumberLabelInfo m_LabelInfo; // 0x50
	private HeroicMarkNumberLabelInfo m_MasterLabelInfo; // 0x58
	public uint Level; // 0x60
	public uint MarkType; // 0x64
	public ResourceID BGBigICONResource; // 0x68
	public ResourceID CSMarkICON; // 0x6C
	public int Spacing; // 0x70
	public ResourceID VfxRes; // 0x74
	public ResourceID VfxResSmall; // 0x78
	public ResourceID BGMasterBigICONResource; // 0x7C
	public ResourceID CSMasterMarkICON; // 0x80
	public int MasterSpacing; // 0x84
	public ResourceID MasterVFXRes; // 0x88
	public ResourceID MasterSmallVFXRes; // 0x8C
	public ResourceID BGGrandmasterBigICONResource; // 0x90
	public ResourceID CSGrandmasterMarkICON; // 0x94
	public ResourceID GrandmasterVFXRes; // 0x98
	public ResourceID GrandmasterSmallVFXRes; // 0x9C

	// Properties
	public HeroicMarkNumberLabelInfo LabelInfo { get; }
	public HeroicMarkNumberLabelInfo MasterLabelInfo { get; }

	// Methods

	// RVA: 0x49BC440 Offset: 0x49BC440 VA: 0x49BC440
	public HeroicMarkNumberLabelInfo get_LabelInfo() { }

	// RVA: 0x49BC5DC Offset: 0x49BC5DC VA: 0x49BC5DC
	public HeroicMarkNumberLabelInfo get_MasterLabelInfo() { }

	// RVA: 0x49BC778 Offset: 0x49BC778 VA: 0x49BC778 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BC828 Offset: 0x49BC828 VA: 0x49BC828 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BCC44 Offset: 0x49BCC44 VA: 0x49BCC44
	public void .ctor() { }

	// RVA: 0x49BCCCC Offset: 0x49BCCCC VA: 0x49BCCCC
	private static void .cctor() { }

	// RVA: 0x49BCD1C Offset: 0x49BCD1C VA: 0x49BCD1C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BCD24 Offset: 0x49BCD24 VA: 0x49BCD24
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
