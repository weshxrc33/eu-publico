// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelDetailItemGenerator : BaseLevelObject // TypeDefIndex: 35467
{

	// Fields
	public uint m_ItemID; // 0x138
	public float m_RefreshInterval; // 0x13C
	public uint m_ItemCount; // 0x140
	public bool m_AlwaysGenerate; // 0x144
	public bool m_WaitStart; // 0x145
	public GameObject m_TipObject; // 0x148
	public MeshRenderer m_TimeRender; // 0x150
	private Material EFDODBJCJND; // 0x158
	private uint DDKKCCLIGAK; // 0x160
	private GameObject BJMBMIMFJMB; // 0x168
	private const float GDNBBGNOOAO = 0.45;
	private const float AHNPJCHPGEK = 1;
	private const float IFNDKPHHCNM = 0.55;

	// Methods

	// RVA: 0x638F8D8 Offset: 0x638F8D8 VA: 0x638F8D8 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x638F960 Offset: 0x638F960 VA: 0x638F960 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x638FBE8 Offset: 0x638FBE8 VA: 0x638FBE8
	public void OnNewPropGenerated() { }

	// RVA: 0x638FD7C Offset: 0x638FD7C VA: 0x638FD7C Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x638FE04 Offset: 0x638FE04 VA: 0x638FE04
	private void BGPEIPEFJLJ() { }

	// RVA: 0x638FEE0 Offset: 0x638FEE0 VA: 0x638FEE0 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x638FF60 Offset: 0x638FF60 VA: 0x638FF60 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x63900B4 Offset: 0x63900B4 VA: 0x63900B4 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x63901BC Offset: 0x63901BC VA: 0x63901BC
	public void ShowInMap(string JDEBEIIIBNB) { }

	// RVA: 0x639032C Offset: 0x639032C VA: 0x639032C Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x6390434 Offset: 0x6390434 VA: 0x6390434
	public void .ctor() { }

	// RVA: 0x6390444 Offset: 0x6390444 VA: 0x6390444
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x639044C Offset: 0x639044C VA: 0x639044C
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x6390454 Offset: 0x6390454 VA: 0x6390454
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x639045C Offset: 0x639045C VA: 0x639045C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6390464 Offset: 0x6390464 VA: 0x6390464
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x639046C Offset: 0x639046C VA: 0x639046C
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PFBOAGEBBAJ // TypeDefIndex: 35466
{

	// Fields
	public int value__; // 0x0
	public const LevelDetailItemGenerator.PFBOAGEBBAJ Add = 0;
	public const LevelDetailItemGenerator.PFBOAGEBBAJ Destroy = 1;
}
