// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class BE_BodyBlock : MonoBehaviour, GDCLMKBOCKI // TypeDefIndex: 37616
{

	// Fields
	public UIWidget Widget; // 0x20
	private Transform OPMMDJJIFAO; // 0x28
	public BE_BlockSectionHeader m_Header; // 0x30
	private List<BE_ProcessBlock> BFKEAMAJMDH; // 0x38
	private BE_ProcessBlock CPAHJPHKGFD; // 0x40
	private int LKFLEDAANPD; // 0x48
	public BE_BlockSpot In; // 0x50
	public BE_BlockSpot Out; // 0x58
	public UISprite m_MidleSprite; // 0x60
	public UISprite MiddleErrSprite; // 0x68
	public int DefaultMiddleGapHeight; // 0x70
	private BodyData JCHCGPAFEAP; // 0x78
	public int OutSpotConvexHeight; // 0x80

	// Properties
	public Transform OFDODBDCHAE { get; }
	public BE_BlockSectionHeader KMMKFDPHCDJ { get; }
	public List<BE_ProcessBlock> AAJIIABCHGI { get; set; }
	public BE_ProcessBlock OGEIDOPKDNM { get; set; }
	public int HCGOJHNIEFL { get; set; }
	public BE_BlockSpot JHMKJJJBALD { get; }
	public BE_BlockSpot FIMHEJMGFJF { get; }
	public UISprite PNAPHCJBGNM { get; }
	public int LLGPOGENMKJ { get; }
	public BodyData JBOGLAFKOOF { get; set; }

	// Methods

	// RVA: 0x6CA4E38 Offset: 0x6CA4E38 VA: 0x6CA4E38 Slot: 4
	public Transform get_Transform() { }

	// RVA: 0x6CA4E98 Offset: 0x6CA4E98 VA: 0x6CA4E98 Slot: 10
	public BE_BlockSectionHeader get_Header() { }

	// RVA: 0x6CA4EF0 Offset: 0x6CA4EF0 VA: 0x6CA4EF0 Slot: 5
	public List<BE_ProcessBlock> get_ChildProcessBlock() { }

	// RVA: 0x6CA4F48 Offset: 0x6CA4F48 VA: 0x6CA4F48 Slot: 6
	public void set_ChildProcessBlock(List<BE_ProcessBlock> JMBIHKHIHFF) { }

	// RVA: 0x6CA4FB8 Offset: 0x6CA4FB8 VA: 0x6CA4FB8 Slot: 7
	public BE_ProcessBlock get_BelongProcessBlock() { }

	// RVA: 0x6CA5018 Offset: 0x6CA5018 VA: 0x6CA5018
	public void set_BelongProcessBlock(BE_ProcessBlock JMBIHKHIHFF) { }

	// RVA: 0x6CA5080 Offset: 0x6CA5080 VA: 0x6CA5080 Slot: 11
	public int get_Index() { }

	// RVA: 0x6CA50D8 Offset: 0x6CA50D8 VA: 0x6CA50D8 Slot: 12
	public void set_Index(int JMBIHKHIHFF) { }

	// RVA: 0x6CA5138 Offset: 0x6CA5138 VA: 0x6CA5138 Slot: 8
	public BE_BlockSpot get_SpotIn() { }

	// RVA: 0x6CA5198 Offset: 0x6CA5198 VA: 0x6CA5198 Slot: 9
	public BE_BlockSpot get_SpotOut() { }

	// RVA: 0x6CA51F0 Offset: 0x6CA51F0 VA: 0x6CA51F0 Slot: 13
	public UISprite get_MiddleSprite() { }

	// RVA: 0x6CA5250 Offset: 0x6CA5250 VA: 0x6CA5250 Slot: 16
	public UIWidget GetWidget() { }

	// RVA: 0x6CA52B0 Offset: 0x6CA52B0 VA: 0x6CA52B0
	public int get_TotalHeight() { }

	// RVA: 0x6CA5598 Offset: 0x6CA5598 VA: 0x6CA5598 Slot: 14
	public BodyData get_BodyData() { }

	// RVA: 0x6CA55F0 Offset: 0x6CA55F0 VA: 0x6CA55F0 Slot: 15
	public void set_BodyData(BodyData JMBIHKHIHFF) { }

	// RVA: 0x6CA5658 Offset: 0x6CA5658 VA: 0x6CA5658
	private void Awake() { }

	// RVA: 0x6CA5774 Offset: 0x6CA5774 VA: 0x6CA5774
	private void OnDestroy() { }

	// RVA: 0x6CA5910 Offset: 0x6CA5910 VA: 0x6CA5910 Slot: 17
	public void UpdateSize() { }

	// RVA: 0x6CA5FA4 Offset: 0x6CA5FA4 VA: 0x6CA5FA4 Slot: 18
	public void SetBGColor(Color JDPIDLHGDGB) { }

	// RVA: 0x6CA60DC Offset: 0x6CA60DC VA: 0x6CA60DC Slot: 19
	public void UpdateDepth(int LJKCJHPAIOI = 1) { }

	// RVA: 0x6CA6388 Offset: 0x6CA6388 VA: 0x6CA6388 Slot: 21
	public void SetHighLightState(bool HKFDKOHDDEG) { }

	// RVA: 0x6CA6604 Offset: 0x6CA6604 VA: 0x6CA6604 Slot: 22
	public void SetEnabled(bool HKFDKOHDDEG) { }

	// RVA: 0x6CA67FC Offset: 0x6CA67FC VA: 0x6CA67FC Slot: 20
	public void SetErrState(bool MGGBIGNFOGC) { }

	// RVA: 0x6CA6904 Offset: 0x6CA6904 VA: 0x6CA6904
	public void .ctor() { }
}
