// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelNewPlayerRecommendation : UIBaseModel // TypeDefIndex: 26667
{

	// Fields
	public const uint PropID_RefreshNewPlayerRecommendationInfo = 1;
	public bool NewPlayerRecommendationShowSwitch; // 0x1C
	public bool NeedRefreshNewPlayerData; // 0x1D
	private List<SceneEditSlotInfo> m_NewPlayerRecDataList; // 0x20

	// Methods

	// RVA: 0x4B0297C Offset: 0x4B0297C VA: 0x4B0297C
	public bool GetNewPlayerRecommendationActive() { }

	// RVA: 0x4B02BC8 Offset: 0x4B02BC8 VA: 0x4B02BC8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4B02C28 Offset: 0x4B02C28 VA: 0x4B02C28
	public void RequestNewPlayerRecommendationInfo() { }

	// RVA: 0x4B02FAC Offset: 0x4B02FAC VA: 0x4B02FAC
	public void UpdateNewPlayerRecommendationExpireTime() { }

	// RVA: 0x4B02A94 Offset: 0x4B02A94 VA: 0x4B02A94
	public int GetNewPlayerRecommendationExpireTimeStamp() { }

	// RVA: 0x4B03148 Offset: 0x4B03148 VA: 0x4B03148
	public List<SceneEditSlotInfo> GetNewPlayerRecommendationData() { }

	// RVA: 0x4B031A8 Offset: 0x4B031A8 VA: 0x4B031A8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4B03288 Offset: 0x4B03288 VA: 0x4B03288
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4B0331C Offset: 0x4B0331C VA: 0x4B0331C
	private void <RequestNewPlayerRecommendationInfo>b__6_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4B03580 Offset: 0x4B03580 VA: 0x4B03580
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
