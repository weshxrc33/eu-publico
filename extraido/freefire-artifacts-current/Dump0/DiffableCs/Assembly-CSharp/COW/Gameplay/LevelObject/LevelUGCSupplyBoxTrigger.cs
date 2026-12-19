// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.LevelObject
public class LevelUGCSupplyBoxTrigger : LevelUGCCustomizeTrigger // TypeDefIndex: 33713
{

	// Fields
	private UGCEntityRepItem m_UGCEntityRepItem; // 0x150
	private UGCSupplyBoxTriggerRepItem m_ComponentData; // 0x158
	private GameObject m_Model; // 0x160
	private int _modelOldValue; // 0x168
	private bool _enableOldValue; // 0x16C

	// Methods

	// RVA: 0x5A36EC0 Offset: 0x5A36EC0 VA: 0x5A36EC0 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x5A36F48 Offset: 0x5A36F48 VA: 0x5A36F48 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x5A37004 Offset: 0x5A37004 VA: 0x5A37004
	public void SetEntityID() { }

	// RVA: 0x5A37298 Offset: 0x5A37298 VA: 0x5A37298 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x5A3731C Offset: 0x5A3731C VA: 0x5A3731C
	private void OnModelChangeEvent(int newValue) { }

	// RVA: 0x5A378D4 Offset: 0x5A378D4 VA: 0x5A378D4
	private void OnEnableChangeEvent(bool newValue) { }

	// RVA: 0x5A3777C Offset: 0x5A3777C VA: 0x5A3777C
	private ResourceID GetResourceIDByType(LevelUGCSupplyBoxTrigger.EUGCCSupplyBoxModelType type) { }

	// RVA: 0x5A37B40 Offset: 0x5A37B40 VA: 0x5A37B40
	public void .ctor() { }

	// RVA: 0x5A37B48 Offset: 0x5A37B48 VA: 0x5A37B48
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x5A37B50 Offset: 0x5A37B50 VA: 0x5A37B50
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x5A37B58 Offset: 0x5A37B58 VA: 0x5A37B58
	public void <>iFixBaseProxy_OnOnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUGCCSupplyBoxModelType // TypeDefIndex: 33712
{

	// Fields
	public int value__; // 0x0
	public const LevelUGCSupplyBoxTrigger.EUGCCSupplyBoxModelType None = 0;
	public const LevelUGCSupplyBoxTrigger.EUGCCSupplyBoxModelType Normal = 1;
	public const LevelUGCSupplyBoxTrigger.EUGCCSupplyBoxModelType Zombie = 2;
}
