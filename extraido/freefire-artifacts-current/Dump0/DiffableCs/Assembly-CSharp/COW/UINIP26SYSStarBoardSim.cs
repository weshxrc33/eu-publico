// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UINIP26SYSStarBoardSim // TypeDefIndex: 15187
{

	// Fields
	private UINIP26SYSStarBoardSim.FlightTune m_Tune; // 0x10
	private readonly List<UINIP26SYSStarBoardSim.StarBody> m_Stars; // 0x60
	private readonly List<UINIP26SYSStarBoardSim.MeteorFlight> m_Flights; // 0x68
	private int m_NextFlightId; // 0x70
	private float m_Left; // 0x74
	private float m_Right; // 0x78
	private float m_Top; // 0x7C
	private float m_Bottom; // 0x80
	private float m_SpawnX; // 0x84
	private float m_SpawnY; // 0x88
	private bool m_HasAuthoredSpawn; // 0x8C
	private float m_AuthoredSpawnX; // 0x90
	private float m_AuthoredSpawnY; // 0x94
	private float m_LaunchX; // 0x98
	private float m_LaunchY; // 0x9C
	private readonly List<Vector2> m_AimGuide; // 0xA0
	private float m_AimVelX; // 0xA8
	private float m_AimVelY; // 0xAC
	private int m_AimRng; // 0xB0
	private readonly List<float> m_AimBouncePlan; // 0xB8
	private readonly UINIP26SYSStarBoardSim.MeteorFlight m_Probe; // 0xC0
	private readonly UINIP26SYSStarBoardSim.MeteorFlight m_SegmentProbe; // 0xC8
	private float m_SimAcc; // 0xD0
	private float m_StarRadius; // 0xD4
	private float m_MeteorRadius; // 0xD8
	private float m_RedMeteorRadius; // 0xDC

	// Properties
	public float SpawnX { get; }
	public float SpawnY { get; }
	public float AimVelX { get; }
	public float AimVelY { get; }
	public IList<UINIP26SYSStarBoardSim.StarBody> Stars { get; }
	public IList<UINIP26SYSStarBoardSim.MeteorFlight> Flights { get; }
	public int FlyingCount { get; }
	public UINIP26SYSStarBoardSim.FlightTune Tune { get; }
	public float DefaultStarRadius { get; }

	// Methods

	// RVA: 0x18A6548 Offset: 0x18A6548 VA: 0x18A6548
	public float get_SpawnX() { }

	// RVA: 0x18A65A0 Offset: 0x18A65A0 VA: 0x18A65A0
	public float get_SpawnY() { }

	// RVA: 0x18A90E0 Offset: 0x18A90E0 VA: 0x18A90E0
	public float get_AimVelX() { }

	// RVA: 0x18A9138 Offset: 0x18A9138 VA: 0x18A9138
	public float get_AimVelY() { }

	// RVA: 0x18A77AC Offset: 0x18A77AC VA: 0x18A77AC
	public IList<UINIP26SYSStarBoardSim.StarBody> get_Stars() { }

	// RVA: 0x18A1830 Offset: 0x18A1830 VA: 0x18A1830
	public IList<UINIP26SYSStarBoardSim.MeteorFlight> get_Flights() { }

	// RVA: 0x189ED8C Offset: 0x189ED8C VA: 0x189ED8C
	public int get_FlyingCount() { }

	// RVA: 0x18A9190 Offset: 0x18A9190 VA: 0x18A9190
	public UINIP26SYSStarBoardSim.FlightTune get_Tune() { }

	// RVA: 0x18A0AE8 Offset: 0x18A0AE8 VA: 0x18A0AE8
	public void SetTune(UINIP26SYSStarBoardSim.FlightTune tune) { }

	// RVA: 0x18A9284 Offset: 0x18A9284 VA: 0x18A9284
	public float GetStarRestitution(UINIP26SYSStarBoardSim.EStarKind kind) { }

	// RVA: 0x18A9204 Offset: 0x18A9204 VA: 0x18A9204
	private static float ClampRestitution(float value) { }

	// RVA: 0x189F414 Offset: 0x189F414 VA: 0x189F414
	public void SetVisualCollisionRadii(float starRadius, float meteorRadius, float redMeteorRadius) { }

	// RVA: 0x189FD44 Offset: 0x189FD44 VA: 0x189FD44
	public float get_DefaultStarRadius() { }

	// RVA: 0x18A62C8 Offset: 0x18A62C8 VA: 0x18A62C8
	public void SetSpawn(float x, float y) { }

	// RVA: 0x189F310 Offset: 0x189F310 VA: 0x189F310
	public void SetBoard(float width, float height) { }

	// RVA: 0x189FC9C Offset: 0x189FC9C VA: 0x189FC9C
	public void ClearStars() { }

	// RVA: 0x189FD9C Offset: 0x189FD9C VA: 0x189FD9C
	public void AddStar(int nodeIndex, UINIP26SYSStarBoardSim.EStarKind kind, float x, float y, float radius) { }

	// RVA: 0x18A7D74 Offset: 0x18A7D74 VA: 0x18A7D74
	public void LayoutDefaultStars() { }

	// RVA: 0x189FF24 Offset: 0x189FF24 VA: 0x189FF24
	public void LayoutRandomStars(int count) { }

	// RVA: 0x18A7DD0 Offset: 0x18A7DD0 VA: 0x18A7DD0
	public void MoveStar(int index, float x, float y) { }

	// RVA: 0x18A7C28 Offset: 0x18A7C28 VA: 0x18A7C28
	public void SyncStar(int index, float x, float y, float radius, bool alive) { }

	// RVA: 0x18A27EC Offset: 0x18A27EC VA: 0x18A27EC
	public void ResetSession() { }

	// RVA: 0x189FBF4 Offset: 0x189FBF4 VA: 0x189FBF4
	public void ClearFlights() { }

	// RVA: 0x18A75F8 Offset: 0x18A75F8 VA: 0x18A75F8
	public void RemoveFlightAt(int index) { }

	// RVA: 0x18A6348 Offset: 0x18A6348 VA: 0x18A6348
	public void SetAim(float fingerX, float fingerY) { }

	// RVA: 0x18A94FC Offset: 0x18A94FC VA: 0x18A94FC
	private static int NewAimSeed() { }

	// RVA: 0x18A5910 Offset: 0x18A5910 VA: 0x18A5910
	public UINIP26SYSStarBoardSim.MeteorFlight Launch() { }

	// RVA: 0x18A3E14 Offset: 0x18A3E14 VA: 0x18A3E14
	public void Tick(float dt) { }

	// RVA: 0x18A5BDC Offset: 0x18A5BDC VA: 0x18A5BDC
	public void SimulateAllFlyingToEnd() { }

	// RVA: 0x18A9328 Offset: 0x18A9328 VA: 0x18A9328
	private void ResetSpawn() { }

	// RVA: 0x18A967C Offset: 0x18A967C VA: 0x18A967C
	private void ResolveVelocity(float fingerX, float fingerY) { }

	// RVA: 0x18A9548 Offset: 0x18A9548 VA: 0x18A9548
	private void ResolveDirection(float dx, float dy) { }

	// RVA: 0x18AA598 Offset: 0x18AA598 VA: 0x18AA598
	private void DirectionToVelocity(float dx, float dy, out float vx, out float vy) { }

	// RVA: 0x18A96FC Offset: 0x18A96FC VA: 0x18A96FC
	private void EnsureFirstStarHit() { }

	// RVA: 0x18A9A60 Offset: 0x18A9A60 VA: 0x18A9A60
	private void PlanGuaranteedBounces(int needHits) { }

	// RVA: 0x18AADA0 Offset: 0x18AADA0 VA: 0x18AADA0
	private bool TryAimAngle(float angleDeg, float speed) { }

	// RVA: 0x18AA710 Offset: 0x18AA710 VA: 0x18AA710
	public bool ProbeGuideHitsStar(IList<Vector2> guide) { }

	// RVA: 0x18AA680 Offset: 0x18AA680 VA: 0x18AA680
	private bool ProbeHitsStar(float velX, float velY) { }

	// RVA: 0x18AB020 Offset: 0x18AB020 VA: 0x18AB020
	private bool RunProbeUntilHit(UINIP26SYSStarBoardSim.MeteorFlight probe) { }

	// RVA: 0x18A9D10 Offset: 0x18A9D10 VA: 0x18A9D10
	private UINIP26SYSStarBoardSim.MeteorFlight CreateFlight(float x, float y, float velX, float velY) { }

	// RVA: 0x18AAE48 Offset: 0x18AAE48 VA: 0x18AAE48
	private UINIP26SYSStarBoardSim.MeteorFlight ResetProbe(UINIP26SYSStarBoardSim.MeteorFlight probe, float x, float y, float velX, float velY) { }

	// RVA: 0x18AB124 Offset: 0x18AB124 VA: 0x18AB124
	private static void ResetContacts(UINIP26SYSStarBoardSim.MeteorFlight flight, int count) { }

	// RVA: 0x18AA020 Offset: 0x18AA020 VA: 0x18AA020
	private void StepFlight(UINIP26SYSStarBoardSim.MeteorFlight flight, float dt, bool recordHits, bool randomBounce, bool planBounces) { }

	// RVA: 0x18AB2E0 Offset: 0x18AB2E0 VA: 0x18AB2E0
	private void StepGuide(UINIP26SYSStarBoardSim.MeteorFlight flight, float dt) { }

	// RVA: 0x18AB264 Offset: 0x18AB264 VA: 0x18AB264
	private float GetMeteorRadius(UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18ABF94 Offset: 0x18ABF94 VA: 0x18ABF94
	private bool MoveWithSweep(UINIP26SYSStarBoardSim.MeteorFlight flight, float dt, ref float radius, bool recordHits, bool randomBounce, bool planBounces) { }

	// RVA: 0x18ABDC8 Offset: 0x18ABDC8 VA: 0x18ABDC8
	private void ResolveExpandedOverlaps(UINIP26SYSStarBoardSim.MeteorFlight flight, ref int iter, ref float radius, bool recordHits, bool randomBounce, bool planBounces) { }

	// RVA: 0x18AB540 Offset: 0x18AB540 VA: 0x18AB540
	private bool FindFirstStarHit(UINIP26SYSStarBoardSim.MeteorFlight flight, float x0, float y0, float dx, float dy, float meteorRadius, out int hitIndex, out float hitT) { }

	// RVA: 0x18ABCA4 Offset: 0x18ABCA4 VA: 0x18ABCA4
	private static bool ShouldStartDrop(UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18AC814 Offset: 0x18AC814 VA: 0x18AC814
	private static bool ShouldForceFinish(UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18AC650 Offset: 0x18AC650 VA: 0x18AC650
	private static void AppendPath(UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18AC2B4 Offset: 0x18AC2B4 VA: 0x18AC2B4
	private bool BounceWalls(UINIP26SYSStarBoardSim.MeteorFlight flight, float radius, bool recordHits) { }

	// RVA: 0x18ACC90 Offset: 0x18ACC90 VA: 0x18ACC90
	private float BounceTop() { }

	// RVA: 0x18ACB54 Offset: 0x18ACB54 VA: 0x18ACB54
	private static void RecordWallImpact(UINIP26SYSStarBoardSim.MeteorFlight flight, bool recordHits) { }

	// RVA: 0x18AC438 Offset: 0x18AC438 VA: 0x18AC438
	private bool CollideOverlaps(UINIP26SYSStarBoardSim.MeteorFlight flight, ref float meteorRadius, bool recordHits, bool randomBounce, bool planBounces) { }

	// RVA: 0x18AB778 Offset: 0x18AB778 VA: 0x18AB778
	private void ResolveStarHit(UINIP26SYSStarBoardSim.MeteorFlight flight, int hitIndex, ref float meteorRadius, bool recordHits, bool randomBounce, bool planBounces) { }

	// RVA: 0x18ACE48 Offset: 0x18ACE48 VA: 0x18ACE48
	private bool IsStarHitCooling(UINIP26SYSStarBoardSim.MeteorFlight flight, int starIndex) { }

	// RVA: 0x18AD320 Offset: 0x18AD320 VA: 0x18AD320
	private void ApplyRedSpeedBoost(UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18ABED0 Offset: 0x18ABED0 VA: 0x18ABED0
	private void TickRedBoost(UINIP26SYSStarBoardSim.MeteorFlight flight, float dt) { }

	// RVA: 0x18AD010 Offset: 0x18AD010 VA: 0x18AD010
	private void ApplyBounceShape(UINIP26SYSStarBoardSim.MeteorFlight flight, float nx, float ny, float rest, bool randomBounce, bool planBounces) { }

	// RVA: 0x18ACF14 Offset: 0x18ACF14 VA: 0x18ACF14
	private void ApplyPassiveBounce(UINIP26SYSStarBoardSim.MeteorFlight flight, float nx, float ny, float rest) { }

	// RVA: 0x18AD50C Offset: 0x18AD50C VA: 0x18AD50C
	private void ReflectOnNormal(ref float vx, ref float vy, float nx, float ny, float noiseDeg, float rest) { }

	// RVA: 0x18AD6B4 Offset: 0x18AD6B4 VA: 0x18AD6B4
	private void ApplyNormalBias(ref float vx, ref float vy, float nx, float ny) { }

	// RVA: 0x18AD7FC Offset: 0x18AD7FC VA: 0x18AD7FC
	private void ApplyBounceAngle(ref float vx, ref float vy, float nx, float ny, float noiseDeg) { }

	// RVA: 0x18ADB10 Offset: 0x18ADB10 VA: 0x18ADB10
	private void FinishBounceDir(ref float vx, ref float vy, float nx, float ny, float extraDeg, float fallbackSide) { }

	// RVA: 0x18ADD38 Offset: 0x18ADD38 VA: 0x18ADD38
	private void ClampOutward(ref float vx, ref float vy, float nx, float ny) { }

	// RVA: 0x18ADE88 Offset: 0x18ADE88 VA: 0x18ADE88
	private void ApplyTopEscape(ref float vx, ref float vy, float nx, float ny, float fallbackSide) { }

	// RVA: 0x18ACCF4 Offset: 0x18ACCF4 VA: 0x18ACCF4
	private void ApplySlideOff(UINIP26SYSStarBoardSim.MeteorFlight flight, float nx, float ny) { }

	// RVA: 0x18AD99C Offset: 0x18AD99C VA: 0x18AD99C
	private float SearchBounceExtra(UINIP26SYSStarBoardSim.MeteorFlight afterHit, float natVx, float natVy, float nx, float ny, float noiseDeg) { }

	// RVA: 0x18ADFD0 Offset: 0x18ADFD0 VA: 0x18ADFD0
	private bool NextSegmentHitsStar(UINIP26SYSStarBoardSim.MeteorFlight src, float natVx, float natVy, float nx, float ny, float noiseDeg, float extraDeg) { }

	// RVA: 0x18AE170 Offset: 0x18AE170 VA: 0x18AE170
	private UINIP26SYSStarBoardSim.MeteorFlight CloneKinematic(UINIP26SYSStarBoardSim.MeteorFlight src) { }

	// RVA: 0x18ADC74 Offset: 0x18ADC74 VA: 0x18ADC74
	private static void RotateVel(ref float vx, ref float vy, float extraDeg) { }

	// RVA: 0x18AD464 Offset: 0x18AD464 VA: 0x18AD464
	private static float NextSigned(ref int rng, float spread) { }

	// RVA: 0x18A93B8 Offset: 0x18A93B8 VA: 0x18A93B8
	private bool OverlapsExisting(float x, float y, float minGap2) { }

	// RVA: 0x18AC8C4 Offset: 0x18AC8C4 VA: 0x18AC8C4
	private void EnsureContacts(UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18AA3F4 Offset: 0x18AA3F4 VA: 0x18AA3F4
	private void Finish(UINIP26SYSStarBoardSim.MeteorFlight flight, UINIP26SYSStarPickSimulator.EHitKind kind, int nodeIndex, UINIP26SYSStarBoardSim.EStarKind starKind, bool recordHits) { }

	// RVA: 0x18AD3C4 Offset: 0x18AD3C4 VA: 0x18AD3C4
	public static UINIP26SYSStarPickSimulator.EHitKind ToHitKind(UINIP26SYSStarBoardSim.EStarKind kind) { }

	// RVA: 0x18A8EAC Offset: 0x18A8EAC VA: 0x18A8EAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EStarKind // TypeDefIndex: 15181
{

	// Fields
	public int value__; // 0x0
	public const UINIP26SYSStarBoardSim.EStarKind White = 0;
	public const UINIP26SYSStarBoardSim.EStarKind Gold = 1;
	public const UINIP26SYSStarBoardSim.EStarKind Red = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFlightState // TypeDefIndex: 15182
{

	// Fields
	public int value__; // 0x0
	public const UINIP26SYSStarBoardSim.EFlightState Idle = 0;
	public const UINIP26SYSStarBoardSim.EFlightState Aiming = 1;
	public const UINIP26SYSStarBoardSim.EFlightState Flying = 2;
	public const UINIP26SYSStarBoardSim.EFlightState Finished = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class StarBody // TypeDefIndex: 15183
{

	// Fields
	public int NodeIndex; // 0x10
	public UINIP26SYSStarBoardSim.EStarKind Kind; // 0x14
	public float X; // 0x18
	public float Y; // 0x1C
	public float Radius; // 0x20
	public bool Alive; // 0x24

	// Methods

	// RVA: 0x18C6F14 Offset: 0x18C6F14 VA: 0x18C6F14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BoardHit // TypeDefIndex: 15184
{

	// Fields
	public UINIP26SYSStarPickSimulator.EHitKind Kind; // 0x10
	public int NodeIndex; // 0x14
	public UINIP26SYSStarBoardSim.EStarKind StarKind; // 0x18

	// Methods

	// RVA: 0x18C6F1C Offset: 0x18C6F1C VA: 0x18C6F1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class MeteorFlight // TypeDefIndex: 15185
{

	// Fields
	public int Id; // 0x10
	public float X; // 0x14
	public float Y; // 0x18
	public float VelX; // 0x1C
	public float VelY; // 0x20
	public float FlyTime; // 0x24
	public int HitCount; // 0x28
	public int ConsumedHits; // 0x2C
	public int Rng; // 0x30
	public bool[] InContact; // 0x38
	public float[] LastHitTime; // 0x40
	public UINIP26SYSStarBoardSim.EFlightState State; // 0x48
	public bool LaunchStraight; // 0x4C
	public bool Dropping; // 0x4D
	public bool RedBoostActive; // 0x4E
	public float RedBoostRemain; // 0x50
	public readonly List<float> BouncePlan; // 0x58
	public readonly List<UINIP26SYSStarBoardSim.BoardHit> Hits; // 0x60
	public readonly List<Vector2> WallImpacts; // 0x68
	public readonly List<Vector2> PathPoints; // 0x70
	public readonly List<Vector2> Guide; // 0x78
	public float GuideDistance; // 0x80
	public float GuideExitVelX; // 0x84
	public float GuideExitVelY; // 0x88
	public readonly UINIP26SYSStarPickSimulator.StarPickMeteor Score; // 0x90

	// Methods

	// RVA: 0x18C6F24 Offset: 0x18C6F24 VA: 0x18C6F24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct FlightTune // TypeDefIndex: 15186
{

	// Fields
	public float Speed; // 0x0
	public float Gravity; // 0x4
	public float Restitution; // 0x8
	public float WhiteRestitution; // 0xC
	public float GoldRestitution; // 0x10
	public float RedRestitution; // 0x14
	public float BounceAngleDeg; // 0x18
	public float BounceNormalBias; // 0x1C
	public float BounceRandomDeg; // 0x20
	public int GuaranteeStarHits; // 0x24
	public float GuaranteeNudgeDeg; // 0x28
	public float PlaybackSpeed; // 0x2C
	public float RedSpeedBoostPercent; // 0x30
	public float RedSpeedBoostDuration; // 0x34
	public float SameStarHitCooldown; // 0x38
	public float BounceTangentKeep; // 0x3C
	public float BounceMinOutDot; // 0x40
	public float TopEscapeNormalY; // 0x44
	public float TopEscapeMinSpeedX; // 0x48
	public float GuideSnapJitter; // 0x4C

	// Methods

	// RVA: 0x18C7158 Offset: 0x18C7158 VA: 0x18C7158
	public static UINIP26SYSStarBoardSim.FlightTune DefaultTune() { }
}
