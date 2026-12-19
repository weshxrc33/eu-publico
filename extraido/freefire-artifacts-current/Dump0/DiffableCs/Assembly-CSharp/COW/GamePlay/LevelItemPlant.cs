// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelItemPlant : BaseLevelObject // TypeDefIndex: 35583
{

	// Fields
	public uint m_ItemID; // 0x138
	public uint m_ItemCount; // 0x13C
	public float m_GrownInterval; // 0x140
	private float IGFBCKHBLOF; // 0x144
	public Transform m_PlantModel; // 0x148
	private GameObject HNBBEKPGCJJ; // 0x150
	private bool IGBKPHNEOHF; // 0x158
	private float IDALNPBEGOJ; // 0x15C
	protected BoxCollider MPALMOEHKCA; // 0x160
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x168

	// Properties
	protected BoxCollider ALBNCCNILPB { get; }
	public float HCKMADBPDFC { get; }
	public float DLPKICEECBO { get; }

	// Methods

	// RVA: 0x63FB5FC Offset: 0x63FB5FC VA: 0x63FB5FC
	protected BoxCollider LMCJBLICMCE() { }

	// RVA: 0x63FB700 Offset: 0x63FB700 VA: 0x63FB700 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x63FB788 Offset: 0x63FB788 VA: 0x63FB788 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x63FB7F8 Offset: 0x63FB7F8 VA: 0x63FB7F8 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x63FBA14 Offset: 0x63FBA14 VA: 0x63FBA14
	public float get_GrowthRate() { }

	// RVA: 0x63FBA74 Offset: 0x63FBA74 VA: 0x63FBA74
	public float get_GrowthSpeed() { }

	// RVA: 0x63FBB9C Offset: 0x63FBB9C VA: 0x63FBB9C
	protected void ENEEBJPJKOI(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x63FBEB8 Offset: 0x63FBEB8 VA: 0x63FBEB8
	protected void MDPJNEICHCM(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x63FC090 Offset: 0x63FC090 VA: 0x63FC090 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x63FC394 Offset: 0x63FC394 VA: 0x63FC394 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x63FC49C Offset: 0x63FC49C VA: 0x63FC49C Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x63FC610 Offset: 0x63FC610 VA: 0x63FC610
	private void AIMFIABMPOG(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x63FC8F8 Offset: 0x63FC8F8 VA: 0x63FC8F8 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x63FC958 Offset: 0x63FC958 VA: 0x63FC958 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x63FCBBC Offset: 0x63FCBBC VA: 0x63FCBBC
	public void .ctor() { }

	// RVA: 0x63FCC40 Offset: 0x63FCC40 VA: 0x63FCC40
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x63FCC48 Offset: 0x63FCC48 VA: 0x63FCC48
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x63FCC50 Offset: 0x63FCC50 VA: 0x63FCC50
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x63FCC58 Offset: 0x63FCC58 VA: 0x63FCC58
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x63FCC60 Offset: 0x63FCC60 VA: 0x63FCC60
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x63FCC68 Offset: 0x63FCC68 VA: 0x63FCC68
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x63FCC70 Offset: 0x63FCC70 VA: 0x63FCC70
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PMLKMJNEKFB // TypeDefIndex: 35582
{

	// Fields
	public int value__; // 0x0
	public const LevelItemPlant.PMLKMJNEKFB Add = 0;
	public const LevelItemPlant.PMLKMJNEKFB Destroy = 1;
}
