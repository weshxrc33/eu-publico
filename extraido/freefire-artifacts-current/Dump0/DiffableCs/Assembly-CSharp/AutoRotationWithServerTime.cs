// Dll : Assembly-CSharp.dll
// Namespace: 
public class AutoRotationWithServerTime : Entity // TypeDefIndex: 423
{

	// Fields
	public bool Clockwise; // 0x68
	public GameObject Target; // 0x70
	public float RotateSpeed; // 0x78
	public int TickInterval; // 0x7C
	private bool m_NeedUpdate; // 0x80
	private uint m_LastValidTickCount; // 0x84
	private AutoRotationWithServerTime.ShadowState m_ShadowState; // 0x88

	// Methods

	// RVA: 0x352B18C Offset: 0x352B18C VA: 0x352B18C Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x352B298 Offset: 0x352B298 VA: 0x352B298 Slot: 25
	public override void OnFixedUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x352B3EC Offset: 0x352B3EC VA: 0x352B3EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ShadowState : ShadowStateBase // TypeDefIndex: 422
{

	// Fields
	public float CurAngle; // 0x24
	public float NextAngle; // 0x28

	// Methods

	// RVA: 0x352B4B8 Offset: 0x352B4B8 VA: 0x352B4B8
	public void .ctor() { }
}
