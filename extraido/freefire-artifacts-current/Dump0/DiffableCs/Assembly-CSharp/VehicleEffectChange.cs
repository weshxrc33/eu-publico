// Dll : Assembly-CSharp.dll
// Namespace: 
public class VehicleEffectChange : MonoBehaviour // TypeDefIndex: 493
{

	// Fields
	private List<GameObject> m_MoveEffectObjects; // 0x20
	private VehicleSkinData m_VehicleSkinData; // 0x28
	private GameObject m_VehicleRoot; // 0x30
	private int m_HorseMoveSound2DTicket; // 0x38
	private uint m_HorseMoveSound3DTicket; // 0x3C
	private int m_VehicleMoveSound2DTicket; // 0x40
	private Coroutine m_MoveEffectLoopCoroutine; // 0x48
	private bool m_HasVehicleMoveEffect; // 0x50
	private bool m_IsHorseMoveSoundPlaying; // 0x51
	private float m_MoveEffectSpaceTime; // 0x54
	private float m_MoveEffectDurationTime; // 0x58
	private Vehicle m_InGameVehicle; // 0x60
	private VehicleSkinData m_InGameVehicleSkinData; // 0x68
	private VisualInstanceHolder m_InGameHorseMoveEffectHolder; // 0x70
	private readonly List<BoneNameRef> m_InGameHorseMoveEffectBoneNameRefs; // 0x78
	private bool m_IsInGameHorseMoveEffectShowing; // 0x80

	// Methods

	// RVA: 0x3F9DFBC Offset: 0x3F9DFBC VA: 0x3F9DFBC
	internal void InitInGameHorseMoveEffect(Vehicle vehicle) { }

	// RVA: 0x3F9E1EC Offset: 0x3F9E1EC VA: 0x3F9E1EC
	internal void ReleaseInGameHorseMoveEffect() { }

	// RVA: 0x3F9E2D8 Offset: 0x3F9E2D8 VA: 0x3F9E2D8
	private void FixedUpdate() { }

	// RVA: 0x3F9E2DC Offset: 0x3F9E2DC VA: 0x3F9E2DC
	private void CheckInGameHorseMoveEffectShow() { }

	// RVA: 0x3F9E554 Offset: 0x3F9E554 VA: 0x3F9E554
	private void StartInGameHorseEffectAndSound() { }

	// RVA: 0x3F9E264 Offset: 0x3F9E264 VA: 0x3F9E264
	private void StopInGameHorseSkinEffectAndSound(bool playEndSound) { }

	// RVA: 0x3F9EC08 Offset: 0x3F9EC08 VA: 0x3F9EC08
	private void OnInGameHorseMoveEffectLoaded(GameObject instance) { }

	// RVA: 0x3F9EDA0 Offset: 0x3F9EDA0 VA: 0x3F9EDA0
	private void CacheInGameHorseMoveEffectBoneNameRefs(GameObject go) { }

	// RVA: 0x3F9EA18 Offset: 0x3F9EA18 VA: 0x3F9EA18
	private void ResetInGameHorseMoveEffectBoneNameRefs() { }

	// RVA: 0x3F9E95C Offset: 0x3F9E95C VA: 0x3F9E95C
	private GameObject GetInGameVehicleSkinRoot() { }

	// RVA: 0x3F9E410 Offset: 0x3F9E410 VA: 0x3F9E410
	private bool ShouldShowInGameHorseMoveEffect() { }

	// RVA: 0x3F9E100 Offset: 0x3F9E100 VA: 0x3F9E100
	private VehicleSkinData GetInGameVehicleSkinData(Vehicle vehicle) { }

	// RVA: 0x3F9E7F4 Offset: 0x3F9E7F4 VA: 0x3F9E7F4
	private void PlayInGameHorseSpeedLineOneShot(ResourceID soundID) { }

	// RVA: 0x3F9F088 Offset: 0x3F9F088 VA: 0x3F9F088
	public void InitMoveEffect(VehicleSkinData vehicleSkinData, GameObject vehicleRoot) { }

