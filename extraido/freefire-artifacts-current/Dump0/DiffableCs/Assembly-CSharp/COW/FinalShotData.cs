// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FinalShotData : CSVBaseData, IGetId // TypeDefIndex: 11470
{

	// Fields
	public Vector3 IngameTeamKillEffectPosOffset; // 0x10
	public Vector3 IngameTeamKillEffectRotationVector3; // 0x1C
	public Vector3 IngameTeamKillEffectScale; // 0x28
	public string HideModelTimeMale; // 0x38
	public string HideModelTimeFemale; // 0x40
	public FinalShotData.ELastKillEffectType LastKillEffectType; // 0x48
	public ResourceID PreviewLastKillEffect; // 0x4C
	public float LastKillTime; // 0x50
	public float InGameLastKillEffectRecycleTime; // 0x54
	public ResourceID IngameLastKillSound; // 0x58
	public ResourceID BooyahSkinPreview; // 0x5C
	public ResourceID BooyahSkin; // 0x60
	public uint WeaponID; // 0x64
	public uint SkyBoxPrivilege; // 0x68
	public ResourceID IngameLastKillAnimEffect; // 0x6C
	public ResourceID PreviewLastKillAnimEffectFemale; // 0x70
	public ResourceID PreviewLastKillAnimEffect; // 0x74
	public ResourceID LastKillAnimFemale; // 0x78
	public ResourceID LastKillAnim; // 0x7C
	public ResourceID IngameLastKillEffectPerson; // 0x80
	public ResourceID IngameLastKillEffect; // 0x84
	public uint ID; // 0x88
	public uint SortID; // 0x8C
	public ResourceID IngameLastKillAnimEffectFemale; // 0x90
	public bool HideSafeZone; // 0x94
	public bool IngameLastKillEffectLookAtKiller; // 0x95
	public Quaternion IngameTeamKillEffectRotation; // 0x98

	// Methods

	// RVA: 0x48880D8 Offset: 0x48880D8 VA: 0x48880D8
	public bool IsInGameLastKillEffectPlayable(HMGPJFPFGNN killerID, bool isMatchLastKill, bool isTeamLastKill) { }

	// RVA: 0x4888438 Offset: 0x4888438 VA: 0x4888438
	public List<int> GetFinalShotFeatures() { }

	// RVA: 0x4888748 Offset: 0x4888748 VA: 0x4888748 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x48887A4 Offset: 0x48887A4 VA: 0x48887A4 Slot: 14
	public uint GetId() { }

	// RVA: 0x48887FC Offset: 0x48887FC VA: 0x48887FC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4888854 Offset: 0x4888854 VA: 0x4888854 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x48888AC Offset: 0x48888AC VA: 0x48888AC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4888C94 Offset: 0x4888C94 VA: 0x4888C94 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x4888D28 Offset: 0x4888D28 VA: 0x4888D28
	public void .ctor() { }

	// RVA: 0x4888DB0 Offset: 0x4888DB0 VA: 0x4888DB0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4888DFC Offset: 0x4888DFC VA: 0x4888DFC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4888E04 Offset: 0x4888E04 VA: 0x4888E04
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4888E0C Offset: 0x4888E0C VA: 0x4888E0C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x4888E14 Offset: 0x4888E14 VA: 0x4888E14
	public void <>iFixBaseProxy_PostDeserializeData() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELastKillEffectType // TypeDefIndex: 11468
{

	// Fields
	public int value__; // 0x0
	public const FinalShotData.ELastKillEffectType None = 0;
	public const FinalShotData.ELastKillEffectType VFX = 1;
	public const FinalShotData.ELastKillEffectType Animation = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11469
{

	// Fields
	public static readonly FinalShotData.<>c <>9; // 0x0
	public static Comparison<int> <>9__1_0; // 0x8

	// Methods

	// RVA: 0x4888E1C Offset: 0x4888E1C VA: 0x4888E1C
	private static void .cctor() { }

	// RVA: 0x4888E80 Offset: 0x4888E80 VA: 0x4888E80
	public void .ctor() { }

	// RVA: 0x4888E88 Offset: 0x4888E88 VA: 0x4888E88
	internal int <GetFinalShotFeatures>b__1_0(int a, int b) { }
}
