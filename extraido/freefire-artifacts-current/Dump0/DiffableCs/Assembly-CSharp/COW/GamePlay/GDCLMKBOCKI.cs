// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public interface GDCLMKBOCKI // TypeDefIndex: 37621
{

	// Properties
	public abstract Transform OFDODBDCHAE { get; }
	public abstract List<BE_ProcessBlock> AAJIIABCHGI { get; set; }
	public abstract BE_ProcessBlock OGEIDOPKDNM { get; }
	public abstract BE_BlockSpot JHMKJJJBALD { get; }
	public abstract BE_BlockSpot FIMHEJMGFJF { get; }
	public abstract BE_BlockSectionHeader KMMKFDPHCDJ { get; }
	public abstract int HCGOJHNIEFL { get; set; }
	public abstract UISprite PNAPHCJBGNM { get; }
	public abstract BodyData JBOGLAFKOOF { get; set; }

	// Methods

	//  Slot: 0
	public abstract Transform get_Transform();

	//  Slot: 1
	public abstract List<BE_ProcessBlock> get_ChildProcessBlock();

	//  Slot: 2
	public abstract void set_ChildProcessBlock(List<BE_ProcessBlock> JMBIHKHIHFF);

	//  Slot: 3
	public abstract BE_ProcessBlock get_BelongProcessBlock();

	//  Slot: 4
	public abstract BE_BlockSpot get_SpotIn();

	//  Slot: 5
	public abstract BE_BlockSpot get_SpotOut();

	//  Slot: 6
	public abstract BE_BlockSectionHeader get_Header();

	//  Slot: 7
	public abstract int get_Index();

	//  Slot: 8
	public abstract void set_Index(int JMBIHKHIHFF);

	//  Slot: 9
	public abstract UISprite get_MiddleSprite();

	//  Slot: 10
	public abstract BodyData get_BodyData();

	//  Slot: 11
	public abstract void set_BodyData(BodyData JMBIHKHIHFF);

	//  Slot: 12
	public abstract UIWidget GetWidget();

	//  Slot: 13
	public abstract void UpdateSize();

	//  Slot: 14
	public abstract void SetBGColor(Color JDPIDLHGDGB);

	//  Slot: 15
	public abstract void UpdateDepth(int LJKCJHPAIOI = 1);

	//  Slot: 16
	public abstract void SetErrState(bool MGGBIGNFOGC);

	//  Slot: 17
	public abstract void SetHighLightState(bool HKFDKOHDDEG);

	//  Slot: 18
	public abstract void SetEnabled(bool HKFDKOHDDEG);
}
