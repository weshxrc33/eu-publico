// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SpectateHighligntLike : CSVBaseData, IGetId // TypeDefIndex: 11916
{

	// Fields
	public uint HighlightID; // 0x10
	public uint Priority; // 0x14
	public string Mode; // 0x18
	public string Buttondesc; // 0x20
	public uint ClickLimit; // 0x28
	public ResourceID UIButtonicon; // 0x2C

	// Methods

	// RVA: 0x501CAEC Offset: 0x501CAEC VA: 0x501CAEC
	public bool CheckCanShowByMode() { }

	// RVA: 0x501CC60 Offset: 0x501CC60 VA: 0x501CC60
	public static uint TypeConvertToID(UIHudThumbUpChatBtnController.EThumbUpType thumbUpType) { }

	// RVA: 0x501CCDC Offset: 0x501CCDC VA: 0x501CCDC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x501CD38 Offset: 0x501CD38 VA: 0x501CD38 Slot: 14
	public uint GetId() { }

	// RVA: 0x501CD90 Offset: 0x501CD90 VA: 0x501CD90 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x501CDE8 Offset: 0x501CDE8 VA: 0x501CDE8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x501CE40 Offset: 0x501CE40 VA: 0x501CE40 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x501CFD8 Offset: 0x501CFD8 VA: 0x501CFD8
	public void .ctor() { }

	// RVA: 0x501D060 Offset: 0x501D060 VA: 0x501D060
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x501D0AC Offset: 0x501D0AC VA: 0x501D0AC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x501D0B4 Offset: 0x501D0B4 VA: 0x501D0B4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x501D0BC Offset: 0x501D0BC VA: 0x501D0BC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHighlikeID // TypeDefIndex: 11914
{

	// Fields
	public int value__; // 0x0
	public const SpectateHighligntLike.EHighlikeID FirstBlood = 1;
	public const SpectateHighligntLike.EHighlikeID TripleKill = 2;
	public const SpectateHighligntLike.EHighlikeID QuadKill = 3;
	public const SpectateHighligntLike.EHighlikeID HeadShot = 4;
	public const SpectateHighligntLike.EHighlikeID FinishHuntMission = 5;
	public const SpectateHighligntLike.EHighlikeID AntiKill = 6;
	public const SpectateHighligntLike.EHighlikeID KillByCar = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1_0 // TypeDefIndex: 11915
{

	// Fields
	public uint curGameMode; // 0x10

	// Methods

	// RVA: 0x501CC58 Offset: 0x501CC58 VA: 0x501CC58
	public void .ctor() { }

	// RVA: 0x501D0C4 Offset: 0x501D0C4 VA: 0x501D0C4
	internal bool <CheckCanShowByMode>b__0(string element) { }
}