	// RVA: 0x3F9F634 Offset: 0x3F9F634 VA: 0x3F9F634
	public void InitVehicleMoveEffect(VehicleSkinData vehicleSkinData, GameObject vehicleRoot) { }

	// RVA: 0x3F9FAA8 Offset: 0x3F9FAA8 VA: 0x3F9FAA8
	public void StartVehicleMoveEffectLoopPlay(float spaceTime = 5, float durationTime = 5) { }

	// RVA: 0x3F9FBCC Offset: 0x3F9FBCC VA: 0x3F9FBCC
	public void StopVehicleMoveEffectLoopPlay() { }

	[IteratorStateMachine]
	// RVA: 0x3F9FC70 Offset: 0x3F9FC70 VA: 0x3F9FC70
	private IEnumerator CoVehicleMoveEffectLoopPlay(float spaceTime, float durationTime) { }

	// RVA: 0x3F9FDA0 Offset: 0x3F9FDA0 VA: 0x3F9FDA0
	public void HorseMoveStartEvent() { }

	// RVA: 0x3F9FE38 Offset: 0x3F9FE38 VA: 0x3F9FE38
	public void HorseMoveEndEvent() { }

	// RVA: 0x3F9FDEC Offset: 0x3F9FDEC VA: 0x3F9FDEC
	public void PlayHorseMoveEffect() { }

	// RVA: 0x3F9FE84 Offset: 0x3F9FE84 VA: 0x3F9FE84
	public void StopHorseMoveEffect() { }

	// RVA: 0x3FA0030 Offset: 0x3FA0030 VA: 0x3FA0030
	public void PlayVehicleMoveEffect() { }

	// RVA: 0x3F9FCFC Offset: 0x3F9FCFC VA: 0x3F9FCFC
	public void StopVehicleMoveEffect() { }

	// RVA: 0x3FA0058 Offset: 0x3FA0058 VA: 0x3FA0058
	public void PlayVehicleMoveSound() { }

	// RVA: 0x3FA0190 Offset: 0x3FA0190 VA: 0x3FA0190
	public void StopVehicleMoveSound() { }

	// RVA: 0x3F9FED0 Offset: 0x3F9FED0 VA: 0x3F9FED0
	private void SetMoveEffectActive(bool active) { }

	// RVA: 0x3F9FFE8 Offset: 0x3F9FFE8 VA: 0x3F9FFE8
	private void PlayHorseMoveSound() { }

	// RVA: 0x3FA000C Offset: 0x3FA000C VA: 0x3FA000C
	private void StopHorseMoveSound() { }

	// RVA: 0x3FA0200 Offset: 0x3FA0200 VA: 0x3FA0200
	private void PlayHorseMoveOneShotSound(ResourceID soundID) { }

	// RVA: 0x3F9F4C0 Offset: 0x3F9F4C0 VA: 0x3F9F4C0
	private void ClearMoveEffects() { }

	// RVA: 0x3FA02E4 Offset: 0x3FA02E4 VA: 0x3FA02E4
	private void OnDisable() { }

	// RVA: 0x3FA0360 Offset: 0x3FA0360 VA: 0x3FA0360
	private void OnEnable() { }

	// RVA: 0x3FA0378 Offset: 0x3FA0378 VA: 0x3FA0378
	private void OnDestroy() { }

	// RVA: 0x3FA03F4 Offset: 0x3FA03F4 VA: 0x3FA03F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoVehicleMoveEffectLoopPlay>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 492
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public VehicleEffectChange <>4__this; // 0x20
	public float spaceTime; // 0x28
	public float durationTime; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F9FD74 Offset: 0x3F9FD74 VA: 0x3F9FD74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3FA04E8 Offset: 0x3FA04E8 VA: 0x3FA04E8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3FA04EC Offset: 0x3FA04EC VA: 0x3FA04EC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3FA06CC Offset: 0x3FA06CC VA: 0x3FA06CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3FA06D4 Offset: 0x3FA06D4 VA: 0x3FA06D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3FA0714 Offset: 0x3FA0714 VA: 0x3FA0714 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
