// Dll : Assembly-CSharp.dll
// Namespace: 
public class CSRoundDragonParams // TypeDefIndex: 106
{

	// Fields
	public Vector3 FocusAPos; // 0x10
	public Vector3 FocusBPos; // 0x1C
	public float Radius; // 0x28
	public float Height; // 0x2C
	public float SpeedStraight; // 0x30
	public float SpeedArc; // 0x34
	public float FocusDistance; // 0x38
	public float ArcLength; // 0x3C
	public Vector2 Airline_X_VectorInWorld; // 0x40
	public Vector2 Airline_Z_VectorInWorld; // 0x48
	public float CurPhaseStartTime; // 0x50
	public float CurPhaseDurationTime; // 0x54
	public ECNPDDGPDFM CurPhase; // 0x58
	public float CurPhaseRatio; // 0x5C

	// Methods

	// RVA: 0x154D2FC Offset: 0x154D2FC VA: 0x154D2FC
	public void SetParams(Vector3 focusA, Vector3 focusB, float radius, float height, float speedStraight, float speedArc) { }

	// RVA: 0x154D318 Offset: 0x154D318 VA: 0x154D318
	public void CalcRouteParam() { }

	// RVA: 0x154D43C Offset: 0x154D43C VA: 0x154D43C
	public Vector3 GetWorldPositionByPhaseAndRatio(ECNPDDGPDFM phase, float ratio) { }

	// RVA: 0x154D55C Offset: 0x154D55C VA: 0x154D55C
	public void .ctor() { }
}
