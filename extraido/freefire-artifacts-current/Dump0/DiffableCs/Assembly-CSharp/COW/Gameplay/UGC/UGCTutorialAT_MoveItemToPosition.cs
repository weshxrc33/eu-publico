// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTutorialAT_MoveItemToPosition : UGCTutorialAtomicTaskBase // TypeDefIndex: 33178
{

	// Fields
	private const float POSITION_TOLERANCE = 0.5;
	public const string REGISTRY_KEY_START_POS = "MoveItem_StartPos";
	public const string REGISTRY_KEY_TARGET_POS = "MoveItem_TargetPos";
	public const string REGISTRY_KEY_SOURCE_OBJ = "MoveItem_SourceObj";
	private UGCTutorialAtomicTaskParam_MoveItemToPosition m_Param; // 0x38
	private UGCTutorialContextContent_SceneItem m_SceneItemCtx; // 0x40
	private SceneEditObjectBase m_TargetObj; // 0x48
	private Vector3 m_TargetPos; // 0x50
	private EventDispatcher.VEventHandler m_ModifyChangedHandler; // 0x60
	private bool m_ModifyEventRegistered; // 0x68

	// Methods

	// RVA: 0x58AEEC8 Offset: 0x58AEEC8 VA: 0x58AEEC8 Slot: 5
	protected override void OnStart() { }

	// RVA: 0x58AFAFC Offset: 0x58AFAFC VA: 0x58AFAFC Slot: 6
	protected override void OnDispose() { }

	// RVA: 0x58AFCAC Offset: 0x58AFCAC VA: 0x58AFCAC Slot: 4
	public override bool CheckCompletion() { }

	// RVA: 0x58B00B8 Offset: 0x58B00B8 VA: 0x58B00B8 Slot: 7
	protected override void AutoComplete() { }

	// RVA: 0x58B05B4 Offset: 0x58B05B4 VA: 0x58B05B4
	private void OnModifyChanged() { }

	// RVA: 0x58AFDA0 Offset: 0x58AFDA0 VA: 0x58AFDA0
	private static bool IsAgentModifying() { }

	// RVA: 0x58AF9A4 Offset: 0x58AF9A4 VA: 0x58AF9A4
	private void RegisterGuideData() { }

	// RVA: 0x58AFBE0 Offset: 0x58AFBE0 VA: 0x58AFBE0
	private void UnregisterGuideData() { }

	// RVA: 0x58AF6A4 Offset: 0x58AF6A4 VA: 0x58AF6A4
	private Vector3 ParseTargetPosition() { }

	// RVA: 0x58AF784 Offset: 0x58AF784 VA: 0x58AF784
	private SceneEditObjectBase FindObjectByIndex(int instanceIndex) { }

	// RVA: 0x58AFFA8 Offset: 0x58AFFA8 VA: 0x58AFFA8
	private static bool IsPositionReached(Vector3 current, Vector3 target) { }

	// RVA: 0x58B08AC Offset: 0x58B08AC VA: 0x58B08AC
	public void .ctor() { }

	// RVA: 0x58B08B4 Offset: 0x58B08B4 VA: 0x58B08B4
	public void <>iFixBaseProxy_AutoComplete() { }
}
