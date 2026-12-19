// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarEffectExtralInfo : MonoBehaviour // TypeDefIndex: 11194
{

	// Fields
	public UILabel[] ShowLabels; // 0x20
	public UISprite icon; // 0x28
	public EEmoteInfoType InfoType; // 0x30
	public EEmoteRankMode RankMode; // 0x34
	public EmoteRankView RankView; // 0x38
	public const string DefaultClanName = "T_50_SY_PEAK_MUTIGUILD";
	public const string DefaultClanIconName = "FF_UI_Clan_Icon_03";
	public const string DefaultClanFrameName = "FF_UI_Clan_Frame_1_s";
	public const string DefaultPlayerName = "T_51_SY_PEAK_PEAKPLAYER";
	public const string DefaultCreateDay = "T_50_SY_PEAK_MUTIDAYS";
	public const uint DefaultPrimeLevel = 4;
	public const string DefaultBRMasterIcon = "Icon_Rank_Medal_8";
	public const string DefaultCSMasterIcon = "Icon_CSRank_Medal_8";
	private UIModelPrime m_ModelPrime; // 0x40
	private UIModelCustomRoom m_ModelCustomRoom; // 0x48

	// Properties
	private UIModelPrime ModelPrime { get; }
	private UIModelCustomRoom ModelCustomRoom { get; }

	// Methods

	// RVA: 0x42D1BC4 Offset: 0x42D1BC4 VA: 0x42D1BC4
	private UIModelPrime get_ModelPrime() { }

	// RVA: 0x42D1C90 Offset: 0x42D1C90 VA: 0x42D1C90
	private UIModelCustomRoom get_ModelCustomRoom() { }

	// RVA: 0x42D1D5C Offset: 0x42D1D5C VA: 0x42D1D5C
	public void SetInfo(EmoteExtralInfo extralInfo) { }

	// RVA: 0x42D26DC Offset: 0x42D26DC VA: 0x42D26DC
	private void SetRankInfo(EmoteExtralInfo info) { }

	// RVA: 0x42D2E80 Offset: 0x42D2E80 VA: 0x42D2E80
	public void .ctor() { }
}
