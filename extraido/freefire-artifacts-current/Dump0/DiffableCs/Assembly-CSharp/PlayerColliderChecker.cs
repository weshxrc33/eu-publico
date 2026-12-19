// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlayerColliderChecker : MonoBehaviour // TypeDefIndex: 447
{

	// Fields
	[HideInInspector]
	public List<ColliderInfo> m_colliderInfoList; // 0x20

	// Methods

	// RVA: 0x353277C Offset: 0x353277C VA: 0x353277C
	public void .ctor() { }

	// RVA: 0x3532784 Offset: 0x3532784 VA: 0x3532784 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x353278C Offset: 0x353278C VA: 0x353278C
	public void Start() { }

	// RVA: 0x3532790 Offset: 0x3532790 VA: 0x3532790
	public void ActiveColliders() { }

	// RVA: 0x3532834 Offset: 0x3532834 VA: 0x3532834
	public void FindColliders() { }

	// RVA: 0x3532B54 Offset: 0x3532B54 VA: 0x3532B54
	public PlayerColliderChecker.HitPart GetPartByCollider(Collider c) { }

	// RVA: 0x3532C4C Offset: 0x3532C4C VA: 0x3532C4C
	public static int GetPartsMask(List<int> checkPartList) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HitPart // TypeDefIndex: 445
{

	// Fields
	public int value__; // 0x0
	public const PlayerColliderChecker.HitPart Head = 0;
	public const PlayerColliderChecker.HitPart Neck = 1;
	public const PlayerColliderChecker.HitPart Chest = 2;
	public const PlayerColliderChecker.HitPart Hips = 3;
	public const PlayerColliderChecker.HitPart LeftArm = 4;
	public const PlayerColliderChecker.HitPart LeftForeArm = 5;
	public const PlayerColliderChecker.HitPart RightArm = 6;
	public const PlayerColliderChecker.HitPart RightForeArm = 7;
	public const PlayerColliderChecker.HitPart LeftUpLeg = 8;
	public const PlayerColliderChecker.HitPart LeftLeg = 9;
	public const PlayerColliderChecker.HitPart RightUpLeg = 10;
	public const PlayerColliderChecker.HitPart RightLeg = 11;
	public const PlayerColliderChecker.HitPart LeftFoot = 12;
	public const PlayerColliderChecker.HitPart RightFoot = 13;
	public const PlayerColliderChecker.HitPart LeftHand = 14;
	public const PlayerColliderChecker.HitPart RightHand = 15;
	public const PlayerColliderChecker.HitPart LeftClav = 16;
	public const PlayerColliderChecker.HitPart RightClav = 17;
	public const PlayerColliderChecker.HitPart NoFlag = 18;
	public const PlayerColliderChecker.HitPart WeakPoint = 19;
	public const PlayerColliderChecker.HitPart None = 20;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewBoxPart // TypeDefIndex: 446
{

	// Fields
	public int value__; // 0x0
	public const PlayerColliderChecker.ViewBoxPart Chest = 0;
	public const PlayerColliderChecker.ViewBoxPart Head = 1;
	public const PlayerColliderChecker.ViewBoxPart Neck = 2;
	public const PlayerColliderChecker.ViewBoxPart Arm = 3;
	public const PlayerColliderChecker.ViewBoxPart ForeArm = 4;
	public const PlayerColliderChecker.ViewBoxPart UpLeg = 5;
	public const PlayerColliderChecker.ViewBoxPart Leg = 6;
	public const PlayerColliderChecker.ViewBoxPart Foot = 7;
}
