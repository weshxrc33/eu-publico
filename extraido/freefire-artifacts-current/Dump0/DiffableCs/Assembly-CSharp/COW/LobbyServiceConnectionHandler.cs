// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class LobbyServiceConnectionHandler : ServiceConnectionHandler // TypeDefIndex: 14416
{

	// Fields
	private bool m_ConnectNotiFailedOnce; // 0x68
	private static LobbyServiceConnectionHandler.FreatureCache lite_datas; // 0x0
	private static readonly Dictionary<uint, string> MATCHMAKING_ERR_MESSAGE_DICT; // 0x18
	private static readonly Dictionary<uint, string> GROUP_ERR_MESSAGE_DICT; // 0x20
	private static readonly Dictionary<uint, string> CUSTOMROOM_ERR_MESSAGE_DICT; // 0x28

	// Methods

	// RVA: 0x15CE27C Offset: 0x15CE27C VA: 0x15CE27C
	public void .ctor(string token, AntiAddicHistoryInfo antiAddicHistoryInfo, AccessValidInfo accessValidInfo) { }

	// RVA: 0x15D0064 Offset: 0x15D0064 VA: 0x15D0064 Slot: 16
	public override EServiceHandler GetServiceHandlerName() { }

	// RVA: 0x15D00BC Offset: 0x15D00BC VA: 0x15D00BC
	public bool Connect(string addr, int port) { }

	// RVA: 0x15D0244 Offset: 0x15D0244 VA: 0x15D0244 Slot: 10
	public override void OnConnected(bool result) { }

	// RVA: 0x15D03DC Offset: 0x15D03DC VA: 0x15D03DC Slot: 14
	public override void OnDisconnected(EAccount.Proto reason) { }

	// RVA: 0x15D09AC Offset: 0x15D09AC VA: 0x15D09AC
	private string GetLobbyEndpoint() { }

	// RVA: 0x15D017C Offset: 0x15D017C VA: 0x15D017C
	private void LogConnectNotiFailure(string exceptionMsg) { }

	// RVA: 0x15D02DC Offset: 0x15D02DC VA: 0x15D02DC
	private void LogConnectNotiRecovery() { }

	// RVA: 0x15D0AB4 Offset: 0x15D0AB4 VA: 0x15D0AB4
	private void OnMsgAchievement(MessageNotify res) { }

	// RVA: 0x15D0C3C Offset: 0x15D0C3C VA: 0x15D0C3C
	private void OnMsgActivity(MessageNotify res) { }

	// RVA: 0x15D0F40 Offset: 0x15D0F40 VA: 0x15D0F40
	private void OnMsgFFAnti(MessageNotify res) { }

	// RVA: 0x15D10C8 Offset: 0x15D10C8 VA: 0x15D10C8
	private void OnLightFeatureNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15D1460 Offset: 0x15D1460 VA: 0x15D1460
	private void OnSendDataToClientNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15D1550 Offset: 0x15D1550 VA: 0x15D1550
	private void OnMsgAttendance(MessageNotify res) { }

	// RVA: 0x15D17B0 Offset: 0x15D17B0 VA: 0x15D17B0
	private void OnMsgAvatarProfile(MessageNotify res) { }

	// RVA: 0x15D1ADC Offset: 0x15D1ADC VA: 0x15D1ADC
	private void OnMsgChampionship(MessageNotify res) { }

	// RVA: 0x15D1FB4 Offset: 0x15D1FB4 VA: 0x15D1FB4
	private void OnMsgClan(MessageNotify res) { }

	// RVA: 0x15D2F44 Offset: 0x15D2F44 VA: 0x15D2F44
	private void OnMsgCupMatch(MessageNotify res) { }

	// RVA: 0x15D34C0 Offset: 0x15D34C0 VA: 0x15D34C0
	private void OnMsgCustomEvent(MessageNotify res) { }

	// RVA: 0x15D3664 Offset: 0x15D3664 VA: 0x15D3664
	private void OnCustomCardRedPointNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15D3778 Offset: 0x15D3778 VA: 0x15D3778
	private void OnCustomCardReceiveNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15D387C Offset: 0x15D387C VA: 0x15D387C
	private void OnMsgCustomRoom(MessageNotify res) { }

	// RVA: 0x15D9E70 Offset: 0x15D9E70 VA: 0x15D9E70
	private void OnRoomMatchMakingSuccess(MatchmakingSussNtf resData, string outAddr, int outPort) { }

	// RVA: 0x15DA5D4 Offset: 0x15DA5D4 VA: 0x15DA5D4
	private void OnRoomMatchSuccessLoading(MatchmakingSussNtf resData, string outAddr, int outPort) { }

	// RVA: 0x15D9D70 Offset: 0x15D9D70 VA: 0x15D9D70
	private void OnUGCInGameMatchSuccessLoading(MatchmakingSussNtf resData, string outAddr, int outPort) { }

	// RVA: 0x15DA8D0 Offset: 0x15DA8D0 VA: 0x15DA8D0
	private void MatchSuccessLoading(MatchmakingSussNtf resData, string outAddr, int outPort) { }

	// RVA: 0x15D96CC Offset: 0x15D96CC VA: 0x15D96CC
	private bool CheckIsInBatchRoom() { }

	// RVA: 0x15D97A8 Offset: 0x15D97A8 VA: 0x15D97A8
	private bool CheckIsInRoom() { }

	// RVA: 0x15D98B4 Offset: 0x15D98B4 VA: 0x15D98B4
	private bool CheckIsUGCRoomMatchMaking() { }

	// RVA: 0x15D0890 Offset: 0x15D0890 VA: 0x15D0890
	private void OnDisconnected_CustomRoom() { }

	// RVA: 0x15D9AFC Offset: 0x15D9AFC VA: 0x15D9AFC
	private void EndHangupRoom(bool isReturnRoom) { }

	// RVA: 0x15D99C0 Offset: 0x15D99C0 VA: 0x15D99C0
	private void CheckActiveSkillRepeat(RoomInfo info) { }

	// RVA: 0x15D9EF8 Offset: 0x15D9EF8 VA: 0x15D9EF8
	private void OnRoomRecruitNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15DA0BC Offset: 0x15DA0BC VA: 0x15DA0BC
	private void OnRoomRecruitListNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15DA26C Offset: 0x15DA26C VA: 0x15DA26C
	private void OnRoomStopRecruitNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15DA334 Offset: 0x15DA334 VA: 0x15DA334
	private void OnRoomRecruitGetInfoNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15DA4D0 Offset: 0x15DA4D0 VA: 0x15DA4D0
	private void OnChangeOwnerActiveStatusNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15DB468 Offset: 0x15DB468 VA: 0x15DB468
	private bool IsRecruitRoomInfoChanged(RecruitRoomInfo oldInfo, RecruitRoomInfo newInfo) { }

	// RVA: 0x15DB548 Offset: 0x15DB548 VA: 0x15DB548
	private void OnMsgElitePass(MessageNotify res) { }

	// RVA: 0x15D8AF0 Offset: 0x15D8AF0 VA: 0x15D8AF0
	private void PopupErrWindow(Dictionary<uint, string> errMsgDict, uint errCode, bool cleanAllPopups = true, string extraMsg = "") { }

	// RVA: 0x15DB8B0 Offset: 0x15DB8B0 VA: 0x15DB8B0
	private void OnMsgEsports(MessageNotify res) { }

	// RVA: 0x15DBB6C Offset: 0x15DBB6C VA: 0x15DBB6C
	private void OnMsgFresh(MessageNotify res) { }

	// RVA: 0x15DBDBC Offset: 0x15DBDBC VA: 0x15DBDBC
	private void OnMsgFriend(MessageNotify res) { }

	// RVA: 0x15DD684 Offset: 0x15DD684 VA: 0x15DD684
	private void OnVeteranFriendOnline(MessageNotify msg) { }

	// RVA: 0x15DC42C Offset: 0x15DC42C VA: 0x15DC42C
	private void OnMsgFriend_Remove(uint ret, MessageNotify msg) { }

	// RVA: 0x15DD594 Offset: 0x15DD594 VA: 0x15DD594
	private void OnReceiveIntimacyChange(MessageNotify msg) { }

	// RVA: 0x15DD424 Offset: 0x15DD424 VA: 0x15DD424
	private void OnReceiveRelationshipMsgInfo(MessageNotify msg, EFriend.Proto cmdType) { }

	// RVA: 0x15DC5C8 Offset: 0x15DC5C8 VA: 0x15DC5C8
	private void OnMsgFriend_ConfirmAdd(uint res, MessageNotify msg) { }

	// RVA: 0x15DCB3C Offset: 0x15DCB3C VA: 0x15DCB3C
	private void OnMsgFriend_ConfidantOnline(uint res, MessageNotify msg) { }

	// RVA: 0x15DD864 Offset: 0x15DD864 VA: 0x15DD864
	private void OnMsgFriend_IntimacyOnline(MessageNotify msg) { }

	// RVA: 0x15DCA20 Offset: 0x15DCA20 VA: 0x15DCA20
	private bool ShouldBlockNearbyFriendRequest(uint add_from) { }

	// RVA: 0x15DD960 Offset: 0x15DD960 VA: 0x15DD960
	private void OnMsgLbs(MessageNotify res) { }

	// RVA: 0x15DDCF0 Offset: 0x15DDCF0 VA: 0x15DDCF0
	private void OnMsgGin(MessageNotify res) { }

	// RVA: 0x15DE134 Offset: 0x15DE134 VA: 0x15DE134
	private void OnMsgGooglePlay(MessageNotify res) { }

	// RVA: 0x15DE318 Offset: 0x15DE318 VA: 0x15DE318
	private void OnMsgGroup(MessageNotify res) { }

	// RVA: 0x15DFE94 Offset: 0x15DFE94 VA: 0x15DFE94
	private bool ShouldFilterGroupProtoInGame() { }

	// RVA: 0x15E0064 Offset: 0x15E0064 VA: 0x15E0064
	private static bool IsEssentialGroupProtoForInGame(EGroup.Proto proto) { }

	// RVA: 0x15E01F8 Offset: 0x15E01F8 VA: 0x15E01F8
	private void OnMsgGroup_Create(uint ret, MessageNotify msg) { }

	// RVA: 0x15E2850 Offset: 0x15E2850 VA: 0x15E2850
	private void OnMsgGroup_RefuseNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E207C Offset: 0x15E207C VA: 0x15E207C
	private void OnMsgGroup_LeaveNtf(MessageNotify msg) { }

	// RVA: 0x15E06D0 Offset: 0x15E06D0 VA: 0x15E06D0
	private void OnMsgGroup_InviteNtf(MessageNotify msg) { }

	// RVA: 0x15E1118 Offset: 0x15E1118 VA: 0x15E1118
	private void OnMsgGroup_AcceptJoinNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E6564 Offset: 0x15E6564 VA: 0x15E6564
	private void OnMsgGroup_JoinRequestNtf(MessageNotify msg) { }

	// RVA: 0x15E6DC0 Offset: 0x15E6DC0 VA: 0x15E6DC0
	private void OnMsgGroup_ChangePublic(uint ret, MessageNotify msg) { }

	// RVA: 0x15E6F10 Offset: 0x15E6F10 VA: 0x15E6F10
	private void OnMsgGroup_CSRANKINGBAN(uint ret, MessageNotify msg) { }

	// RVA: 0x15E70A8 Offset: 0x15E70A8 VA: 0x15E70A8
	private void OnMsgGroup_ChangeOptionalMapRes(uint ret, MessageNotify msg) { }

	// RVA: 0x15E7198 Offset: 0x15E7198 VA: 0x15E7198
	private void OnMsgGroup_GroupBanNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E741C Offset: 0x15E741C VA: 0x15E741C
	private void OnMsgGroup_RankingBanNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E7A08 Offset: 0x15E7A08 VA: 0x15E7A08
	private void OnMsgGroup_MigrateGroupNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E7E08 Offset: 0x15E7E08 VA: 0x15E7E08
	private void OnMsg_TransferLeaderNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E76A0 Offset: 0x15E76A0 VA: 0x15E76A0
	private void OnMsgGroup_ReminderNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E77A8 Offset: 0x15E77A8 VA: 0x15E77A8
	private void OnMsgGroup_RemindeeNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E126C Offset: 0x15E126C VA: 0x15E126C
	private void OnMsgGroup_JoinNtf(MessageNotify msg) { }

	// RVA: 0x15E3DA4 Offset: 0x15E3DA4 VA: 0x15E3DA4
	private void OnMsgGroup_Info(MessageNotify msg) { }

	// RVA: 0x15E29A4 Offset: 0x15E29A4 VA: 0x15E29A4
	private void OnMsgGroup_StartNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E31D4 Offset: 0x15E31D4 VA: 0x15E31D4
	private void OnMsgGroup_StopNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E3840 Offset: 0x15E3840 VA: 0x15E3840
	private void OnMsgGroup_DismissNtf(MessageNotify msg) { }

	// RVA: 0x15E576C Offset: 0x15E576C VA: 0x15E576C
	private void OnMsgGroup_ShowEmoteNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E5C40 Offset: 0x15E5C40 VA: 0x15E5C40
	private void OnMsgGroup_ShowPetActionNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E5D94 Offset: 0x15E5D94 VA: 0x15E5D94
	private void OnMsgGroup_ShowAntiAddiction(uint ret, MessageNotify msg) { }

	// RVA: 0x15E61D4 Offset: 0x15E61D4 VA: 0x15E61D4
	private void OnMsgGroup_ShowTeamMateCheating(uint ret, MessageNotify msg) { }

	// RVA: 0x15D0628 Offset: 0x15D0628 VA: 0x15D0628
	private void OnDisconnected_User() { }

	// RVA: 0x15D06D8 Offset: 0x15D06D8 VA: 0x15D06D8
	private void OnDisconnected_Group() { }

	// RVA: 0x15E41B0 Offset: 0x15E41B0 VA: 0x15E41B0
	private void OnMsgGroup_ReadyNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E4E5C Offset: 0x15E4E5C VA: 0x15E4E5C
	private void OnMsgGroup_ChangeNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15EBF64 Offset: 0x15EBF64 VA: 0x15EBF64
	private bool CheckCSRankSpecialMatch(uint gamemode, uint matchmode, uint event_id) { }

	// RVA: 0x15E4644 Offset: 0x15E4644 VA: 0x15E4644
	private void OnMsgGroup_StartRoomMatchMakingNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E49C8 Offset: 0x15E49C8 VA: 0x15E49C8
	private void OnMsgGroup_StopRoomMatchMakingNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E5674 Offset: 0x15E5674 VA: 0x15E5674
	private void OnMsgGroup_ChangeMapNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E00E4 Offset: 0x15E00E4 VA: 0x15E00E4
	private void UpdateGroupInfo(GroupInfo resData, bool isNew = false, bool force = true, bool fromRematchMerge = false) { }

	// RVA: 0x15E6400 Offset: 0x15E6400 VA: 0x15E6400
	private void OnMsgGroup_GetGroupCodeNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E6CC4 Offset: 0x15E6CC4 VA: 0x15E6CC4
	private void OnChangeAvailableMapsNtf(MessageNotify msg) { }

	// RVA: 0x15E823C Offset: 0x15E823C VA: 0x15E823C
	private void OnGroupQuickMatchRankLimit(uint ret, MessageNotify msg) { }

	// RVA: 0x15E8370 Offset: 0x15E8370 VA: 0x15E8370
	private void OnGroupQuickMatchCreditPunish(uint ret, MessageNotify msg) { }

	// RVA: 0x15E84A4 Offset: 0x15E84A4 VA: 0x15E84A4
	private void OnGroupReserveShowNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E8738 Offset: 0x15E8738 VA: 0x15E8738
	private void OnGroupGetRecruitListNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E88E8 Offset: 0x15E88E8 VA: 0x15E88E8
	private void OnGroupRecruitInfoNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E8BBC Offset: 0x15E8BBC VA: 0x15E8BBC
	private void OnGroupStopRecruitNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E8CA4 Offset: 0x15E8CA4 VA: 0x15E8CA4
	private void OnAccountRecruitBannedNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E8D94 Offset: 0x15E8D94 VA: 0x15E8D94
	private void OnGroupRecruitRemovedNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15EBC08 Offset: 0x15EBC08 VA: 0x15EBC08
	private void OnGroupNewbieRecruitTeamNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15E8F94 Offset: 0x15E8F94 VA: 0x15E8F94
	private void OnGroupModifyHippoEquipNtf(MessageNotify msg) { }

	// RVA: 0x15E9324 Offset: 0x15E9324 VA: 0x15E9324
	private void OnMsgApplySetShareNtf(MessageNotify msg) { }

	// RVA: 0x15E9674 Offset: 0x15E9674 VA: 0x15E9674
	private void OnMsgApproveSetShareApplyNtf(MessageNotify msg) { }

	// RVA: 0x15E9B9C Offset: 0x15E9B9C VA: 0x15E9B9C
	private void OnMsgOfferSetShareNtf(MessageNotify msg) { }

	// RVA: 0x15E9F10 Offset: 0x15E9F10 VA: 0x15E9F10
	private void OnMsgAcceptSetShareOfferNtf(MessageNotify msg) { }

	// RVA: 0x15EA438 Offset: 0x15EA438 VA: 0x15EA438
	private void OnMsgTakeOffSetShareNtf(MessageNotify msg) { }

	// RVA: 0x15EA720 Offset: 0x15EA720 VA: 0x15EA720
	private void OnMsgGroupMemberLimitNtf(MessageNotify msg) { }

	// RVA: 0x15EA7E4 Offset: 0x15EA7E4 VA: 0x15EA7E4
	private void OnMsgGroup_ShowTransformNTF(MessageNotify msg) { }

	// RVA: 0x15EAAC4 Offset: 0x15EAAC4 VA: 0x15EAAC4
	private void OnGroupMergeNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15EB868 Offset: 0x15EB868 VA: 0x15EB868
	private void OnGroupMergeSuccessNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15EBB0C Offset: 0x15EBB0C VA: 0x15EBB0C
	private void OnGroupChangeDisPlayNtf(MessageNotify msg) { }

	// RVA: 0x15EBD0C Offset: 0x15EBD0C VA: 0x15EBD0C
	private void OnGroupJoinHackerGroupNtf(MessageNotify msg) { }

	// RVA: 0x15EA96C Offset: 0x15EA96C VA: 0x15EA96C
	private void OnGroupLonewolfPlayerLogoutGameserverNtf(MessageNotify msg) { }

	// RVA: 0x15EC02C Offset: 0x15EC02C VA: 0x15EC02C
	private void OnRematchStartQuickMatchNtf() { }

	// RVA: 0x15EBE48 Offset: 0x15EBE48 VA: 0x15EBE48
	private bool ShouldBlockNearbyGroupInvite(EGroup.InviteeType target_type) { }

	// RVA: 0x15EC7C4 Offset: 0x15EC7C4 VA: 0x15EC7C4
	private void OnMsgHippo(MessageNotify res) { }

	// RVA: 0x15ECAE0 Offset: 0x15ECAE0 VA: 0x15ECAE0
	private void OnMsgInventory(MessageNotify res) { }

	// RVA: 0x15EDAAC Offset: 0x15EDAAC VA: 0x15EDAAC
	private void OnMsgLimitedEvent(MessageNotify res) { }

	// RVA: 0x15EDE48 Offset: 0x15EDE48 VA: 0x15EDE48
	private void OnMsgMail(MessageNotify res) { }

	// RVA: 0x15EE13C Offset: 0x15EE13C VA: 0x15EE13C
	private void OnMsgMatchMaking(MessageNotify res) { }

	// RVA: 0x15F1AF4 Offset: 0x15F1AF4 VA: 0x15F1AF4
	private void OnMsgMatchMakingCdtHackerNtf(MessageNotify msg) { }

	// RVA: 0x15F1524 Offset: 0x15F1524 VA: 0x15F1524
	private void OnMsgMatchMakingRankingBannedNtf(MessageNotify msg) { }

	// RVA: 0x15F1854 Offset: 0x15F1854 VA: 0x15F1854
	private void OnMsgMatchMakingTeammateRankingBannedNtf(MessageNotify msg) { }

	// RVA: 0x15F1348 Offset: 0x15F1348 VA: 0x15F1348
	private void OnMsgMatchMakingStopNtf(MessageNotify msg) { }

	// RVA: 0x15F0ACC Offset: 0x15F0ACC VA: 0x15F0ACC
	private void OnMsgMatchMakingStartNtf(MessageNotify msg) { }

	// RVA: 0x15F0D2C Offset: 0x15F0D2C VA: 0x15F0D2C
	private void OnMsgAdminAbuseMatchMakingStartNtf(MessageNotify msg) { }

	// RVA: 0x15F1D88 Offset: 0x15F1D88 VA: 0x15F1D88
	private void OnMsgGetMatchMakingInfoNtf(MessageNotify msg) { }

	// RVA: 0x15F1FB4 Offset: 0x15F1FB4 VA: 0x15F1FB4
	private void OnMsgGetSocialPlayerReachMaxCntNtf(MessageNotify msg) { }

	// RVA: 0x15F2298 Offset: 0x15F2298 VA: 0x15F2298
	private void OnMsgGetRefuseSocialInviteNTF(MessageNotify msg) { }

	// RVA: 0x15F2490 Offset: 0x15F2490 VA: 0x15F2490
	private void OnMsgGetInviteSocialNtf(MessageNotify msg) { }

	// RVA: 0x15F2628 Offset: 0x15F2628 VA: 0x15F2628
	private void OnMsgGetRetMapVersionNtf(MessageNotify msg) { }

	// RVA: 0x15F2724 Offset: 0x15F2724 VA: 0x15F2724
	private void OnMsgUpdateUGCSocialURLNtf(MessageNotify msg) { }

	// RVA: 0x15EFDB8 Offset: 0x15EFDB8 VA: 0x15EFDB8
	private void OnMsgMatchMakingSussNtf(MessageNotify msg) { }

	// RVA: 0x15F3118 Offset: 0x15F3118 VA: 0x15F3118
	private void OnMatchSuccessLoading(uint ret, MatchmakingSussNtf resData, string outAddr, int outPort) { }

	// RVA: 0x15F0F84 Offset: 0x15F0F84 VA: 0x15F0F84
	private void OnMsgGameOpeningInfoNtf(MessageNotify msg) { }

	// RVA: 0x15F1080 Offset: 0x15F1080 VA: 0x15F1080
	private void OnMsgGameAntiAddicTionNtf(MessageNotify msg) { }

	// RVA: 0x15D0788 Offset: 0x15D0788 VA: 0x15D0788
	private void OnDisconnected_MatchMaking() { }

	// RVA: 0x15F31F0 Offset: 0x15F31F0 VA: 0x15F31F0
	private void OnMsgGameServerManager(MessageNotify res) { }

	// RVA: 0x15F3274 Offset: 0x15F3274 VA: 0x15F3274
	private void OnMsgGSMDebugSussNtf(uint ret, MessageNotify msg) { }

	// RVA: 0x15F3A74 Offset: 0x15F3A74 VA: 0x15F3A74
	private void OnMsgMatchStats(MessageNotify res) { }

	// RVA: 0x15F3E74 Offset: 0x15F3E74 VA: 0x15F3E74
	private EAntiAddiction.TotalTimeBanMode IntConvertToEnum(int i) { }

	// RVA: 0x15F408C Offset: 0x15F408C VA: 0x15F408C
	private void OnMsgAntiaddiction(MessageNotify res) { }

	// RVA: 0x15F4364 Offset: 0x15F4364 VA: 0x15F4364
	private void OnMsgAntiAddictionHintNtf(MessageNotify res) { }

	// RVA: 0x15F5020 Offset: 0x15F5020 VA: 0x15F5020
	private void OnMsgAntiChildUnbindNtf(MessageNotify res) { }

	// RVA: 0x15F511C Offset: 0x15F511C VA: 0x15F511C
	private void OnMsgAntiGuardianUnbindNtf(MessageNotify res) { }

	// RVA: 0x15F5218 Offset: 0x15F5218 VA: 0x15F5218
	private void OnMsgAntiGuardianAcceptApplyNtf(MessageNotify res) { }

	// RVA: 0x15F5314 Offset: 0x15F5314 VA: 0x15F5314
	private void OnMsgAntiGuardianRefuseApplyNtf(MessageNotify res) { }

	// RVA: 0x15F5410 Offset: 0x15F5410 VA: 0x15F5410
	private void OnMsgAntiAddictionParentalControlNtf(MessageNotify res) { }

	// RVA: 0x15F550C Offset: 0x15F550C VA: 0x15F550C
	private void OnMsgAntiChildApplyBindNtf(MessageNotify res) { }

	// RVA: 0x15F5608 Offset: 0x15F5608 VA: 0x15F5608
	private void OnMsgAntiChildCancelApplyBindNtf(MessageNotify res) { }

	// RVA: 0x15F5704 Offset: 0x15F5704 VA: 0x15F5704
	private void OnMsgAntiAddictionUnbindResetNtf(MessageNotify res) { }

	// RVA: 0x15F5800 Offset: 0x15F5800 VA: 0x15F5800
	private void OnMsgModeStats(MessageNotify res) { }

	// RVA: 0x15F59D8 Offset: 0x15F59D8 VA: 0x15F59D8
	private void OnMsgOccupation(MessageNotify res) { }

	// RVA: 0x15F5B6C Offset: 0x15F5B6C VA: 0x15F5B6C
	private void OnOccupationUpdateNTF(OccupationUpdateNtf data) { }

	// RVA: 0x15F5F08 Offset: 0x15F5F08 VA: 0x15F5F08
	private void OnMsgPetExpChange(MessageNotify res) { }

	// RVA: 0x15F6014 Offset: 0x15F6014 VA: 0x15F6014
	private void OnMsgPresence(MessageNotify res) { }

	// RVA: 0x15F61B0 Offset: 0x15F61B0 VA: 0x15F61B0
	private void OnTCPPresnceListNtf(MessageNotify msg) { }

	// RVA: 0x15F62B0 Offset: 0x15F62B0 VA: 0x15F62B0
	private void OnTCPChangeSocialStatusNtf(MessageNotify msg) { }

	// RVA: 0x15F63B0 Offset: 0x15F63B0 VA: 0x15F63B0
	private void OnMsgPrime(MessageNotify res) { }

	// RVA: 0x15F6594 Offset: 0x15F6594 VA: 0x15F6594
	private void OnMsgCredit(MessageNotify res) { }

	// RVA: 0x15F6C34 Offset: 0x15F6C34 VA: 0x15F6C34
	private void OnMsgReconnection(MessageNotify res) { }

	// RVA: 0x15F71CC Offset: 0x15F71CC VA: 0x15F71CC
	private void OnMsgHasLatestGameInfo(uint ret, MessageNotify msg) { }

	// RVA: 0x15F7648 Offset: 0x15F7648 VA: 0x15F7648
	private void OnMsgHasLatestRoomInfo(uint ret, MessageNotify msg) { }

	// RVA: 0x15F7AC0 Offset: 0x15F7AC0 VA: 0x15F7AC0
	private void OnMsgHasLatestGroupInfo(uint ret, MessageNotify msg) { }

	// RVA: 0x15F7CE8 Offset: 0x15F7CE8 VA: 0x15F7CE8
	private void OnMsgRelayMart(MessageNotify res) { }

	// RVA: 0x15F7F34 Offset: 0x15F7F34 VA: 0x15F7F34
	private void OnMsgRematch(MessageNotify res) { }

	// RVA: 0x15F8A88 Offset: 0x15F8A88 VA: 0x15F8A88
	private void OnMsgSharedGacha(MessageNotify res) { }

	// RVA: 0x15F8DD0 Offset: 0x15F8DD0 VA: 0x15F8DD0
	private void OnMsgSocialHall(MessageNotify res) { }

	// RVA: 0x15F9290 Offset: 0x15F9290 VA: 0x15F9290
	private void OnMsgStore(MessageNotify res) { }

	// RVA: 0x15F98B0 Offset: 0x15F98B0 VA: 0x15F98B0
	private void OnMsgTeamTopUp(MessageNotify res) { }

	// RVA: 0x15F9C7C Offset: 0x15F9C7C VA: 0x15F9C7C
	private void OnMsgUpdateUser(MessageNotify res) { }

	// RVA: 0x15FA1F4 Offset: 0x15FA1F4 VA: 0x15FA1F4
	private void OnMsgVIPCard(MessageNotify res) { }

	// RVA: 0x15FA42C Offset: 0x15FA42C VA: 0x15FA42C
	private void OnMsgWeaponPower(MessageNotify res) { }

	// RVA: 0x15FA688 Offset: 0x15FA688 VA: 0x15FA688
	private void OnMsgWorkShop(MessageNotify res) { }

	// RVA: 0x15FACD8 Offset: 0x15FACD8 VA: 0x15FACD8
	private static void .cctor() { }

	// RVA: 0x15FC4B0 Offset: 0x15FC4B0 VA: 0x15FC4B0
	public EServiceHandler <>iFixBaseProxy_GetServiceHandlerName() { }

	// RVA: 0x15FC4B8 Offset: 0x15FC4B8 VA: 0x15FC4B8
	public void <>iFixBaseProxy_OnConnected(bool P0) { }

	// RVA: 0x15FC4C0 Offset: 0x15FC4C0 VA: 0x15FC4C0
	public void <>iFixBaseProxy_OnDisconnected(EAccount.Proto P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct FreatureCache // TypeDefIndex: 14402
{

	// Fields
	public string feature_name; // 0x0
	public byte[] feature_data; // 0x8
	public uint data_len; // 0x10
	public uint data_crc; // 0x14
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14403
{

	// Fields
	public static readonly LobbyServiceConnectionHandler.<>c <>9; // 0x0
	public static Action <>9__14_0; // 0x8
	public static Action <>9__24_0; // 0x10
	public static Predicate<RoomPlayerInfo> <>9__24_1; // 0x18
	public static Converter<ulong, string> <>9__24_2; // 0x20
	public static Converter<ulong, string> <>9__24_3; // 0x28
	public static Predicate<GroupMemberInfo> <>9__78_0; // 0x30
	public static Predicate<GroupMemberInfo> <>9__115_0; // 0x38
	public static Comparison<OccupationUpdateInfo> <>9__160_0; // 0x40
	public static Comparison<OccupationUpdateInfo> <>9__160_1; // 0x48

	// Methods

	// RVA: 0x16239C4 Offset: 0x16239C4 VA: 0x16239C4
	private static void .cctor() { }

	// RVA: 0x1623A28 Offset: 0x1623A28 VA: 0x1623A28
	public void .ctor() { }

	// RVA: 0x1623A30 Offset: 0x1623A30 VA: 0x1623A30
	internal void <OnLightFeatureNtf>b__14_0() { }

	// RVA: 0x1623B7C Offset: 0x1623B7C VA: 0x1623B7C
	internal void <OnMsgCustomRoom>b__24_0() { }

	// RVA: 0x1623C14 Offset: 0x1623C14 VA: 0x1623C14
	internal bool <OnMsgCustomRoom>b__24_1(RoomPlayerInfo a) { }

	// RVA: 0x1623C9C Offset: 0x1623C9C VA: 0x1623C9C
	internal string <OnMsgCustomRoom>b__24_2(ulong e) { }

	// RVA: 0x1623CC4 Offset: 0x1623CC4 VA: 0x1623CC4
	internal string <OnMsgCustomRoom>b__24_3(ulong i) { }

	// RVA: 0x1623CEC Offset: 0x1623CEC VA: 0x1623CEC
	internal bool <OnMsgGroup_JoinNtf>b__78_0(GroupMemberInfo m) { }

	// RVA: 0x1623D60 Offset: 0x1623D60 VA: 0x1623D60
	internal bool <OnGroupMergeNtf>b__115_0(GroupMemberInfo m) { }

	// RVA: 0x1623DD4 Offset: 0x1623DD4 VA: 0x1623DD4
	internal int <OnOccupationUpdateNTF>b__160_0(OccupationUpdateInfo a, OccupationUpdateInfo b) { }

	// RVA: 0x1623DFC Offset: 0x1623DFC VA: 0x1623DFC
	internal int <OnOccupationUpdateNTF>b__160_1(OccupationUpdateInfo a, OccupationUpdateInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 14404
{

	// Fields
	public GroupMemberInfo member; // 0x10

	// Methods

	// RVA: 0x1623E24 Offset: 0x1623E24 VA: 0x1623E24
	public void .ctor() { }

	// RVA: 0x1623E2C Offset: 0x1623E2C VA: 0x1623E2C
	internal bool <OnGroupModifyHippoEquipNtf>b__0(GroupMemberInfo mem) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass115_0 // TypeDefIndex: 14405
{

	// Fields
	public GroupMemberInfo memberNew; // 0x10

	// Methods

	// RVA: 0x1623E5C Offset: 0x1623E5C VA: 0x1623E5C
	public void .ctor() { }

	// RVA: 0x1623E64 Offset: 0x1623E64 VA: 0x1623E64
	internal bool <OnGroupMergeNtf>b__1(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass126_0 // TypeDefIndex: 14406
{

	// Fields
	public LobbyServiceConnectionHandler <>4__this; // 0x10
	public MessageNotify res; // 0x18

	// Methods

	// RVA: 0x1623E94 Offset: 0x1623E94 VA: 0x1623E94
	public void .ctor() { }

	// RVA: 0x1623E9C Offset: 0x1623E9C VA: 0x1623E9C
	internal void <OnMsgMatchMaking>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 14407
{

	// Fields
	public UGCSimpleDownloadTask resDownloadTask; // 0x10
	public UIModelMapOpeningInfo modelMap; // 0x18

	// Methods

	// RVA: 0x1623F98 Offset: 0x1623F98 VA: 0x1623F98
	public void .ctor() { }

	// RVA: 0x1623FA0 Offset: 0x1623FA0 VA: 0x1623FA0
	internal void <OnMsgUpdateUGCSocialURLNtf>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass169_0 // TypeDefIndex: 14408
{

	// Fields
	public RoomInfo resData; // 0x10

	// Methods

	// RVA: 0x1624080 Offset: 0x1624080 VA: 0x1624080
	public void .ctor() { }

	// RVA: 0x1624088 Offset: 0x1624088 VA: 0x1624088
	internal void <OnMsgHasLatestRoomInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 14409
{

	// Fields
	public CreditScoreCheckNtf resData; // 0x10
	public int i; // 0x18
	public Predicate<GroupMemberInfo> <>9__4; // 0x20

	// Methods

	// RVA: 0x16242CC Offset: 0x16242CC VA: 0x16242CC
	public void .ctor() { }

	// RVA: 0x16242D4 Offset: 0x16242D4 VA: 0x16242D4
	internal bool <OnMsgCustomRoom>b__4(GroupMemberInfo value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 14410
{

	// Fields
	public LobbyServiceConnectionHandler <>4__this; // 0x10
	public MatchmakingSussNtf resData; // 0x18
	public string outAddr; // 0x20
	public int outPort; // 0x28

	// Methods

	// RVA: 0x1624324 Offset: 0x1624324 VA: 0x1624324
	public void .ctor() { }

	// RVA: 0x162432C Offset: 0x162432C VA: 0x162432C
	internal void <OnRoomMatchSuccessLoading>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 14411
{

	// Fields
	public VeteranFriendOnlineNtf resData; // 0x10

	// Methods

	// RVA: 0x1624354 Offset: 0x1624354 VA: 0x1624354
	public void .ctor() { }

	// RVA: 0x162435C Offset: 0x162435C VA: 0x162435C
	internal void <OnVeteranFriendOnline>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 14412
{

	// Fields
	public RelatedFriendOnlineNtf resData; // 0x10

	// Methods

	// RVA: 0x162444C Offset: 0x162444C VA: 0x162444C
	public void .ctor() { }

	// RVA: 0x1624454 Offset: 0x1624454 VA: 0x1624454
	internal bool <OnMsgFriend_ConfidantOnline>b__0(LeaderBoardInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 14413
{

	// Fields
	public GroupMemberInfo memberNew; // 0x10

	// Methods

	// RVA: 0x1624484 Offset: 0x1624484 VA: 0x1624484
	public void .ctor() { }

	// RVA: 0x162448C Offset: 0x162448C VA: 0x162448C
	internal bool <OnMsgGroup_JoinNtf>b__1(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass80_0 // TypeDefIndex: 14414
{

	// Fields
	public ulong myId; // 0x10

	// Methods

	// RVA: 0x16244BC Offset: 0x16244BC VA: 0x16244BC
	public void .ctor() { }

	// RVA: 0x16244C4 Offset: 0x16244C4 VA: 0x16244C4
	internal bool <OnMsgGroup_StartNtf>b__0(GroupMemberInfo mem) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 14415
{

	// Fields
	public ShowEmoteNtf resData; // 0x10

	// Methods

	// RVA: 0x16244E8 Offset: 0x16244E8 VA: 0x16244E8
	public void .ctor() { }

	// RVA: 0x16244F0 Offset: 0x16244F0 VA: 0x16244F0
	internal bool <OnMsgGroup_ShowEmoteNtf>b__0(GroupMemberInfo x) { }
}
