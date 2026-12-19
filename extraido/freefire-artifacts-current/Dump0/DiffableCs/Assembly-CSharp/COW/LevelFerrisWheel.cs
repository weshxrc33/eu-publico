// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LevelFerrisWheel : BaseLevelObject // TypeDefIndex: 13705
{

	// Fields
	public FerrisWheelSeatGroup[] SeatGroup; // 0x138
	public Transform RotationCenter; // 0x140
	public Rigidbody RotationCenterRigidbody; // 0x148
	public Transform GetOffPos; // 0x150
	public float Radius; // 0x158
	public float RotaSpeed; // 0x15C
	private LevelFerrisWheel.ShadowState m_ShadowState; // 0x160
	protected uint m_LastValidTickCount; // 0x168

	// Methods

	// RVA: 0x68E87A4 Offset: 0x68E87A4 VA: 0x68E87A4 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x68E8824 Offset: 0x68E8824 VA: 0x68E8824 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x68E8890 Offset: 0x68E8890 VA: 0x68E8890 Slot: 25
	public override void OnFixedUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x68E8DF8 Offset: 0x68E8DF8 VA: 0x68E8DF8
	private void UpdateRotationAngle(float newVal, uint tickCount) { }

	// RVA: 0x68E8E94 Offset: 0x68E8E94 VA: 0x68E8E94 Slot: 33
	public override void ResetForInGameReload() { }

	// RVA: 0x68E8EF8 Offset: 0x68E8EF8 VA: 0x68E8EF8
	public void OnPlayerGetOn(HMGPJFPFGNN pID, byte seatGroup, byte seatIndex) { }

	// RVA: 0x68E92AC Offset: 0x68E92AC VA: 0x68E92AC
	public void OnPlayerGetOff(byte seatGroup, byte seatIndex) { }

	// RVA: 0x68E91BC Offset: 0x68E91BC VA: 0x68E91BC
	private FerrisWheelSeat GetPlayerMountSeat(byte groupID, byte seatInx) { }

	// RVA: 0x68E9478 Offset: 0x68E9478 VA: 0x68E9478 Slot: 73
	public override void SyncAction(object[] param) { }

	// RVA: 0x68E99B0 Offset: 0x68E99B0 VA: 0x68E99B0
	public void .ctor() { }

	// RVA: 0x68E9A3C Offset: 0x68E9A3C VA: 0x68E9A3C
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x68E9A44 Offset: 0x68E9A44 VA: 0x68E9A44
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x68E9A4C Offset: 0x68E9A4C VA: 0x68E9A4C
	public void <>iFixBaseProxy_ResetForInGameReload() { }

	// RVA: 0x68E9A54 Offset: 0x68E9A54 VA: 0x68E9A54
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELevelFerrisWheelAction // TypeDefIndex: 13703
{

	// Fields
	public int value__; // 0x0
	public const LevelFerrisWheel.ELevelFerrisWheelAction SYNC_ANGLE = 0;
	public const LevelFerrisWheel.ELevelFerrisWheelAction GET_ON = 1;
	public const LevelFerrisWheel.ELevelFerrisWheelAction GET_OFF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ShadowState : ShadowStateBase // TypeDefIndex: 13704
{

	// Fields
	public float CurAngle; // 0x24
	public float NextAngle; // 0x28

	// Methods

	// RVA: 0x68E9A34 Offset: 0x68E9A34 VA: 0x68E9A34
	public void .ctor() { }
}
