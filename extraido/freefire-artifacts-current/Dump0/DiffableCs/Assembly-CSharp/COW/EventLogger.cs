// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class EventLogger // TypeDefIndex: 13482
{

	// Fields
	public const string EVENT_TYPE_MAGIC_VOICE_INIT = "EventTypeMagicVoiceInit";
	public const string EVENT_TYPE_DISCONNECTFROMNETWORK = "EventTypeDisconnectFromNetwork";
	public const string EVENT_TYPE_GAME_LAG = "EventTypeGameLag";
	public const string EVENT_TYPE_SHARE = "EventTypeShare";
	public const string EVENT_TYPE_CUSTOM_ROOM_PRESET_SAVE = "EventTypeCustomRoomPresetSave";
	public const string EVENT_TYPE_UGC_SHARE = "EventTypeUGCShare";
	public const string EVENT_TYPE_SHARE_CHAT = "EventTypeShareChat";
	public const string EVENT_TYPE_IAP_RESULT = "EventTypeIAPResult";
	public const string EVENT_TYPE_SPLASHBANNER_GOTO = "EventTypeSplashBannerGoto";
	public const string EVENT_TYPE_NEWBIE_SPLASHBANNER_GOTO = "EventTypeNewbieSplashBannerGoto";
	public const string EVENT_TYPE_ANNIVERSARY_SPLASHBANNER_GOTO = "EventTypeLimitEventSplashBanner";
	public const string EVENT_TYPE_OBSERVER_LOG = "EventTypeObserverLog";
	public const string EVENT_TYPE_REPORT_CHEAT = "EventTypeReport";
	public const string EVENT_TYPE_GACHA_REWARDPOOL_OPEN = "EventTypeOpenRewardPoolCount";
	public const string EVENT_TYPE_LIMIT_LOTTERY_DEFAULT_REMOVE = "EventTypeLimitLotteryDefaultRemove";
	public const string EVENT_TYPE_GIFT_RECEIVE = "EventTypeGiftReceive";
	public const string EVENT_TYPE_CHAT = "EventTypeChat";
	public const string EVENT_TYPE_WHISPER_CHAT = "EventTypeWhisperChat";
	public const string EVENT_TYPE_BILLBOARD = "EventTypeBillboard";
	public const string EVENT_TYPE_IAP_BUNDLE_PAYMENT = "EventTypeIAPBundlePayment";
	public const string EVENT_TYPE_SCAN_IAP_INVENTORY_RESULT = "EventTypeScanIAPInventoryResult";
	public const string EVENT_TYPE_ANDROID_APPLICATION_DETECTION = "EventTypeAndroidApplicationDetection";
	public const string EVENT_TYPE_ENTER_GAME = "EventTypeEnterGame";
	public const string EVENT_TYPE_LEAVE_GAME = "EventTypeLeaveGame";
	public const string EVENT_TYPE_LEAVE_SCENEEDIT_GAME = "EventTypeLeaveSceneEditGame";
	public const string EVENT_TYPE_END_GAME = "EventTypeEndGame";
	public const string EVENT_TYPE_COMPLETE_GAME = "EventTypeCompleteGame";
	public const string EVENT_TYPE_HIGH_FRAME_SWITCH = "EventTypeHighFrameSwitch";
	public const string EVENT_TYPE_GETAVATAR_BUNDLE = "EventTypeGetAvatarBundleClick";
	public const string EVENT_TYPE_FFAnti = "EventTypeFFAnti";
	public const string EVENT_TYPE_BACK_MALL_COUNT = "EventTypeBackMallCount";
	public const string EVENT_TYPE_INGAME_TIPS = "EventTypeIngameTips";
	public const string EVENT_TYPE_CONNECT_NOTI_FAIL = "EventTypeConnectNotiFail";
	public const string EVENT_TYPE_LOGIN_FAIL = "EventTypeLoginFail";
	public const string EVENT_TYPE_SETTING_DOWNLOAD = "EventTypeClientSettingDownloadInfo";
	public const string EVENT_TYPE_SETTING_UPLOAD = "EventTypeClientSettingUploadInfo";
	public const string EVENT_TYPE_FIRST_LAUNCH_LOCAL_SETTING = "EventTypeFirstLaunchLocalSetting";
	public const string EVENT_TYPE_HUD_SETTING_INFO = "EventTypeHUDSettingInfo";
	public const string EVENT_TYPE_BASIC_SETTING = "EventTypeClientBasicSettingChange";
	public const string EVENT_TYPE_MAX_SETTING = "EventTypeClientMaxSettingChange";
	public const string EVENT_TYPE_OPERATION_SETTING = "EventTypeClientOperationSettingChange";
	public const string EVENT_TYPE_CHAMPIONSHIPCLIKC = "EventTypeChampionshipClick";
	public const string EVENT_TYPE_ENTER_WAITING_ISLAND = "EventTypeEnterWaitingIsland";
	public const string EVENT_TYPE_LEAVE_WAITING_ISLAND = "EventTypeLeaveWaitingIsland";
	public const string EVENT_TYPE_CLIENT_CLICK = "EventTypeClientClick";
	public const string EVENT_TYPE_PERSONAL_INFO_CLICK = "EventTypePersonalInfoClick";
	public const string EVENT_TYPE_SOCIAL_MEDIA_BIND_GOTO = "EventTypeSocialMediaBindGoto";
	public const string EVENT_TYPE_SOCIAL_MEDIA_BIND = "EventTypeSocialMediaBind";
	public const string EVENT_TYPE_NAVIGATION_BATCH = "EventTypeNavigateBatch";
	public const string EVENT_TYPE_UGCPLATFORM_NAVIGATION_BATCH = "EventTypeUGCPlatformNavigateBatch";
	public const string EVENT_TYPE_CLIENTSETTING = "EventTypeClientSetting";
	public const string EVENT_TYPE_REJECT_JOIN_GROUP = "EventTypeRejectJoinGroup";
	public const string EVENT_TYPE_REJECT_GROUP_INVITE = "EventTypeRejectGroupInvite";
	public const string EVENT_TYPE_GROUP_INVITE_WITHIN_CLIENT = "EventTypeGroupInviteWithinClient";
	public const string EVENT_TYPE_DEFAULT_MUSIC_CLICK = "EventTypeDefaultMusicClick";
	public const string EVENT_TYPE_RESERVATION_SENT = "EventTypeReservationSent";
	public const string EVENT_TYPE_RESERVATION_REPLY = "EventTypeReservationReply";
	public const string EVENT_TYPE_RESERVATION_CONFIRM = "EventTypeReservationConfirm";
	public const string EVENT_TYPE_RESERVATION_RESULT = "EventTypeReservationResult";
	public const string EVENT_TYPE_MALL_CLICK = "EventTypeShopClick";
	public const string EVENT_TYPE_BANNER_CLICK = "EventTypeBannerClick";
	public const string EVENT_TYPE_LIMITED_EVENT_SHARE = "EventTypeLimitedEventShare";
	public const string EVENT_TYPE_NAVI_PAGE_VIEW_TIME = "EventTypeNaviPageViewTime";
	public const string EVENT_TYPE_TRAINING_CENTER_ENTER = "EventTypeTrainingCenterEnter";
	public const string EVENT_TYPE_PROFILEPAGE_VIEW_TIME = "EventTypeProfilePageViewTime";
	public const string EVENT_TYPE_BOOYAH_EMOTE_EQUIP = "EventTypeBooyahEmoteEquip";
	public const string EVENT_TYPE_BOOYAH_EMOTE_PLAY = "EventTypeBooyahEmotePlay";
	public const string EVENT_TYPE_BIGEVENTSPLASH_PUSH = "EventTypeBigEventSplashPush";
	public const string EVENT_TYPE_BIGEVENTTEMPLATE_SPLASH_PUSH = "EventTypeBigEventTemplateSplashPush";
	public const string EVENT_TYPE_BROADCAST_TYPE_CNT = "EventTypeBroadCastTypeCnt";
	public const string EVENT_TYPE_CLOSE_UP_SHARE = "EventTypeCloseUpShare";
	public const string EVENT_TYPE_CLIENT_SETTING_CHANGE = "EventTypeClientSettingChange";
	public const string EVENT_TYPE_LIVE_PROTECT_SETTING_CHANGE = "EventTypeLiveProtectSettingChange";
	public const string EVENT_TYPE_FRIEND_RECOMMEND = "EventTypeFriendRecommend";
	public const string EVENT_TYPE_BR_DEADINFO = "EventTypeBRDeadInfo";
	public const string EVENT_TYPE_SYSTEM_SCREENSHOT = "EventTypeSystemScreenShot";
	public const string EVENT_TYPE_MVPINFO = "EventTypeMVPInfo";
	public const string EVENT_TYPE_BIGBANNERGOTO = "EventTypeBigBannerGoto";
	public const string EVENT_TYPE_CSCUP_LOBBYRESULT = "EventTypeCupLobbyResult";
	public const string EVENT_TYPE_REGISTER_INTITLE = "EventTypeRegisterIntitle";
	public const string EVENT_TYPE_WORKSHOP_SCENEEDIT = "EventTypeWorkshopSceneEdit";
	public const string EVENT_TYPE_UGC_CUSTOM_MODE_MAP_CONTENT = "EventTypeUGCCustomModeMapContent";
	public const string EVENT_TYPE_CDN_TRANSFER_TRAFFICMONITOR = "EventTypeCDNTransferTrafficMonitor";
	public const string EVENT_TYPE_GUIDEWAR_CABINPANEL_VIEWTIME = "EventTypeGuildWarCabinPanelViewTime";
	public const string EVENT_TYPE_AutoPopupWindowCtrl = "EventTypeAutoPopupWindowCtrl";
	public const string EVENT_TYPE_SPLASHBANNERPOPUP = "EventTypeSplashBannerPopup";
	public const string EVENT_TYPE_NEWBIE_SPLASHBANNERPOPUP = "EventTypeNewbieSplashBannerPopup";
	public const string EVENT_TYPE_GUILDWAR_SPLASHBANNERPOPUP = "EventTypeGuildWarSplashBannerPopup";
	public const string EVENT_TYPE_GUIDE_TRIGGER = "EventTypeGuideTrigger";
	public const string EVENT_TYPE_CS_GUIDE_TRIGGER = "EventTypeCSGuideTrigger";
	public const string EVENT_TYPE_GUIDE_CLOSE_INFO = "EventTypeGuideCloseInfo";
	public const string EVENT_TYPE_CUSTOMROOM_VOICECHAT = "EventTypeCustomRoomVoiceChat";
	public const string EVENT_TYPE_ROOM_STATUS_CHANGE = "EventTypeRoomStatusChange";
	public const string EVENT_TYPE_OPTIONAL_BUNDLE_DOWNLOAD = "EventTypeOptionalBundleDownload";
	public const string EVENT_TYPE_OPTIONAL_BUNDLE_DELETE = "EventTypeOptionalBundleDelete";
	public const string EVENT_TYPE_BUNDLE_NOT_READY_BLOCK = "EventTypeBundleNotReadyBlock";
	public const string EVENT_TYPE_TEAM_DOWNLOAD = "EventTypeTeamDownload";
	public const string EVENT_TYPE_HUD_SETTING_CHANGE = "EventTypeHUDSettingChange";
	public const string EVENT_TYPE_VEHICLE_HUD_SETTING_CHANGE = "EventTypeVehicleHUDSettingChange";
	public const string EVENT_TYPE_BRTUTORIAL_FORCEGUIDETRIGGER = "EventTypeBRTutorialForceGuideTrigger";
	public const string EVENT_TYPE_BRTUTORIAL_GOAL = "EventTypeBRTutorialGoal";
	public const string EVENT_TYPE_NEWBIE_MATCHMAKINGINFO = "EventTypeNewbieMatchMakingInfo";
	public const string EVENT_TYPE_NEWBIE_MATCHMAKING_CANCELINFO = "EventTypeNewbieMatchMakingCancelInfo";
	public const string EVENT_TYPE_TABVIEWTIME = "EventTypeNaviTabViewTime";
	public const string EVENT_TYPE_HACK_CLIENT_FIX = "EventTypeHackClientFix";
	public const string EVENT_TYPE_IFIX_CONTENT_CHECK_INFO = "EventTypeIFixContentCheckInfo";
	public const string EVENT_TYPE_UGC_IMPORT_PROJECT_REVIEW = "EventTypeUGCImportProjectReview";
	public const string EVENT_TYPE_MAX_LOBBY_YARD = "EventTypeMaxLobbyYard";
	public const string EVENT_TYPE_TRAINING_LOCAL_GAME = "EventTypeTrainingLocalGame";
	public const string EVENT_TYPE_WEREWOLVES_GAME = "EventTypeWereWolvesGame";
	public const string EVENT_TYPE_LOCAL_NOTIFICATION_STATS = "EventTypeLocalNotificationStats";
	public const string EVENT_TYPE_REMOTE_NOTIFICATION = "EventTypeRemoteNotification";
	public const string EVENT_TYPE_FCM_RMT_NTF_RECV = "EventTypeFcmRmtNtfRecv";
	public const string EVENT_TYPE_EVENT_PUSH_LINK_RETURN = "EventTypeEventPushLinkReturn";
	public const string EVENT_TYPE_REPLAY_SETTING = "EventTypeReplaySetting";
	public const string EVENT_TYPE_RECRUIT_QUICK_SWITCH_TEAM = "EventTypeRecruitQuickSwitchTeam";
	public const string EVENT_TYPE_REPLAY_SAVE_STATS = "EventTypeReplaySaveStats";
	public const string EVENT_TYPE_HIGHLIGHTS_TRIGGER = "EventTypeHighlightsTrigger";
	public const string EVENT_TYPE_REPLAY_SAVE_INFO = "EventTypeReplaySaveInfo";
	public const string EVENT_TYPE_REPLAY_PLAY_INFO = "EventTypeReplayPlayInfo";
	public const string EVENT_TYPE_REPLAY_HIGHLIGH_FILTER_SETTING = "EventTypeHighLightFilterSetting";
	public const string EVENT_TYPE_BR_TACTICAL_REVIEW = "EventTypeBRTacticalReview";
	public const string EVENT_TYPE_AUTO_PICKUP_CHANGE = "EventTypeAutoPickSettingChange";
	public const string EVENT_TYPE_FORCE_TUTORIAL_INFO = "EventTypeForceGuideProcedureInfo";
	public const string EVENT_TYPE_FORCE_TUTORIAL_ENTER = "EventTypeForceGuideEnter";
	public const string EVENT_TYPE_FORCE_TUTORIAL_PHASE = "EventTypeForceGuidePhaseInfo";
	public const string EVENT_TYPE_FORCE_TUTORIAL_FPSINFO = "EventTypeForceGuideFpsInfo";
	public const string EVENT_TYPE_FORCE_TUTORIAL_DOWNLOADINFO = "EventTypeForceGuideDownloadInfo";
	public const string EVENT_TYPE_UNIVERSAL_LINK_GOTO = "EventTypeUniversalLinkGoto";
	public const string EVENT_TYPE_NEWMODE_GOTO = "EventTypeNewModeGoto";
	public const string EVENT_TYPE_UGC_LOGIN_INFO = "EventTypeUGCLoginInfo";
	public const string Event_Type_ClickWorkshopMapExposed = "EventTypeClickWorkshopMapExposed";
	public const string EVENT_TYPE_FULL_SCREEN_ANIMATION = "EventTypeFullScreenAnimation";
	public const string EVENT_TYPE_GUEST_SAF_AUTHORIZATION = "EventTypeGuestAuthorization";
	public const string EVENT_TYPE_ANDROID_REGISTER_STORAGE_PERMISSION = "EventTypeAndroidRegisterStoragePermission";
	public const string EVENT_TYPE_BAN_VOICE = "EVENT_TYPE_BAN_VOICE";
	public const string EVENT_TYPE_VOICE_CONNECT_INFO = "EventTypeVoiceConnectInfo";
	public const string EVENT_TYPE_BANVOICE = "EventTypeBanVoice";
	public const string EVENT_TYPE_POP_UP_WINDOW_VIEW_TIME = "EventTypePopupWindowViewTime";
	public const string EVENT_TYPE_RANKLEVEL_CHANGE = "EventTypeRankLevelChange";
	public const string EVENT_TYPE_EXPANSION_GROUP_MODE = "EventTypeExpansionGroupMode";
	public const string EVENT_TYPE_FRIENDR_ECOMMEND_POP_UP = "EventTypeFriendRecommendPopup";
	public const string EVENT_TYPE_GROUP_READY_REMIND = "EventTypeGroupReadyRemind";
	public const string EVENT_TYPE_MAP_SELECTED = "EventTypeMapSelected";
	public const string EVENT_TYPE_UGC_MAP_DETAILS_POPUP = "EventTypeUGCMapDetailsPopup";
	public const string EVENT_TYPE_BUNDLE_REPAIR = "EventTypeBundleRepair";
	public const string EVENT_TYPE_BUNDLE_REPAIR_CLICK = "EventTypeBundleRepairClick";
	public const string EVENT_TYPE_TRIAL_PICKUP_WEAPON = "EventTypeTrialPickUpWeapon";
	public const string EVENT_TYPE_BIGEVENT_FIRST_VIEW = "EventTypeBigEventFirstView";
	public const string EVENT_TYPE_BIGEVENT_VIDEO_STATS = "EventTypeBigEventVideoStats";
	public const string EVENT_TYPE_NIGHT_PARTY_LEAVE_COLLECT_STARS = "EventTypeNightPartyLeaveCollectStars";
	public const string EVENT_TYPE_NB2_RELAUNCH_GRAND_PRIZE_SELECTION = "EventTypeNB2RelaunchGrandPrizeSelection";
	public const string EVENT_TYPE_MATCHNPC_DIALOG = "EventTypeMatchNPCDialog";
	public const string EVENT_TYPE_GROUP_ANIM_MVP = "EventTypeGroupAnimMVP";
	public const string EVENT_TYPE_CLICK_FUNNEL_ENTERUGC = "EventTypeClickFunnelEnterUGC";
	public const string EVENT_TYPE_CLICK_FUNNEL_CREATE_MAP = "EventTypeClickFunnelCreateMap";
	public const string EVENT_TYPE_CDN_DOWNLOAD_FAIL = "EventTypeCDNDownloadFail";
	public const string EVENT_TYPE_PROTOCOL_STATS = "EventTypeProtocolStats";
	public const string EVENT_TYPE_VETERAN_GAMEPLAY_TRIGGER = "EventTypeVeteranGamePlayTrigger";
	public const string EVENT_TYPE_VETERAN_GAMEPLAY_MATCH_TRIGGER = "EventTypeVeteranGamePlayMatchTrigger";
	public const string EVENT_TYPE_VETERAN_TAG_MATCH_STATS = "EventTypeVeteranTagMatchStats";
	public const string EVENT_TYPE_VETERAN_NEWHOT_TAG_TRIGGER = "EventTypeVeteranNewHotTagTrigger";
	public const string EVENT_TYPE_PERMANENT_VALUE_FULL = "EventTypePermanentValueToWeaponSkin";
	public const string EVENT_TYPE_KELLY_RUN_WEB_PAGE = "EventTypeKellyRunWebPage";
	public const string EVENT_TYPE_SPLASH_BANNER_CLOSE = "EventTypeSplashBannerClose";
	public const string EVENT_TYPE_LOBBY_PERFORMANCE_STATS = "EventTypeLobbyPerformanceStats";
	public const string EVENT_TYPE_ITEMS_LOVE_CHANGE = "EventTypeItemsLoveChange";
	public const string EVENT_TYPE_SCREENSHOT_SHAREBAR_TIME = "EventTypeScreenShotShareBarTime";
	public const string EVENT_TYPE_MATCHMAKING_CANCEL = "EventTypeMatchMakingCancel";
	public const string EVENT_TYPE_UGC_DOWNLOAD_TO_RECREATION = "EventTypeUGCDownloadToRecreation";
	public const string EVENT_TYPE_UGC_SURVEY_FEEDBACK = "EventTypeUGCSurveyFeedback";
	public const string EVENT_TYPE_UGC_MAPSURVEY_URLEXPOSED = "EventTypeUGCMapSurveyURLExposed";
	public const string EVENT_TYPE_UGC_OUTGAME_MATCHRESULTPAGE = "EventTypeOutGameMatchResultPage";
	public const string EVENT_TYPE_WEAPON_EXP_ADDFAVORITES = "EventTypeWeaponExpAddFavorites";
	public const string Event_Type_MMTotalTime = "EventTypeMMTotalTime";
	public const string Event_Type_FFAssistant = "EventTypeFFAssist";
	public const string Event_Type_FFAssistant_Notice = "EventTypeFFAssistNotice";
	public const string Event_Type_VeteranIntimacyInfo = "EventTypeVeteranIntimacyInfo";
	public const string Event_Type_LoginSummary = "EventTypeLoginSummary";
	public const string EVENT_TYPE_ENTER_LEAVE_LOBBY = "EventTypeEnterLeaveLobby";
	public const string EVENT_TYPE_LOGINTIME = "EventTypeLoginTime";
	public const string EVENT_TYPE_OPTIONAL_DOWNLOADINFO = "OptionalDownloadInfo";
	private const string EVENT_TYPE_NETWORK_SETTING = "EventTypeNetworkSetting";
	public const string EVENT_TYPE_UGC_REQUEST_GAME_DATA_URL = "EventTypeUGCRequestGameDataURL";
	public const string EVENT_TYPE_UGC_LOADING_GAME_DATA_DOWNLOAD = "EventTypeUGCLoadingGameDataDownload";
	public const string EVENT_TYPE_UGC_LOADING_RES_DOWNLOAD = "EventTypeUGCLoadingResDownload";
	public const string EVENT_TYPE_UGC_ENTER_LOADING_SUMMARY = "EventTypeUGCEnterLoadingSummary";
	public const string EVENT_TYPE_UGC_CL_SOURCE_NEWBIE_MAP_FETCH_RESULT = "EventTypeUGCCLSourceNewbieMapFetchResult";
	public const string EVENT_TYPE_UGC_CL_SOURCE_NEWBIE_RES_DOWNLOAD_STATUS = "EventTypeUGCCLSourceNewbieResDownloadStatus";
	public const string EVENT_TYPE_UGC_CL_SOURCE_NEWBIE_FLOW_FAIL_ACTION = "EventTypeUGCCLSourceNewbieFlowFailAction";
	public const string EVENT_TYPE_RECOMMEND_GROUP_INVITE = "EventTypeRecommendGroupInvite";
	public const string EVENT_TYPE_APPLY_LOADOUT_PLAN = "EventTypeApplyLoadoutPlan";
	public const string EVENT_TYPE_LOADOUT_PLAN_RENAME = "EventTypeLoadoutPlanRename";
	public const string EVENT_TYPE_PRELOAD_STATICS_INFO = "EventTypePreloadResourceStaticsInfo";
	public const string EVENT_TYPE_POOL_STATICS_INFO = "EventTypePoolStaticsInfo";
	public const string EVENT_TYPE_LOC_USE_INFO = "EventTypeLocTranslationUseInfo";
	public const string EVENT_TYPE_EMOTE_CHANGE = "EventTypeEmoteChange";
	public const string EVENT_TYPE_SUPER_EMOTE_PLAY = "EventTypeSuperEmotePlay";
	public const string EVENT_TYPE_LBS_NEARBY_SEARCH_USE = "EventTypeLBSNearbySearchUse";
	public const string EVENT_TYPE_LBS_NEARBY_SEARCH_FIRST_AUTH = "EventTypeLBSNearbySearchFirstAuth";
	public const string EVENT_TYPE_LBS_NEARBY_SEARCH_RECOMMEND = "EventTypeLBSNearbySearchRecommend";
	public const string EVENT_TYPE_LBS_LOCATION_PERMISSION = "EventTypeLBSLocationPermission";
	public const string EVENT_TYPE_WEAPONGLORY_SETTING = "EventTypeWeaponGlorySetting";
	public const string EVENT_TYPE_SLOPE_SLIDE_DOWN_DETECTION = "EventTypeSlopeSlideDownDetection";
	public const string EVENT_TYPE_UGC_CUSTOM_COVER_SETTING = "EventTypeUGCCustomCoverSetting";
	public const string EVENT_TYPE_UGC_SUBSCRIBE_TO_CRAFTLAND_UPDATE = "EventTypeUGCSubscribeToCraftlandUpdate";
	public const string EVENT_TYPE_UGC_PLATFORM_HOME_SETTING_CHANGE = "EventTypeUGCPlatformHomeSettingChange";
	public const string EVENT_TYPE_MIC_VOICE_SETTING = "EventTypeMicVoiceSetting";
	public const string EVENT_TYPE_BUILD_SYSTEM_SETTING = "EventTypeBuildSystemSetting";
	public const string EVENT_TYPE_BUILD_SYSTEM_APPLY = "EventTypeBuildSystemApply";
	public const string EVENT_TYPE_PACK_CHECK_BOX_STATS = "EventTypePackCheckBoxStats";
	public const string EVENT_TYPE_PUBLISH_BUILD_SYSTEM = "EventTypePublishBuildSystem";
	public const string EVENT_TYPE_REPLAYKIT_RECORD_SETTING = "EventTypeScreenRecordSetting";
	public const string EVENT_TYPE_REPLAYKIT_SAVE_STATS = "EventTypeScreenRecordSaveStats";
	public const string EVENT_TYPE_REPLAYKIT_DELETE_STATS = "EventTypeScreenRecordDeleteStats";
	public const string EVENT_TYPE_TRAINING_STATS = "EventTypeTrainingStats";
	public const string EVENT_TYPE_OUT_GAME_REPORT = "EventTypeOutGameReport";
	public const string EVENT_TYPE_CLAN_REPORT = "EventTypeClanReport";
	public const string EVENT_TYPE_UGC_CREATE_ROOM_PARAM_SETTING = "EventTypeUGCCreateRoomParamSetting";
	public const string EVENT_CPU_FREQUENCIES = "EventTypeCPUFreq";
	public const string EVENT_RESOURCE_RECORD = "EventTypeResourceRecord";
	public const string EVENT_TYPE_UGC_CONFIRM_RES_DOWNLOAD = "EventTypeUGCConfirmResDownload";
	public const string EVENT_TYPE_QUICK_MSG_SETTING = "EventTypeQuickMessageSetting";
	public const string EVENT_TYPE_LOBBY_MESSAGE = "EventTypeLobbyMessage";
	public const string EVENT_TYPE_PLAYER_SURVEY = "EventTypePlayerSurvey";
	public const string EVENT_TYPE_QUICK_FEEDBACK_QUEST = "EventTypeQuickFeedbackQuest";
	public const string EVENT_TYPE_ANTI_ADDICTION_BIND_PHONE = "EventTypeAntiAddictionBindPhone";
	public const string EVENT_TYPE_ANTI_ADDICTION_CHOOSE = "EventTypeAntiAddictionChoose";
	public const string EVENT_TYPE_ANTI_ADDICTION_CHOOSE_BR = "EventTypeAntiAddictionChooseBR";
	public const string EVENT_TYPE_PLATFORM_AGE_VERIFY_BR = "EventTypePlatformAgeVerifyBR";
	public const string EVENT_TYPE_ANTI_ADDICTION_PRECHECK_IP_US = "EventTypeAntiAddictionPrecheckIPUS";
	public const string EVENT_TYPE_ANTI_ADDICTION_CHOOSE_IP_US = "EventTypeAntiAddictionChooseIPUS";
	public const string EVENT_TYPE_ANTI_ADDICTION_BAN_ACK_IP_US = "EventTypeAntiAddictionBanAckIPUS";
	public const string EVENT_TYPE_MINOR_CHAT_REPORT = "EventTypeMinorChatReport";
	public const string EVENT_TYPE_ANTI_ADDICTION_BAN = "EventTypeAntiAddictionBan";
	public const string EVENT_TYPE_BUNDLE_SIZE = "EventTypeBundleSize";
	public const string EVENT_TYPE_HIGH_PING_POPUP = "EventTypeHighPingPopUp";
	public const string EVENT_TYPE_METROPOLIS_CHAT = "EventTypeMetropolisChatSummary";
	public const string EVENT_TYPE_ITEM_EXPOSED = "EventTypeItemExposed";
	public const string EVENT_TYPE_PRIME_SHARE = "EventTypePrimeShare";
	public const string EVENT_TYPE_PRIME_SHARE_SUCCESS = "EventTypePrimeShareSuccess";
	public const string EVENG_TYPE_PRIME_SHARE_CANCEL = "EventTypePrimeShareCancel";
	public const string EVENT_TYPE_WEB_VIEW_MEMORY_OPTIMIZATION = "EventTypeWebViewMemOptAnd32";
	public const string EVENT_TYPE_WEB_VIEW_DOMAIN_BLACKLIST_TRIGGER = "EventTypeWebViewDomainBlacklistTrigger";
	public const string EVENT_TYPE_SOCIAL_ISLAND = "EventTypeSocialIsland";
	public const string EVENT_TYPE_SPECIAL_MODE_DISPLAY_CLICK = "EventTypeSpecialModeDisplayClick";
	public const string EVENT_TYPE_UGC_GAME_CUSTOM = "EventTypeUGCCreativeModeRoundStatsClient";
	public const string EVENT_TYPE_UGC_PLAYER_CUSTOM = "EventTypeUGCCreativeModePlayerRoundStatsClient";
	public const string EVENT_TYPE_MIC_VOICE_TIME = "EventTypeMicVoiceTime";
	public const string EVENT_TYPE_MultiplayerEmotion = "EventTypeMultiplayerEmotion";
	public const string EVENT_TYPE_GUILD_WAR_BARRAGE = "EventTypeGuildWarBarrage";
	public const string EVENT_TYPE_BUNDLEBOX_CLICK = "EventTypeBundleboxClick";
	public const string EVENT_TYPE_SPECIAL_KILL = "EventTypeSpecialKill";
	public const string EVENT_TYPE_UGC_PLATFORM_STUDIO_SETTING = "EventTypeUGCPlatformStudioSettingChange";
	public const string Event_Type_AI_Theme_Generation = "EventTypeAIThemeGeneration";
	public const string EVENT_TYPE_AI_TEXT_FUZZY_SEARCH_DETAIL = "EventTypeAITextFuzzySearchDetail";
	public const string EVENT_TYPE_AI_TEXT_FUZZY_SEARCH_DETAIL_BLOCK = "EventTypeAITextFuzzySearchDetailBlock";
	public const string EVENT_TYPE_AI_ASSISTANT_MODE_PARA_TUNING = "EventTypeAIAssistantModeParaTuning";
	public const string EVENT_TYPE_LLM_RESPONSE_TIME = "EventTypeLLMResponseTimeClient";
	public const string EVENT_TYPE_NOTIFICATION_POPUP = "EventTypeNotificationPopUp";
	public const string EVENT_TYPE_REPORT_GATEWAY_FAILED = "EventTypeEventGatewayReportFailed";
	public const string Prefs_Gateway_Failed_Detail = "Gateway_Failed_Detail";
	public const string EVENT_TYPE_OTP_BIND = "EventTypeOTPBind";
	public const string EVENT_TYPE_OTP_UNBIND = "EventTypeOTPUnbind";
	public const string EVENT_TYPE_OTP_CHANGE_BIND = "EventTypeOTPChangeBind";
	public const string EVENT_TYPE_OTP_ACCOUNT_RECOVERY = "EventTypeOTPAccountRecovery";
	public const string EVENT_TYPE_MAINPLATFORM_CHANGEBIND = "EventTypeMainPlatformChangeBind";
	public const string EVENT_TYPE_HIPPO_CRISIS_PRESTART = "EventTypeHippoCrisisPreStart";
	public const string EVENT_TYPE_BANNED_PLAYER_APPEAL = "EventTypeBannedPlayerAppeal";
	public const string EVENT_TYPE_ADDMATCHINGBLACKLIST = "EventTypeAddMatchMakingBlacklist";
	public const string EVENT_TYPE_REMOVEBLACKLIST = "EventTypeRemoveBlacklist";
	public const string EVENT_TYPE_SOCIAL_ISLAND_INVITE = "EventTypeSocialIslandInvite";
	public const string EVENT_TYPE_ACCEPT_SOCIAL_ISLAND_INVITE = "EventTypeAcceptSocialIslandInvite";
	public const string EVENT_TYPE_TRAINING_INVITE = "EventTypeTrainingInvite";
	public const string EVENT_TYPE_ACCEPT_TRAINING_INVITE = "EventTypeAcceptTrainingInvite";
	public const string EVENT_TYPE_JOIN_OTHER_SOCIAL_ISLAND = "EventTypeJoinOtherSocialIsland";
	public const string EVENT_TYPE_JOIN_OTHER_TRAINING = "EventTypeJoinOtherTraining";
	public const string EVENT_TYPE_UGC_GAMEDATA_DOWNLOAD_OUT_GAME = "EventTypeUGCGameDataDownloadOutGame";
	public const string EVENT_TYPE_UGC_MODE_PAGE_RES_CHECK = "EventTypeUGCModePageResCheck";
	public const string EVENT_TYPE_UGC_SHOW_MAP_DOWNLOAD = "EventTypeUGCShowMapDownload";
	public const string EVENT_TYPE_SET_GALLERY = "EventTypeSetGallery";
	public const string EVENT_TYPE_QUIT_TIMEOUT = "EventTypeQuitTimeout";
	public const string EVENT_TYPE_UGC_PLATFORM_MAPS_EXPOSURE = "EventTypeUGCPlatformMapsExposure";
	public const string EVENT_TYPE_UGC_MONETIZATION_TRIGGERED = "EventTypeUGCMonetizationTriggered";
	public const string EVENT_TYPE_MIC_ACCESS_POPUP = "EventTypeMicAccessPopUp";
	public const string EVENT_TYPE_CDN_DOWNLOAD_INFO = "EventTypeCDNDownloadInfo";
	public const string EVENT_TYPE_AI_ASSISTANT_FAQ = "EventTypeAIAssistantFAQ";
	public const string EVENT_TYPE_CRAFTLAND_SEARCH_USAGE_RECORD = "EventTypeCraftlandSearchUsageRecord";
	public const string EVENT_TYPE_CRAFTLAND_TEMPLATE_SAVE = "EventTypeCraftlandTemplateSave";
	public const string EVENT_TYPE_CRAFTLAND_TEMPLATE_UPLOAD = "EventTypeCraftlandTemplateUpload";
	public const string EVENT_TYPE_CRAFTLAND_ASSET_UPLOAD_SUCCESS = "EventTypeCraftlandAssetUploadSuccess";
	public const string EVENT_TYPE_CRAFTLAND_SEARCH_PAGE_ASSET_PURCHASE = "EventTypeCraftlandSearchPageAssetPurchase";
	public const string EVENT_TYPE_CRAFTLAND_ASSET_STORE_CLICK = "EventTypeCraftlandAssetStoreClick";
	public const string EVENT_TYPE_CRAFTLAND_ASSET_STORE_EXPOSURE = "EventTypeCraftlandAssetStoreExposure";
	public const string EVENT_TYPE_CRAFTLAND_ASSET_REPORT = "EventTypeCraftlandAssetReport";
	public const string EVENT_TYPE_CRAFTLAND_MAP_OBJECT_USAGE = "EventTypeCraftlandMapObjectUsage";
	public const string EVENT_TYPE_TECH_BUILD_VOTE = "EventTypeTechBuildVote";
	public const string EVENT_TYPE_THUMBSUP = "EventTypePonyThumbsup";
	public const string EVENT_TYPE_PONY_MAP_START_DOWNLOAD = "EventTypePonyMapStartDownload";
	public const string EVENT_TYPE_CLANWAR_TITLE_EQUIP = "EventTypeClanWarTitleEquip";
	public const string EVENT_TYPE_TARGET_TRACTION_MISSION = "EventTypeTargetTractionMission";
	public const string EVENT_TYPE_SCAN_QRCODE_INFO = "EventTypeScanQRCodeInfo";
	public const string EVENT_TYPE_SCAN_QRCODE_STATS = "EventTypeScanQRCodeStats";
	public const string EVENT_TYPE_AI_BOTAGENT = "EventTypeAIBotAgent";
	public const string EVENT_TYPE_TAKE_PHOTO = "EventTypeTakePhoto";
	public const string EVENT_TYPE_UGC_PRELOAD_TIMEOUT = "EventTypeUGCPreloadTimeout";
	public const string EVENT_TYPE_UGC_MAP_TRANSLATION_FAIL = "EventTypeUGCMapTranslationFail";
	public const string EVENT_TYPE_SHARE_FRAME_STICKER_USE = "EventTypeShareFrameStickerUse";
	public const string EVENT_TYPE_UGC_VIEW_MAP_LEADERBOARD = "EventTypeUGCViewMapLeaderboard";
	public const string EVENT_TYPE_INVITE_FRIEND_TOPUP = "EventTypeInviteFriendTopup";
	public const string EVENT_TYPE_STORE_VERSION = "EventTypeStoreVersion";
	public const string EVENT_TYPE_AITHREEDIMITEMGENERATION = "EventTypeAIThreeDimItemGeneration";
	public const string EVENT_TYPE_CRAFTLAND_BLOCK_SCRIPT_TEMPLATE_SAVE = "EventTypeCraftlandBlockScriptTemplateSave";
	public const string EVENT_TYPE_CRAFTLAND_OPERATION_LOADING_DURATION = "EventTypeCraftlandOperationLoadingDuration";
	public const string EVENT_TYPE_FIGHT_CLUB_INVITE_DUEL = "EventTypeFightClubInviteDuel";
	public const string EVENT_TYPE_TRIGGER_LUCKY_REMIND = "EventTypeTriggerLuckyRemind";
	public const string EVENT_TYPE_RELAY_MART_ADD_CART = "EventTypeRelayMartAddCart";
	public const string EVENT_TYPE_RELAY_MART_SHARE_COUPON = "EventTypeRelayMartShareCoupon";
	public const string EVENT_TYPE_UGC_DOWNLOAD_CL_BASIC_PACKAGE = "EventTypeUGCDownloadCLBasicPackage";
	public const string EVENT_TYPE_UGC_UNLOCK_OFFLINE_MODE = "EventTypeUGCUnlockOfflineMode";
	public const string EVENT_TYPE_UGC_PLAYER_ENTER_OFFLINE_MODE = "EventTypeUGCPlayerEnterOfflineMode";
	public const string EVENT_TYPE_SOCIAL_HUB_PERSONAL_INFO_TRIGGER = "EventTypeSocialHubPersonalInfoTrigger";
	public const string EVENT_TYPE_SOCIAL_HUB_SOFT_CLOSE_CHOICE = "EventTypeSocialHubSoftCloseChoice";
	public const string EVENT_TYPE_SOCIAL_HUB_OFFLINE = "EventTypeSocialHubOffline";
	public const string EVENT_TYPE_SOCIAL_HUB_LW_WATCH = "EventTypeSocialHubLWWatch";
	public const string EVENT_TYPE_SOCIAL_HUB_MIC_VOICE_TIME = "EventTypeSocialHubMicVoiceTime";
	public const string EVENT_TYPE_UGC_OFFLINE_MATCH_STATS = "EventTypeUGCOfflineMatchStats";
	public const string EVENT_TYPE_FIGHT_ON_INFO = "EventTypeFightOnInfo";
	public const string EVENT_TYPE_NEWBIE_FRIEND_RECOMMEND = "EventTypeNewbieFriendRecommend";
	public const string EVENT_TYPE_NEWBIE_TEAM_FLOATING_WINDOW = "EventTypeNewbieTeamFloatingWindow";
	public const string EVENT_TYPE_NEWBIE_DAILY_QA = "EventTypeNewbieDailyQA";
	public const string EVENT_TPYE_UGC_PLATEFORM_START_SURVEY_SUBMIT = "EventTypeUGCPlatformStartSurveySubmit";
	public const string EVENT_TYPE_UGC_CREATOR_NEWBIE_TASK = "EventTypeUGCCreatorNewbieTask";
	public const string EVENT_TYPE_FILEINFO_ENCRYPT = "EventTypeFileInfoEncrypt";
	public const string EVENT_TYPE_UGC_COLLIDER_RESOURCE_CHECK = "EventTypeUGCColliderResourceCheck";
	public const string EVENT_TYPE_SETTLEMENT_INVITE = "EventTypeSettlementInvite";
	public const string EVENT_TYPE_SETTLEMENT_INVITE_POPUP = "EventTypeSettlementInvitePopup";
	public const string EVENT_TYPE_MAIL_SEND_SUCCESSFULLY_CLIENT = "EventTypeMailSendSuccesslyClient";
	public const string EVENT_TYPE_GAME_MASTER_BR_INGAME_INFO = "EventTypeGameMasterBRInGameInfo";
	private static EventLogger.EventClick eventClick; // 0x0
	private static EventLogger.EventType9AnniversaryPrivilegeItemUse eventType9AnniversaryPrivilegeItemUse; // 0x8
	private static EventLogger.EventBriefBoxClick eventBriefBoxClick; // 0x10
	private static EventLogger.EventTypeSocialHubPersonalInfoTrigger eventSocialHubPersonalInfoTrigger; // 0x18
	private static EventLogger.EventTypeSocialHubMicVoiceTime eventSocialHubMicVoiceTime; // 0x20
	private static EventLogger.EventNavigate eventNavigation; // 0x28
	private static EventLogger.EventUGCNavigate eventUGCNavigation; // 0x30
	private static EventLogger.EventTypeCraftlandAssetStoreClick eventTypeCraftlandAssetStoreClick; // 0x38
	private static EventLogger.EventTypeCraftlandAssetStoreExposure eventTypeCraftlandAssetStoreExposure; // 0x40
	private static EventLogger.EventTypeCraftlandTemplateSave eventTypeCraftlandTemplateSave; // 0x48
	private static EventLogger.EventBackMallCount eventBackMallCount; // 0x50
	private static EventLogger.EventBroadCastTypeCnt eventBroadCast; // 0x58
	private static EventLogger.EventTrainingLocalGame eventTrainingLocalGame; // 0x60
	private static EventLogger.EventTypeTrainingStats eventTypeTrainingStats; // 0x68
	private static EventLogger.EventWereWolvesGame eventWereWolvesGame; // 0x70
	private static EventLogger.EventLogPageDetentionTimeCached eventLogPageDetentionTimeCached; // 0x78
	private static EventLogger.EventTypePopupWindowViewTime eventTypePopupWindowViewTimeCached; // 0x80
	private static EventLogger.EventCustomRoomVoiceChat eventCustomRoomVoiceChat; // 0x88
	private static EventLogger.EventTypeClickWorkshopMapExposed eventtypeclickworkshpmapexposed; // 0x90
	private static EventLogger.EventTypeRelayMartAddCart eventTypeRelayMartAddCart; // 0x98
	public static int LastPauseFrame; // 0xA0
	private static EventLogger.EventTypeOptionalBundleDownload m_EventTypeOptionalBundleDownloadCache; // 0xA8
	private static readonly List<EventLogger.EventTypeBundleNotReadyBlock> m_PendingBundleNotReadyBlocks; // 0xB0
	private static EventLogger.EventTypeUGCMapDetailsPopup eventTypeUGCMapDetailsPopup; // 0xB8
	private static EventLogger.EventTypeCDNDownloadFail eventTypeCDNDownloadFail; // 0xC0
	private static EventLogger.EventTypeProtocolStats eventTypeProtocolStats; // 0xC8
	private static EventLogger.EventTypeLobbyPerformanceStats eventLobbyPerformanceStats; // 0xD0
	private static EventLogger.EventTypeLoginTime eventLoginTime; // 0xD8
	private static EventLogger.EventTypeNetworkSetting eventNetworkSetting; // 0xE0
	private static EventLogger.EventTypeWeaponGlorySetting eventWeaponGlorySetting; // 0xE8
	private static EventLogger.EventTypeSpecialModeDisplayClick eventSpecialModeDisplayClick; // 0xF0
	private static EventLogger.EventTypeMicVoiceTime eventMicVoiceTime; // 0xF8
	private static EventLogger.EventTypeBundleBoxClick bundleBoxClick; // 0x100
	private static EventLogger.EventNotificationPopUp eventNotificationPopUp; // 0x108
	private static EventLogger.EventGatewayReportFailed eventGatewayFailed; // 0x110
	private static EventLogger.EventTrialPickUpWeapon eventTrialPickUpWeapon; // 0x118
	private static List<uint> bundleBoxClickIds; // 0x120
	private static Dictionary<uint, uint> PerformanceWaitNetTimeCount; // 0x128
	private static EventLogger.EventTypeUGCPlatformMapsExposure eventUGCMapExposure; // 0x130
	private static EventLogger.EventTypeUGCMonetizationTriggered eventUGCMonetizationTriggered; // 0x138
	private static EventLogger.EventTypeCDNDownloadInfo eventCDNDownloadInfo; // 0x140
	private static EventLogger.EventTypeAIAssistantModeParaTuning eventAIAssistantModeParaTuning; // 0x148
	private static EventLogger.EventTypeUGCPreloadTimeout eventUGCPreloadTimeout; // 0x150
	private static EventLogger.EventTypeCraftlandOperationLoadingDuration eventCraftlandOperationDuration; // 0x158
	private static EventLogger.EventTypeMinorChatReport eventTypeMinorChatReport; // 0x160
	private static EventLogger.EventTypeMinorChatReport eventTypeMinorVoiceReport; // 0x168
	private static EventLogger.EventShareWebViewScreenShotExtraInfo eventWebViewScreenshotInfo; // 0x170
	private static MutableString m_MutableString; // 0x178
	public static EventLogger.EventTypeMMTotalTime typeMMTotalTime; // 0x180
	public static EventLogger.EventReturnLobbyAfterDeath_RuntimeData EventReturnLobbyAfterDeathRuntimeData; // 0x188
	public static EventLogger.EventOpOnBag_RuntimeData EventOpOnBagRuntimeData; // 0x190
	public static EventLogger.EventWaitingForMatchmaking_RuntimeData EventWaitingForMatchmakingRuntimeData; // 0x198
	public static EventLogger.EventAddFriendActively_RuntimeData EventAddFriendActivelyRuntimeData; // 0x1A0
	public static int BigJankInfoCount; // 0x1A8
	public static EventLogger.EventFPS_RuntimeData EventFPSRuntimeData; // 0x1B0
	public static EventLogger.EventFPS_RuntimeData EventFPSRuntimeDataCache; // 0x1B8
	public static EventLogger.EventGameMemory_RuntimeData EventGameMemoryData; // 0x1C0
	public static EventLogger.EventGameLag_RuntimeData EventGameLagData; // 0x1C8
	public static EventLogger.EventObserverLog EventObserverLogData; // 0x1D0
	public static bool HasStartObserver; // 0x1D8
	public static EventLogger.EventElitePassEntry EventElitePassEntryLog; // 0x1E0
	public static EventLogger.EventClientPushSetting EventClientPushSettingData; // 0x1E8
	public static EventLogger.EventTypeClientSettingChange EventClientSettingChange; // 0x1F0
	public static float JoinMatchStartTime; // 0x1F8
	public static float ConnectGSStartTime; // 0x1FC
	public static float LoadingStartTime; // 0x200
	public static uint match_num; // 0x204
	public static string Region; // 0x208
	public static ulong UserID; // 0x210
	public static uint AndroidEngineInitFlag; // 0x218
	public static float m_sepctorTime; // 0x21C
	public static float m_sepctorStartTime; // 0x220
	private static bool m_LocalTeamEliminated; // 0x224
	private static ulong m_LocalTeamEliminatedMatchID; // 0x228
	private static float m_DeathSpectatingStartTime; // 0x230
	private static float m_DeathSpectatingDuration; // 0x234
	public static string m_chipset; // 0x238
	public static EventLogger.EventEnterGame EnterGame; // 0x240
	public static EventLogger.EventLeaveGame LeaveGame; // 0x248
	public static EventLogger.EventLeaveGameExtraInfo LeaveGameExtraInfo; // 0x250
	public static EventLogger.VoiceToTextInfo VoiceToTextInfoData; // 0x258
	public static EventLogger.EventEnterWaitingIsland EnterWaitingIsland; // 0x260
	public static EventLogger.EventLeaveWaitingIsland LeaveWaitingIsland; // 0x268
	private static float m_RenderStateSampleTimer; // 0x270
	private static int m_NguiDCTotalSum; // 0x274
	private static int m_OpaqueObjCountSum; // 0x278
	private static int m_TransparentObjCountSum; // 0x27C
	private static int m_ParticleSimulationCountSum; // 0x280
	private static float m_WaitForPresentMsSum; // 0x284
	private static int m_RenderStateSampleCount; // 0x288
	public static EventLogger.EventIngameTips IngameTips; // 0x290
	private static uint ingameTipsOrginal; // 0x298
	public static EventLogger.IngameEnterGameData enterGameData; // 0x2A0
	public static EventLogger.EventBRDeadInfo EventBRDead; // 0x2A8
	public static EventLogger.EventTypeSlopeSlideDownDetection SlopeSlideDownDetection; // 0x2B0
	public static EventLogger.EventTypeVeteranGamePlayTrigger VeteranGamePlayTriggerData; // 0x2B8
	public static EventLogger.EventTypeVeteranGamePlayMatchTrigger VeteranGamePlayMatchTriggerData; // 0x2C0
	public static EventLogger.EventTypePreloadResourceStaticsInfo PreloadResourceStaticsInfo; // 0x2C8
	public static EventLogger.EventTypePoolStaticsInfo PoolStaticsInfo; // 0x2D0
	public static EventLogger.EventTypeLocTranslationUseInfo LocTranslationUseInfo; // 0x2D8
	public static EventLogger.EventTypeMicVoiceSetting MicVoiceSettings; // 0x2E0
	public static EventLogger.FrontEndGameFPSLogDataContext FrontEndGameFPSContext; // 0x2E8
	public static Dictionary<Type, EventLogger.JankPage> FrontEndGameJankPages; // 0x2F0
	private const string PREFS_LBS_LOCATION_PERMISSION_REPORT_DATE = "LBSLocationPermissionReportDate_";
	private static int s_AnimationJankCount; // 0x2F8
	private static int s_SkyDivingJankCount; // 0x2FC
	private static int s_DeadLootBoardJankCount; // 0x300
	private static int s_ExtraUIJankCount; // 0x304
	private static int s_MsgGroupJankCount; // 0x308
	private static int s_CDNJankCount; // 0x30C
	private static int s_BugReportJankCount; // 0x310
	private static int s_SyncNewSysFrameCount; // 0x314
	private static List<string> s_AsyncNewSysPerfName; // 0x318
	private static List<string> s_PrepareDelNewSysPerfName; // 0x320
	private static float s_NewSysPerfTimeOut; // 0x328
	private static int s_DuringFrameCount; // 0x32C
	private const int AutoResetUserActionUIMask = 16;
	private const int AutoResetUserActionUIMaskMedkit = 256;
	private const int AutoResetUserActionUIMaskPickupList = 2048;
	private const int AutoResetUserActionUIMaskSwitchUIGroup = 4096;
	private const int AutoResetUserActionUIMaskSwitchTCP = 8192;
	private const int AutoResetUserActionUIMaskCSRoundResult = 16384;
	private const int AutoResetUserActionUIMaskExecuteAIAgent = 131072;
	private const int AutoResetUserActionUIMaskExecuteCollectionTransformer = 262144;
	private const int AutoResetUserActionUIMaskExecuteCollectionAction = 524288;
	private const int AutoResetUserActionUIMaskChat = 1048576;
	private const int AutoResetUserActionUIMaskPetAnim = 2097152;
	private const int AutoResetUserActionUIMaskReportFeedBack = 4194304;
	private const int AutoResetUserActionUIMaskHurtHint = 16777216;
	private const int AutoResetUserActionUIMaskDeadUI = 33554432;
	private const int AutoResetUserActionUIMaskReviveUI = 67108864;
	private const int AutoResetUserActionLuckyDrawBox = 32768;
	private const int AutoResetUserActionVehicleObserverHud = 134217728;
	private const int AutoResetUserActionKillNotification = 134217728;
	private static int s_OpenedUserActionUI; // 0x330
	private static int s_OpenUserActionUIFc; // 0x334
	private static int s_ClosedUserActionUI; // 0x338
	private static int s_CloseUserActionUIFc; // 0x33C
	private static List<uint> s_TcpMsgCmds; // 0x340
	private static int s_TcpMsgCmdFrame; // 0x348
	private static int s_TcpMsgHandleTimeMs; // 0x34C
	private static List<uint> s_PreviousTcpMsgCmds; // 0x350
	private static int s_PreviousTcpMsgCmdFrame; // 0x358
	private static int s_PreviousTcpMsgHandleTimeMs; // 0x35C
	public static uint s_EnterSapDelayResetId; // 0x360
	private static EventLogger.ManualGCReason s_ManualGcReason; // 0x364
	private static readonly List<KeyValuePair<uint, uint>> s_TopResentCmdsBuf; // 0x368
	private static readonly StringBuilder s_TopResentCmdsSb; // 0x370
	public static float LauncherLoadingTime; // 0x378
	private static float s_LauncherHotUpdateTime; // 0x37C
	private static float s_LauncherOptionalDownloadTime; // 0x380
	private static float s_LauncherMultiRegionDownloadTime; // 0x384
	private static float s_LauncherUpdateTimeForReport; // 0x388
	public static bool ServerLoginGetDescFailed; // 0x38C
	public static bool RequestedMSDKForm; // 0x38D
	public static bool AgeVerifyDuringLogin; // 0x38E
	private static EventLogger.EventLoginInfo s_LoginInfoCache; // 0x390
	private static Stopwatch stopWatch; // 0x398
	private static Stopwatch s_InstantiateJankStopwatch; // 0x3A0
	private static bool s_EnableLogInstantiateJank; // 0x3A8
	private static IEnumerator DelayCoroutine; // 0x3B0
	[CompilerGenerated]
	private static int <BRDeadSourceReason>k__BackingField; // 0x3B8
	public static EventLogger.EventTypeVoiceConnectInfo EventVoiceConnectInfo; // 0x3C0
	public const int STORAGE_PERMISSION_LOG_TYPE_SHOW = 1;
	public const int STORAGE_PERMISSION_LOG_TYPE_CLOSE = 2;
	public const int STORAGE_PERMISSION_LOG_TYPE_CALLBACK = 3;
	private const string PLAYER_PREFS_KEY_STORAGE_PERMISSION_DEVICE_ID = "STORAGE_PERMISSION_DEVICE_ID";
	private static float m_SearchTimeDelta; // 0x3C8
	public static EventLogger.EventCPUFreq RecordedCPUFrequencies; // 0x3D0
	public static EventLogger.EventCPUFreq_RuntimeData CPUFreqRuntimeData; // 0x3D8
	public static EventLogger.EventResourceRecord ResourceRecord; // 0x3E0
	public static EventLogger.EventResourceRecord_RuntimeData ResourceRecordRuntimeData; // 0x3E8
	private static EventLogger.EventVoiceTimeRecord m_RecordVoiceTime; // 0x3F0
	private static EventLogger.EventSocialHubMicVoiceTimeRecord m_RecordSocialHubMicVoiceTime; // 0x3F8
	private static EventLogger.EventVoiceTimeRecord m_RecordMicVoiceTime; // 0x400
	private static EventLogger.EventTypeSpecialKill m_SpecialKillLog; // 0x408
	public const string EVENT_TYPE_9_ANNIVERSARY_SCENE_INTERACTION = "EventType9AnniversarySceneInteraction";
	public const string EVENT_TYPE_9_ANNIVERSARY_PRIVILEGE_ITEM_USE = "EventType9AnniversaryPrivilegeItemUse";
	public const string EVENT_TYPE_MSDK_REG_FORM_SHOWN = "EventTypeMinorLoginPopupAppear";
	public const string EVENT_TYPE_MSDK_REG_FORM_CLOSED = "EventTypeMinorLoginPopupReturn";
	public const string EVENT_TYPE_MSDK_REG_FORM_TIMEOUT = "EventTypeMinorLoginPopupTimeout";

	// Properties
	private static MutableString mutableString { get; }
	private static int BRDeadSourceReason { get; set; }

	// Methods

	// RVA: 0x583E890 Offset: 0x583E890 VA: 0x583E890
	private static MutableString get_mutableString() { }

	// RVA: 0x583E9C4 Offset: 0x583E9C4 VA: 0x583E9C4
	public static void LogWebViewDomainBlacklistTrigger(WebViewEventLogScene scene, string originalUrl, string originalDomain, string matchedDomain, string fallbackUrl, string finalUrl, WebViewBlockReason reason, WebViewBlockResult result) { }

	// RVA: 0x583EDE8 Offset: 0x583EDE8 VA: 0x583EDE8
	private static string GetWebViewEventLogSceneValue(WebViewEventLogScene scene) { }

	// RVA: 0x583F038 Offset: 0x583F038 VA: 0x583F038
	private static string SanitizeWebViewUrl(string url) { }

	// RVA: 0x583FA60 Offset: 0x583FA60 VA: 0x583FA60
	public static void LogSettlementInvite(EventLogger.EventTypeSettlementInvite log) { }

	// RVA: 0x583FB24 Offset: 0x583FB24 VA: 0x583FB24
	public static void LogSettlementInvitePopup(EventLogger.EventTypeSettlementInvitePopup log) { }

	// RVA: 0x583FBE8 Offset: 0x583FBE8 VA: 0x583FBE8
	public static void SendBundleSizeInfo(float equippedSize, float ownedSize) { }

	// RVA: 0x583FF14 Offset: 0x583FF14 VA: 0x583FF14
	public static void SendRepairClickLog(string repairResult) { }

	// RVA: 0x583FFFC Offset: 0x583FFFC VA: 0x583FFFC
	public static void SendRepairOccurErrorLog(string repairReason, int bundle_id, string optional_version) { }

	// RVA: 0x5840114 Offset: 0x5840114 VA: 0x5840114
	public static void SendOptionalDownloadInfo(List<uint> downloaded_bundle, List<string> downloaded_abPack, List<uint> unfinished_bundle, List<string> unfinished_abPack) { }

	// RVA: 0x5840384 Offset: 0x5840384 VA: 0x5840384
	public static void SendBigEventFirstViewLog(uint event_id, string from_page_id) { }

	// RVA: 0x5840484 Offset: 0x5840484 VA: 0x5840484
	public static void SendNightPartyLeaveCollectStarsLog(EventLogger.EventTypeNightPartyLeaveCollectStars log) { }

	// RVA: 0x5840548 Offset: 0x5840548 VA: 0x5840548
	public static void SendNB2RelaunchGrandPrizeSelectionLog(uint bundleId) { }

	// RVA: 0x5840624 Offset: 0x5840624 VA: 0x5840624
	public static void OnLocalPlayerKnockdownOrKilled() { }

	// RVA: 0x58406BC Offset: 0x58406BC VA: 0x58406BC
	public static void LogSuperEmotePlay(uint superEmoteId, uint type, float playTime, uint superEmoteJoinPlayRoleNum) { }

	// RVA: 0x58408A8 Offset: 0x58408A8 VA: 0x58408A8
	public static void LogSlopeSlideDownDetection(Vector3 position) { }

	// RVA: 0x5840A30 Offset: 0x5840A30 VA: 0x5840A30
	public static void OnLogin() { }

	// RVA: 0x5840EE0 Offset: 0x5840EE0 VA: 0x5840EE0
	private static void ReportDailyLBSLocationPermission() { }

	// RVA: 0x5841140 Offset: 0x5841140 VA: 0x5841140
	public static void OnLogout() { }

	// RVA: 0x58424B8 Offset: 0x58424B8 VA: 0x58424B8
	public static void AddContinuousLkesInfo(ulong getLikeAccountId, bool isFriend, int triggerType, int triggerReason, int likeCnt) { }

	// RVA: 0x5842700 Offset: 0x5842700 VA: 0x5842700
	public static void SwitchObserver() { }

	// RVA: 0x58427A0 Offset: 0x58427A0 VA: 0x58427A0
	public static void StartObserver(int mode) { }

	// RVA: 0x5842978 Offset: 0x5842978 VA: 0x5842978
	public static void OnLocalTeamEliminated() { }

	// RVA: 0x5842A78 Offset: 0x5842A78 VA: 0x5842A78
	public static void StartDeathSpectating() { }

	// RVA: 0x5842BD8 Offset: 0x5842BD8 VA: 0x5842BD8
	private static bool IsLocalTeamEliminatedInCurrentMatch() { }

	// RVA: 0x5842CFC Offset: 0x5842CFC VA: 0x5842CFC
	public static void EndDeathSpectating() { }

	// RVA: 0x5842E00 Offset: 0x5842E00 VA: 0x5842E00
	private static int GetDeathSpectatingDurationSec() { }

	// RVA: 0x5842FF0 Offset: 0x5842FF0 VA: 0x5842FF0
	private static void ResetDeathSpectating() { }

	// RVA: 0x5843090 Offset: 0x5843090 VA: 0x5843090
	private static void RestartDeathSpectating() { }

	// RVA: 0x5843178 Offset: 0x5843178 VA: 0x5843178
	public static void ClickEndObserver() { }

	// RVA: 0x5843344 Offset: 0x5843344 VA: 0x5843344
	public static void SendLogObserver() { }

	// RVA: 0x5843508 Offset: 0x5843508 VA: 0x5843508
	public static void LogWeaponExpAddFavorites(uint weapon_id, uint weapon_level, uint operation, uint oper_view) { }

	// RVA: 0x584365C Offset: 0x584365C VA: 0x584365C
	public static void LogSplashBannerGoto(uint id, string goto_url, uint goto_pos) { }

	// RVA: 0x58437AC Offset: 0x58437AC VA: 0x58437AC
	public static void LogNewBieSplashBannerGoto(uint goto_pos) { }

	// RVA: 0x58438C8 Offset: 0x58438C8 VA: 0x58438C8
	public static void LogAnniversaySplashBannerGoto(uint id, string goto_url, uint goto_pos) { }

	// RVA: 0x5843A18 Offset: 0x5843A18 VA: 0x5843A18
	public static void LogAnniversaySplashBannerPush(uint event_id, uint entry_id, bool state) { }

	// RVA: 0x5843B54 Offset: 0x5843B54 VA: 0x5843B54
	public static void LogAnniversayTemplateSplashBannerPush(uint event_id, uint entry_id, bool state) { }

	// RVA: 0x5843C90 Offset: 0x5843C90 VA: 0x5843C90
	public static void LogEventLoadingTimeUtilCloseMask(float time) { }

	// RVA: 0x5843D4C Offset: 0x5843D4C VA: 0x5843D4C
	public static void LogBRTutorialLobbyGuide(bool guideWithMask) { }

	// RVA: 0x5843E28 Offset: 0x5843E28 VA: 0x5843E28
	public static void LogBRTutorialABTest(bool abTestOpen) { }

	// RVA: 0x5843F04 Offset: 0x5843F04 VA: 0x5843F04
	public static void LogBRTutorialABTestAutoMatch(bool autoMatch) { }

	// RVA: 0x5843FE0 Offset: 0x5843FE0 VA: 0x5843FE0
	public static void LogBRTutorialGoal(uint goalId) { }

	// RVA: 0x58440BC Offset: 0x58440BC VA: 0x58440BC
	public static void LogNewbieMatchMakingInfo(uint gameMode) { }

	// RVA: 0x5844198 Offset: 0x5844198 VA: 0x5844198
	public static void LogNewbieMatchMakingCancelInfo() { }

	// RVA: 0x5844270 Offset: 0x5844270 VA: 0x5844270
	public static void LogAnimationJankInfo() { }

	// RVA: 0x5844320 Offset: 0x5844320 VA: 0x5844320
	private static bool IsAnimationJank() { }

	// RVA: 0x58443C4 Offset: 0x58443C4 VA: 0x58443C4
	public static void LogSkyDivingJankInfo() { }

	// RVA: 0x5844474 Offset: 0x5844474 VA: 0x5844474
	private static bool IsSkyDivingJank() { }

	// RVA: 0x5844518 Offset: 0x5844518 VA: 0x5844518
	public static void LogDeadLootBoardJankInfo() { }

	// RVA: 0x58445C8 Offset: 0x58445C8 VA: 0x58445C8
	private static bool IsDeadLootBoardJank() { }

	// RVA: 0x584466C Offset: 0x584466C VA: 0x584466C
	public static void LogExtraUIJankInfo() { }

	// RVA: 0x584471C Offset: 0x584471C VA: 0x584471C
	private static bool IsExtraUIJank() { }

	// RVA: 0x58447C0 Offset: 0x58447C0 VA: 0x58447C0
	public static void LogMsgGroupJankInfo() { }

	// RVA: 0x5844870 Offset: 0x5844870 VA: 0x5844870
	private static bool IsMsgGroupJank() { }

	// RVA: 0x5844914 Offset: 0x5844914 VA: 0x5844914
	public static void LogCDNJankInfo() { }

	// RVA: 0x58449C4 Offset: 0x58449C4 VA: 0x58449C4
	private static bool IsCDNJank() { }

	// RVA: 0x5844A68 Offset: 0x5844A68 VA: 0x5844A68
	public static void LogBugReportJankInfo() { }

	// RVA: 0x5844B18 Offset: 0x5844B18 VA: 0x5844B18
	private static bool IsBugReportJank() { }

	// RVA: 0x5844BBC Offset: 0x5844BBC VA: 0x5844BBC
	public static void LogNewSystemPerfInfo() { }

	// RVA: 0x5844C6C Offset: 0x5844C6C VA: 0x5844C6C
	public static void BeginNewSystemPerfInfo(string perfname) { }

	// RVA: 0x5844E70 Offset: 0x5844E70 VA: 0x5844E70
	public static void EndNewSystemPerfInfo(string perfname) { }

	// RVA: 0x584505C Offset: 0x584505C VA: 0x584505C
	private static bool DuringNewSystem() { }

	// RVA: 0x5840AD0 Offset: 0x5840AD0 VA: 0x5840AD0
	public static void SendStoreEventLog() { }

	// RVA: 0x58453B8 Offset: 0x58453B8 VA: 0x58453B8
	public static void StartLogFPS(EventLogger.EventFPS_RuntimeData.FPSTrackingStep step, float gameTime, float duration) { }

	// RVA: 0x5846060 Offset: 0x5846060 VA: 0x5846060
	public static void LogFPS(float currentTime, float fps) { }

	// RVA: 0x584550C Offset: 0x584550C VA: 0x584550C
	private static void SendFPSLog(bool leaveGame = false, bool isEndGameCall = false) { }

	// RVA: 0x5847CEC Offset: 0x5847CEC VA: 0x5847CEC
	public static void SampleRenderState() { }

	// RVA: 0x5847F34 Offset: 0x5847F34 VA: 0x5847F34
	private static void ResetRenderStateSampling() { }

	// RVA: 0x5847FD0 Offset: 0x5847FD0 VA: 0x5847FD0
	public static void RecordTcpHttpMsgCmd(uint tcpMsgCmd, int handleTimeMs) { }

	// RVA: 0x5848278 Offset: 0x5848278 VA: 0x5848278
	private static void AddTcpMsgCmdsForFrame(EventLogger.BigJankInfo bigJankInfo, int frame) { }

	// RVA: 0x5848420 Offset: 0x5848420 VA: 0x5848420
	private static void ClearTcpMsgCmdsForFrame(int frame) { }

	// RVA: 0x5848580 Offset: 0x5848580 VA: 0x5848580
	public static void OnOpenOrCloseUI(EventLogger.UserActionUI ui, bool open) { }

	// RVA: 0x5847270 Offset: 0x5847270 VA: 0x5847270
	private static bool CheckUserActionUIJank(EventLogger.EventFPS_RuntimeData.FPSTrackingStep FPSStep, EventLogger.BigJankInfo bigJankInfo, bool record = true) { }

	// RVA: 0x5847514 Offset: 0x5847514 VA: 0x5847514
	private static bool CheckUserActionUICloseJank(EventLogger.EventFPS_RuntimeData.FPSTrackingStep FPSStep, EventLogger.BigJankInfo bigJankInfo, bool record = true) { }

	// RVA: 0x5848750 Offset: 0x5848750 VA: 0x5848750
	public static void RecordManualGCReason(EventLogger.ManualGCReason reason) { }

	// RVA: 0x58487FC Offset: 0x58487FC VA: 0x58487FC
	public static void ClearManualGCReasonMask() { }

	// RVA: 0x5847770 Offset: 0x5847770 VA: 0x5847770
	private static void CheckManualGCJank(EventLogger.BigJankInfo bigJankInfo) { }

	// RVA: 0x584784C Offset: 0x584784C VA: 0x584784C
	private static void CheckUdpCMD(EventLogger.BigJankInfo bigJankInfo) { }

	// RVA: 0x584795C Offset: 0x584795C VA: 0x584795C
	private static void CheckSyncLoadResource(EventLogger.BigJankInfo bigJankInfo) { }

	// RVA: 0x5847AD8 Offset: 0x5847AD8 VA: 0x5847AD8
	private static void CheckBigJankStatus(EventLogger.BigJankInfo bigJankInfo) { }

	// RVA: 0x58488A0 Offset: 0x58488A0 VA: 0x58488A0
	public static void LogPlayerNumFPS(float currentTime, int fps) { }

	// RVA: 0x5848BE4 Offset: 0x5848BE4 VA: 0x5848BE4
	public static void LogGameMemory(EventLogger.EGameTimeType _type, bool completeLog = true) { }

	// RVA: 0x5848F3C Offset: 0x5848F3C VA: 0x5848F3C
	public static void RecordLeavePVPMemory() { }

	// RVA: 0x5848DEC Offset: 0x5848DEC VA: 0x5848DEC
	private static void SendGameMemoryLog() { }

	// RVA: 0x58493DC Offset: 0x58493DC VA: 0x58493DC
	public static void StartLogGameLag() { }

	// RVA: 0x5849568 Offset: 0x5849568 VA: 0x5849568
	public static void RecordLongPressPinCount() { }

	// RVA: 0x584963C Offset: 0x584963C VA: 0x584963C
	public static void SetGameItemMarkClickLog(IFACBAGHDAE itemMarkType, ODCBFLLAEKD pointType = 58, bool isContainer = false) { }

	// RVA: 0x58497E4 Offset: 0x58497E4 VA: 0x58497E4
	public static void SetGameItemMarkTypeLog(IFACBAGHDAE itemMarkType, uint itemMarkId, bool isContainer = false) { }

	// RVA: 0x5849B68 Offset: 0x5849B68 VA: 0x5849B68
	public static void SendGameLagLog() { }

	// RVA: 0x5849E78 Offset: 0x5849E78 VA: 0x5849E78
	public static void LogPing(bool noPop = false, bool completeLog = true) { }

	// RVA: 0x584A56C Offset: 0x584A56C VA: 0x584A56C
	private static string BuildTopResentCmdsString(int topN) { }

	// RVA: 0x584A874 Offset: 0x584A874 VA: 0x584A874
	public static void ClearRudpDelayInfo() { }

	// RVA: 0x584A920 Offset: 0x584A920 VA: 0x584A920
	public static void LogRudpDelayInfo() { }

	// RVA: 0x584AB0C Offset: 0x584AB0C VA: 0x584AB0C
	public static void LogEnterDeathReplayInfo(int stage) { }

	// RVA: 0x584AD90 Offset: 0x584AD90 VA: 0x584AD90
	public static void LogTriggerBotAgent(int id, bool play) { }

	// RVA: 0x584B124 Offset: 0x584B124 VA: 0x584B124
	public static void LogUIHudBotAgentMarkBtn(bool isshow, int preVol, int curVol) { }

	// RVA: 0x584B2E8 Offset: 0x584B2E8 VA: 0x584B2E8
	public static void LogCSUIHudBotAgentMarkBtn(bool isshow, int preVol, int curVol) { }

	// RVA: 0x584B4AC Offset: 0x584B4AC VA: 0x584B4AC
	public static void LogExitDeathReplayInfo(int stage, bool complete, int time = 0) { }

	// RVA: 0x584B70C Offset: 0x584B70C VA: 0x584B70C
	public static void LogRecoverFromDeathReplay(int stage) { }

	// RVA: 0x584B89C Offset: 0x584B89C VA: 0x584B89C
	public static void LogBigMapClickPinTime(int time) { }

	// RVA: 0x584B9F0 Offset: 0x584B9F0 VA: 0x584B9F0
	public static void LogDisconnectFromNetwork(EventLogger.EDisconnectionType disconnectionType, int reason) { }

	// RVA: 0x583F4F4 Offset: 0x583F4F4 VA: 0x583F4F4
	public static bool SendEventLog(string eventType, EventLogger.EventLoggerBase payload, string regionOverride) { }

	// RVA: 0x584C2E4 Offset: 0x584C2E4 VA: 0x584C2E4
	public static void SendEventLogJson(string eventType, string payloadJson) { }

	// RVA: 0x584BFE4 Offset: 0x584BFE4 VA: 0x584BFE4
	private static bool IsOfflineCareLog(string eventType) { }

	// RVA: 0x584C620 Offset: 0x584C620 VA: 0x584C620
	public static void SendCachedUGCNavigationLogs() { }

	// RVA: 0x584C148 Offset: 0x584C148 VA: 0x584C148
	private static void CacheOfflineCareLog(string eventType, EventLogger.EventLoggerBase payload) { }

	// RVA: 0x584C714 Offset: 0x584C714 VA: 0x584C714
	public static void SendBeforeLoginEventLog(string eventType, EventLogger.EventLoggerBase payload, string region = "", ulong accountId = 0) { }

	// RVA: 0x584CAF0 Offset: 0x584CAF0 VA: 0x584CAF0
	public static void SendFailedEventLog() { }

	// RVA: 0x584CED4 Offset: 0x584CED4 VA: 0x584CED4
	private static void OnEventLogSent(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x584D608 Offset: 0x584D608 VA: 0x584D608
	public static void SendNetworkEventLog(string eventType, object payload) { }

	// RVA: 0x584D928 Offset: 0x584D928 VA: 0x584D928
	public static void LogConnectNotiFail(string notiIp, bool connSuccess, string exceptionMsg) { }

	// RVA: 0x584DF2C Offset: 0x584DF2C VA: 0x584DF2C
	private static float ParseSwitchSampleRate(string content) { }

	// RVA: 0x584DFE4 Offset: 0x584DFE4 VA: 0x584DFE4
	private static string GetCurrentDateTime() { }

	// RVA: 0x584E08C Offset: 0x584E08C VA: 0x584E08C
	private static float GetLauncherLoadingTimeForReport() { }

	// RVA: 0x584E220 Offset: 0x584E220 VA: 0x584E220
	public static void PrefetchLoginInfo() { }

	// RVA: 0x584F078 Offset: 0x584F078 VA: 0x584F078
	public static EventLogger.EventLoginInfo LoginInfo() { }

	// RVA: 0x584F1FC Offset: 0x584F1FC VA: 0x584F1FC
	private static void RefreshDynamicLoginInfo(EventLogger.EventLoginInfo info) { }

	// RVA: 0x584E2F0 Offset: 0x584E2F0 VA: 0x584E2F0
	private static EventLogger.EventLoginInfo BuildLoginInfo() { }

	// RVA: 0x584F404 Offset: 0x584F404 VA: 0x584F404
	public static void LogIAPResult(string item_identifier, int error_code, string error_message, bool is_first_time, UINavigationUtil.UINavigationFrom ui_from) { }

	// RVA: 0x584F644 Offset: 0x584F644 VA: 0x584F644
	public static void LogTakePhoto(EventLogger.EventTypeTakePhoto share) { }

	[IDTag(0)]
	// RVA: 0x584F72C Offset: 0x584F72C VA: 0x584F72C
	public static void LogShare(EventLogger.EventShare share) { }

	// RVA: 0x584F7F0 Offset: 0x584F7F0 VA: 0x584F7F0
	public static void LogCustomRoomPresetSave(uint presetId, ERoomPresetOrigin origin, uint slotId) { }

	[IDTag(1)]
	// RVA: 0x584F8F0 Offset: 0x584F8F0 VA: 0x584F8F0
	public static void LogShare(EventLogger.EventShare share, EventLogger.EventShareExtraInfoBase extraInfo) { }

	// RVA: 0x584F9F0 Offset: 0x584F9F0 VA: 0x584F9F0
	public static void LogUGCShare(EventLogger.EventUGCShare share) { }

	// RVA: 0x584FAB4 Offset: 0x584FAB4 VA: 0x584FAB4
	public static void LogShareChat(EventLogger.EventShareChat shareChat) { }

	// RVA: 0x584FB78 Offset: 0x584FB78 VA: 0x584FB78
	public static void LogShareFrameStickerUse(EventLogger.EventTypeShareFrameStickerUse frameStickerUse) { }

	// RVA: 0x584FC3C Offset: 0x584FC3C VA: 0x584FC3C
	public static void LogReportCheat(ulong cheater, uint reason, HMGPJFPFGNN cheaterPlayerID, uint[] subReason, bool inGame = true, uint reporteeType = 4, int reportScene = -1, string cheaterClientVersion = "", uint cheaterClientType = 0, UIModelReport.EReportMethod reportMethod = 0) { }

	// RVA: 0x58505F4 Offset: 0x58505F4 VA: 0x58505F4
	public static void LogReportCheatInHistory(ulong cheater, uint reason, MatchStats stats, ulong matchID = 0, uint[] subReason, uint reporteeType = 4, string cheaterClientVersion = "", uint cheaterClientType = 0) { }

	// RVA: 0x5850E08 Offset: 0x5850E08 VA: 0x5850E08
	public static void LogBRMatchResult(uint pre_rank, uint pre_level, int pre_ranking_points, uint cur_rank, uint cur_level, int cur_ranking_points) { }

	// RVA: 0x5850FE4 Offset: 0x5850FE4 VA: 0x5850FE4
	public static void LogClanWarTitleEquip(uint preTitleId, uint curTitleId) { }

	// RVA: 0x58510D4 Offset: 0x58510D4 VA: 0x58510D4
	public static void LogOpenGachaRewardPool() { }

	// RVA: 0x585128C Offset: 0x585128C VA: 0x585128C
	public static void LogLimitLotteryDefaultRemove(uint lotteryID, uint lotterySubID, bool isDefault, uint[] removeItems) { }

	// RVA: 0x5851418 Offset: 0x5851418 VA: 0x5851418
	public static void SendChatEvent(EventLogger.EventChat eventChat) { }

	// RVA: 0x58514FC Offset: 0x58514FC VA: 0x58514FC
	public static void LogGiftReceive(uint itemId, uint expireTime, uint source) { }

	// RVA: 0x58516E4 Offset: 0x58516E4 VA: 0x58516E4
	public static void LogMailSendSuccessfullyClient(string localMailId, long mailTs, int mailType, string extraInfo) { }

	// RVA: 0x58518C0 Offset: 0x58518C0 VA: 0x58518C0
	public static void LogIAPBundlePurchase(int storeID, int bundleID, float priceUSD, int discount, int rebateID, string productIdentifier, UINavigationUtil.UINavigationFrom ui_from) { }

	// RVA: 0x5851B04 Offset: 0x5851B04 VA: 0x5851B04
	public static void LogAndroidApplicationDetection(List<int> installedIDs) { }

	[Obsolete("Use EventLogClickType instead!", false)]
	// RVA: 0x5851D4C Offset: 0x5851D4C VA: 0x5851D4C
	public static void LogChampionshipClick(EventLogger.ChampioshipClickType type, uint championshipType, uint championshipID) { }

	// RVA: 0x5851E6C Offset: 0x5851E6C VA: 0x5851E6C
	public static void InitCacheLogSend() { }

	// RVA: 0x5841244 Offset: 0x5841244 VA: 0x5841244
	private static void SendCachedLogs() { }

	// RVA: 0x58520DC Offset: 0x58520DC VA: 0x58520DC
	public static void InitSceneEditCacheLogSend() { }

	// RVA: 0x5842104 Offset: 0x5842104 VA: 0x5842104
	public static void SendSceneEditCachedLogs() { }

	// RVA: 0x5840D2C Offset: 0x5840D2C VA: 0x5840D2C
	private static void ReportFailedLogs() { }

	// RVA: 0x58422A4 Offset: 0x58422A4 VA: 0x58422A4
	public static void CacheFailedLogs() { }

	// RVA: 0x5852210 Offset: 0x5852210 VA: 0x5852210
	public static int StopWatchElapsedMilliseconds() { }

	// RVA: 0x58522AC Offset: 0x58522AC VA: 0x58522AC
	public static void SampleLoadTimeBegin() { }

	// RVA: 0x585235C Offset: 0x585235C VA: 0x585235C
	public static void SampleLoadTimeEnd() { }

	// RVA: 0x58523F4 Offset: 0x58523F4 VA: 0x58523F4
	private static void InitLogLobbyPerformanceStats() { }

	// RVA: 0x585272C Offset: 0x585272C VA: 0x585272C
	public static void LogLobbyPerformanceStatsLoadTime(EventLogger.PageType pageType) { }

	// RVA: 0x58529C4 Offset: 0x58529C4 VA: 0x58529C4
	public static void LogLobbyPerformanceWaitNetTime(EventLogger.PageType pageType, float wait_time_float) { }

	// RVA: 0x5852D0C Offset: 0x5852D0C VA: 0x5852D0C
	public static void LogLobbyPerformanceStatsFPS(EventLogger.PageType pageType) { }

	// RVA: 0x5852FBC Offset: 0x5852FBC VA: 0x5852FBC
	public static void SendLobbyPerformanceStats() { }

	// RVA: 0x58538A8 Offset: 0x58538A8 VA: 0x58538A8
	private static uint GetShadowOption() { }

	// RVA: 0x5853A08 Offset: 0x5853A08 VA: 0x5853A08
	public static void LogEnterGame() { }

	// RVA: 0x5854C44 Offset: 0x5854C44 VA: 0x5854C44
	public static void LogCabinWaitingEnd() { }

	// RVA: 0x58544DC Offset: 0x58544DC VA: 0x58544DC
	private static void InitLeaveGameLog() { }

	// RVA: 0x5854D0C Offset: 0x5854D0C VA: 0x5854D0C
	public static void LogEnterBattery() { }

	// RVA: 0x5854DF0 Offset: 0x5854DF0 VA: 0x5854DF0
	public static void AddPetClickCnt() { }

	// RVA: 0x5854E90 Offset: 0x5854E90 VA: 0x5854E90
	public static void AddScoreboardClickCnt() { }

	// RVA: 0x5854F30 Offset: 0x5854F30 VA: 0x5854F30
	public static void AddScoreboardWeaponSkillSwitchClickCnt() { }

	// RVA: 0x5854FD0 Offset: 0x5854FD0 VA: 0x5854FD0
	public static void AddGrowthPanelClickCnt() { }

	// RVA: 0x5855070 Offset: 0x5855070 VA: 0x5855070
	public static void AddCSRandomIconClickCnt() { }

	// RVA: 0x5855110 Offset: 0x5855110 VA: 0x5855110
	private static EventLogger.EventLeaveGameExtraInfo.AdminAbuseChatInfo GetLeaveGameAdminAbuseChat() { }

	// RVA: 0x5855248 Offset: 0x5855248 VA: 0x5855248
	public static void InitLeaveGameAdminAbuse(ulong adminUserID) { }

	// RVA: 0x58552E8 Offset: 0x58552E8 VA: 0x58552E8
	public static void AddAdminAbuseChatOpenCnt() { }

	// RVA: 0x5855380 Offset: 0x5855380 VA: 0x5855380
	public static void AddAdminAbuseChatSendCnt() { }

	// RVA: 0x5855418 Offset: 0x5855418 VA: 0x5855418
	public static void AddLoadoutButtonClickCnt(bool isInVehicle, bool isMoving) { }

	// RVA: 0x5855630 Offset: 0x5855630 VA: 0x5855630
	public static void AddWeaponExecutionTriggerCnt(int weaponID, int executionID) { }

	// RVA: 0x5855888 Offset: 0x5855888 VA: 0x5855888
	public static void AddScoreboardViewTime(int deltaTime) { }

	// RVA: 0x5855930 Offset: 0x5855930 VA: 0x5855930
	public static void AddPetId(int id) { }

	// RVA: 0x58559D0 Offset: 0x58559D0 VA: 0x58559D0
	public static void LogClickMiniMapCnt() { }

	// RVA: 0x5855AEC Offset: 0x5855AEC VA: 0x5855AEC
	public static void LogClickWaitingMapMarkCnt() { }

	// RVA: 0x5855BD4 Offset: 0x5855BD4 VA: 0x5855BD4
	public static void LogFollowEmoteBecomeDriver() { }

	// RVA: 0x5855CF0 Offset: 0x5855CF0 VA: 0x5855CF0
	public static void LogFollowEmoteJoinAsPassenger() { }

	// RVA: 0x5855E0C Offset: 0x5855E0C VA: 0x5855E0C
	public static void LogBigMapViewTimer(float timer) { }

	// RVA: 0x5855EC0 Offset: 0x5855EC0 VA: 0x5855EC0
	public static void LogCDNGuideViewTimer(ulong detalTime) { }

	// RVA: 0x5855F68 Offset: 0x5855F68 VA: 0x5855F68
	public static void LogSlideUseMoveStickCnt() { }

	// RVA: 0x5856008 Offset: 0x5856008 VA: 0x5856008
	public static void LogBigMapIsAirLineClick() { }

	// RVA: 0x58560A4 Offset: 0x58560A4 VA: 0x58560A4
	public static void LogSettingAdviceIsPopUp() { }

	// RVA: 0x585620C Offset: 0x585620C VA: 0x585620C
	public static void LogLeaveGame(bool isEndGameCall = false, bool completeLog = true) { }

	// RVA: 0x5856F60 Offset: 0x5856F60 VA: 0x5856F60
	public static void TryLogLeaveLobbySocialArea() { }

	// RVA: 0x5857104 Offset: 0x5857104 VA: 0x5857104
	public static void SendLogSlopeSlideDownDetection() { }

	// RVA: 0x5857320 Offset: 0x5857320 VA: 0x5857320
	public static void SendLogLeaveSceneEditGame() { }

	// RVA: 0x584C1F0 Offset: 0x584C1F0 VA: 0x584C1F0
	private static void NormalizeNullPublicStringFields(object target) { }

	// RVA: 0x58576D0 Offset: 0x58576D0 VA: 0x58576D0
	private static void NormalizeNullPublicStringFieldsInternal(object target, HashSet<object> visited) { }

	// RVA: 0x5858014 Offset: 0x5858014 VA: 0x5858014
	private static bool IsStringValueDictionaryType(Type targetType) { }

	// RVA: 0x585835C Offset: 0x585835C VA: 0x585835C
	private static bool IsStringListType(Type targetType) { }

	// RVA: 0x5858724 Offset: 0x5858724 VA: 0x5858724
	public static void SendLogLeaveGame() { }

	// RVA: 0x5858D54 Offset: 0x5858D54 VA: 0x5858D54
	public static void LogLeaveVehicleByOverheadRayCast() { }

	// RVA: 0x5858DF4 Offset: 0x5858DF4 VA: 0x5858DF4
	public static void LogHighPointPushTriggerPosition(Vector3 position) { }

	// RVA: 0x5859034 Offset: 0x5859034 VA: 0x5859034
	public static int HighPointPushTriggerCount() { }

	// RVA: 0x5859114 Offset: 0x5859114 VA: 0x5859114
	public static void LogParachuteInfo(bool diving_use, bool diving_joystick_use, bool isLeadJumpOff) { }

	// RVA: 0x585924C Offset: 0x585924C VA: 0x585924C
	public static void LogTechDeviceDesInfo() { }

	// RVA: 0x58592EC Offset: 0x58592EC VA: 0x58592EC
	public static void RecordAudioMixerUsage() { }

	// RVA: 0x58593F8 Offset: 0x58593F8 VA: 0x58593F8
	public static void LogHudSwitchWeaponSkinClick(uint weapon_id, uint cur_skin_id, uint pre_skin_id) { }

	// RVA: 0x5859580 Offset: 0x5859580 VA: 0x5859580
	public static void EnableLogInstantiateJank(bool enable, bool clear) { }

	// RVA: 0x58596F4 Offset: 0x58596F4 VA: 0x58596F4
	public static void StartLogInstantiateJank() { }

	// RVA: 0x58598C4 Offset: 0x58598C4 VA: 0x58598C4
	public static void EndLogInstantiateJank(GameObject go) { }

	// RVA: 0x5859D14 Offset: 0x5859D14 VA: 0x5859D14
	public static void SendLogEndGame(bool completeLog = true) { }

	[IteratorStateMachine]
	// RVA: 0x585A03C Offset: 0x585A03C VA: 0x585A03C
	private static IEnumerator DelayFCoroutine() { }

	// RVA: 0x585A0CC Offset: 0x585A0CC VA: 0x585A0CC
	public static void SetLobbyBatteryConsumption(int batteryConsumption, int lobbyTime) { }

	// RVA: 0x585A180 Offset: 0x585A180 VA: 0x585A180
	public static void ResetLobbyBatteryConsumption() { }

	// RVA: 0x585A21C Offset: 0x585A21C VA: 0x585A21C
	public static void LogHighFPSSwitch() { }

	// RVA: 0x585A328 Offset: 0x585A328 VA: 0x585A328
	public static void LogTabViewTime(EventLogger.EventNaviTabViewTime eventTypeFlashStoreTabInfo) { }

	// RVA: 0x585A3E4 Offset: 0x585A3E4 VA: 0x585A3E4
	public static void LogIngameTutorialTrigger(uint id) { }

	// RVA: 0x585A4C0 Offset: 0x585A4C0 VA: 0x585A4C0
	public static void LogIngameCSGuideTrigger(uint guideId) { }

	// RVA: 0x585A5FC Offset: 0x585A5FC VA: 0x585A5FC
	public static void LogIngameTutorialCloseInfo(uint id, uint closeid) { }

	// RVA: 0x585A6EC Offset: 0x585A6EC VA: 0x585A6EC
	public static void LogBundleNotReadyBlock(EBundleNotReadyBlockScene scene, List<EventLogger.EventTypeBundleNotReadyBlock.MissingBundleInfo> missingBundles) { }

	// RVA: 0x585A914 Offset: 0x585A914 VA: 0x585A914
	public static void LogOptionalBundleDownload(uint bundle_id, string package_name, uint download_network_status, List<uint> download_type, string complete_result, string optional_version, bool downloadSource = false, DownloadInfoSourceForm downloadForm) { }

	// RVA: 0x585AE7C Offset: 0x585AE7C VA: 0x585AE7C
	public static void LogHudSettingChange(List<HudConfigItem> configs, int prePreset, bool isSmartAdjust) { }

	// RVA: 0x585B314 Offset: 0x585B314 VA: 0x585B314
	public static void LogVehicleHudSettingChange(List<HudConfigItem> configs) { }

	// RVA: 0x585B694 Offset: 0x585B694 VA: 0x585B694
	public static void LogOptionalBundleDelete(uint bundle_id, List<uint> download_type, string optional_version, bool delete_recommend) { }

	// RVA: 0x585B7F0 Offset: 0x585B7F0 VA: 0x585B7F0
	public static void LogEventTypeTeamDownload(uint member_cnt, bool if_all_team) { }

	// RVA: 0x585B8E4 Offset: 0x585B8E4 VA: 0x585B8E4
	public static void LogNavigate(string from, string to) { }

	// RVA: 0x585BC20 Offset: 0x585BC20 VA: 0x585BC20
	public static void LogCraftlandAssetStoreClick(UGCResourceShopMetaData metaData, int type_id = 0, int event_id = 0) { }

	// RVA: 0x585BFC0 Offset: 0x585BFC0 VA: 0x585BFC0
	public static void LogCraftlandAssetStoreExposure(UGCResourceShopMetaData metaData, int type_id = 0, int event_id = 0) { }

	// RVA: 0x585C360 Offset: 0x585C360 VA: 0x585C360
	public static void LogUGCNavigate(UINavigationUtil.UINavigationFrom ui_from, string from_info, UINavigationUtil.UINavigationFrom ui_to, string to_info) { }

	// RVA: 0x585C60C Offset: 0x585C60C VA: 0x585C60C
	public static void LogTemplateSave(string uuid, string templateName, List<SceneEditObjectBase> objects, List<GraphData> graphs) { }

	// RVA: 0x585CBF8 Offset: 0x585CBF8 VA: 0x585CBF8
	public static void LogTemplateUpload(string uuid, ulong resourceId, string resourceName, int mainCategory, int category, string desc, int bPublic, int recreation, uint cost) { }

	// RVA: 0x585CDE0 Offset: 0x585CDE0 VA: 0x585CDE0
	public static void LogAssetUploadSuccess(ulong resourceId) { }

	// RVA: 0x585CF14 Offset: 0x585CF14 VA: 0x585CF14
	public static void LogAssetReport(UGCResourceShopMetaData metaData, List<uint> common_datas, string common_text, List<uint> other_datas, string other_text) { }

	// RVA: 0x585D160 Offset: 0x585D160 VA: 0x585D160
	public static void LogResoruceShopSearchPurchase(UGCResourceShopMetaData metaData, int cl_category_id, int purchase_index, bool is_ai_result, int type_id = 0, int event_id = 0) { }

	// RVA: 0x585D324 Offset: 0x585D324 VA: 0x585D324
	public static void LogClick(EventLogger.ClickType clickType, string[] hierarchy) { }

	// RVA: 0x585D78C Offset: 0x585D78C VA: 0x585D78C
	public static void LogBriefBoxClick(ulong targetID, int module, int subModule, int detail, bool isGuild) { }

	// RVA: 0x585DBE0 Offset: 0x585DBE0 VA: 0x585DBE0
	public static void LogRelayMartAddCart(int relay_mart_id, List<EventLogger.EventTypeRelayMartAddCartGoodsInfo> item_info, int discount_price, bool is_use_coupon, EventLogger.EventTypeRelayMartUsedCouponInfo used_coupon_info) { }

	// RVA: 0x585DE64 Offset: 0x585DE64 VA: 0x585DE64
	public static void LogNotificationPopUpInteraction(ENotificationPopUpType windowType, ENotificationPopUpInteractionType interactionType) { }

	// RVA: 0x585E3D4 Offset: 0x585E3D4 VA: 0x585E3D4
	public static void SendLogEventTypeTrialPickUpWeapon() { }

	// RVA: 0x585E4CC Offset: 0x585E4CC VA: 0x585E4CC
	public static void LogEventTypeTrialPickUpWeapon_TrialCollection(uint itemId) { }

	// RVA: 0x585E668 Offset: 0x585E668 VA: 0x585E668
	public static void LogEventTypeTrialPickUpWeapon_PickUpWeapon(uint weaponId) { }

	// RVA: 0x585E91C Offset: 0x585E91C VA: 0x585E91C
	public static void LogEventTypeTrialPickUpWeapon_TriggerFinalShot() { }

	// RVA: 0x585E9F0 Offset: 0x585E9F0 VA: 0x585E9F0
	public static void LogUINavigationClose(string page_name, int view_time) { }

	// RVA: 0x585ED60 Offset: 0x585ED60 VA: 0x585ED60
	public static void SendTrainingCenterEnter(int id, int sortId, int tag, int tabs, int preProcess) { }

	// RVA: 0x585EE7C Offset: 0x585EE7C VA: 0x585EE7C
	public static void LogUGCMapDetailsPopup(uint scene, string code, ulong id) { }

	// RVA: 0x585F1A8 Offset: 0x585F1A8 VA: 0x585F1A8
	public static void LogPopupWindowClose(string windowName, int viewTime) { }

	// RVA: 0x585F518 Offset: 0x585F518 VA: 0x585F518
	public static void LogRecommendList(SceneEditSlotInfo data, bool click) { }

	// RVA: 0x585F900 Offset: 0x585F900 VA: 0x585F900
	public static void OnApplicationPause(bool paused) { }

	// RVA: 0x585FBA4 Offset: 0x585FBA4 VA: 0x585FBA4
	public static void OnApplicationQuit() { }

	// RVA: 0x585FCFC Offset: 0x585FCFC VA: 0x585FCFC
	public static void InitIngameTipsSetting(uint value) { }

	// RVA: 0x585FF00 Offset: 0x585FF00 VA: 0x585FF00
	public static void LogIngameTipsSetting(uint value) { }

	// RVA: 0x585FFA0 Offset: 0x585FFA0 VA: 0x585FFA0
	public static void SendIngameTipsSetting() { }

	// RVA: 0x5860084 Offset: 0x5860084 VA: 0x5860084
	public static void SendBasicSettingLog(EventLogger.EventSettingChangeLog log) { }

	// RVA: 0x5860148 Offset: 0x5860148 VA: 0x5860148
	public static void SendMaxSettingLog(EventLogger.EventSettingChangeLog log) { }

	// RVA: 0x586020C Offset: 0x586020C VA: 0x586020C
	public static void SendOperationSettingLog(EventLogger.EventSettingChangeLog log) { }

	// RVA: 0x58602D0 Offset: 0x58602D0 VA: 0x58602D0
	public static void LogLeaveWaitingIslandBattleStarted(bool battleStarted) { }

	// RVA: 0x5860370 Offset: 0x5860370 VA: 0x5860370
	public static void LogClientPushSetting(bool is_first_login = false) { }

	// RVA: 0x58606F8 Offset: 0x58606F8 VA: 0x58606F8
	public static void LogClientSettingChange() { }

	// RVA: 0x5860824 Offset: 0x5860824 VA: 0x5860824
	public static void LogFriendRecommend(RecommendFriendInfo recommendFriend, int choose) { }

	// RVA: 0x58609C0 Offset: 0x58609C0 VA: 0x58609C0
	public static void LogMaxLobbyYardEditTime(int time) { }

	// RVA: 0x5860A9C Offset: 0x5860A9C VA: 0x5860A9C
	public static EventLogger.EventTrainingLocalGame GetTrainingLocalGameInfo() { }

	// RVA: 0x5860C58 Offset: 0x5860C58 VA: 0x5860C58
	public static void SendTrainingLocalGameLog() { }

	// RVA: 0x5860D4C Offset: 0x5860D4C VA: 0x5860D4C
	public static EventLogger.EventTypeTrainingStats GetTrainingStats() { }

	// RVA: 0x5860E70 Offset: 0x5860E70 VA: 0x5860E70
	public static void SendEventTypeTrainingStats() { }

	// RVA: 0x5860F64 Offset: 0x5860F64 VA: 0x5860F64
	public static void StartCustomRoomVoiceChat(RoomInfo info) { }

	// RVA: 0x58611F8 Offset: 0x58611F8 VA: 0x58611F8
	public static void LogCustomRoomVoiceMicClick(uint micClick, uint hornClick) { }

	// RVA: 0x58612F0 Offset: 0x58612F0 VA: 0x58612F0
	public static void LogCustomRoomVoiceState(bool micOn, bool hornOn) { }

	// RVA: 0x58613E0 Offset: 0x58613E0 VA: 0x58613E0
	public static void SendCustomRoomVoiceChat() { }

	// RVA: 0x5861530 Offset: 0x5861530 VA: 0x5861530
	public static EventLogger.EventWereWolvesGame GetEventWereWolvesGame() { }

	// RVA: 0x5861654 Offset: 0x5861654 VA: 0x5861654
	public static void SendWereWolvesGameLog() { }

	[CompilerGenerated]
	// RVA: 0x58617B4 Offset: 0x58617B4 VA: 0x58617B4
	private static int get_BRDeadSourceReason() { }

	[CompilerGenerated]
	// RVA: 0x5861830 Offset: 0x5861830 VA: 0x5861830
	public static void set_BRDeadSourceReason(int value) { }

	// RVA: 0x58618BC Offset: 0x58618BC VA: 0x58618BC
	public static void SendBRDeadInfo(int deadReason) { }

	// RVA: 0x5861C14 Offset: 0x5861C14 VA: 0x5861C14
	public static EventLogger.EventShareWebViewScreenShotExtraInfo GetCurrentWebViewScreenshotInfo() { }

	// RVA: 0x5861CB8 Offset: 0x5861CB8 VA: 0x5861CB8
	public static void SetCurrentWebViewScreenshotInfo(string url, string activityName) { }

	// RVA: 0x5861E20 Offset: 0x5861E20 VA: 0x5861E20
	public static void ClearCurrentWebViewScreenshotInfo() { }

	// RVA: 0x5861EB8 Offset: 0x5861EB8 VA: 0x5861EB8
	public static void OnSystemScreenShot() { }

	// RVA: 0x58625B0 Offset: 0x58625B0 VA: 0x58625B0
	public static void LogMatchSuccessLoading() { }

	// RVA: 0x5862704 Offset: 0x5862704 VA: 0x5862704
	public static void SendMVPInfoLog(uint rank, bool isMVP) { }

	// RVA: 0x58628E8 Offset: 0x58628E8 VA: 0x58628E8
	public static void SendRegisterCreateNameLog(uint intitleTime, uint sourceType) { }

	// RVA: 0x58629D8 Offset: 0x58629D8 VA: 0x58629D8
	public static void SendBRTacticalReviewLog(ulong matchId, int durationTime, int reviewTime, int matchTime, int channel) { }

	// RVA: 0x5862AF4 Offset: 0x5862AF4 VA: 0x5862AF4
	public static void SendReplaySaveStatsLog(bool success, uint match, uint game, uint group, byte rank) { }

	// RVA: 0x5862C14 Offset: 0x5862C14 VA: 0x5862C14
	public static void SendHighlightsTriggerLog(uint match, uint game, uint group, uint map, ulong matchID, float time) { }

	// RVA: 0x5862D58 Offset: 0x5862D58 VA: 0x5862D58
	public static void SendReplaySaveInfoLog(uint match, uint game, uint group, uint map, ulong matchID, uint channel, bool highlight, float replayTime, float highlightTime, byte rank, List<EventLogger.HightlightEventInfoData> highlight_event_infos) { }

	// RVA: 0x5862EF8 Offset: 0x5862EF8 VA: 0x5862EF8
	public static void SendReplayHighlightFilterSetting(uint event_id, bool if_check, ulong match_id) { }

	// RVA: 0x5862FF8 Offset: 0x5862FF8 VA: 0x5862FF8
	public static void SendCupLobbyResultLog(bool isShow, bool isDraw) { }

	// RVA: 0x5863120 Offset: 0x5863120 VA: 0x5863120
	public static void SendWorkshopSceneEditLog(uint totalTime, uint closeCnt, uint closeTime, uint editCnt, uint freeTime, uint adjustFloorUpCnt, uint adjustFloorDownCnt, float adjustFloorMaxHeight, uint topViewTime, uint topViewCnt, uint maxGroupedCnt, uint slot_id, string workshop_code, uint game_mode, uint debug_time, uint debug_cnt, uint saveCount, Dictionary<uint, uint> saveErrorInfos, uint intersectionEditTime, uint clickConsoleCnt, uint clickConsoleLinkCnt, uint preAutoSaveSetting, uint curAutoSaveSetting, uint autoSaveSuccessCnt, uint autoSaveFailCnt, uint timeline_asset_cnt, List<EventLogger.EventTypeWorkshopSceneEdit.TimelineTrackInfo> timeline_track_info, uint timeline_track_edit_time, uint timeline_scene_edit_time, uint timeline_asset_avg_duration, bool is_halfway_join_enabled, List<uint> timeline_switch_camera_track_cnt, uint timeline_camera_track_fpv_edit_time, uint timeline_camera_track_normal_edit_time, List<EventLogger.EventTypeWorkshopSceneEdit.TimelineAnimationTrackInfo> timeline_animation_track_info, List<EventLogger.EventTypeWorkshopSceneEdit.TimelineAudioTrackInfo> timeline_audio_track_info, uint timeline_event_track_send_cnt, uint timeline_audience_pers_btn_cnt) { }

	// RVA: 0x5863930 Offset: 0x5863930 VA: 0x5863930
	public static void SendCDNTransferTrafficMonitor(uint type, ulong transfer_size, uint transfer_time) { }

	// RVA: 0x5863A30 Offset: 0x5863A30 VA: 0x5863A30
	public static void SendGuildWarCabinPanelViewTime(ulong view_time) { }

	// RVA: 0x5863C30 Offset: 0x5863C30 VA: 0x5863C30
	public static void LogEventTypeRecruitQuickSwitchTeam() { }

	// RVA: 0x5863D40 Offset: 0x5863D40 VA: 0x5863D40
	public static void SendUGCCLSourceNewbieMapFetchSuccessLog(string workshopCode) { }

	// RVA: 0x5863E68 Offset: 0x5863E68 VA: 0x5863E68
	public static void SendUGCCLSourceNewbieMapFetchFailLog(string workshopCode, EventLogger.EventTypeUGCCLSourceNewbieMapFetchResult.EFailReason failReason) { }

	// RVA: 0x5863F94 Offset: 0x5863F94 VA: 0x5863F94
	public static void SendUGCCLSourceNewbieResDownloadCompleteLog(string workshopCode, int duration, int attemptCnt) { }

	// RVA: 0x58640DC Offset: 0x58640DC VA: 0x58640DC
	public static void SendUGCCLSourceNewbieResDownloadFailLog(string workshopCode, EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason failReason, int duration, int attemptCnt) { }

	// RVA: 0x5864228 Offset: 0x5864228 VA: 0x5864228
	public static void SendUGCCLSourceNewbieFlowFailActionLog(string workshopCode, EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailStage failStage, EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason failReason, EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EAction action, EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EActionType actionType) { }

	// RVA: 0x5864384 Offset: 0x5864384 VA: 0x5864384
	public static void SendSplashBannerPopupLog(uint id) { }

	// RVA: 0x58644F8 Offset: 0x58644F8 VA: 0x58644F8
	public static void SendNewBieSplashBannerPopupLog() { }

	// RVA: 0x5864654 Offset: 0x5864654 VA: 0x5864654
	public static void SendGuildWarSplashBannerPopupLog(EventLogger.EGuildWarSplashBannerType type) { }

	// RVA: 0x58647C8 Offset: 0x58647C8 VA: 0x58647C8
	public static void SendLocalNotificationStats(EventLogger.EventLocalNotificationStats stats) { }

	// RVA: 0x586488C Offset: 0x586488C VA: 0x586488C
	public static void SendEventRemoteNotification(string env_name, string task_id, uint event_push_type = 0) { }

	// RVA: 0x58649DC Offset: 0x58649DC VA: 0x58649DC
	public static void SendEventFcmRmtNtfRecv(EventLogger.EventFcmRmtNtfRecv e) { }

	// RVA: 0x5864AA8 Offset: 0x5864AA8 VA: 0x5864AA8
	public static void LogEventPushLinkReturn(string url, string pushType) { }

	// RVA: 0x5864BE4 Offset: 0x5864BE4 VA: 0x5864BE4
	public static void SendEventTypeDefaultMusicClick(bool click) { }

	// RVA: 0x5864CC0 Offset: 0x5864CC0 VA: 0x5864CC0
	public static void SendEventTypeHackClientFix(uint fix_type) { }

	// RVA: 0x5864D9C Offset: 0x5864D9C VA: 0x5864D9C
	public static void LogIFixContentCheckInfo() { }

	// RVA: 0x5864F0C Offset: 0x5864F0C VA: 0x5864F0C
	public static void SendEventUniversalLinkGoto(string universal_link) { }

	// RVA: 0x5864FF4 Offset: 0x5864FF4 VA: 0x5864FF4
	public static void SendEventNewModeGoto(uint gameMode, uint matchMode, uint groupMode, uint from) { }

	// RVA: 0x5865104 Offset: 0x5865104 VA: 0x5865104
	public static bool SendUGCLoginInfo() { }

	// RVA: 0x586527C Offset: 0x586527C VA: 0x586527C
	public static void LogEventTypeFullScreenAnimation(FullscreenCgDesc cgDesc, uint lotteryID = 0, uint lotterySubID = 0, uint season = 0, float playTime = 0, float animTime = 0, uint isPlayActively = 0) { }

	// RVA: 0x586546C Offset: 0x586546C VA: 0x586546C
	public static void ConstructEventTypeVoiceConnectInfo(RoomInfo joinRequest) { }

	// RVA: 0x5865824 Offset: 0x5865824 VA: 0x5865824
	public static void AddVoiceConnectInfo(bool is_disconnect) { }

	// RVA: 0x58656CC Offset: 0x58656CC VA: 0x58656CC
	public static void LogEventVoiceConnectInfo() { }

	// RVA: 0x58659F0 Offset: 0x58659F0 VA: 0x58659F0
	public static void LogEventGuestSAFPermission(int result) { }

	// RVA: 0x5865ACC Offset: 0x5865ACC VA: 0x5865ACC
	private static string GetStoragePermissionDeviceId() { }

	// RVA: 0x5865C24 Offset: 0x5865C24 VA: 0x5865C24
	public static void LogEventAndroidRegisterStoragePermission(int type, int result = -1) { }

	// RVA: 0x5865D40 Offset: 0x5865D40 VA: 0x5865D40
	public static void LogEventMapSelected(uint matchMode, uint gameMode, List<uint> mapIdList) { }

	// RVA: 0x5865F20 Offset: 0x5865F20 VA: 0x5865F20
	public static void LogEventTypeMatchMakingCancel(uint gameMode, uint matchMode, uint groupMode, float waitTimeSecs) { }

	// RVA: 0x5866034 Offset: 0x5866034 VA: 0x5866034
	public static void LogEventTypeFriendRecommendPopup(ulong recommendAccountId, EventLogger.ERecommendPopupStatus status) { }

	// RVA: 0x5866128 Offset: 0x5866128 VA: 0x5866128
	public static void LogEventTypeExpansionGroupInvite(ulong account_id, string region, uint game_mode, uint match_mode, uint before_group_mode, uint after_group_mode, uint type, ulong receiverID, ulong group_id) { }

	// RVA: 0x58662AC Offset: 0x58662AC VA: 0x58662AC
	public static void LogEventTypeFFAssist(List<EventLogger.EventTypeAssistInfos> assistInfos) { }

	// RVA: 0x58663BC Offset: 0x58663BC VA: 0x58663BC
	public static void LogEventTypeFFAssistNotice(List<EventLogger.EventTypeAssistNoticeInfos> assistNoticeInfos) { }

	// RVA: 0x58664CC Offset: 0x58664CC VA: 0x58664CC
	public static void LogEventTypeVeteranIntimacyInfo(List<EventLogger.IntimacyInfo> intimacyInfos, uint leaveDays) { }

	// RVA: 0x58665F8 Offset: 0x58665F8 VA: 0x58665F8
	public static void LogEventTypeLoginSummary(EventLogger.EventTypeLoginSummary data) { }

	// RVA: 0x58666F4 Offset: 0x58666F4 VA: 0x58666F4
	public static void LogEventTypeVeteranGamePlayTrigger() { }

	// RVA: 0x58667A0 Offset: 0x58667A0 VA: 0x58667A0
	public static void LogEventTypeVeteranGamePlayMatchTrigger() { }

	// RVA: 0x586684C Offset: 0x586684C VA: 0x586684C
	public static void LogEventTypeVeteranTagMatchStats(uint main_group_id, uint[] sub_group_ids, uint[] barrage_types, uint is_group_highlight, uint player_choice) { }

	// RVA: 0x5866A70 Offset: 0x5866A70 VA: 0x5866A70
	public static void LogEventTypeVeteranNewHotTagTrigger(uint game_mode, string tag, int type) { }

	// RVA: 0x5866B8C Offset: 0x5866B8C VA: 0x5866B8C
	public static void LogSceneEditFunnelEnterUGCLog() { }

	// RVA: 0x5867174 Offset: 0x5867174 VA: 0x5867174
	public static void LogSceneEditFunnelCreateMap() { }

	// RVA: 0x586775C Offset: 0x586775C VA: 0x586775C
	public static void CDNDownFail(string targetUrl, int failType, string failReason) { }

	// RVA: 0x5867CEC Offset: 0x5867CEC VA: 0x5867CEC
	public static void LogProtocolStats(string protocol, uint returnTime, uint status_code) { }

	// RVA: 0x58681A8 Offset: 0x58681A8 VA: 0x58681A8
	public static void LogSplashBannerClose(uint bannerId, bool isCheck) { }

	// RVA: 0x586832C Offset: 0x586832C VA: 0x586832C
	public static void LogUGCDownloadToRecreation(string workshopCode, ulong authorId, uint mapScene, uint slotID) { }

	// RVA: 0x5868450 Offset: 0x5868450 VA: 0x5868450
	public static void LogUGCSurveyFeedback(uint issue1_option_id, uint[] issue2_option_ids, string detail_comments, uint survey_scene, string[] screenshot_urls, string[] video_urls, string language, string platform, string device_model, string os_version, string project_id, string project_name, string project_url, uint mode_template_id, uint group_mode, string editor_version, string game_version, string resource_version, string network_type, string report_log) { }

	// RVA: 0x586873C Offset: 0x586873C VA: 0x586873C
	public static void LogUGCMapSurveyURLExposed(string workshop_code, uint map_scene, ulong match_id, uint accu_match_cnt, uint click_survey_cnt) { }

	// RVA: 0x5868878 Offset: 0x5868878 VA: 0x5868878
	public static void LogUGCOutGameMatchResultPage(string workshop_code, ulong match_id, ulong group_id, bool is_like, bool is_dislike, bool is_subs_before, uint subs_action, bool is_click_mapcomment, bool is_click_moremaps, bool is_click_newgame, ulong author_id) { }

	// RVA: 0x5868A24 Offset: 0x5868A24 VA: 0x5868A24
	public static void SendPermanentValueToWeaponSkinLog(uint weapon_skin_id, uint cur_permanent_value, uint acc_permanent_value) { }

	// RVA: 0x5868B20 Offset: 0x5868B20 VA: 0x5868B20
	public static void OnScreenShotMessageWindowClose(uint returnTime) { }

	// RVA: 0x5869008 Offset: 0x5869008 VA: 0x5869008
	public static void SendItemsLoveChangeLog(List<EventLogger.EventTypeItemsLoveChange.ItemChangeInfo> list) { }

	// RVA: 0x5869114 Offset: 0x5869114 VA: 0x5869114
	public static void SendMMTotalTimeLog() { }

	// RVA: 0x58691C0 Offset: 0x58691C0 VA: 0x58691C0
	public static void SetMMTotalTimeLogsStartSolo() { }

	// RVA: 0x586976C Offset: 0x586976C VA: 0x586976C
	public static void LogEventTypePrimeShare(ulong actionAccountID, bool isShareActive) { }

	// RVA: 0x5869B5C Offset: 0x5869B5C VA: 0x5869B5C
	public static void LogEventTypePrimeShareSuccess(ulong actionAccountID, bool isShareActive, uint[] itemInfo, int shareeRemainsTime) { }

	// RVA: 0x5869D30 Offset: 0x5869D30 VA: 0x5869D30
	public static void LogEventTypePrimeShareCancel(int source, int remainTimes, uint[] itemInfo) { }

	// RVA: 0x5869E6C Offset: 0x5869E6C VA: 0x5869E6C
	public static void SetMMTotalTimeLogsStartGroup() { }

	// RVA: 0x586A498 Offset: 0x586A498 VA: 0x586A498
	public static void SetMMTotalTimeLogsEnd(MMresult result, ulong matchId, int mapId) { }

	// RVA: 0x586A7DC Offset: 0x586A7DC VA: 0x586A7DC
	public static void InitEventLoginTime() { }

	// RVA: 0x586A8E8 Offset: 0x586A8E8 VA: 0x586A8E8
	public static void LogLoginSdkTime(float t) { }

	// RVA: 0x586A9F0 Offset: 0x586A9F0 VA: 0x586A9F0
	public static void LogLoginServerTime(float t) { }

	// RVA: 0x586AAF8 Offset: 0x586AAF8 VA: 0x586AAF8
	public static void LogTimeSinceGameStartup(int t) { }

	// RVA: 0x586ABCC Offset: 0x586ABCC VA: 0x586ABCC
	public static void LogLauncherLoadingTime(float t) { }

	// RVA: 0x586ACD0 Offset: 0x586ACD0 VA: 0x586ACD0
	public static void LogLauncherHotUpdateTime(float t) { }

	// RVA: 0x586AD7C Offset: 0x586AD7C VA: 0x586AD7C
	public static void LogLauncherOptionalDownloadTime(float t) { }

	// RVA: 0x586AE28 Offset: 0x586AE28 VA: 0x586AE28
	public static void LogLauncherMultiRegionDownloadTime(float t) { }

	// RVA: 0x586AED4 Offset: 0x586AED4 VA: 0x586AED4
	public static void LogRetrieveVersionTime(float t) { }

	// RVA: 0x586AFDC Offset: 0x586AFDC VA: 0x586AFDC
	public static void LogHotUpdateDownloadTime(float t) { }

	// RVA: 0x586B0E4 Offset: 0x586B0E4 VA: 0x586B0E4
	public static void SendLoginTime(bool isEmulator) { }

	// RVA: 0x586B798 Offset: 0x586B798 VA: 0x586B798
	public static void SendWebViewMemoryOptimization() { }

	// RVA: 0x586B7D8 Offset: 0x586B7D8 VA: 0x586B7D8
	public static void LogNetworkSetting(bool isMultiSessionEnable) { }

	// RVA: 0x586B92C Offset: 0x586B92C VA: 0x586B92C
	public static void LogEventTypePreloadResourceStaticsInfo() { }

	// RVA: 0x586BB18 Offset: 0x586BB18 VA: 0x586BB18
	public static void LogEventTypePoolStaticsInfo() { }

	// RVA: 0x586BD04 Offset: 0x586BD04 VA: 0x586BD04
	public static void LogEventTypeLocTransUseInfo() { }

	// RVA: 0x586BEB0 Offset: 0x586BEB0 VA: 0x586BEB0
	public static void LogAutoSearchItemInfo(uint itemDataID) { }

	// RVA: 0x586C0FC Offset: 0x586C0FC VA: 0x586C0FC
	public static void LogAutoSearchPickInfo(uint itemDataID) { }

	// RVA: 0x586C348 Offset: 0x586C348 VA: 0x586C348
	public static void LogBagThrowItems(uint itemDataID, int itemNum, int isStack, int isSplit, int isThrowAll) { }

	// RVA: 0x586C4F4 Offset: 0x586C4F4 VA: 0x586C4F4
	public static void LogBagOpenTime(int openTime, int isStack) { }

	// RVA: 0x586C660 Offset: 0x586C660 VA: 0x586C660
	public static void LogBagOpenOnStrop() { }

	// RVA: 0x5856B94 Offset: 0x5856B94 VA: 0x5856B94
	public static void LogAutoSearchTime(bool resetSearchTime) { }

	// RVA: 0x586C700 Offset: 0x586C700 VA: 0x586C700
	public static void LogWeaponGlorySetting(uint cfg_id, ulong leaderboard_id, uint weapon_id, uint rank, bool is_active) { }

	// RVA: 0x586C870 Offset: 0x586C870 VA: 0x586C870
	public static void LogUGCCustomCoverSetting(SceneEditSlotInfo info, EUGCScene settingScene, EventLogger.EventUGCCoverSettingType settingMode, EventLogger.EventUGCCoverActionType action) { }

	// RVA: 0x586C9CC Offset: 0x586C9CC VA: 0x586C9CC
	public static void LogUGCPlatformStudioSetting(bool preValue, bool curValue) { }

	// RVA: 0x586CB6C Offset: 0x586CB6C VA: 0x586CB6C
	public static void LogUGCAIThemeGenerateInfo(uint slotid, uint themeid, string code, List<DBFNJIHFFON> itemList, List<Vector3> areaInfos, bool isrefresh, uint mapId, uint areaId, uint planId, uint s1Cnt, uint s2Cnt) { }

	// RVA: 0x586D014 Offset: 0x586D014 VA: 0x586D014
	public static void LogMicVoiceSetting(EGameVoiceListenMode speaker, EGameVoiceListenMode mic) { }

	// RVA: 0x586D59C Offset: 0x586D59C VA: 0x586D59C
	public static void LogBagShowSetting(bool isShowLobby, bool isShowInCSGame, bool isShowInOtherGame) { }

	// RVA: 0x586D69C Offset: 0x586D69C VA: 0x586D69C
	public static void LogOutGameReport(uint report_scene, ulong reportee, uint reason, string extra_info) { }

	// RVA: 0x586D7C0 Offset: 0x586D7C0 VA: 0x586D7C0
	public static void LogClanReport(ulong clan_id, uint reason, string clan_name, string slogan, string clan_region) { }

	// RVA: 0x586D920 Offset: 0x586D920 VA: 0x586D920
	public static void LogUGCCreateRoomParamSetting(IKKNEDGDNIN roomParams, RoomInfo info) { }

	// RVA: 0x586E264 Offset: 0x586E264 VA: 0x586E264
	public static void EventLogUGCConfirmResDownload(UGCSimpleDownloadTask ugcDownloadTask) { }

	// RVA: 0x586E430 Offset: 0x586E430 VA: 0x586E430
	public static void StartLogCPUFrequencies(EventLogger.CPUFreqRecordType recordType) { }

	// RVA: 0x586E484 Offset: 0x586E484 VA: 0x586E484
	public static void ForceEndLogCPUFrequencies() { }

	// RVA: 0x586E4C4 Offset: 0x586E4C4 VA: 0x586E4C4
	public static void LogCPUFrequencies() { }

	// RVA: 0x586E504 Offset: 0x586E504 VA: 0x586E504
	private static void InitCPUFreqRecording(EventLogger.CPUFreqRecordType recordType) { }

	// RVA: 0x586E558 Offset: 0x586E558 VA: 0x586E558
	private static void RecordCPUFrequencies(List<List<long>> cpuFrequencies) { }

	// RVA: 0x586E5AC Offset: 0x586E5AC VA: 0x586E5AC
	private static void FindBigLittleCore(List<List<long>> cpuFrequencies) { }

	// RVA: 0x586E600 Offset: 0x586E600 VA: 0x586E600
	private static void PrepareCPUFreqReportData() { }

	// RVA: 0x586E640 Offset: 0x586E640 VA: 0x586E640
	private static void ResetCPUFreqData() { }

	// RVA: 0x586E680 Offset: 0x586E680 VA: 0x586E680
	private static void AnalyseAndSendCPUFrequencies() { }

	// RVA: 0x586E6C0 Offset: 0x586E6C0 VA: 0x586E6C0
	public static void RecordAudioInfo(AudioClip clip) { }

	// RVA: 0x586E714 Offset: 0x586E714 VA: 0x586E714
	public static void SendResourceInfo() { }

	// RVA: 0x586E754 Offset: 0x586E754 VA: 0x586E754
	public static void SendHighPingPopUpLog(int groupMode, uint choice) { }

	// RVA: 0x586E844 Offset: 0x586E844 VA: 0x586E844
	public static void SendReplaykitSettingLog(bool microphone, bool ingame, bool lobby, int type) { }

	// RVA: 0x586E964 Offset: 0x586E964 VA: 0x586E964
	public static void SendReplaykitDeleteLog(int video_time, int type) { }

	// RVA: 0x586EA54 Offset: 0x586EA54 VA: 0x586EA54
	public static void SendReplaykitSaveLog(bool success, uint match_mode, uint game_mode, int video_time, int type) { }

	// RVA: 0x586EB74 Offset: 0x586EB74 VA: 0x586EB74
	public static void OnJoinFloatingLand() { }

	// RVA: 0x5856D30 Offset: 0x5856D30 VA: 0x5856D30
	public static void OnLeaveFloatingLand() { }

	// RVA: 0x586ECB0 Offset: 0x586ECB0 VA: 0x586ECB0
	public static void SendEventTypeLobbyMessage(uint channelType, uint messageId, uint sceneId) { }

	// RVA: 0x586EDAC Offset: 0x586EDAC VA: 0x586EDAC
	public static void LogEventTypeAntiAddictionBindPhone(EBindPhoneOpt opt, string oldNumber, string newNumber, string res) { }

	// RVA: 0x586EEE8 Offset: 0x586EEE8 VA: 0x586EEE8
	public static void LogEventTypeAntiAddictionChoose(bool isAdult, bool isFirst) { }

	// RVA: 0x586EFDC Offset: 0x586EFDC VA: 0x586EFDC
	public static void LogEventTypeAntiAddictionChooseBR(bool isSkipped, string ageGroup, string verificationStatus, EventLogger.ChooseBRTriggerScene triggerScene, int ageState, bool isManual) { }

	// RVA: 0x586F174 Offset: 0x586F174 VA: 0x586F174
	public static void LogEventTypePlatformAgeVerifyBR(bool isSuccess, string finalResult, int retryNum) { }

	// RVA: 0x586F2CC Offset: 0x586F2CC VA: 0x586F2CC
	public static void LogEventTypeAntiAddictionPrecheck_IP_US(string ip_region, bool is_minor, bool is_valid_region) { }

	// RVA: 0x586F3E8 Offset: 0x586F3E8 VA: 0x586F3E8
	public static void LogEventTypeAntiAddictionChoose_IP_US(UserAgeMgr.AgeResult ageResult, bool isAllowed, bool isErrorLogin = false) { }

	// RVA: 0x586F68C Offset: 0x586F68C VA: 0x586F68C
	public static void LogEventTypeAntiAddictionBanAck_IP_US(string installID) { }

	// RVA: 0x586F7CC Offset: 0x586F7CC VA: 0x586F7CC
	public static void LogEventTypeAntiAddictionBan(bool inLobby, EventLogger.AntiAddictionBanTriggerScene triggerScene = 1) { }

	// RVA: 0x586F8C0 Offset: 0x586F8C0 VA: 0x586F8C0
	public static void CacheMinorChatReport(ulong adultAccountId, string adultAccountNickname, int channelType, ulong time) { }

	// RVA: 0x586FD34 Offset: 0x586FD34 VA: 0x586FD34
	public static void CacheMinorVoiceReport(ulong adultAccountId, string adultAccountNickname, int channelType, ulong time) { }

	// RVA: 0x5870168 Offset: 0x5870168 VA: 0x5870168
	public static void LogEventTypeMinorChatReport() { }

	// RVA: 0x5870260 Offset: 0x5870260 VA: 0x5870260
	public static void LogEventTypeMinorVoiceReport() { }

	// RVA: 0x5870358 Offset: 0x5870358 VA: 0x5870358
	public static void LogEventTypeUGCPlayerCustom(uint roundId, string[] keys, object[] values) { }

	// RVA: 0x58707D8 Offset: 0x58707D8 VA: 0x58707D8
	public static void LogEventTypeUGCCreativeModeRoundStatsClient(uint roundId, string[] keys, object[] values) { }

	// RVA: 0x5870C58 Offset: 0x5870C58 VA: 0x5870C58
	public static void LogEventTypeMetropolisChat(EventLogger.EventTypeMetropolisChatSummary log) { }

	// RVA: 0x5870D1C Offset: 0x5870D1C VA: 0x5870D1C
	public static void LogFrontEndGameFPS() { }

	// RVA: 0x587133C Offset: 0x587133C VA: 0x587133C
	public static void EndLogFrontEndGameFPS() { }

	// RVA: 0x58532BC Offset: 0x58532BC VA: 0x58532BC
	public static string GetJankInfoJson() { }

	// RVA: 0x587148C Offset: 0x587148C VA: 0x587148C
	public static void LogCustomRoomVoiceTime(uint roomTime, uint teamTime) { }

	// RVA: 0x587165C Offset: 0x587165C VA: 0x587165C
	public static void LogCustomRoomVoiceChange(uint count) { }

	// RVA: 0x5871894 Offset: 0x5871894 VA: 0x5871894
	public static void RegisterEventLogVoice(EventLogger.EventVoiceTimeRecord eventLog) { }

	// RVA: 0x586D370 Offset: 0x586D370 VA: 0x586D370
	public static void RecordVoiceTimeInfo(EGameVoiceListenMode speaker, EGameVoiceListenMode mic) { }

	// RVA: 0x5871A48 Offset: 0x5871A48 VA: 0x5871A48
	public static void LogSocialHubSoftCloseChoice(ulong matchId, ulong nextMatchId, bool isActive) { }

	// RVA: 0x5871B5C Offset: 0x5871B5C VA: 0x5871B5C
	public static void LogSocialHubOffline(ulong enterTs, ulong exitTs) { }

	// RVA: 0x5871C64 Offset: 0x5871C64 VA: 0x5871C64
	public static void LogSocialHubLWWatch(ulong matchId, ulong startTs, ulong endTs) { }

	// RVA: 0x5871DDC Offset: 0x5871DDC VA: 0x5871DDC
	public static void InitSocialHubMicVoiceTime(EGameVoiceListenMode microphoneMode) { }

	// RVA: 0x5872214 Offset: 0x5872214 VA: 0x5872214
	public static void RecordSocialHubMicVoiceMode(EGameVoiceListenMode microphoneMode) { }

	// RVA: 0x587201C Offset: 0x587201C VA: 0x587201C
	public static void SendSocialHubMicVoiceTime() { }

	// RVA: 0x5872318 Offset: 0x5872318 VA: 0x5872318
	private static EventLogger.EventTypeSocialHubPersonalInfoTrigger GetSocialHubPersonalInfoTriggerLog() { }

	// RVA: 0x5872544 Offset: 0x5872544 VA: 0x5872544
	private static EventLogger.EventTypeSocialHubPersonalInfoTrigger.TriggerDetail GetOrCreateSocialHubTriggerDetail(List<EventLogger.EventTypeSocialHubPersonalInfoTrigger.TriggerDetail> list, int triggerSource) { }

	// RVA: 0x5872704 Offset: 0x5872704 VA: 0x5872704
	private static void AddUniqueAccount(List<ulong> list, ulong accountId) { }

	// RVA: 0x5872830 Offset: 0x5872830 VA: 0x5872830
	private static void LogSocialHubPersonalInfoTriggerDetail(List<EventLogger.EventTypeSocialHubPersonalInfoTrigger.TriggerDetail> list, EventLogger.ESocialHubPersonalInfoTriggerSource source, ulong targetAccountId, bool isClick) { }

	// RVA: 0x587295C Offset: 0x587295C VA: 0x587295C
	private static bool IsValidSocialHubPersonalInfoTriggerDetail(EventLogger.ESocialHubPersonalInfoTriggerSource source, ulong targetAccountId) { }

	// RVA: 0x58729C4 Offset: 0x58729C4 VA: 0x58729C4
	public static void LogSocialHubPersonalInfoTrigger(EventLogger.ESocialHubPersonalInfoTriggerSource source, ulong targetAccountId) { }

	// RVA: 0x5872AEC Offset: 0x5872AEC VA: 0x5872AEC
	public static void LogSocialHubPersonalInfoClick(EventLogger.ESocialHubPersonalInfoTriggerSource source, ulong targetAccountId) { }

	// RVA: 0x5872C14 Offset: 0x5872C14 VA: 0x5872C14
	public static void LogSocialHubAddFriendTrigger(EventLogger.ESocialHubPersonalInfoTriggerSource source, ulong targetAccountId) { }

	// RVA: 0x5872D3C Offset: 0x5872D3C VA: 0x5872D3C
	public static void LogSocialHubAddFriendClick(EventLogger.ESocialHubPersonalInfoTriggerSource source, ulong targetAccountId) { }

	// RVA: 0x5872E64 Offset: 0x5872E64 VA: 0x5872E64
	public static void LogSocialHubGroupInviteTrigger(EventLogger.ESocialHubPersonalInfoTriggerSource source, ulong targetAccountId) { }

	// RVA: 0x5872F8C Offset: 0x5872F8C VA: 0x5872F8C
	public static void LogSocialHubGroupInviteClick(EventLogger.ESocialHubPersonalInfoTriggerSource source, ulong targetAccountId) { }

	// RVA: 0x58730B4 Offset: 0x58730B4 VA: 0x58730B4
	public static void LogSocialIslandVoice(uint enterTime, uint exitTime, uint voiceOnTime, uint voiceMicTime, uint chat, float vehicleTime, uint block) { }

	// RVA: 0x5873278 Offset: 0x5873278 VA: 0x5873278
	public static void LogSpecialModeDisplayClick(ulong matchid, bool isEntrance) { }

	// RVA: 0x587346C Offset: 0x587346C VA: 0x587346C
	public static void LogSpecialModeDisplaySend() { }

	// RVA: 0x5873560 Offset: 0x5873560 VA: 0x5873560
	public static void InitNewMicVoiceTime() { }

	// RVA: 0x5873970 Offset: 0x5873970 VA: 0x5873970
	public static void RecordMicTime(bool open) { }

	// RVA: 0x5873AFC Offset: 0x5873AFC VA: 0x5873AFC
	public static void RecordChangeToMicPressPrivacy(bool isChangeToAll) { }

	// RVA: 0x5873C04 Offset: 0x5873C04 VA: 0x5873C04
	public static void RecordChangeToMicPressCnt() { }

	// RVA: 0x5873CD8 Offset: 0x5873CD8 VA: 0x5873CD8
	public static void RecordLowVolumeCnt() { }

	// RVA: 0x5873DAC Offset: 0x5873DAC VA: 0x5873DAC
	public static void RecordRecevierTime(bool open) { }

	// RVA: 0x5873F38 Offset: 0x5873F38 VA: 0x5873F38
	public static void RecordMicVoiceServiceOK() { }

	// RVA: 0x5874038 Offset: 0x5874038 VA: 0x5874038
	public static void RecordMicVoiceOffline() { }

	// RVA: 0x587370C Offset: 0x587370C VA: 0x587370C
	public static void SendRecordMicVoiceLog() { }

	// RVA: 0x5874138 Offset: 0x5874138 VA: 0x5874138
	public static void LogEventDuoEmote(ulong inviter, uint emoteId, bool inLobby, bool success, ulong inviteeAccount) { }

	// RVA: 0x58742C4 Offset: 0x58742C4 VA: 0x58742C4
	public static void LogEventCooperateEmote(ulong leader, List<ulong> servants, uint emoteId) { }

	// RVA: 0x5874564 Offset: 0x5874564 VA: 0x5874564
	public static void LogEventDanceGroupEmote(ulong leader, uint emoteId, int joinCnt) { }

	// RVA: 0x587472C Offset: 0x587472C VA: 0x587472C
	public static void LogBundleBoxClick(uint[] itemIds) { }

	// RVA: 0x58748C8 Offset: 0x58748C8 VA: 0x58748C8
	public static void RecordAloneActionPopupCnt() { }

	// RVA: 0x587499C Offset: 0x587499C VA: 0x587499C
	public static void RecordAutoEnemyPinCount() { }

	// RVA: 0x5874A70 Offset: 0x5874A70 VA: 0x5874A70
	private static EventLogger.SmartBubbleInfo GetOrCreateSmartBubbleInfo(int type, int bubbleId) { }

	// RVA: 0x5874D00 Offset: 0x5874D00 VA: 0x5874D00
	public static void RecordFistEmojiSmartTrigger() { }

	// RVA: 0x5874E00 Offset: 0x5874E00 VA: 0x5874E00
	public static void RecordFistEmojiSmartClick() { }

	// RVA: 0x5874F00 Offset: 0x5874F00 VA: 0x5874F00
	public static void RecordFistEmojiSmartSuccess() { }

	// RVA: 0x5875000 Offset: 0x5875000 VA: 0x5875000
	public static void RecordEmojiUseInfo(int emojiId) { }

	// RVA: 0x5875254 Offset: 0x5875254 VA: 0x5875254
	public static void RecordMapPinInfo(ODCBFLLAEKD pointType, bool isMultiLockAirdrop = false) { }

	// RVA: 0x5875404 Offset: 0x5875404 VA: 0x5875404
	public static void RecordBroadcastInfo(string key, int durationMs) { }

	// RVA: 0x5875628 Offset: 0x5875628 VA: 0x5875628
	public static void RecordSmartBubbleTrigger(int bubbleId) { }

	// RVA: 0x58756D0 Offset: 0x58756D0 VA: 0x58756D0
	public static void RecordSmartBubbleClick(int bubbleId) { }

	// RVA: 0x5875778 Offset: 0x5875778 VA: 0x5875778
	public static void RecordResponseChatTrigger() { }

	// RVA: 0x5875818 Offset: 0x5875818 VA: 0x5875818
	public static void RecordResponseChatClick() { }

	// RVA: 0x58758B8 Offset: 0x58758B8 VA: 0x58758B8
	public static void RecordThumbUpTrigger() { }

	// RVA: 0x5875958 Offset: 0x5875958 VA: 0x5875958
	public static void RecordThumbUpClick() { }

	// RVA: 0x58759F8 Offset: 0x58759F8 VA: 0x58759F8
	public static void RecordOneTapTeamRally() { }

	// RVA: 0x5875ACC Offset: 0x5875ACC VA: 0x5875ACC
	private static EventLogger.SlideInfo GetSlideInfoByID(int slideID) { }

	// RVA: 0x5875E30 Offset: 0x5875E30 VA: 0x5875E30
	public static void RecordSlideGetOnClick(int slideID) { }

	// RVA: 0x5875F24 Offset: 0x5875F24 VA: 0x5875F24
	public static void RecordSlideJumpOnClick(int slideID) { }

	// RVA: 0x5876018 Offset: 0x5876018 VA: 0x5876018
	public static void RecordSlideTurnOnClick(int slideID) { }

	// RVA: 0x587610C Offset: 0x587610C VA: 0x587610C
	public static void RecordSlideGetOffClick(int slideID) { }

	// RVA: 0x5876200 Offset: 0x5876200 VA: 0x5876200
	public static void RecordSlideJumpOffClick(int slideID) { }

	// RVA: 0x58762F4 Offset: 0x58762F4 VA: 0x58762F4
	public static void RecordSpecialKill(uint itemID, uint killType) { }

	// RVA: 0x5876718 Offset: 0x5876718 VA: 0x5876718
	public static void SendSpecialKillLog() { }

	// RVA: 0x5876810 Offset: 0x5876810 VA: 0x5876810
	public static void SendOTPBindLog(int bindType, string bindInfo, int operType) { }

	// RVA: 0x587692C Offset: 0x587692C VA: 0x587692C
	public static void SendOTPBindlogBeforeLogin(int bindType, string bindInfo, int operType, ulong accountId, string region) { }

	// RVA: 0x5876A84 Offset: 0x5876A84 VA: 0x5876A84
	public static void SendOTPUnBindLog(int bindType, string bindInfo, int operType) { }

	// RVA: 0x5876BA0 Offset: 0x5876BA0 VA: 0x5876BA0
	public static void SendOTPUnBindlogBeforeLogin(int bindType, string bindInfo, int operType, ulong accountId, string region) { }

	// RVA: 0x5876CF8 Offset: 0x5876CF8 VA: 0x5876CF8
	public static void SendOTPChangeBindLog(int oriBindType, string oriBindInfo, int bindType, string bindInfo, int operType) { }

	// RVA: 0x5876E38 Offset: 0x5876E38 VA: 0x5876E38
	public static void SendOTPChangeBindlogBeforeLogin(int oriBindType, string oriBindInfo, int bindType, string bindInfo, int operType, ulong accountId, string region) { }

	// RVA: 0x5876FD0 Offset: 0x5876FD0 VA: 0x5876FD0
	public static void SendOTPAccountRecoveryLog(int bindType, ulong accountId) { }

	// RVA: 0x58770C4 Offset: 0x58770C4 VA: 0x58770C4
	public static void SendOTPMainPlatformChangeBindLog(uint platform, string openId, ulong accountId) { }

	// RVA: 0x58771D0 Offset: 0x58771D0 VA: 0x58771D0
	public static void LogEventTypeBannedPlayerAppeal(ulong accountId, string region, int level, int banReason) { }

	// RVA: 0x5877308 Offset: 0x5877308 VA: 0x5877308
	public static void SendSetGallaryLog(EventLogger.EventTypeSetGallery log) { }

	// RVA: 0x58773C4 Offset: 0x58773C4 VA: 0x58773C4
	public static void SendCraftlandMapObjectUsageLog(string workshopCode, long mapUpdateTs, List<OFEKIGNEJHE> itemInfo, List<GKJADIFGDFB> resourceInfo) { }

	// RVA: 0x5877CF8 Offset: 0x5877CF8 VA: 0x5877CF8
	public static void SendSocialMediaBindGotoLog(string platform) { }

	// RVA: 0x5877E6C Offset: 0x5877E6C VA: 0x5877E6C
	public static void SendSocialMediaBindLog(string platform, UIModelProfileCustom.ProfileSocialMediaBindType bindType) { }

	// RVA: 0x5877FFC Offset: 0x5877FFC VA: 0x5877FFC
	public static void LogUGCMapTranslationFail(string workshopCode, string language) { }

	// RVA: 0x5878118 Offset: 0x5878118 VA: 0x5878118
	public static void LogAIAssistantFAQ(ulong matchId, uint gameMode, uint matchMode, uint groupMode, bool isUgc, uint sceneId, uint voiceInputCnt, uint textInputCnt) { }

	// RVA: 0x5878280 Offset: 0x5878280 VA: 0x5878280
	public static void LogTargetTractionMission(uint gameMode, uint curRank, uint taskId, uint reason) { }

	// RVA: 0x5878390 Offset: 0x5878390 VA: 0x5878390
	public static void LogScanQRCodeInfo(uint scanSource, uint codeType, uint result, uint isFromAlbum = 0, uint qRCodeGenerationChannel = 0) { }

	// RVA: 0x58784AC Offset: 0x58784AC VA: 0x58784AC
	public static void LogScanQRCodeStats(string decodeBackend, double durationSeconds, long callbackCount, bool succeeded, double callbacksPerSecond) { }

	// RVA: 0x58785EC Offset: 0x58785EC VA: 0x58785EC
	public static void CheckAndSendQuitTimes() { }

	// RVA: 0x5878E78 Offset: 0x5878E78 VA: 0x5878E78
	public static void SendMicAccessPopUp(EventLogger.EventTypeMicAccessPopUp log) { }

	// RVA: 0x5878F34 Offset: 0x5878F34 VA: 0x5878F34
	public static void RecordCDNDownloadInfo(string url, uint downloadTime, int statusCode, int downloadTextureSize) { }

	// RVA: 0x5879274 Offset: 0x5879274 VA: 0x5879274
	public static void Log9AnniversarySceneInteraction(EventLogger.ENinthAnniversarySceneType sceneType, uint sceneId, EventLogger.ENinthAnniversaryInteractionType interactionType) { }

	// RVA: 0x587941C Offset: 0x587941C VA: 0x587941C
	public static void Record9AnniversaryPrivilegeItemUse(uint itemId) { }

	// RVA: 0x5851FA0 Offset: 0x5851FA0 VA: 0x5851FA0
	public static void Send9AnniversaryPrivilegeItemUse() { }

	// RVA: 0x58797A0 Offset: 0x58797A0 VA: 0x58797A0
	public static void SendInviteFriendTopup(ulong leaderId, bool isPrivate, ulong inviteeId, EventLogger.InviteFriendTopupScene scene) { }

	// RVA: 0x587995C Offset: 0x587995C VA: 0x587995C
	public static void SendAIThreeDimItemGeneration(uint slot_id, string workshop_code, string input_text, List<ulong> output_item_ids, ulong target_item_id) { }

	// RVA: 0x5879AA8 Offset: 0x5879AA8 VA: 0x5879AA8
	public static void LogMagicVoiceInit(int effectId) { }

	// RVA: 0x5879B84 Offset: 0x5879B84 VA: 0x5879B84
	public static void SendCraftlandBlockScriptTemplateSave(string template_uuid, string template_name, string template_description) { }

	// RVA: 0x5879CA8 Offset: 0x5879CA8 VA: 0x5879CA8
	public static void SendMsdkRegFormShown() { }

	// RVA: 0x5879D80 Offset: 0x5879D80 VA: 0x5879D80
	public static void SendMsdkRegFormClosed(int closeType) { }

	// RVA: 0x5879E5C Offset: 0x5879E5C VA: 0x5879E5C
	public static void SendMsdkRegFormTimeout(int beforeShown, int afterClosed) { }

	// RVA: 0x5879F4C Offset: 0x5879F4C VA: 0x5879F4C
	public static void SendFightClubInviteDuel(ulong matchId, uint matchMode, uint gameMode, bool isInitiate) { }

	// RVA: 0x587A060 Offset: 0x587A060 VA: 0x587A060
	public static void SendTriggerLuckyRemind(uint lotteryId, uint lotterySubId, uint pageType, uint luckyId) { }

	// RVA: 0x587A170 Offset: 0x587A170 VA: 0x587A170
	public static void SendTriggerFileInfoEncrypt(List<EventLogger.FileInfoEncryptResult> decryptResults, List<EventLogger.FileInfoEncryptResult> encryptResults) { }

	// RVA: 0x587A27C Offset: 0x587A27C VA: 0x587A27C
	public static void SendUGCColliderResourceCheck(bool success, int checkDurationMs) { }

	// RVA: 0x587A41C Offset: 0x587A41C VA: 0x587A41C
	public static void SendUGCDownloadCLBasicPackage() { }

	// RVA: 0x587A4F4 Offset: 0x587A4F4 VA: 0x587A4F4
	public static void SendUGCUnlockOfflineMode() { }

	// RVA: 0x587A5CC Offset: 0x587A5CC VA: 0x587A5CC
	public static void SendUGCPlayerEnterOfflineMode(int downloadMapCnt) { }

	// RVA: 0x587A790 Offset: 0x587A790 VA: 0x587A790
	public static void SendUGCOfflineMatchStats(string workshopCode, uint survivalTime, bool isDrop, long mapUpdateTs) { }

	// RVA: 0x587A8E8 Offset: 0x587A8E8 VA: 0x587A8E8
	public static void SendRelayMartShareCoupon(string couponCode, int relayMartId, List<ulong> shareAccountIds, int shareScene) { }

	// RVA: 0x587AA1C Offset: 0x587AA1C VA: 0x587AA1C
	public static void SendRematchFinishLog() { }

	// RVA: 0x587AE48 Offset: 0x587AE48 VA: 0x587AE48
	private static EventLogger.FightOnResult BuildFightOnResult(UIModelGroup modelGroup, RematchPlayer currentPlayer) { }

	// RVA: 0x587B08C Offset: 0x587B08C VA: 0x587B08C
	private static bool IsSystemSelfQuitReason(ERematch.QuitReason reason) { }

	// RVA: 0x587B0EC Offset: 0x587B0EC VA: 0x587B0EC
	public static void SendLogGameMasterBRInGameInfo(AFDNBPBJHOH manager) { }

	// RVA: 0x587B478 Offset: 0x587B478 VA: 0x587B478
	public static void SendUGCPlatformStartSurveySubmits(EventLogger.UGCPlatformStartSurveySubmitDetail[] details, EventLogger.EventTypeUGCPlatformStartSurveySubmitTriggerReason reason) { }

	// RVA: 0x587B57C Offset: 0x587B57C VA: 0x587B57C
	public static void LogNewbieFriendRecommend(List<EventLogger.NewbieFriendRecommendAccountInfo> recList) { }

	// RVA: 0x587B6D0 Offset: 0x587B6D0 VA: 0x587B6D0
	public static void LogEventTypeNewbieTeamFloatingWindow(EventLogger.ENewbieTeamFloatingWindowType floatingType, uint gameMode, uint matchMode, uint groupMode) { }

	// RVA: 0x587B7E0 Offset: 0x587B7E0 VA: 0x587B7E0
	public static void LogEventTypeNewbieDailyQA(int questionId, EventLogger.ENewbieDailyQAResult result) { }

	// RVA: 0x587B8D0 Offset: 0x587B8D0 VA: 0x587B8D0
	public static void LogLBSNearbySearchUse(int opType) { }

	// RVA: 0x587BA90 Offset: 0x587BA90 VA: 0x587BA90
	public static void LogLBSNearbySearchFirstAuth(int result) { }

	// RVA: 0x587BC50 Offset: 0x587BC50 VA: 0x587BC50
	public static void LogLBSNearbySearchRecommend(List<EventLogger.EventTypeLBSNearbySearchRecommendInfo> recommendList) { }

	// RVA: 0x587BE18 Offset: 0x587BE18 VA: 0x587BE18
	public static bool LogLBSLocationPermission(GPSManager.LocationPermissionSnapshot snapshot) { }

	// RVA: 0x587C00C Offset: 0x587C00C VA: 0x587C00C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLoggerBase // TypeDefIndex: 12882
{

	// Fields
	public string region; // 0x10
	public ulong account_id; // 0x18

	// Methods

	// RVA: 0x5992390 Offset: 0x5992390 VA: 0x5992390
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeWebViewDomainBlacklistTrigger : EventLogger.EventLoggerBase // TypeDefIndex: 12883
{

	// Fields
	public string platform; // 0x20
	public string webview_scene; // 0x28
	public string original_url; // 0x30
	public string original_domain; // 0x38
	public string matched_blacklist_domain; // 0x40
	public string fallback_url; // 0x48
	public string final_url; // 0x50
	public int block_reason; // 0x58
	public int block_result; // 0x5C
	public string error_code; // 0x60
	public string error_msg; // 0x68
	public string trace_id; // 0x70

	// Methods

	// RVA: 0x5992398 Offset: 0x5992398 VA: 0x5992398
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class QuickFeedbackAnswerRecord // TypeDefIndex: 12884
{

	// Fields
	public uint QuestionId; // 0x10
	public uint PreQuestionId; // 0x14
	public uint OptionType; // 0x18
	public int AnswerValue; // 0x1C

	// Methods

	// RVA: 0x59923A0 Offset: 0x59923A0 VA: 0x59923A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeQuickFeedbackQuest : EventLogger.EventLoggerBase // TypeDefIndex: 12885
{

	// Fields
	public uint stage; // 0x20
	public ulong match_id; // 0x28
	public uint game_mode; // 0x30
	public uint match_mode; // 0x34
	public uint player_type; // 0x38
	public bool is_filled; // 0x3C
	public List<EventLogger.EventTypeQuickFeedbackQuestInfo> quick_quest_info; // 0x40

	// Methods

	// RVA: 0x59923A8 Offset: 0x59923A8 VA: 0x59923A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeQuickFeedbackQuestInfo // TypeDefIndex: 12886
{

	// Fields
	public uint quest_id; // 0x10
	public uint pre_quest_id; // 0x14
	public uint option_type; // 0x18
	public int choice; // 0x1C

	// Methods

	// RVA: 0x59923B0 Offset: 0x59923B0 VA: 0x59923B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeFightOnInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12887
{

	// Fields
	public uint game_mode; // 0x20
	public uint match_mode; // 0x24
	public ulong match_id; // 0x28
	public ulong group_id; // 0x30
	public int team_member_count; // 0x38
	public bool is_fight_on; // 0x3C
	public int choice; // 0x40
	public int result; // 0x44
	public ulong fight_on_group_id; // 0x48
	public EventLogger.FightOnResult fight_on_result; // 0x50

	// Methods

	// RVA: 0x59923B8 Offset: 0x59923B8 VA: 0x59923B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FightOnResult // TypeDefIndex: 12888
{

	// Fields
	public int result; // 0x10
	public int reason; // 0x14

	// Methods

	// RVA: 0x59923C0 Offset: 0x59923C0 VA: 0x59923C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGameMasterSaveInfo // TypeDefIndex: 12889
{

	// Fields
	public uint skill_id; // 0x10
	public string skill_param; // 0x18
	public uint target; // 0x20

	// Methods

	// RVA: 0x59923C8 Offset: 0x59923C8 VA: 0x59923C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGameMasterSpinUseInfo // TypeDefIndex: 12890
{

	// Fields
	public uint spin_all_click_cnt; // 0x10
	public uint spin_detail_click_cnt; // 0x14
	public uint spin_target_click_cnt; // 0x18

	// Methods

	// RVA: 0x59923D0 Offset: 0x59923D0 VA: 0x59923D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGameMasterChatInfo // TypeDefIndex: 12891
{

	// Fields
	public uint open_cnt; // 0x10
	public uint chat_cnt; // 0x14

	// Methods

	// RVA: 0x59923D8 Offset: 0x59923D8 VA: 0x59923D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGameMasterBRInGameInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12892
{

	// Fields
	public ulong match_id; // 0x20
	public uint match_mode; // 0x28
	public uint group_mode; // 0x2C
	public uint map_id; // 0x30
	public ulong admin_id; // 0x38
	public List<EventLogger.EventTypeGameMasterSaveInfo> admin_abuse_save_info; // 0x40
	public EventLogger.EventTypeGameMasterSpinUseInfo admin_abuse_spin_use_info; // 0x48
	public EventLogger.EventTypeGameMasterChatInfo admin_abuse_chat; // 0x50

	// Methods

	// RVA: 0x59923E0 Offset: 0x59923E0 VA: 0x59923E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSettlementInvite : EventLogger.EventLoggerBase // TypeDefIndex: 12893
{

	// Fields
	public int account_damage; // 0x20
	public int account_real_damage; // 0x24
	public int account_kill_cnt; // 0x28
	public int account_knockdown_cnt; // 0x2C
	public int account_death_cnt; // 0x30
	public int account_assist_cnt; // 0x34
	public int account_relife_cnt; // 0x38
	public int account_revive_cnt; // 0x3C
	public uint game_mode; // 0x40
	public uint match_mode; // 0x44
	public uint group_mode; // 0x48
	public ulong match_id; // 0x50
	public uint map_id; // 0x58
	public ulong target_id; // 0x60
	public int target_damage; // 0x68
	public int target_real_damage; // 0x6C
	public int target_kill_cnt; // 0x70
	public int target_knockdown_cnt; // 0x74
	public int target_death_cnt; // 0x78
	public int target_assist_cnt; // 0x7C
	public int target_relife_cnt; // 0x80
	public int target_revive_cnt; // 0x84
	public int op_type; // 0x88

	// Methods

	// RVA: 0x59924E4 Offset: 0x59924E4 VA: 0x59924E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SettlementInvitePopupKDAInfo // TypeDefIndex: 12894
{

	// Fields
	public int kill; // 0x10
	public int dmg; // 0x14
	public int help_up; // 0x18
	public int assist; // 0x1C

	// Methods

	// RVA: 0x59924EC Offset: 0x59924EC VA: 0x59924EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSettlementInvitePopup : EventLogger.EventLoggerBase // TypeDefIndex: 12895
{

	// Fields
	public uint game_mode; // 0x20
	public uint match_mode; // 0x24
	public uint group_mode; // 0x28
	public ulong match_id; // 0x30
	public ulong target_id; // 0x38
	public int op_type; // 0x40
	public int team_size; // 0x44
	public List<EventLogger.SettlementInvitePopupKDAInfo> kda_info; // 0x48

	// Methods

	// RVA: 0x59924F4 Offset: 0x59924F4 VA: 0x59924F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMagicVoiceInit : EventLogger.EventLoggerBase // TypeDefIndex: 12896
{

	// Fields
	public int effect_id; // 0x20

	// Methods

	// RVA: 0x59924FC Offset: 0x59924FC VA: 0x59924FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventNaviTabViewTime : EventLogger.EventLoggerBase // TypeDefIndex: 12897
{

	// Fields
	public string page_name; // 0x20
	public List<EventLogger.TabViewInfo> tab_view_infos; // 0x28

	// Methods

	// RVA: 0x5992504 Offset: 0x5992504 VA: 0x5992504
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TabViewInfo // TypeDefIndex: 12898
{

	// Fields
	public string tab_name; // 0x10
	public ulong tab_view_time; // 0x18

	// Methods

	// RVA: 0x599250C Offset: 0x599250C VA: 0x599250C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class ClickEntryMatcher // TypeDefIndex: 12899
{

	// Fields
	public static string Name; // 0x0
	public static Predicate<EventLogger.ClickEntry> MatchClickEntryByNameImpl; // 0x8

	// Methods

	// RVA: 0x5992514 Offset: 0x5992514 VA: 0x5992514
	private static bool MatchClickEntryByName(EventLogger.ClickEntry entry) { }

	// RVA: 0x59925BC Offset: 0x59925BC VA: 0x59925BC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeVeteranGamePlayMatchTrigger : EventLogger.EventLoggerBase // TypeDefIndex: 12900
{

	// Fields
	public char process_type; // 0x20
	public ulong first_match_id; // 0x28
	public uint first_match_mode; // 0x30
	public uint first_game_mode; // 0x34
	public ulong second_match_id; // 0x38
	public uint second_match_mode; // 0x40
	public uint second_game_mode; // 0x44
	public bool if_open_second_game; // 0x48
	public bool if_cancel_second_matching; // 0x49

	// Methods

	// RVA: 0x5992658 Offset: 0x5992658 VA: 0x5992658
	public void Clear() { }

	// RVA: 0x59926C4 Offset: 0x59926C4 VA: 0x59926C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeVeteranGamePlayTrigger : EventLogger.EventLoggerBase // TypeDefIndex: 12901
{

	// Fields
	public char process_type; // 0x20
	public bool if_pop_banner; // 0x22
	public bool if_click_play_game; // 0x23
	public bool if_close_banner; // 0x24
	public bool if_open_mode_selection_interface; // 0x25
	public bool if_enter_default_selection; // 0x26
	public bool if_enter_auto_matching; // 0x27
	public bool if_choose_mode; // 0x28
	public bool if_close_mode_selection_interface; // 0x29
	public bool if_click_start_game; // 0x2A
	public bool if_open_first_game; // 0x2B
	public bool if_cancel_first_matching; // 0x2C
	public bool if_finish_challenge_task; // 0x2D
	public bool if_pop_challenge_page; // 0x2E
	public bool if_award_challenge_task; // 0x2F
	public bool if_pop_first_match_link_page; // 0x30
	public bool if_pop_award_first_match; // 0x31
	public bool if_pop_character_skill_bubble; // 0x32
	public bool if_click_character_skill_bubble; // 0x33
	public bool character_recommend_equip_success; // 0x34
	public bool skill_recommend_equip_success; // 0x35
	public uint choose_match_mode; // 0x38
	public uint choose_game_mode; // 0x3C

	// Methods

	// RVA: 0x59926CC Offset: 0x59926CC VA: 0x59926CC
	public void Clear() { }

	// RVA: 0x5992738 Offset: 0x5992738 VA: 0x5992738
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeForceTutorialPhaseInfo // TypeDefIndex: 12902
{

	// Fields
	public uint id; // 0x10
	public float time; // 0x14

	// Methods

	// RVA: 0x5992740 Offset: 0x5992740 VA: 0x5992740
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeForceTutorialEvaluateInfo // TypeDefIndex: 12903
{

	// Fields
	public uint id; // 0x10
	public float value; // 0x14
	public float score; // 0x18

	// Methods

	// RVA: 0x5992748 Offset: 0x5992748 VA: 0x5992748
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeForceGuideProcedureInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12904
{

	// Fields
	public List<EventLogger.EventTypeForceTutorialPhaseInfo> phase_infos; // 0x20
	public List<EventLogger.EventTypeForceTutorialEvaluateInfo> evaluate_infos; // 0x28
	public uint choice; // 0x30
	public uint adjust_choice; // 0x34
	public float total_score; // 0x38
	public int fail_type; // 0x3C
	public bool in_game; // 0x40

	// Methods

	// RVA: 0x5992750 Offset: 0x5992750 VA: 0x5992750
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeForceGuideEnter : EventLogger.EventLoggerBase // TypeDefIndex: 12905
{

	// Fields
	public uint choice; // 0x20

	// Methods

	// RVA: 0x5992758 Offset: 0x5992758 VA: 0x5992758
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeForceGuideDownloadInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12906
{

	// Fields
	public uint choice; // 0x20
	public int fail_type; // 0x24

	// Methods

	// RVA: 0x5992760 Offset: 0x5992760 VA: 0x5992760
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeForceGuidePhaseInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12907
{

	// Fields
	public uint phase_id; // 0x20
	public float phase_time; // 0x24

	// Methods

	// RVA: 0x5992768 Offset: 0x5992768 VA: 0x5992768
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeForceGuideFpsInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12908
{

	// Fields
	public bool if_trigger; // 0x20
	public bool if_choose; // 0x21

	// Methods

	// RVA: 0x5992770 Offset: 0x5992770 VA: 0x5992770
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeVeteranIntimacyInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12909
{

	// Fields
	public uint leave_days; // 0x20
	public List<EventLogger.IntimacyInfo> intimacy_info; // 0x28

	// Methods

	// RVA: 0x5992778 Offset: 0x5992778 VA: 0x5992778
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ContinuousLikesInfo // TypeDefIndex: 12910
{

	// Fields
	public ulong got_like_account_id; // 0x10
	public bool is_friend; // 0x18
	public int type; // 0x1C
	public int reason; // 0x20
	public int cnt; // 0x24

	// Methods

	// RVA: 0x5992780 Offset: 0x5992780 VA: 0x5992780
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IntimacyInfo // TypeDefIndex: 12911
{

	// Fields
	public int rank; // 0x10
	public bool is_online; // 0x14
	public int intimacy_value; // 0x18

	// Methods

	// RVA: 0x5992788 Offset: 0x5992788 VA: 0x5992788
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventTypeReservationChannel // TypeDefIndex: 12912
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeReservationChannel FrontEndGame = 0;
	public const EventLogger.EventTypeReservationChannel InGame = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventTypeReservationGameType // TypeDefIndex: 12913
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeReservationGameType Default = 0;
	public const EventLogger.EventTypeReservationGameType SceneEditGame = 1;
	public const EventLogger.EventTypeReservationGameType InGame = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeReservationSent : EventLogger.EventLoggerBase // TypeDefIndex: 12914
{

	// Fields
	public ulong received_account_id; // 0x20
	public uint channel; // 0x28
	public ulong match_id; // 0x30
	public uint match_mode; // 0x38
	public uint game_mode; // 0x3C
	public string workshop_code; // 0x40
	public bool is_receiver_in_cl_editor; // 0x48

	// Methods

	// RVA: 0x5992790 Offset: 0x5992790 VA: 0x5992790
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeReservationReply : EventLogger.EventLoggerBase // TypeDefIndex: 12915
{

	// Fields
	public ulong send_account_id; // 0x20
	public bool action; // 0x28
	public bool if_shield; // 0x29
	public bool is_timeout; // 0x2A
	public uint channel; // 0x2C
	public ulong match_id; // 0x30
	public uint match_mode; // 0x38
	public uint game_mode; // 0x3C
	public string workshop_code; // 0x40
	public bool is_receiver_in_cl_editor; // 0x48

	// Methods

	// RVA: 0x5992798 Offset: 0x5992798 VA: 0x5992798
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeReservationConfirm : EventLogger.EventLoggerBase // TypeDefIndex: 12916
{

	// Fields
	public ulong received_account_id; // 0x20
	public bool if_confirm; // 0x28

	// Methods

	// RVA: 0x5992870 Offset: 0x5992870 VA: 0x5992870
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeReservationResult : EventLogger.EventLoggerBase // TypeDefIndex: 12917
{

	// Fields
	public ulong send_account_id; // 0x20
	public ulong received_account_id; // 0x28
	public bool result; // 0x30
	public uint channel; // 0x34
	public ulong match_id; // 0x38
	public uint match_mode; // 0x40
	public uint game_mode; // 0x44
	public string workshop_code; // 0x48
	public bool is_receiver_in_cl_editor; // 0x50

	// Methods

	// RVA: 0x5992878 Offset: 0x5992878 VA: 0x5992878
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLimitedEventShare : EventLogger.EventLoggerBase // TypeDefIndex: 12918
{

	// Fields
	public bool share_out; // 0x20
	public uint platform; // 0x24
	public uint event_id; // 0x28
	public uint page_id; // 0x2C
	public uint type; // 0x30

	// Methods

	// RVA: 0x5992880 Offset: 0x5992880 VA: 0x5992880
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSplashBannerPopup : EventLogger.EventLoggerBase // TypeDefIndex: 12919
{

	// Fields
	public uint id; // 0x20
	public string network; // 0x28
	public string network_type_a; // 0x30
	public string system_software; // 0x38

	// Methods

	// RVA: 0x5992888 Offset: 0x5992888 VA: 0x5992888
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeNewbieSplashBannerPopUp : EventLogger.EventLoggerBase // TypeDefIndex: 12920
{

	// Fields
	public string network; // 0x20
	public string network_type_a; // 0x28
	public string system_software; // 0x30

	// Methods

	// RVA: 0x5992890 Offset: 0x5992890 VA: 0x5992890
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGuildWarSplashBannerType // TypeDefIndex: 12921
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EGuildWarSplashBannerType TournamentInLobby = 1;
	public const EventLogger.EGuildWarSplashBannerType TournamentInClan = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGuildWarSplashBannerPopup : EventLogger.EventLoggerBase // TypeDefIndex: 12922
{

	// Fields
	public int position; // 0x20
	public string network; // 0x28
	public string network_type_a; // 0x30
	public string system_software; // 0x38

	// Methods

	// RVA: 0x5992898 Offset: 0x5992898 VA: 0x5992898
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCloseUpShare : EventLogger.EventLoggerBase // TypeDefIndex: 12923
{

	// Fields
	public bool share_out; // 0x20
	public uint platform; // 0x24
	public uint item_id; // 0x28

	// Methods

	// RVA: 0x59928A0 Offset: 0x59928A0 VA: 0x59928A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventBannerClickLog : EventLogger.EventLoggerBase // TypeDefIndex: 12924
{

	// Fields
	public uint banner_type; // 0x20
	public uint banner_id; // 0x24
	public bool is_effect; // 0x28
	public uint tag_id; // 0x2C
	public uint sort_id; // 0x30

	// Methods

	// RVA: 0x59928A8 Offset: 0x59928A8 VA: 0x59928A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventObserverLog : EventLogger.EventLoggerBase // TypeDefIndex: 12925
{

	// Fields
	public float observer_time; // 0x20
	public uint switch_count; // 0x24
	public bool click_close; // 0x28
	public int group_mode; // 0x2C
	public uint match_mode; // 0x30
	public uint game_mode; // 0x34
	public ulong match_id; // 0x38
	public List<EventLogger.ContinuousLikesInfo> streak_likes; // 0x40

	// Methods

	// RVA: 0x59928B0 Offset: 0x59928B0 VA: 0x59928B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeDefaultMusicClick : EventLogger.EventLoggerBase // TypeDefIndex: 12926
{

	// Fields
	public bool click_state; // 0x20

	// Methods

	// RVA: 0x59928B8 Offset: 0x59928B8 VA: 0x59928B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeHackClientFix : EventLogger.EventLoggerBase // TypeDefIndex: 12927
{

	// Fields
	public uint fix_type; // 0x20

	// Methods

	// RVA: 0x59928C0 Offset: 0x59928C0 VA: 0x59928C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeIFixContentCheckInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12928
{

	// Fields
	public bool enable_ifix_check; // 0x20
	public int error_detail; // 0x24

	// Methods

	// RVA: 0x59928C8 Offset: 0x59928C8 VA: 0x59928C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCImportProjectReview : EventLogger.EventLoggerBase // TypeDefIndex: 12929
{

	// Fields
	public ulong account_id; // 0x20
	public string region; // 0x28
	public uint slot_id; // 0x30
	public ulong imported_project_uid; // 0x38
	public bool is_success; // 0x40
	public int import_reason; // 0x44
	public int scene_id; // 0x48

	// Methods

	// RVA: 0x59928D0 Offset: 0x59928D0 VA: 0x59928D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeVeteranTagMatchStats : EventLogger.EventLoggerBase // TypeDefIndex: 12930
{

	// Fields
	public uint main_group_id; // 0x20
	public uint[] sub_group_ids; // 0x28
	public uint[] barrage_type; // 0x30
	public uint is_group_highlight; // 0x38
	public uint player_choice; // 0x3C
	public uint mode_trend_tag; // 0x40
	public bool pre_group_tag; // 0x44
	public string real_mode; // 0x48

	// Methods

	// RVA: 0x59928D8 Offset: 0x59928D8 VA: 0x59928D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeVeteranNewHotTagTrigger : EventLogger.EventLoggerBase // TypeDefIndex: 12931
{

	// Fields
	public uint game_mode; // 0x20
	public string tag; // 0x28
	public int type; // 0x30

	// Methods

	// RVA: 0x59928E0 Offset: 0x59928E0 VA: 0x59928E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLogPageDetentionTimeCached : EventLogger.EventLoggerBase // TypeDefIndex: 12932
{

	// Fields
	public List<EventLogger.EventLogPageDetentionTimeItem> views; // 0x20

	// Methods

	// RVA: 0x59928E8 Offset: 0x59928E8 VA: 0x59928E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLogPageDetentionTimeItem // TypeDefIndex: 12933
{

	// Fields
	public string page_name; // 0x10
	public int view_time; // 0x18
	public int cnt; // 0x1C

	// Methods

	// RVA: 0x59928F0 Offset: 0x59928F0 VA: 0x59928F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventPageDetentionTime : EventLogger.EventLoggerBase // TypeDefIndex: 12934
{

	// Fields
	public string page_name; // 0x20
	public int view_time; // 0x28

	// Methods

	// RVA: 0x59928F8 Offset: 0x59928F8 VA: 0x59928F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeTrainingCenterStage : EventLogger.EventLoggerBase // TypeDefIndex: 12935
{

	// Fields
	public int id; // 0x20
	public int sort_id; // 0x24
	public int tag; // 0x28
	public int tabs; // 0x2C
	public int pre_process; // 0x30

	// Methods

	// RVA: 0x5992900 Offset: 0x5992900 VA: 0x5992900
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventProfilePageViewTime : EventLogger.EventPageDetentionTime // TypeDefIndex: 12936
{

	// Fields
	public ulong viewed_id; // 0x30

	// Methods

	// RVA: 0x5992908 Offset: 0x5992908 VA: 0x5992908
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventGroupInvite : EventLogger.EventLoggerBase // TypeDefIndex: 12937
{

	// Fields
	public ulong inviter; // 0x20
	public ulong invitee; // 0x28

	// Methods

	// RVA: 0x5992910 Offset: 0x5992910 VA: 0x5992910
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeRecommendGroupInvite : EventLogger.EventLoggerBase // TypeDefIndex: 12938
{

	// Fields
	public ulong invitee; // 0x20
	public ulong inviter; // 0x28
	public string region; // 0x30
	public uint[] recommend_reason; // 0x38
	public uint match_mode; // 0x40
	public uint game_mode; // 0x44
	public uint group_mode; // 0x48
	public ulong match_id; // 0x50
	public ulong inviter_group_id; // 0x58
	public uint group_type; // 0x60
	public uint group_size; // 0x64
	public uint result; // 0x68

	// Methods

	// RVA: 0x5992918 Offset: 0x5992918 VA: 0x5992918
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGroupInviteWithinClient : EventLogger.EventGroupInvite // TypeDefIndex: 12939
{

	// Fields
	public uint channel; // 0x30
	public uint invitee_type; // 0x34
	public ulong group_id; // 0x38
	public uint match_mode; // 0x40
	public uint game_mode; // 0x44
	public uint group_mode; // 0x48
	public uint[] map_ids; // 0x50
	public uint group_type; // 0x58
	public uint group_size; // 0x5C
	public uint result; // 0x60

	// Methods

	// RVA: 0x5992920 Offset: 0x5992920 VA: 0x5992920
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventSplashBannerGoto : EventLogger.EventLoggerBase // TypeDefIndex: 12940
{

	// Fields
	public uint id; // 0x20
	public uint goto_pos; // 0x24
	public string goto_url; // 0x28

	// Methods

	// RVA: 0x5992928 Offset: 0x5992928 VA: 0x5992928
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventNewBieSplashBannerGoto : EventLogger.EventLoggerBase // TypeDefIndex: 12941
{

	// Fields
	public uint goto_pos; // 0x20

	// Methods

	// RVA: 0x5992930 Offset: 0x5992930 VA: 0x5992930
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventSplashBannerPush : EventLogger.EventLoggerBase // TypeDefIndex: 12942
{

	// Fields
	public bool state; // 0x20
	public uint entry_id; // 0x24
	public uint event_id; // 0x28

	// Methods

	// RVA: 0x5992938 Offset: 0x5992938 VA: 0x5992938
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTemplateSplashBannerPush : EventLogger.EventLoggerBase // TypeDefIndex: 12943
{

	// Fields
	public bool state; // 0x20
	public uint entry_id; // 0x24
	public uint event_id; // 0x28

	// Methods

	// RVA: 0x5992940 Offset: 0x5992940 VA: 0x5992940
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventWaitingForMatchmaking_RuntimeData // TypeDefIndex: 12944
{

	// Fields
	public float TimeStart; // 0x10
	public uint GroupMode; // 0x14

	// Methods

	// RVA: 0x5992948 Offset: 0x5992948 VA: 0x5992948
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventReturnLobbyAfterDeath_RuntimeData // TypeDefIndex: 12945
{

	// Fields
	public float TimeDeath; // 0x10

	// Methods

	// RVA: 0x5992950 Offset: 0x5992950 VA: 0x5992950
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventOpOnBag_RuntimeData // TypeDefIndex: 12946
{

	// Fields
	public float TimePickup; // 0x10
	public uint PickupItemDataID; // 0x14

	// Methods

	// RVA: 0x5992958 Offset: 0x5992958 VA: 0x5992958
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLogBRTutorialLobbyGuide : EventLogger.EventLoggerBase // TypeDefIndex: 12947
{

	// Fields
	public bool if_force; // 0x20
	public bool if_second_open; // 0x21
	public bool if_second_match_making; // 0x22

	// Methods

	// RVA: 0x5992960 Offset: 0x5992960 VA: 0x5992960
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBRTutorialGoal : EventLogger.EventLoggerBase // TypeDefIndex: 12948
{

	// Fields
	public uint goal_id; // 0x20

	// Methods

	// RVA: 0x5992968 Offset: 0x5992968 VA: 0x5992968
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventNewbieMatchMakingInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12949
{

	// Fields
	public uint game_mode; // 0x20

	// Methods

	// RVA: 0x5992970 Offset: 0x5992970 VA: 0x5992970
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventNewbieMatchMakingCancelInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12950
{

	// Methods

	// RVA: 0x5992978 Offset: 0x5992978 VA: 0x5992978
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLogBRRankLevelChange : EventLogger.EventLoggerBase // TypeDefIndex: 12951
{

	// Fields
	public ulong match_id; // 0x20
	public uint pre_rank; // 0x28
	public uint pre_level; // 0x2C
	public int pre_ranking_points; // 0x30
	public uint cur_rank; // 0x34
	public uint cur_level; // 0x38
	public int cur_ranking_points; // 0x3C
	public uint season_id; // 0x40

	// Methods

	// RVA: 0x5992980 Offset: 0x5992980 VA: 0x5992980
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventAddFriendActively_RuntimeData // TypeDefIndex: 12952
{

	// Fields
	public bool IsSearch; // 0x10

	// Methods

	// RVA: 0x5992988 Offset: 0x5992988 VA: 0x5992988
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventReport : EventLogger.EventLoggerBase // TypeDefIndex: 12953
{

	// Fields
	public ulong reportee; // 0x20
	public uint reason; // 0x28
	public ulong match_id; // 0x30
	public uint map_id; // 0x38
	public uint game_mode; // 0x3C
	public uint group_mode; // 0x40
	public uint match_mode; // 0x44
	public ulong teammate_1; // 0x48
	public ulong teammate_2; // 0x50
	public ulong teammate_3; // 0x58
	public uint is_special; // 0x60
	public uint[] sub_reason; // 0x68
	public bool is_emulator; // 0x70
	public uint report_scene; // 0x74
	public uint reportee_type; // 0x78
	public int method; // 0x7C
	public string workshop_code; // 0x80

	// Methods

	// RVA: 0x5992990 Offset: 0x5992990 VA: 0x5992990
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventSettingChangeLog : EventLogger.EventLoggerBase // TypeDefIndex: 12954
{

	// Fields
	public List<string> changed_settings; // 0x20
	public bool is_ingame; // 0x28

	// Methods

	// RVA: 0x5992998 Offset: 0x5992998 VA: 0x5992998
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAutoPopupWindowCtrl : EventLogger.EventLoggerBase // TypeDefIndex: 12955
{

	// Fields
	public uint random_result; // 0x20

	// Methods

	// RVA: 0x59929A0 Offset: 0x59929A0 VA: 0x59929A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeItemsLoveChange : EventLogger.EventLoggerBase // TypeDefIndex: 12958
{

	// Fields
	public List<EventLogger.EventTypeItemsLoveChange.ItemChangeInfo> item_change_info; // 0x20

	// Methods

	// RVA: 0x59929A8 Offset: 0x59929A8 VA: 0x59929A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemChangeInfo // TypeDefIndex: 12956
{

	// Fields
	public uint type; // 0x10
	public uint sub_type; // 0x14
	public uint collection_type; // 0x18
	public uint item_id; // 0x1C
	public uint change; // 0x20

	// Methods

	// RVA: 0x59929B0 Offset: 0x59929B0 VA: 0x59929B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LoveChangeType // TypeDefIndex: 12957
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeItemsLoveChange.LoveChangeType DEFAULT = 0;
	public const EventLogger.EventTypeItemsLoveChange.LoveChangeType ADD = 1;
	public const EventLogger.EventTypeItemsLoveChange.LoveChangeType REMOVE = 2;
	public const EventLogger.EventTypeItemsLoveChange.LoveChangeType REMOVE_BY_SYSTEM = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FrontEndGameFPSLogDataContext // TypeDefIndex: 12959
{

	// Fields
	public float LastFrameTimesSum; // 0x10
	public float LastFrameTimes; // 0x14
	public uint TotalFPSCount; // 0x18
	public float JankLimitSecs; // 0x1C
	public float JankLimitRatio; // 0x20

	// Methods

	// RVA: 0x59929B8 Offset: 0x59929B8 VA: 0x59929B8
	public void ClearAll() { }

	// RVA: 0x5992A14 Offset: 0x5992A14 VA: 0x5992A14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class JankPage // TypeDefIndex: 12960
{

	// Fields
	public string page_type; // 0x10
	public uint jank_times; // 0x18
	public Dictionary<Type, EventLogger.JankPopup> jank_popups; // 0x20

	// Methods

	// RVA: 0x5992A98 Offset: 0x5992A98 VA: 0x5992A98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class JankPopup // TypeDefIndex: 12961
{

	// Fields
	public string page_type; // 0x10
	public uint jank_times; // 0x18

	// Methods

	// RVA: 0x5992B24 Offset: 0x5992B24 VA: 0x5992B24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBundleRepair : EventLogger.EventLoggerBase // TypeDefIndex: 12962
{

	// Fields
	public string reason; // 0x20
	public int bundle_id; // 0x28
	public string optional_version; // 0x30

	// Methods

	// RVA: 0x5992B2C Offset: 0x5992B2C VA: 0x5992B2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBundleRepairClick : EventLogger.EventLoggerBase // TypeDefIndex: 12963
{

	// Fields
	public string repair_result; // 0x20

	// Methods

	// RVA: 0x5992B34 Offset: 0x5992B34 VA: 0x5992B34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBundleSize : EventLogger.EventLoggerBase // TypeDefIndex: 12965
{

	// Fields
	public List<EventLogger.EventTypeBundleSize.BundleSizeInfoData> bundle_size_info; // 0x20

	// Methods

	// RVA: 0x5992B3C Offset: 0x5992B3C VA: 0x5992B3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BundleSizeInfoData // TypeDefIndex: 12964
{

	// Fields
	public uint optional_re_def_id; // 0x10
	public string size; // 0x18

	// Methods

	// RVA: 0x5992B44 Offset: 0x5992B44 VA: 0x5992B44
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLoggerClanWarTitleChange : EventLogger.EventLoggerBase // TypeDefIndex: 12966
{

	// Fields
	public uint preTitleId; // 0x20
	public uint curTitleId; // 0x24

	// Methods

	// RVA: 0x5992B4C Offset: 0x5992B4C VA: 0x5992B4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeOptionalDownloadInfo : EventLogger.EventLoggerBase // TypeDefIndex: 12967
{

	// Fields
	public uint[] bundle; // 0x20
	public string[] ab_pack; // 0x28
	public uint[] failed_bundle; // 0x30
	public string[] failed_pack; // 0x38
	public uint auto_download; // 0x40
	public uint auto_delete; // 0x44

	// Methods

	// RVA: 0x5992B54 Offset: 0x5992B54 VA: 0x5992B54
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBigEventFirstView : EventLogger.EventLoggerBase // TypeDefIndex: 12968
{

	// Fields
	public uint event_id; // 0x20
	public string from_page_id; // 0x28

	// Methods

	// RVA: 0x5992B5C Offset: 0x5992B5C VA: 0x5992B5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeNightPartyLeaveCollectStars : EventLogger.EventLoggerBase // TypeDefIndex: 12969
{

	// Fields
	public uint process_id; // 0x20
	public uint summon_count; // 0x24
	public uint all_in_summon; // 0x28
	public List<int> score_list; // 0x30
	public List<int> skip_list; // 0x38
	public uint start_token_num; // 0x40
	public uint end_token_num; // 0x44

	// Methods

	// RVA: 0x5992B64 Offset: 0x5992B64 VA: 0x5992B64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeNB2RelaunchGrandPrizeSelection : EventLogger.EventLoggerBase // TypeDefIndex: 12970
{

	// Fields
	public uint bundle_id; // 0x20

	// Methods

	// RVA: 0x5992B6C Offset: 0x5992B6C VA: 0x5992B6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMatchNPCDialog : EventLogger.EventLoggerBase // TypeDefIndex: 12971
{

	// Fields
	public uint story_id; // 0x20
	public double dialog_time; // 0x28
	public uint custom_event_id; // 0x30

	// Methods

	// RVA: 0x5992B74 Offset: 0x5992B74 VA: 0x5992B74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventFPS_RuntimeData // TypeDefIndex: 12974
{

	// Fields
	public EventLogger.EventFPS_RuntimeData.FPSTrackingStep FPSStep; // 0x10
	public float m_LastRealtimeSinceStartup; // 0x14
	public float m_RealtimeDelta; // 0x18
	public float EndTime; // 0x1C
	public float TotalFPSValueCount; // 0x20
	public float TotalFPSValuePowerCount; // 0x24
	public double TotalCPUTimeFrameValue; // 0x28
	public uint TotalFPSCount; // 0x30
	public float KillCamFPSValueCount; // 0x34
	public uint KillCamFPSCount; // 0x38
	public float KillCamTime; // 0x3C
	public uint TotalFPSB10Count; // 0x40
	public uint TotalFPSB20Count; // 0x44
	public uint SuccessiveFPSB10Count; // 0x48
	public uint MaxSuccessiveFPSB10Count; // 0x4C
	public bool IsRecording; // 0x50
	public int JitterCount; // 0x54
	public float JankLimitRatio; // 0x58
	public float JankLimitSecs; // 0x5C
	public float BigJankLimitRatio; // 0x60
	public float BigJankLimitSecs; // 0x64
	public float[] LastFrameTimes; // 0x68
	public float LastFrameTimesSum; // 0x70
	public uint JankCount; // 0x74
	public uint BigJankCount; // 0x78
	public double TotalBigJankTime; // 0x80
	public List<EventLogger.BigJankInfo> BigJankInfos; // 0x88
	public uint big_jank_count_deathreplay; // 0x90
	public double TotalJankTime; // 0x98
	public double TotalTime; // 0xA0
	public float MaxJankDuration; // 0xA8
	public float MaxJankGameTime; // 0xAC
	public uint BigJankCountOnBoard; // 0xB0
	public uint BigJankCountParachute; // 0xB4
	public uint BigJankCountBr; // 0xB8
	public uint BigJankCountInteraction; // 0xBC
	public uint BigJankCountOb; // 0xC0
	public bool NeedPlayerNumFPS; // 0xC4
	public float LastRecordTime; // 0xC8
	public List<EventLogger.PlayerNumFPS> PlayerNumFPSList; // 0xD0
	public bool LogJankTimesForKnockdownOrKill; // 0xD8
	public bool LogJankTimesForKnockdownOrKillSinglePhase; // 0xD9
	public Queue<EventLogger.EventFPS_RuntimeData.JankTime> JankTimesForKnockdownOrKill; // 0xE0
	public int KnockdownOrKillCount; // 0xE8
	public int KnockdownOrKillHasJankCount; // 0xEC
	public int KnockdownOrKillTotalJankCount; // 0xF0
	public List<float> KnockdownOrKillStutters; // 0xF8
	public float KnockdownOrKillStartTime; // 0x100

	// Methods

	// RVA: 0x5992B7C Offset: 0x5992B7C VA: 0x5992B7C
	public void StartRecording(EventLogger.EventFPS_RuntimeData.FPSTrackingStep step, float gameTime, float duration) { }

	// RVA: 0x5992FB4 Offset: 0x5992FB4 VA: 0x5992FB4
	public void Clear(bool leaveGame) { }

	// RVA: 0x59931D8 Offset: 0x59931D8 VA: 0x59931D8
	public bool IsExpired(float gameTime) { }

	// RVA: 0x5993274 Offset: 0x5993274 VA: 0x5993274
	public void OnLocalPlayerKnockdownOrKilled() { }

	// RVA: 0x59935E0 Offset: 0x59935E0 VA: 0x59935E0
	public void GetKnockdownOrKillInfo(out float jankRate, out float jankCount, List<float> stutters) { }

	// RVA: 0x59936D0 Offset: 0x59936D0 VA: 0x59936D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FPSTrackingStep // TypeDefIndex: 12972
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventFPS_RuntimeData.FPSTrackingStep OnBoard = 0;
	public const EventLogger.EventFPS_RuntimeData.FPSTrackingStep InGame = 1;
	public const EventLogger.EventFPS_RuntimeData.FPSTrackingStep Initial = 2;
	public const EventLogger.EventFPS_RuntimeData.FPSTrackingStep Cabin = 3;
	public const EventLogger.EventFPS_RuntimeData.FPSTrackingStep NB = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct JankTime // TypeDefIndex: 12973
{

	// Fields
	public float RealTime; // 0x0
	public float DeltaTime; // 0x4
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventGameLag_RuntimeData // TypeDefIndex: 12975
{

	// Fields
	public float TotalLagTime; // 0x10
	public int TotalLagFrameCount; // 0x14
	public float MatchTime; // 0x18
	public int FrameCount; // 0x1C
	public bool isStart; // 0x20

	// Methods

	// RVA: 0x5993894 Offset: 0x5993894 VA: 0x5993894
	public void Clear() { }

	// RVA: 0x59938F0 Offset: 0x59938F0 VA: 0x59938F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventGameMemory_RuntimeData // TypeDefIndex: 12976
{

	// Fields
	public int Enter_PVP_Memory; // 0x10
	public int Leave_PVP_Memory; // 0x14
	public int Enter_PVP_AvailMemory; // 0x18
	public int Leave_PVP_AvailMemory; // 0x1C
	public int Enter_PVP_VSSMemory; // 0x20
	public int Leave_PVP_VSSMemory; // 0x24

	// Methods

	// RVA: 0x59938F8 Offset: 0x59938F8 VA: 0x59938F8
	public void Clear() { }

	// RVA: 0x5993954 Offset: 0x5993954 VA: 0x5993954
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventGameLag : EventLogger.EventLoggerBase // TypeDefIndex: 12977
{

	// Fields
	public int frame_count; // 0x20
	public float match_time; // 0x24
	public float lag_time; // 0x28
	public int lag_count; // 0x2C
	public int quality; // 0x30
	public uint map_id; // 0x34
	public uint game_mode; // 0x38
	public uint group_mode; // 0x3C
	public uint match_mode; // 0x40

	// Methods

	// RVA: 0x599395C Offset: 0x599395C VA: 0x599395C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventDisconnectFromNetwork : EventLogger.EventLoggerBase // TypeDefIndex: 12978
{

	// Fields
	public int game_mode; // 0x20
	public int match_mode; // 0x24
	public int map_id; // 0x28
	public int group_mode; // 0x2C
	public int match_number; // 0x30
	public string system_software; // 0x38
	public string system_hardware; // 0x40
	public int screen_width; // 0x48
	public int screen_hight; // 0x4C
	public string dpi; // 0x50
	public string cpu_hardware; // 0x58
	public int memory; // 0x60
	public string gl_render; // 0x68
	public string gl_version; // 0x70
	public string network; // 0x78
	public bool is_mudp; // 0x80
	public int quality; // 0x84
	public int disconnection_type; // 0x88
	public int disconnect_reason; // 0x8C
	public string gameserver_ip; // 0x90
	public string proxyserver_ip; // 0x98
	public int gameserver_proxy_port; // 0xA0
	public ulong match_id; // 0xA8
	public bool is_vpn; // 0xB0
	public string phone_carrier; // 0xB8
	public string client_ip; // 0xC0

	// Methods

	// RVA: 0x5993964 Offset: 0x5993964 VA: 0x5993964
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventShareAction // TypeDefIndex: 12979
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventShareAction OpenUI = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShare : EventLogger.EventLoggerBase // TypeDefIndex: 12980
{

	// Fields
	public int action; // 0x20
	public bool share_out; // 0x24
	public int platform; // 0x28
	public int page_id; // 0x2C
	public string extra_info; // 0x30
	public uint frame_id; // 0x38
	public List<uint> sticker_list; // 0x40
	public uint is_use_qr_code; // 0x48

	// Methods

	// RVA: 0x599396C Offset: 0x599396C VA: 0x599396C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventCustomRoomPresetSave : EventLogger.EventLoggerBase // TypeDefIndex: 12981
{

	// Fields
	public uint preset_id; // 0x20
	public int save_type; // 0x24
	public uint slot_id; // 0x28

	// Methods

	// RVA: 0x599397C Offset: 0x599397C VA: 0x599397C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareRecordExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12982
{

	// Fields
	public int record_highlight_type; // 0x10
	public ulong match_id; // 0x18
	public uint game_mode; // 0x20
	public uint match_mode; // 0x24

	// Methods

	// RVA: 0x5993984 Offset: 0x5993984 VA: 0x5993984
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeShareFrameStickerUse : EventLogger.EventLoggerBase // TypeDefIndex: 12983
{

	// Fields
	public bool share_out; // 0x20
	public int platform; // 0x24
	public int page_id; // 0x28
	public List<EventLogger.EventTypeShareStickerClickInfo> sticker_click_info; // 0x30
	public List<EventLogger.EventTypeShareFrameClickInfo> frame_click_info; // 0x38

	// Methods

	// RVA: 0x5993994 Offset: 0x5993994 VA: 0x5993994
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeShareStickerClickInfo // TypeDefIndex: 12984
{

	// Fields
	public int sticker_id; // 0x10
	public int cnt; // 0x14
	public int is_equip; // 0x18

	// Methods

	// RVA: 0x59939A4 Offset: 0x59939A4 VA: 0x59939A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeShareFrameClickInfo // TypeDefIndex: 12985
{

	// Fields
	public int frame_id; // 0x10
	public int cnt; // 0x14
	public int is_equip; // 0x18

	// Methods

	// RVA: 0x59939AC Offset: 0x59939AC VA: 0x59939AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareInGameTakePhotoExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12986
{

	// Fields
	public uint match_mode; // 0x10
	public uint game_mode; // 0x14
	public ulong match_id; // 0x18
	public int zone_id; // 0x20
	public int photo_template; // 0x24

	// Methods

	// RVA: 0x59939B4 Offset: 0x59939B4 VA: 0x59939B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareOutGameTakePhotoExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12987
{

	// Fields
	public uint template_id; // 0x10
	public List<ulong> account_ids; // 0x18
	public string from; // 0x20

	// Methods

	// RVA: 0x59939BC Offset: 0x59939BC VA: 0x59939BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareOutGameTakePhotoSeasonReplaySocialExtraInfo : EventLogger.EventShareOutGameTakePhotoExtraInfo // TypeDefIndex: 12988
{

	// Fields
	public List<uint> relationids; // 0x28

	// Methods

	// RVA: 0x5993A48 Offset: 0x5993A48 VA: 0x5993A48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareGachaFeatureExtraInfoBase : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12989
{

	// Fields
	public uint gachaid; // 0x10
	public uint itemid; // 0x14
	public int pagetype; // 0x18
	public uint luckyid; // 0x1C

	// Methods

	// RVA: 0x5993B34 Offset: 0x5993B34 VA: 0x5993B34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareExtraInfoBase // TypeDefIndex: 12990
{

	// Methods

	// RVA: 0x599398C Offset: 0x599398C VA: 0x599398C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareMatchResultPosterExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12991
{

	// Fields
	public uint match_mode; // 0x10
	public uint game_mode; // 0x14
	public ulong match_id; // 0x18
	public uint match_result_poster_comments_id; // 0x20

	// Methods

	// RVA: 0x5993B3C Offset: 0x5993B3C VA: 0x5993B3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareAlbumExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12992
{

	// Fields
	public string photo_time; // 0x10

	// Methods

	// RVA: 0x5993B44 Offset: 0x5993B44 VA: 0x5993B44
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareHighlightPhotoExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12993
{

	// Fields
	public uint channel; // 0x10
	public ulong match_id; // 0x18
	public uint highlight_type; // 0x20

	// Methods

	// RVA: 0x5993B4C Offset: 0x5993B4C VA: 0x5993B4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventSharePrimeLeaderBoardExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12994
{

	// Fields
	public uint leaderBoardType; // 0x10
	public uint rank; // 0x14
	public bool is_friend; // 0x18

	// Methods

	// RVA: 0x5993B54 Offset: 0x5993B54 VA: 0x5993B54
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventUGCShareTakePhotoExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12995
{

	// Fields
	public ulong match_id; // 0x10
	public string workshop_code; // 0x18
	public uint genre_id; // 0x20

	// Methods

	// RVA: 0x5993B5C Offset: 0x5993B5C VA: 0x5993B5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareUGCMapExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12996
{

	// Fields
	public string workshop_code; // 0x10

	// Methods

	// RVA: 0x5993B64 Offset: 0x5993B64 VA: 0x5993B64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareUGCAchievementsExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12997
{

	// Fields
	public int achievement_share_type; // 0x10
	public string workshop_code; // 0x18

	// Methods

	// RVA: 0x5993B6C Offset: 0x5993B6C VA: 0x5993B6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareUGCSingleAchievementExtraInfo : EventLogger.EventShareUGCAchievementsExtraInfo // TypeDefIndex: 12998
{

	// Fields
	public ulong achievement_id; // 0x20
	public string label_key; // 0x28

	// Methods

	// RVA: 0x5993B74 Offset: 0x5993B74 VA: 0x5993B74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareRelayMartDiscountCodeExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 12999
{

	// Fields
	public string discount_code; // 0x10

	// Methods

	// RVA: 0x5993B7C Offset: 0x5993B7C VA: 0x5993B7C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareWebViewScreenShotExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 13000
{

	// Fields
	public string url; // 0x10
	public string activity_name; // 0x18

	// Methods

	// RVA: 0x5993B84 Offset: 0x5993B84 VA: 0x5993B84
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareNB2RelaunchExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 13001
{

	// Fields
	public string page_type; // 0x10

	// Methods

	// RVA: 0x5993B8C Offset: 0x5993B8C VA: 0x5993B8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareSparkPetExtraInfo : EventLogger.EventShareExtraInfoBase // TypeDefIndex: 13002
{

	// Fields
	public ulong growth_value; // 0x10
	public uint growth_level; // 0x18
	public uint cur_streak_days; // 0x1C
	public int active_state; // 0x20
	public int form; // 0x24
	public uint personality; // 0x28
	public int share_type; // 0x2C
	public int target_form; // 0x30
	public uint target_cur_streak_days; // 0x34

	// Methods

	// RVA: 0x5993B94 Offset: 0x5993B94 VA: 0x5993B94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventUGCShare : EventLogger.EventLoggerBase // TypeDefIndex: 13003
{

	// Fields
	public bool share_out; // 0x20
	public int platform; // 0x24
	public string workshop_code; // 0x28
	public ulong shared_uid; // 0x30

	// Methods

	// RVA: 0x5993B9C Offset: 0x5993B9C VA: 0x5993B9C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventShareChat : EventLogger.EventLoggerBase // TypeDefIndex: 13004
{

	// Fields
	public bool share_out; // 0x20
	public int chat_type; // 0x24
	public int page_id; // 0x28

	// Methods

	// RVA: 0x5993BAC Offset: 0x5993BAC VA: 0x5993BAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEventTypeTakePhotoType // TypeDefIndex: 13005
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EEventTypeTakePhotoType Photo = 1;
	public const EventLogger.EEventTypeTakePhotoType Video = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEventTypeTakePhotoSource // TypeDefIndex: 13006
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EEventTypeTakePhotoSource None = 0;
	public const EventLogger.EEventTypeTakePhotoSource InGame_Cabin = 1;
	public const EventLogger.EEventTypeTakePhotoSource InGame_SkyDiving = 2;
	public const EventLogger.EEventTypeTakePhotoSource InGame_Normal = 3;
	public const EventLogger.EEventTypeTakePhotoSource OutGame_Lobby_PreTeam = 4;
	public const EventLogger.EEventTypeTakePhotoSource OutGame_Lobby_MatchWaiting = 5;
	public const EventLogger.EEventTypeTakePhotoSource OutGame_Lobby_Idle = 6;
	public const EventLogger.EEventTypeTakePhotoSource OutGame_Profile = 7;
	public const EventLogger.EEventTypeTakePhotoSource OutGame_GroupPhoto_Studio = 8;
	public const EventLogger.EEventTypeTakePhotoSource OutGame_BigEvent_Photo = 9;
	public const EventLogger.EEventTypeTakePhotoSource LobbySocialAreaOffline = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeTakePhoto : EventLogger.EventLoggerBase // TypeDefIndex: 13007
{

	// Fields
	public int type; // 0x20
	public int source; // 0x24
	public int photo_template; // 0x28
	public int background_id; // 0x2C
	public List<int> emote_list; // 0x30
	public EventLogger.EventTypeTakePhotoExtraInfo extra_info; // 0x38

	// Methods

	// RVA: 0x5993BB4 Offset: 0x5993BB4 VA: 0x5993BB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeConnectNotiFail : EventLogger.EventLoggerBase // TypeDefIndex: 13008
{

	// Fields
	public string noti_region; // 0x20
	public string ip_region; // 0x28
	public string client_ip; // 0x30
	public string noti_ip; // 0x38
	public string country; // 0x40
	public bool conn_success; // 0x48
	public string exception; // 0x50

	// Methods

	// RVA: 0x5993C40 Offset: 0x5993C40 VA: 0x5993C40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLoginFail : EventLogger.EventLoggerBase // TypeDefIndex: 13009
{

	// Fields
	public int fail_scene; // 0x20
	public int fail_reason; // 0x24

	// Methods

	// RVA: 0x5993C48 Offset: 0x5993C48 VA: 0x5993C48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeTakePhotoExtraInfo // TypeDefIndex: 13010
{

	// Fields
	public float focal_length; // 0x10
	public uint game_mode; // 0x14
	public uint match_mode; // 0x18
	public ulong match_id; // 0x20
	public int zone_id; // 0x28
	public List<ulong> group_photo_account_ids; // 0x30
	public bool is_vertical; // 0x38
	public int video_duration_sec; // 0x3C
	public int weapon_setting_type; // 0x40
	public int bag_setting_type; // 0x44
	public int pet_setting_type; // 0x48
	public int pyro_setting_type; // 0x4C
	public List<uint> background_objects_list; // 0x50
	public int player_setting_type; // 0x58
	public int teammate_setting_type; // 0x5C
	public int enemy_setting_type; // 0x60
	public int filter_id; // 0x64
	public string from; // 0x68
	public int is_photo_check_in_point; // 0x70
	public int photo_check_in_point_id; // 0x74
	public int is_use_free_lens; // 0x78
	public int motion_effect_id; // 0x7C

	// Methods

	// RVA: 0x5993C50 Offset: 0x5993C50 VA: 0x5993C50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventIAPResult : EventLogger.EventLoggerBase // TypeDefIndex: 13011
{

	// Fields
	public int error_code; // 0x20
	public string error_message; // 0x28
	public string item_identifier; // 0x30
	public bool is_first_topup; // 0x38
	public uint ui_from; // 0x3C

	// Methods

	// RVA: 0x5993D64 Offset: 0x5993D64 VA: 0x5993D64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventOpenRewardPoolCount : EventLogger.EventLoggerBase // TypeDefIndex: 13012
{

	// Methods

	// RVA: 0x5993D6C Offset: 0x5993D6C VA: 0x5993D6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLimitLotteryDefaultRemove : EventLogger.EventLoggerBase // TypeDefIndex: 13013
{

	// Fields
	public int lottery_id; // 0x20
	public int lottery_sub_id; // 0x24
	public bool is_default; // 0x28
	public uint[] default_remove_items; // 0x30

	// Methods

	// RVA: 0x5993D74 Offset: 0x5993D74 VA: 0x5993D74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventElitePassEntry : EventLogger.EventLoggerBase // TypeDefIndex: 13014
{

	// Fields
	public uint ep_main_entry_count; // 0x20
	public uint ep_challenge_entry_count; // 0x24

	// Methods

	// RVA: 0x5993D7C Offset: 0x5993D7C VA: 0x5993D7C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEventTypeReceiveGiftSource // TypeDefIndex: 13015
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EEventTypeReceiveGiftSource None = 0;
	public const EventLogger.EEventTypeReceiveGiftSource Popup = 1;
	public const EventLogger.EEventTypeReceiveGiftSource Notification = 2;
	public const EventLogger.EEventTypeReceiveGiftSource GameAssistant = 3;
	public const EventLogger.EEventTypeReceiveGiftSource Mail = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventGiftReceive : EventLogger.EventLoggerBase // TypeDefIndex: 13016
{

	// Fields
	public uint item_id; // 0x20
	public uint expire_time; // 0x24
	public uint source; // 0x28

	// Methods

	// RVA: 0x5993D84 Offset: 0x5993D84 VA: 0x5993D84
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventMailSendSuccessfullyClient : EventLogger.EventLoggerBase // TypeDefIndex: 13017
{

	// Fields
	public string local_mail_id; // 0x20
	public long mail_ts; // 0x28
	public int mail_type; // 0x30
	public string extra_info; // 0x38

	// Methods

	// RVA: 0x5993D8C Offset: 0x5993D8C VA: 0x5993D8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventChat : EventLogger.EventLoggerBase // TypeDefIndex: 13018
{

	// Fields
	public ulong group_chan_id; // 0x20
	public uint group_chat_num; // 0x28
	public ulong clan_chan_id; // 0x30
	public uint clan_chat_num; // 0x38
	public uint whisper_chat_num; // 0x3C
	public ulong room_chan_id; // 0x40
	public uint room_chat_num; // 0x48
	public uint use_sticker_times; // 0x4C
	public ulong world_chan_id; // 0x50
	public uint world_chat_num; // 0x58
	public ulong mentor_chan_id; // 0x60
	public uint mentor_chat_num; // 0x68
	public uint block_list_size; // 0x6C
	public ulong social_island_chan_id; // 0x70
	public uint social_island_chan_num; // 0x78
	public ulong newbie_chat_id; // 0x80
	public uint newbie_chat_num; // 0x88

	// Methods

	// RVA: 0x5993D94 Offset: 0x5993D94 VA: 0x5993D94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeWhisperChat : EventLogger.EventLoggerBase // TypeDefIndex: 13019
{

	// Fields
	public List<EventLogger.EventTypeWhisperChatItem> receiver_infos; // 0x20

	// Methods

	// RVA: 0x5993D9C Offset: 0x5993D9C VA: 0x5993D9C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeWhisperChatItem // TypeDefIndex: 13020
{

	// Fields
	public ulong receiver_id; // 0x10
	public uint online_chat_num; // 0x18
	public uint offline_chat_num; // 0x1C

	// Methods

	// RVA: 0x5993DA4 Offset: 0x5993DA4 VA: 0x5993DA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeClientSettingChange : EventLogger.EventLoggerBase // TypeDefIndex: 13021
{

	// Fields
	public int is_max; // 0x20
	public bool is_ingame_change; // 0x24
	public string cur_general_sensitivity; // 0x28
	public string pre_general_sensitivity; // 0x30
	public string cur_free_look_sensitivity; // 0x38
	public string pre_free_look_sensitivity; // 0x40
	public string cur_music; // 0x48
	public string pre_music; // 0x50
	public string cur_sound_effects; // 0x58
	public string pre_sound_effects; // 0x60
	public string cur_voice; // 0x68
	public string pre_voice; // 0x70
	public int cur_voice_changer_is_open; // 0x78
	public int pre_voice_changer_is_open; // 0x7C
	public int cur_voice_changer; // 0x80
	public int pre_voice_changer; // 0x84
	public string cur_graphics; // 0x88
	public string pre_graphics; // 0x90
	public int cur_high_res; // 0x98
	public int pre_high_res; // 0x9C
	public int cur_high_fps; // 0xA0
	public int pre_high_fps; // 0xA4
	public int cur_shadow; // 0xA8
	public int pre_shadow; // 0xAC
	public int cur_free_look; // 0xB0
	public int pre_free_look; // 0xB4
	public int cur_free_look_parachute; // 0xB8
	public int pre_free_look_parachute; // 0xBC
	public int pre_free_look_dash; // 0xC0
	public int cur_free_look_dash; // 0xC4
	public int pre_free_look_drive; // 0xC8
	public int cur_free_look_drive; // 0xCC
	public int cur_hitmarker; // 0xD0
	public int pre_hitmarker; // 0xD4
	public int cur_team_reserve; // 0xD8
	public int pre_team_reserve; // 0xDC
	public int cur_team_block; // 0xE0
	public int pre_team_block; // 0xE4
	public int cur_run; // 0xE8
	public int pre_run; // 0xEC
	public int cur_grenade_slot; // 0xF0
	public int pre_grenade_slot; // 0xF4
	public int cur_chatbubble; // 0xF8
	public int pre_chatbubble; // 0xFC
	public int pre_phone_vibration; // 0x100
	public int cur_phone_vibration; // 0x104
	public int pre_external_sound_vibration; // 0x108
	public int cur_external_sound_vibration; // 0x10C
	public int pre_character_vibration; // 0x110
	public int cur_character_vibration; // 0x114
	public int pre_weapon_vibration; // 0x118
	public int cur_weapon_vibration; // 0x11C
	public int pre_vehicle_vibration; // 0x120
	public int cur_vehicle_vibration; // 0x124
	public int pre_push_friend_request; // 0x128
	public int cur_push_friend_request; // 0x12C
	public int pre_editor_friend_message; // 0x130
	public int cur_editor_friend_message; // 0x134
	public int pre_warning_foot; // 0x138
	public int cur_warning_foot; // 0x13C
	public int pre_warning_gun; // 0x140
	public int cur_warning_gun; // 0x144
	public int pre_lobby_gyro; // 0x148
	public int cur_lobby_gyro; // 0x14C
	public int pre_gloo_wall_smart_release; // 0x150
	public int cur_gloo_wall_smart_release; // 0x154
	public int pre_gloo_wall_auto_switch; // 0x158
	public int cur_gloo_wall_auto_switch; // 0x15C
	public int cur_character_voice; // 0x160
	public int pre_character_voice; // 0x164
	public int pre_automatic_download_in_wifi_state; // 0x168
	public int cur_automatic_download_in_wifi_state; // 0x16C
	public int pre_hide_location; // 0x170
	public int cur_hide_location; // 0x174
	public int pre_damage_tip; // 0x178
	public int cur_damage_tip; // 0x17C
	public int pre_hit_shield; // 0x180
	public int cur_hit_shield; // 0x184
	public int pre_backend_audio; // 0x188
	public int cur_backend_audio; // 0x18C
	public string pre_voice_balance; // 0x190
	public string cur_voice_balance; // 0x198
	public int pre_voice_balance_state; // 0x1A0
	public int cur_voice_balance_state; // 0x1A4
	public bool pre_voice_balance_is_open; // 0x1A8
	public bool cur_voice_balance_is_open; // 0x1A9
	public int pre_invite_notify; // 0x1AC
	public int cur_invite_notify; // 0x1B0
	public int pre_disable_friend_spectate; // 0x1B4
	public int cur_disable_friend_spectate; // 0x1B8
	public int pre_send_remind_notify; // 0x1BC
	public int cur_send_remind_notify; // 0x1C0
	public int cur_in_game_smart_bubble; // 0x1C4
	public int pre_in_game_smart_bubble; // 0x1C8
	public int pre_bullet_screen_guild_war; // 0x1CC
	public int cur_bullet_screen_guild_war; // 0x1D0
	public int pre_bullet_screen_dynamic_duo; // 0x1D4
	public int cur_bullet_screen_dynamic_duo; // 0x1D8
	public float cur_red_dot_sensitivity; // 0x1DC
	public float pre_red_dot_sensitivity; // 0x1E0
	public float cur_double_scope_sensitivity; // 0x1E4
	public float pre_double_scope_sensitivity; // 0x1E8
	public float cur_quad_scope_sensitivity; // 0x1EC
	public float pre_quad_scope_sensitivity; // 0x1F0
	public float cur_sniper_scope_sensitivity; // 0x1F4
	public float pre_sniper_scope_sensitivity; // 0x1F8
	public float cur_first_person_sensitivity; // 0x1FC
	public float pre_first_person_sensitivity; // 0x200
	public int pre_outline; // 0x204
	public int cur_outline; // 0x208
	public int pre_teammate_outline; // 0x20C
	public int cur_teammate_outline; // 0x210
	public int pre_aim_assist; // 0x214
	public int cur_aim_assist; // 0x218
	public int pre_left_fire; // 0x21C
	public int cur_left_fire; // 0x220
	public int pre_scope_operate; // 0x224
	public int cur_scope_operate; // 0x228
	public int pre_change_weapon; // 0x22C
	public int cur_change_weapon; // 0x230
	public int pre_reload; // 0x234
	public int cur_reload; // 0x238
	public int pre_crosshair_reload; // 0x23C
	public int cur_crosshair_reload; // 0x240
	public bool pre_auto_switch_weapon; // 0x244
	public bool cur_auto_switch_weapon; // 0x245
	public bool pre_br_scoreboard; // 0x246
	public bool cur_br_scoreboard; // 0x247
	public bool pre_br_scoreboard_mode; // 0x248
	public bool cur_br_scoreboard_mode; // 0x249
	public int pre_item_finder_mode; // 0x24C
	public int cur_item_finder_mode; // 0x250
	public int pre_smart_ice_wall_show; // 0x254
	public int cur_smart_ice_wall_show; // 0x258
	public int pre_vehicle_control_mode; // 0x25C
	public int cur_vehicle_control_mode; // 0x260
	public int pre_safe_zone_mode; // 0x264
	public int cur_safe_zone_mode; // 0x268
	public int pre_stacked_kill_mode; // 0x26C
	public int cur_stacked_kill_mode; // 0x270
	public int pre_crosshair_mode; // 0x274
	public int cur_crosshair_mode; // 0x278
	public int pre_damage_setting; // 0x27C
	public int cur_damage_setting; // 0x280
	public int pre_blood_mode; // 0x284
	public int cur_blood_mode; // 0x288
	public bool pre_name_alpha_group; // 0x28C
	public bool cur_name_alpha_group; // 0x28D
	public int pre_hide_teammate_name; // 0x290
	public int cur_hide_teammate_name; // 0x294
	public int pre_lbs; // 0x298
	public int cur_lbs; // 0x29C
	public int pre_lbs_blur_level; // 0x2A0
	public int cur_lbs_blur_level; // 0x2A4
	public int pre_train_follow_setting; // 0x2A8
	public int cur_train_follow_setting; // 0x2AC
	public int pre_collection_effect; // 0x2B0
	public int cur_collection_effect; // 0x2B4
	public int pre_ingame_filter; // 0x2B8
	public int cur_ingame_filter; // 0x2BC
	public bool pre_minimap_scale; // 0x2C0
	public bool cur_minimap_scale; // 0x2C1
	public int pre_notch_screen; // 0x2C4
	public int cur_notch_screen; // 0x2C8
	public int pre_minimap_mode; // 0x2CC
	public int cur_minimap_mode; // 0x2D0
	public bool cur_energy_saving_mode; // 0x2D4
	public bool pre_energy_saving_mode; // 0x2D5
	public float pre_kill_sound_effect; // 0x2D8
	public float cur_kill_sound_effect; // 0x2DC
	public int pre_auto_quick_message; // 0x2E0
	public int cur_auto_quick_message; // 0x2E4
	public int pre_debuff_icon_display; // 0x2E8
	public int cur_debuff_icon_display; // 0x2EC
	public bool pre_replaykit_enable; // 0x2F0
	public bool cur_replaykit_enable; // 0x2F1
	public int pre_replaykit_video_quality; // 0x2F4
	public int cur_replaykit_video_quality; // 0x2F8
	public bool pre_network_optimize; // 0x2FC
	public bool cur_network_optimize; // 0x2FD
	public int pre_network_show_self_damage; // 0x300
	public int cur_network_show_self_damage; // 0x304
	public bool pre_stranger_invite; // 0x308
	public bool cur_stranger_invite; // 0x309
	public bool pre_friend_recommend; // 0x30A
	public bool cur_friend_recommend; // 0x30B
	public bool pre_cup_invite; // 0x30C
	public bool cur_cup_invite; // 0x30D
	public bool pre_cup_join; // 0x30E
	public bool cur_cup_join; // 0x30F
	public bool pre_matchend_friend_recommend; // 0x310
	public bool cur_matchend_friend_recommend; // 0x311
	public bool pre_matchend_team_recommend; // 0x312
	public bool cur_matchend_team_recommend; // 0x313
	public bool pre_rebatecard_noti; // 0x314
	public bool cur_rebatecard_noti; // 0x315
	public bool pre_friend_msg_noti; // 0x316
	public bool cur_friend_msg_noti; // 0x317
	public int pre_ingame_emoji_noti; // 0x318
	public int cur_ingame_emoji_noti; // 0x31C
	public int pre_vibration_foot_step; // 0x320
	public int cur_vibration_foot_step; // 0x324
	public int pre_vibration_gun_shoot; // 0x328
	public int cur_vibration_gun_shoot; // 0x32C
	public int pre_vibration_player_interaction; // 0x330
	public int cur_vibration_player_interaction; // 0x334
	public int pre_vibration_taking_damage; // 0x338
	public int cur_vibration_taking_damage; // 0x33C
	public int pre_vibration_automatic_guns; // 0x340
	public int cur_vibration_automatic_guns; // 0x344
	public int pre_vibration_semi_automatic_guns; // 0x348
	public int cur_vibration_semi_automatic_guns; // 0x34C
	public int pre_vibration_bolt_action_guns; // 0x350
	public int cur_vibration_bolt_action_guns; // 0x354
	public int pre_vibration_other_guns; // 0x358
	public int cur_vibration_other_guns; // 0x35C
	public int pre_vibration_driving; // 0x360
	public int cur_vibration_driving; // 0x364
	public int pre_vibration_vehicle_damage; // 0x368
	public int cur_vibration_vehicle_damage; // 0x36C
	public int pre_vibration_collision; // 0x370
	public int cur_vibration_collision; // 0x374
	public bool pre_vibration_lobby; // 0x378
	public bool cur_vibration_lobby; // 0x379
	public int pre_vibration_ui; // 0x37C
	public int cur_vibration_ui; // 0x380
	public int pre_vibration_roulette; // 0x384
	public int cur_vibration_roulette; // 0x388
	public int pre_vibration_pickup; // 0x38C
	public int cur_vibration_pickup; // 0x390
	public int pre_recommend_group_notify; // 0x394
	public int cur_recommend_group_notify; // 0x398
	public int pre_max_login_vedio; // 0x39C
	public int cur_max_login_vedio; // 0x3A0
	public int pre_max_lobby_style; // 0x3A4
	public int cur_max_lobby_style; // 0x3A8
	public int pre_max_audio_style; // 0x3AC
	public int cur_max_audio_style; // 0x3B0
	public int pre_max_own_lobby; // 0x3B4
	public int cur_max_own_lobby; // 0x3B8
	public int pre_max_teammate_lobby; // 0x3BC
	public int cur_max_teammate_lobby; // 0x3C0
	public int pre_max_animation; // 0x3C4
	public int cur_max_animation; // 0x3C8
	public int pre_max_visual_effects; // 0x3CC
	public int cur_max_visual_effects; // 0x3D0
	public int pre_max_hd_texture; // 0x3D4
	public int cur_max_hd_texture; // 0x3D8
	public int pre_max_vehicle_effects; // 0x3DC
	public int cur_max_vehicle_effects; // 0x3E0
	public int pre_blood_hud_style; // 0x3E4
	public int cur_blood_hud_style; // 0x3E8
	public int pre_auto_upload_setting; // 0x3EC
	public int cur_auto_upload_setting; // 0x3F0
	public int cur_real_60fps; // 0x3F4
	public int pre_real_60fps; // 0x3F8
	public int pre_ai_bot_agent; // 0x3FC
	public int cur_ai_bot_agent; // 0x400
	public float pre_ai_voice; // 0x404
	public float cur_ai_voice; // 0x408
	public int pre_ai_cat_feedback; // 0x40C
	public int cur_ai_cat_feedback; // 0x410
	public int pre_ai_cat_loot; // 0x414
	public int cur_ai_cat_loot; // 0x418
	public int pre_ai_cat_operation; // 0x41C
	public int cur_ai_cat_operation; // 0x420
	public int pre_ai_cat_gun; // 0x424
	public int cur_ai_cat_gun; // 0x428
	public int pre_ai_cat_survive; // 0x42C
	public int cur_ai_cat_survive; // 0x430
	public int pre_ai_cat_cooperation; // 0x434
	public int cur_ai_cat_cooperation; // 0x438
	public bool pre_highlight_record; // 0x43C
	public bool cur_highlight_record; // 0x43D
	public int pre_hud_button_hint; // 0x440
	public int cur_hud_button_hint; // 0x444
	public int pre_language; // 0x448
	public int cur_language; // 0x44C
	public int pre_cs_bot_agent; // 0x450
	public int cur_cs_bot_agent; // 0x454
	public float pre_cs_voice; // 0x458
	public float cur_cs_voice; // 0x45C
	public int pre_cs_shop; // 0x460
	public int cur_cs_shop; // 0x464
	public int pre_cs_rule; // 0x468
	public int cur_cs_rule; // 0x46C
	public int pre_cs_map; // 0x470
	public int cur_cs_map; // 0x474
	public int pre_cs_battle; // 0x478
	public int cur_cs_battle; // 0x47C
	public int pre_sound_voice_hold_talk; // 0x480
	public int cur_sound_voice_hold_talk; // 0x484
	public int pre_sound_voice_hold_talk_privacy; // 0x488
	public int cur_sound_voice_hold_talk_privacy; // 0x48C
	public int change_type; // 0x490

	// Methods

	// RVA: 0x5993DAC Offset: 0x5993DAC VA: 0x5993DAC
	public bool IsChange() { }

	// RVA: 0x59946CC Offset: 0x59946CC VA: 0x59946CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLiveProtectSettingChange : EventLogger.EventLoggerBase // TypeDefIndex: 13022
{

	// Fields
	public int cur_block_friend_request; // 0x20
	public int cur_block_private_chat; // 0x24
	public int cur_block_room_invite; // 0x28
	public int cur_block_team_invite; // 0x2C
	public int cur_mask_account_info; // 0x30
	public int cur_whitelist_count; // 0x34
	public int pre_block_friend_request; // 0x38
	public int pre_block_private_chat; // 0x3C
	public int pre_block_room_invite; // 0x40
	public int pre_block_team_invite; // 0x44
	public int pre_mask_account_info; // 0x48
	public int pre_whitelist_count; // 0x4C

	// Methods

	// RVA: 0x59946DC Offset: 0x59946DC VA: 0x59946DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventAutoPickUpSettingChangeLog : EventLogger.EventLoggerBase // TypeDefIndex: 13025
{

	// Fields
	public int pre_pickup_speed; // 0x20
	public int cur_pickup_speed; // 0x24
	public List<EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem> pre_br_setting; // 0x28
	public List<EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem> cur_br_setting; // 0x30
	public List<EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem> pre_cs_setting; // 0x38
	public List<EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem> cur_cs_setting; // 0x40

	// Methods

	// RVA: 0x59946E4 Offset: 0x59946E4 VA: 0x59946E4
	public bool NeedSend() { }

	// RVA: 0x5994C1C Offset: 0x5994C1C VA: 0x5994C1C
	public void InitPreSetting() { }

	// RVA: 0x59950B0 Offset: 0x59950B0 VA: 0x59950B0
	public void InitCurSetting() { }

	// RVA: 0x5994D08 Offset: 0x5994D08 VA: 0x5994D08
	private List<EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem> GetAutoPickupItemSettingByType(int type) { }

	// RVA: 0x59951A4 Offset: 0x59951A4 VA: 0x59951A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PickUpItem // TypeDefIndex: 13023
{

	// Fields
	public int id; // 0x10
	public int setting; // 0x14

	// Methods

	// RVA: 0x599519C Offset: 0x599519C VA: 0x599519C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13024
{

	// Fields
	public static readonly EventLogger.EventAutoPickUpSettingChangeLog.<>c <>9; // 0x0
	public static Comparison<EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem> <>9__7_0; // 0x8
	public static Comparison<EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem> <>9__7_1; // 0x10
	public static Comparison<EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem> <>9__7_2; // 0x18
	public static Comparison<EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem> <>9__7_3; // 0x20

	// Methods

	// RVA: 0x599529C Offset: 0x599529C VA: 0x599529C
	private static void .cctor() { }

	// RVA: 0x5995300 Offset: 0x5995300 VA: 0x5995300
	public void .ctor() { }

	// RVA: 0x5995308 Offset: 0x5995308 VA: 0x5995308
	internal int <NeedSend>b__7_0(EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem x, EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem y) { }

	// RVA: 0x5995334 Offset: 0x5995334 VA: 0x5995334
	internal int <NeedSend>b__7_1(EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem x, EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem y) { }

	// RVA: 0x5995360 Offset: 0x5995360 VA: 0x5995360
	internal int <NeedSend>b__7_2(EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem x, EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem y) { }

	// RVA: 0x599538C Offset: 0x599538C VA: 0x599538C
	internal int <NeedSend>b__7_3(EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem x, EventLogger.EventAutoPickUpSettingChangeLog.PickUpItem y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandTemplateSave : EventLogger.EventLoggerBase // TypeDefIndex: 13027
{

	// Fields
	public string template_uuid; // 0x20
	public string template_name; // 0x28
	public EventLogger.EventTypeCraftlandTemplateSave.ItemInfo[] item_info; // 0x30
	public uint user_block_cnt; // 0x38

	// Methods

	// RVA: 0x59953B8 Offset: 0x59953B8 VA: 0x59953B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemInfo // TypeDefIndex: 13026
{

	// Fields
	public uint item_id; // 0x10
	public uint item_cnt; // 0x14

	// Methods

	// RVA: 0x59953C0 Offset: 0x59953C0 VA: 0x59953C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandTemplateUpload : EventLogger.EventLoggerBase // TypeDefIndex: 13028
{

	// Fields
	public string template_uuid; // 0x20
	public ulong resource_id; // 0x28
	public string name; // 0x30
	public int category_id; // 0x38
	public int main_category_id; // 0x3C
	public string description; // 0x40
	public int is_public; // 0x48
	public int allow_recreation; // 0x4C
	public uint cost; // 0x50

	// Methods

	// RVA: 0x59953C8 Offset: 0x59953C8 VA: 0x59953C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandAssetUploadSuccess : EventLogger.EventLoggerBase // TypeDefIndex: 13029
{

	// Fields
	public ulong resource_id; // 0x20

	// Methods

	// RVA: 0x59953D0 Offset: 0x59953D0 VA: 0x59953D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandAssetReport : EventLogger.EventLoggerBase // TypeDefIndex: 13030
{

	// Fields
	public ulong resource_id; // 0x20
	public string asset_code; // 0x28
	public int update_time; // 0x30
	public int ob_version; // 0x34
	public int editor_type; // 0x38
	public ulong creator_id; // 0x40
	public string creator_region; // 0x48
	public uint[] violation_issues; // 0x50
	public string violation_issue_text; // 0x58
	public uint[] other_issues; // 0x60
	public string other_issue_text; // 0x68

	// Methods

	// RVA: 0x59953D8 Offset: 0x59953D8 VA: 0x59953D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandSearchPageAssetPurchase : EventLogger.EventLoggerBase // TypeDefIndex: 13031
{

	// Fields
	public ulong resource_id; // 0x20
	public string asset_code; // 0x28
	public int update_time; // 0x30
	public int ob_version; // 0x34
	public int editor_type; // 0x38
	public int main_category_id; // 0x3C
	public int cl_category_id; // 0x40
	public int purchase_index; // 0x44
	public bool is_ai_result; // 0x48
	public int type_id; // 0x4C
	public int event_id; // 0x50

	// Methods

	// RVA: 0x59953E0 Offset: 0x59953E0 VA: 0x59953E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandAssetStoreClick : EventLogger.EventLoggerBase // TypeDefIndex: 13032
{

	// Fields
	public List<EventLogger.EventTypeCraftlandAssetStoreClickInfo> click_info; // 0x20

	// Methods

	// RVA: 0x59953E8 Offset: 0x59953E8 VA: 0x59953E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandAssetStoreClickInfo // TypeDefIndex: 13033
{

	// Fields
	public ulong resource_id; // 0x10
	public string asset_code; // 0x18
	public int type_id; // 0x20
	public int event_id; // 0x24
	public int click_cnt; // 0x28

	// Methods

	// RVA: 0x59953F0 Offset: 0x59953F0 VA: 0x59953F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandAssetStoreExposure : EventLogger.EventLoggerBase // TypeDefIndex: 13034
{

	// Fields
	public List<EventLogger.EventTypeCraftlandAssetStoreExposureInfo> exposure_info; // 0x20

	// Methods

	// RVA: 0x59953F8 Offset: 0x59953F8 VA: 0x59953F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandAssetStoreExposureInfo // TypeDefIndex: 13035
{

	// Fields
	public ulong resource_id; // 0x10
	public string asset_code; // 0x18
	public int type_id; // 0x20
	public int event_id; // 0x24
	public int exposure_cnt; // 0x28

	// Methods

	// RVA: 0x5995400 Offset: 0x5995400 VA: 0x5995400
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventUGCNavigate : EventLogger.EventLoggerBase // TypeDefIndex: 13036
{

	// Fields
	public List<EventLogger.EventUGCNavigateInfo> navigate_info; // 0x20

	// Methods

	// RVA: 0x5995408 Offset: 0x5995408 VA: 0x5995408
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventUGCNavigateInfo // TypeDefIndex: 13037
{

	// Fields
	public string from; // 0x10
	public string to; // 0x18
	public string from_info; // 0x20
	public string to_info; // 0x28

	// Methods

	// RVA: 0x5995494 Offset: 0x5995494 VA: 0x5995494
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventNavigate : EventLogger.EventLoggerBase // TypeDefIndex: 13038
{

	// Fields
	public List<EventLogger.EventNavigateClick> clicks; // 0x20

	// Methods

	// RVA: 0x599549C Offset: 0x599549C VA: 0x599549C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventNavigateClick // TypeDefIndex: 13039
{

	// Fields
	public string from; // 0x10
	public string to; // 0x18
	public int cnt; // 0x20

	// Methods

	// RVA: 0x5995528 Offset: 0x5995528 VA: 0x5995528
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EventClick : EventLogger.EventLoggerBase // TypeDefIndex: 13040
{

	// Fields
	public List<EventLogger.ClickEntry> clicks; // 0x20

	// Methods

	// RVA: 0x5995530 Offset: 0x5995530 VA: 0x5995530
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ClickEntry // TypeDefIndex: 13041
{

	// Fields
	public string name; // 0x10
	public uint cnt; // 0x18

	// Methods

	// RVA: 0x5995538 Offset: 0x5995538 VA: 0x5995538
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventBriefBoxClick : EventLogger.EventLoggerBase // TypeDefIndex: 13042
{

	// Fields
	public List<EventLogger.BriefBoxClickEntry> detail_info; // 0x20

	// Methods

	// RVA: 0x5995540 Offset: 0x5995540 VA: 0x5995540
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BriefBoxClickEntry // TypeDefIndex: 13043
{

	// Fields
	public ulong target_id; // 0x10
	public int module; // 0x18
	public int submodule; // 0x1C
	public int detail; // 0x20
	public bool is_guild; // 0x24
	public int cnt; // 0x28

	// Methods

	// RVA: 0x5995548 Offset: 0x5995548 VA: 0x5995548
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BriefBoxClickData // TypeDefIndex: 13044
{

	// Fields
	public ulong target_id; // 0x10
	public int module; // 0x18
	public int submodule; // 0x1C
	public int detail; // 0x20

	// Methods

	// RVA: 0x5995550 Offset: 0x5995550 VA: 0x5995550
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeRelayMartAddCart : EventLogger.EventLoggerBase // TypeDefIndex: 13045
{

	// Fields
	public List<EventLogger.EventTypeRelayMartAddCartEntry> relay_mart_add_cart_infos; // 0x20

	// Methods

	// RVA: 0x5995558 Offset: 0x5995558 VA: 0x5995558
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeRelayMartAddCartEntry // TypeDefIndex: 13046
{

	// Fields
	public int relay_mart_id; // 0x10
	public List<EventLogger.EventTypeRelayMartAddCartGoodsInfo> item_info; // 0x18
	public int discount_price; // 0x20
	public bool is_use_coupon; // 0x24
	public EventLogger.EventTypeRelayMartUsedCouponInfo used_coupon_info; // 0x28

	// Methods

	// RVA: 0x59955E4 Offset: 0x59955E4 VA: 0x59955E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeRelayMartAddCartGoodsInfo // TypeDefIndex: 13047
{

	// Fields
	public int item_id; // 0x10
	public int item_num; // 0x14

	// Methods

	// RVA: 0x59956B8 Offset: 0x59956B8 VA: 0x59956B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeRelayMartUsedCouponInfo // TypeDefIndex: 13048
{

	// Fields
	public string coupon_code; // 0x10
	public ulong coupon_account_id; // 0x18
	public int add_from; // 0x20

	// Methods

	// RVA: 0x59956B0 Offset: 0x59956B0 VA: 0x59956B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBriefBoxModule // TypeDefIndex: 13049
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EBriefBoxModule LobbyGroupList = 1;
	public const EventLogger.EBriefBoxModule Friend = 2;
	public const EventLogger.EBriefBoxModule Chat = 3;
	public const EventLogger.EBriefBoxModule Clan = 4;
	public const EventLogger.EBriefBoxModule LeaderBoard = 5;
	public const EventLogger.EBriefBoxModule HistoryRecord = 6;
	public const EventLogger.EBriefBoxModule LobbyTeamInvite = 7;
	public const EventLogger.EBriefBoxModule LobbyTeamWait = 8;
	public const EventLogger.EBriefBoxModule Room = 9;
	public const EventLogger.EBriefBoxModule SocialIsland = 10;
	public const EventLogger.EBriefBoxModule ClanBriefBox = 11;
	public const EventLogger.EBriefBoxModule QRCode = 12;
	public const EventLogger.EBriefBoxModule UGCSocial = 13;
	public const EventLogger.EBriefBoxModule LobbySocialArea = 14;
	public const EventLogger.EBriefBoxModule UGCLeaderBoard = 15;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBriefBoxSubModule_LobbyGroupList // TypeDefIndex: 13050
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EBriefBoxSubModule_LobbyGroupList InviteList = 1;
	public const EventLogger.EBriefBoxSubModule_LobbyGroupList LeaderBoard = 2;
	public const EventLogger.EBriefBoxSubModule_LobbyGroupList NewBeeRecommend = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBriefBoxSubModule_Friend // TypeDefIndex: 13051
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EBriefBoxSubModule_Friend FrinedTab = 1;
	public const EventLogger.EBriefBoxSubModule_Friend BlackList = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBriefBoxSubModule_Chat // TypeDefIndex: 13052
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EBriefBoxSubModule_Chat None = 0;
	public const EventLogger.EBriefBoxSubModule_Chat World = 1;
	public const EventLogger.EBriefBoxSubModule_Chat GroupFast = 2;
	public const EventLogger.EBriefBoxSubModule_Chat Clan = 3;
	public const EventLogger.EBriefBoxSubModule_Chat Newbie = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBriefBoxSubModule_Clan // TypeDefIndex: 13053
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EBriefBoxSubModule_Clan ClanList = 1;
	public const EventLogger.EBriefBoxSubModule_Clan ClanEdit = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBriefBoxSubModule_TeamInvite // TypeDefIndex: 13054
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EBriefBoxSubModule_TeamInvite InviteTipsBox = 1;
	public const EventLogger.EBriefBoxSubModule_TeamInvite ExpireTeamInvite = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBriefBoxSubModule_LeaderBoard // TypeDefIndex: 13055
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EBriefBoxSubModule_LeaderBoard None = 0;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard Rank = 1;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard Weapon = 2;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard Kill = 3;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard Win = 4;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard Clan = 5;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard KDA = 6;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard BP = 7;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard PVE = 8;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard NK = 9;
	public const EventLogger.EBriefBoxSubModule_LeaderBoard Peak = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBriefBoxSubModule_UGCSocial // TypeDefIndex: 13056
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EBriefBoxSubModule_UGCSocial FriendList = 1;
	public const EventLogger.EBriefBoxSubModule_UGCSocial SceneClick = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventIAPBundlePurchase : EventLogger.EventLoggerBase // TypeDefIndex: 13057
{

	// Fields
	public int store_id; // 0x20
	public int bundle_id; // 0x24
	public float price_usd; // 0x28
	public int discount; // 0x2C
	public int rebate_id; // 0x30
	public string product_identifier; // 0x38
	public uint ui_from; // 0x40

	// Methods

	// RVA: 0x59956C0 Offset: 0x59956C0 VA: 0x59956C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventBroadCastTypeCnt : EventLogger.EventLoggerBase // TypeDefIndex: 13058
{

	// Fields
	public List<EventLogger.EventBroadCastEntry> entries; // 0x20

	// Methods

	// RVA: 0x59956C8 Offset: 0x59956C8 VA: 0x59956C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventBroadCastEntry // TypeDefIndex: 13059
{

	// Fields
	public EventLogger.EventBroadCastType type; // 0x10
	public int cnt; // 0x14

	// Methods

	// RVA: 0x59956D0 Offset: 0x59956D0 VA: 0x59956D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventPopularList // TypeDefIndex: 13060
{

	// Fields
	public string workshop_code; // 0x10
	public int cnt; // 0x18

	// Methods

	// RVA: 0x59956D8 Offset: 0x59956D8 VA: 0x59956D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventWeekList // TypeDefIndex: 13061
{

	// Fields
	public string workshop_code; // 0x10
	public int cnt; // 0x18

	// Methods

	// RVA: 0x59956E0 Offset: 0x59956E0 VA: 0x59956E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RecommendItemLog // TypeDefIndex: 13062
{

	// Fields
	public string workshop_code; // 0x10
	public ulong author_id; // 0x18
	public bool has_custom_cover; // 0x20
	public int cnt; // 0x24

	// Methods

	// RVA: 0x59956E8 Offset: 0x59956E8 VA: 0x59956E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeClickWorkshopMapExposed : EventLogger.EventLoggerBase // TypeDefIndex: 13063
{

	// Fields
	public List<EventLogger.EventPopularList> popular_list; // 0x20
	public List<EventLogger.EventWeekList> week_list; // 0x28
	public List<EventLogger.RecommendItemLog> recommend_list; // 0x30

	// Methods

	// RVA: 0x59956F0 Offset: 0x59956F0 VA: 0x59956F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventAndroidApplicationDetection : EventLogger.EventLoggerBase // TypeDefIndex: 13064
{

	// Fields
	public string detection; // 0x20

	// Methods

	// RVA: 0x59956F8 Offset: 0x59956F8 VA: 0x59956F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EventNavigationClickCount : EventLogger.EventLoggerBase // TypeDefIndex: 13065
{

	// Fields
	public uint activity_id; // 0x20
	public uint navigation_clicks; // 0x24

	// Methods

	// RVA: 0x5995700 Offset: 0x5995700 VA: 0x5995700
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventEnterGame : EventLogger.EventLoggerBase // TypeDefIndex: 13066
{

	// Fields
	public string system_software; // 0x20
	public string system_hardware; // 0x28
	public string dpi; // 0x30
	public string cpu_hardware; // 0x38
	public int memory; // 0x40
	public string gl_render; // 0x48
	public string gl_version; // 0x50
	public string device_model; // 0x58
	public ulong match_id; // 0x60
	public int is_night_mode; // 0x68
	public uint tick_count; // 0x6C
	public uint group_mode; // 0x70
	public uint time_to_wait; // 0x74
	public string lib_path; // 0x78
	public uint quality; // 0x80
	public uint game_mode; // 0x84
	public uint match_mode; // 0x88
	public string lib_token; // 0x90
	public uint map_id; // 0x98
	public uint shadow_option; // 0x9C
	public uint loading_time; // 0xA0
	public uint fake_loading_time; // 0xA4
	public uint cpu_type; // 0xA8
	public string ip_region; // 0xB0
	public uint loadingscene_time; // 0xB8
	public uint gamescene_time; // 0xBC
	public uint connect_gs_time; // 0xC0
	public bool connected_gs; // 0xC4
	public uint loading_time_nopause; // 0xC8
	public uint loading_awaketodestroy; // 0xCC
	public bool is_charge; // 0xD0
	public uint joinmatch_rtt; // 0xD4
	public uint joinmatch_msgtime; // 0xD8
	public uint match_num; // 0xDC
	public int enter_pvp_memory; // 0xE0
	public int enter_pvp_avail_memory; // 0xE4
	public int enter_pvp_vss; // 0xE8
	public bool is_ob; // 0xEC
	public int lobby_battery_consumption; // 0xF0
	public int lobby_time; // 0xF4
	public string gameserver_ip; // 0xF8
	public string proxyserver_ip; // 0x100
	public int gameserver_proxy_port; // 0x108
	public string extra_info; // 0x110

	// Methods

	// RVA: 0x5995708 Offset: 0x5995708 VA: 0x5995708
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FramerateInfo // TypeDefIndex: 13067
{

	// Fields
	public int frame_type; // 0x10
	public int framerate; // 0x14

	// Methods

	// RVA: 0x5995710 Offset: 0x5995710 VA: 0x5995710
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BigJankInfoType // TypeDefIndex: 13068
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.BigJankInfoType BigJank = 0;
	public const EventLogger.BigJankInfoType FPS_DATA_B10 = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BigJankInfo // TypeDefIndex: 13069
{

	// Fields
	public uint frame_tick_count; // 0x10
	public int frame_time_ms; // 0x14
	public List<ushort> udp_cmds; // 0x18
	public int handle_udp_time_ms; // 0x20
	public List<uint> tcp_cmds; // 0x28
	public int handle_tcp_time_ms; // 0x30
	public int interaction_ui_mask; // 0x34
	public bool is_manual_gc; // 0x38
	public int manual_gc_reason; // 0x3C
	public bool is_observer; // 0x40
	public int sync_load_time; // 0x44
	public List<string> sync_load_urls; // 0x48
	public int status; // 0x50
	public string shader_info; // 0x58
	public int info_type; // 0x60

	// Methods

	// RVA: 0x5995718 Offset: 0x5995718 VA: 0x5995718
	public EventLogger.BigJankInfo Clone(EventLogger.BigJankInfo org) { }

	// RVA: 0x5995894 Offset: 0x5995894 VA: 0x5995894
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLeaveSceneEditGame : EventLogger.EventLoggerBase // TypeDefIndex: 13070
{

	// Fields
	public uint slot_id; // 0x20
	public uint map_id; // 0x24
	public string system_software; // 0x28
	public string system_hardware; // 0x30
	public int screen_width; // 0x38
	public int screen_hight; // 0x3C
	public string dpi; // 0x40
	public string cpu_hardware; // 0x48
	public int memory; // 0x50
	public int total_memory; // 0x54
	public int memory_level; // 0x58
	public string gl_render; // 0x60
	public string gl_version; // 0x68
	public string device_model; // 0x70
	public int quality; // 0x78
	public int recommend_quality; // 0x7C
	public string client_version_code; // 0x80
	public int fps; // 0x88
	public float fps_devi; // 0x8C
	public uint fps_data_total_count; // 0x90
	public uint fps_data_b10_count; // 0x94
	public uint fps_data_b10_conti_count; // 0x98
	public uint fps_data_b20_count; // 0x9C
	public int jitter_count; // 0xA0
	public uint jank_count; // 0xA4
	public uint big_jank_count; // 0xA8
	public float max_jank_game_time; // 0xAC
	public float max_jank_duration; // 0xB0
	public float stutter_percent; // 0xB4
	public int avg_jank_time; // 0xB8
	public int avg_big_jank_time; // 0xBC
	public uint big_jank_interaction_count; // 0xC0
	public float cpu_frame_time; // 0xC4
	public EventLogger.FramerateInfo framerate_info; // 0xC8

	// Methods

	// RVA: 0x59959C8 Offset: 0x59959C8 VA: 0x59959C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLeaveGame : EventLogger.EventLoggerBase // TypeDefIndex: 13071
{

	// Fields
	public ulong match_id; // 0x20
	public uint tick_count; // 0x28
	public string system_software; // 0x30
	public string system_hardware; // 0x38
	public int screen_width; // 0x40
	public int screen_hight; // 0x44
	public string dpi; // 0x48
	public string cpu_hardware; // 0x50
	public int memory; // 0x58
	public int total_memory; // 0x5C
	public int memory_level; // 0x60
	public string gl_render; // 0x68
	public string gl_version; // 0x70
	public string device_model; // 0x78
	public int quality; // 0x80
	public int recommend_quality; // 0x84
	public uint map_id; // 0x88
	public uint game_mode; // 0x8C
	public uint group_mode; // 0x90
	public uint match_mode; // 0x94
	public string client_version_code; // 0x98
	public bool disable_auto_gc; // 0xA0
	public int fps0; // 0xA4
	public uint fps_data_total_count0; // 0xA8
	public uint fps_data_b10_count0; // 0xAC
	public uint fps_data_b10_conti_count0; // 0xB0
	public uint fps_data_b20_count0; // 0xB4
	public uint jank_count0; // 0xB8
	public uint big_jank_count0; // 0xBC
	public int fps1; // 0xC0
	public int step1; // 0xC4
	public float fps_devi1; // 0xC8
	public uint fps_data_total_count1; // 0xCC
	public uint fps_data_b10_count1; // 0xD0
	public uint fps_data_b10_conti_count1; // 0xD4
	public uint fps_data_b20_count1; // 0xD8
	public int jitter_count1; // 0xDC
	public uint jank_count1; // 0xE0
	public uint big_jank_count1; // 0xE4
	public float max_jank_game_time1; // 0xE8
	public float max_jank_duration1; // 0xEC
	public float stutter_percent1; // 0xF0
	public int fps2; // 0xF4
	public int step2; // 0xF8
	public float fps_devi2; // 0xFC
	public uint fps_data_total_count2; // 0x100
	public uint fps_data_b10_count2; // 0x104
	public uint fps_data_b10_conti_count2; // 0x108
	public uint fps_data_b20_count2; // 0x10C
	public int jitter_count2; // 0x110
	public uint jank_count2; // 0x114
	public uint big_jank_count2; // 0x118
	public uint big_jank_count_deathreplay; // 0x11C
	public float max_jank_game_time2; // 0x120
	public float max_jank_duration2; // 0x124
	public float stutter_percent2; // 0x128
	public int avg_big_jank2_time; // 0x12C
	public int avg_jank2_time; // 0x130
	public uint big_jank_count_onboard; // 0x134
	public uint big_jank_count_parachute; // 0x138
	public uint big_jank_count_br; // 0x13C
	public uint big_jank_interaction_count2; // 0x140
	public uint big_jank_spectator_count2; // 0x144
	public float cpu_frame_time; // 0x148
	public float knockdown10s_jank_rate0; // 0x14C
	public float knockdown10s_jank_count0; // 0x150
	public List<float> knockdown10s_stutters0; // 0x158
	public float knockdown10s_jank_rate1; // 0x160
	public float knockdown10s_jank_count1; // 0x164
	public List<float> knockdown10s_stutters1; // 0x168
	public float knockdown10s_jank_rate2; // 0x170
	public float knockdown10s_jank_count2; // 0x174
	public List<float> knockdown10s_stutters2; // 0x178
	public int unload_normal_count; // 0x180
	public int unload_emergency_count; // 0x184
	public int unload_force_count; // 0x188
	public int low_memory_count; // 0x18C
	public uint match_num; // 0x190
	public int unload_unused_resource_count; // 0x194
	public int shader_compile_count; // 0x198
	public int shader_parse_count; // 0x19C
	public string chipset; // 0x1A0
	public List<EventLogger.BigJankInfo> big_jank_infos; // 0x1A8
	public int ping; // 0x1B0
	public int maxping; // 0x1B4
	public int ping_total; // 0x1B8
	public int ping_b500; // 0x1BC
	public int ping_a500; // 0x1C0
	public int ping100200; // 0x1C4
	public int ping200300; // 0x1C8
	public int ping300400; // 0x1CC
	public int ping400500; // 0x1D0
	public string gameserver_ip; // 0x1D8
	public string proxyserver_ip; // 0x1E0
	public int gameserver_proxy_port; // 0x1E8
	public string phone_carrier; // 0x1F0
	public string country; // 0x1F8
	public ulong packet_sent; // 0x200
	public ulong rudp_packet_sent; // 0x208
	public ulong rudp_packet_resent; // 0x210
	public uint rudp_resent_start_fire; // 0x218
	public uint rudp_resent_take_damage; // 0x21C
	public string rudp_top10_resent_cmds; // 0x220
	public uint player_state_sync_stall_count; // 0x228
	public float player_state_sync_stall_total_sec; // 0x22C
	public int player_state_sync_stall_avg_ping; // 0x230
	public ulong pri_received; // 0x238
	public ulong pri_handled; // 0x240
	public float rudp_max_delaytime; // 0x248
	public float rudp_avg_delaytime; // 0x24C
	public float rudp_all_avg_delaytime; // 0x250
	public ulong rudp_received_count; // 0x258
	public ulong rudp_delay_received_count; // 0x260
	public int enter_pvp_memory; // 0x268
	public int leave_pvp_memory; // 0x26C
	public int enter_pvp_avail_memory; // 0x270
	public int leave_pvp_avail_memory; // 0x274
	public int low_memory_threshold; // 0x278
	public int max_avail_memory; // 0x27C
	public int min_avail_memory; // 0x280
	public int unload_unused_count; // 0x284
	public int enter_pvp_vss; // 0x288
	public int leave_pvp_vss; // 0x28C
	public int job_worker_count; // 0x290
	public float used_mono_memory; // 0x294
	public float total_mono_memory; // 0x298
	public float enter_battery; // 0x29C
	public float leave_battery; // 0x2A0
	public bool is_charge; // 0x2A4
	public uint resource_load_count; // 0x2A8
	public uint game_time; // 0x2AC
	public uint sep_game_time; // 0x2B0
	public int death_spectating_duration_sec; // 0x2B4
	public int global_fps; // 0x2B8
	public float global_fps2; // 0x2BC
	public int trigger_near_count; // 0x2C0
	public int trigger_far_count; // 0x2C4
	public List<uint> trigger_id_list; // 0x2C8
	public List<string> scene_object_pin_list; // 0x2D0
	public int default_pin_count; // 0x2D8
	public int enemy_pin_count; // 0x2DC
	public int supplies_pin_count; // 0x2E0
	public int pet_id; // 0x2E4
	public uint pet_click_cnt; // 0x2E8
	public uint shadow_option; // 0x2EC
	public uint loading_time; // 0x2F0
	public uint cpu_type; // 0x2F4
	public bool is_high_framerate; // 0x2F8
	public EventLogger.FramerateInfo framerate_info; // 0x300
	public uint click_map_cnt; // 0x308
	public uint waiting_map_click; // 0x30C
	public uint waiting_map_mark; // 0x310
	public bool is_emulator; // 0x314
	public uint sub_mode; // 0x318
	public int scoreboard_click_cnt; // 0x31C
	public int weapon_skill_click_cnt; // 0x320
	public int scoreboard_view_time; // 0x324
	public float map_view_time; // 0x328
	public bool is_airline_click; // 0x32C
	public bool is_popup; // 0x32D
	public int is_framerate_popup; // 0x330
	public bool network_multi_session; // 0x334
	public float auto_find_items_time; // 0x338
	public int auto_find_items_close; // 0x33C
	public int auto_find_items_cnt; // 0x340
	public List<EventLogger.AutoFindItemsInfo> auto_find_items_info; // 0x348
	public List<EventLogger.AutoFindItemsInfo> auto_find_items_pick; // 0x350
	public int auto_find_items_distance; // 0x358
	public int drive_mode; // 0x35C
	public int gc_cnt; // 0x360
	public int gc_mannual_cnt; // 0x364
	public int gc_ms; // 0x368
	public int bag_stack; // 0x36C
	public List<EventLogger.BagThrowItem> bag_throw_items; // 0x370
	public int bag_throw_all; // 0x378
	public List<EventLogger.BagOpenTime> bag_open_time; // 0x380
	public int backpack_on_strop; // 0x388
	public EventLogger.FPSData floating_land_performance; // 0x390
	public List<EventLogger.PlayerNumFPS> fps_player_num_monitor; // 0x398
	public uint coin_remind_cnt; // 0x3A0
	public uint teammate_weapon_page_status; // 0x3A4
	public string workshop_code; // 0x3A8
	public float unnecessary_res_size; // 0x3B0
	public bool is_unnecessary_res_downloaded; // 0x3B4
	public int unnecessary_res_download_time; // 0x3B8
	public string network; // 0x3C0
	public EventLogger.BlockQuickChat block_stats; // 0x3C8
	public uint ingame_item_transfer_failure; // 0x3D0
	public bool is_ob; // 0x3D4
	public int alone_action_popup_cnt; // 0x3D8
	public int auto_enemy_pin_count; // 0x3DC
	public bool is_click_fighting; // 0x3E0
	public uint game_sub_mode; // 0x3E4
	public List<EventLogger.DeathReplayInfo> death_replay_info; // 0x3E8
	public List<int> map_click_pin_time; // 0x3F0
	public int slide_joystick_use_cnt; // 0x3F8
	public bool is_trigger_save_replay; // 0x3FC
	public List<EventLogger.WeaponExectuionTrigger> weapon_execution_trigger; // 0x400
	public int cdn_view_time; // 0x408
	public int map_resource_loading_failed_cnt; // 0x40C
	public string extra_info; // 0x410
	public bool is_disable_friend_spectate; // 0x418
	public int slide_get_on_click; // 0x41C
	public int slide_jump_on_click; // 0x420
	public int slide_turn_on_click; // 0x424
	public int slide_get_off_click; // 0x428
	public int slide_jump_off_click; // 0x42C
	public List<EventLogger.SlideInfo> slide_info; // 0x430
	public List<EventLogger.BotAgentAction> bot_agent_action; // 0x438
	public List<EventLogger.BotAgentPlay> bot_agent_play; // 0x440
	public List<EventLogger.BotAgentSetting> bot_agent_setting; // 0x448
	public List<EventLogger.BotAgentSetting> cs_bot_agent_setting; // 0x450
	public int highlight_type; // 0x458
	public EventLogger.HighlightTriggerInfo highlight_trigger_info; // 0x460
	public List<EventLogger.VoiceToTextInfo> voice_to_text_info; // 0x468
	public List<EventLogger.SmartBubbleInfo> smart_bubble_info; // 0x470
	public EventLogger.FistEmojiSmartTriggerInfo fist_emoji_smart_trigger_info; // 0x478
	public List<EventLogger.EmojiUseInfo> emoji_use_info; // 0x480
	public EventLogger.PinInfo pin_info; // 0x488
	public List<EventLogger.BroadcastInfo> broadcast_info; // 0x490
	public int one_tap_teamrally_num; // 0x498

	// Methods

	// RVA: 0x5995A40 Offset: 0x5995A40 VA: 0x5995A40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BroadcastInfo // TypeDefIndex: 13072
{

	// Fields
	public string key; // 0x10
	public int time; // 0x18

	// Methods

	// RVA: 0x59961DC Offset: 0x59961DC VA: 0x59961DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PinInfo // TypeDefIndex: 13073
{

	// Fields
	public EventLogger.MapPinInfo map; // 0x10

	// Methods

	// RVA: 0x5996164 Offset: 0x5996164 VA: 0x5996164
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MapPinInfo // TypeDefIndex: 13074
{

	// Fields
	public int vault; // 0x10
	public int restore; // 0x14
	public int airdrop; // 0x18
	public int tech_airdrop; // 0x1C
	public int energy_device; // 0x20

	// Methods

	// RVA: 0x59961E4 Offset: 0x59961E4 VA: 0x59961E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SmartBubbleInfo // TypeDefIndex: 13075
{

	// Fields
	public int type; // 0x10
	public int bubble_id; // 0x14
	public int trigger_num; // 0x18
	public int click_num; // 0x1C

	// Methods

	// RVA: 0x59961EC Offset: 0x59961EC VA: 0x59961EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FistEmojiSmartTriggerInfo // TypeDefIndex: 13076
{

	// Fields
	public int trigger_num; // 0x10
	public int click_num; // 0x14
	public int succ_num; // 0x18

	// Methods

	// RVA: 0x599615C Offset: 0x599615C VA: 0x599615C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EmojiUseInfo // TypeDefIndex: 13077
{

	// Fields
	public int emoji_id; // 0x10
	public int use_num; // 0x14

	// Methods

	// RVA: 0x59961F4 Offset: 0x59961F4 VA: 0x59961F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventResourceRecord : EventLogger.EventLoggerBase // TypeDefIndex: 13078
{

	// Fields
	public int quality; // 0x20
	public int total_memory; // 0x24
	public uint game_mode; // 0x28
	public uint map_id; // 0x2C
	public bool is_max; // 0x30
	public List<EventLogger.ResourceInfoAudio> res_audio; // 0x38

	// Methods

	// RVA: 0x59961FC Offset: 0x59961FC VA: 0x59961FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventResourceRecord_RuntimeData // TypeDefIndex: 13079
{

	// Fields
	public Dictionary<int, EventLogger.ResourceInfoAudio> res_audio; // 0x10

	// Methods

	// RVA: 0x5996204 Offset: 0x5996204 VA: 0x5996204
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ResourceInfoAudio // TypeDefIndex: 13080
{

	// Fields
	public string name; // 0x10
	public int load_type; // 0x18
	public int play_times; // 0x1C

	// Methods

	// RVA: 0x599620C Offset: 0x599620C VA: 0x599620C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HighlightTriggerInfo // TypeDefIndex: 13081
{

	// Fields
	public int info_type; // 0x10
	public string info_detail; // 0x18

	// Methods

	// RVA: 0x5996214 Offset: 0x5996214 VA: 0x5996214
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLeaveGameExtraInfo // TypeDefIndex: 13087
{

	// Fields
	public ulong gc_blacklist_total_count; // 0x10
	public ulong gc_heap_expand_bytes; // 0x18
	public bool first_start_up; // 0x20
	public int honor_challenge_win_emote_use_num; // 0x24
	public int honor_challenge_lose_emote_use_num; // 0x28
	public int overhead_rays_trigger; // 0x2C
	public int diving_use; // 0x30
	public int diving_joystick_use; // 0x34
	public int lead_jumpoff_cnt; // 0x38
	public int bag_device_click; // 0x3C
	public int new_system_jank; // 0x40
	public int animation_jank; // 0x44
	public int msggroup_jank; // 0x48
	public int cdn_jank; // 0x4C
	public int bugreport_jank; // 0x50
	public int executeskill_jank; // 0x54
	public int skydiving_jank; // 0x58
	public int deadlootboard_jank; // 0x5C
	public int extraui_jank; // 0x60
	public int ngui_dc_avg; // 0x64
	public int opaque_obj_avg; // 0x68
	public int transparent_obj_avg; // 0x6C
	public int particle_simulation_count_avg; // 0x70
	public float wait_for_present_avg; // 0x74
	public int audio_mixer_cnt; // 0x78
	public int long_press_pin_preview_cnt; // 0x7C
	public List<EventLogger.EventLeaveGameExtraInfo.WeaponSkinSwitchInfo> weapon_skin_switch; // 0x80
	public int leave_pvp_memory; // 0x88
	public int leave_pvp_avail_memory; // 0x8C
	public int leave_pvp_vss; // 0x90
	public int leave_pvp_swapmem; // 0x94
	public int leave_pvp_swapfrequency; // 0x98
	public int leave_pvp_pss; // 0x9C
	public int lock_mutex_5ms_times; // 0xA0
	public int lock_mutex_25ms_times; // 0xA4
	public int lock_mutex_50ms_times; // 0xA8
	public int QTE_trigger; // 0xAC
	public int QTE_early; // 0xB0
	public int QTE_success; // 0xB4
	public int QTE_late; // 0xB8
	public int growth_panel_click; // 0xBC
	public int cs_random_icon_click_cnt; // 0xC0
	public int driver_cnt; // 0xC4
	public int passenger_cnt; // 0xC8
	public int cabin_driver_cnt; // 0xCC
	public int cabin_passenger_cnt; // 0xD0
	public List<EventLogger.EventLeaveGameExtraInfo.LoadoutButtonClickInfo> loadout_button_click; // 0xD8
	public List<EventLogger.EventLeaveGameExtraInfo.HighPointPushTriggerPositionInfo> high_point_push_trigger; // 0xE0
	public ulong admin_id; // 0xE8
	public EventLogger.EventLeaveGameExtraInfo.AdminAbuseChatInfo admin_abuse_chat; // 0xF0
	public List<EventLogger.EventLeaveGameExtraInfo.InstantiateJankInfo> instantiate_jank_infos; // 0xF8

	// Methods

	// RVA: 0x599621C Offset: 0x599621C VA: 0x599621C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class WeaponSkinSwitchInfo // TypeDefIndex: 13082
{

	// Fields
	public uint weapon_id; // 0x10
	public uint pre_skin_id; // 0x14
	public uint cur_skin_id; // 0x18

	// Methods

	// RVA: 0x59963A4 Offset: 0x59963A4 VA: 0x59963A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HighPointPushTriggerPositionInfo // TypeDefIndex: 13083
{

	// Fields
	public float pos_x; // 0x10
	public float pos_y; // 0x14
	public float pos_z; // 0x18

	// Methods

	// RVA: 0x59963AC Offset: 0x59963AC VA: 0x59963AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LoadoutButtonClickInfo // TypeDefIndex: 13084
{

	// Fields
	public int state; // 0x10
	public int cnt; // 0x14

	// Methods

	// RVA: 0x59963B4 Offset: 0x59963B4 VA: 0x59963B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AdminAbuseChatInfo // TypeDefIndex: 13085
{

	// Fields
	public uint open_cnt; // 0x10
	public uint chat_cnt; // 0x14

	// Methods

	// RVA: 0x59963BC Offset: 0x59963BC VA: 0x59963BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InstantiateJankInfo // TypeDefIndex: 13086
{

	// Fields
	public string name; // 0x10
	public int time; // 0x18

	// Methods

	// RVA: 0x59963C4 Offset: 0x59963C4 VA: 0x59963C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventCompleteGame : EventLogger.EventLoggerBase // TypeDefIndex: 13088
{

	// Fields
	public ulong match_id; // 0x20

	// Methods

	// RVA: 0x59963CC Offset: 0x59963CC VA: 0x59963CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DeathReplayInfo // TypeDefIndex: 13089
{

	// Fields
	public int stage; // 0x10
	public int replay_cnt; // 0x14
	public int return_cnt; // 0x18
	public int complete_cnt; // 0x1C
	public int interrupt_cnt; // 0x20
	public List<int> return_time; // 0x28

	// Methods

	// RVA: 0x59963D4 Offset: 0x59963D4 VA: 0x59963D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SlideInfo // TypeDefIndex: 13090
{

	// Fields
	public int slide_id; // 0x10
	public int get_on_click; // 0x14
	public int jump_on_click; // 0x18
	public int get_off_click; // 0x1C
	public int jump_off_click; // 0x20
	public int turn_on_click; // 0x24

	// Methods

	// RVA: 0x5996460 Offset: 0x5996460 VA: 0x5996460
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class WeaponExectuionTrigger // TypeDefIndex: 13091
{

	// Fields
	public int weapon_id; // 0x10
	public int execution_id; // 0x14
	public int trigger_cnt; // 0x18

	// Methods

	// RVA: 0x5996468 Offset: 0x5996468 VA: 0x5996468
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BlockQuickChat // TypeDefIndex: 13092
{

	// Fields
	public int block_all_cnt; // 0x10
	public int block_icon_click; // 0x14
	public int block_single_cnt; // 0x18

	// Methods

	// RVA: 0x5996154 Offset: 0x5996154 VA: 0x5996154
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VoiceToTextInfo // TypeDefIndex: 13093
{

	// Fields
	public int quick_message_click_num; // 0x10
	public int text_click_num; // 0x14
	public int text_sent_num; // 0x18
	public int voice_to_text_click_num; // 0x1C
	public int voice_to_text_retried_num; // 0x20
	public int voice_to_text_convert_num; // 0x24
	public int voice_to_text_completed_num; // 0x28
	public int voice_to_text_sent_num; // 0x2C

	// Methods

	// RVA: 0x5996470 Offset: 0x5996470 VA: 0x5996470
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BotAgentAction // TypeDefIndex: 13094
{

	// Fields
	public int id; // 0x10
	public int cnt; // 0x14

	// Methods

	// RVA: 0x5996478 Offset: 0x5996478 VA: 0x5996478
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BotAgentPlay // TypeDefIndex: 13095
{

	// Fields
	public int id; // 0x10
	public int cnt; // 0x14

	// Methods

	// RVA: 0x5996480 Offset: 0x5996480 VA: 0x5996480
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BotAgentSetting // TypeDefIndex: 13096
{

	// Fields
	public bool cur_switch; // 0x10
	public int pre_voice; // 0x14
	public int cur_voice; // 0x18

	// Methods

	// RVA: 0x5996488 Offset: 0x5996488 VA: 0x5996488
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BagThrowItem // TypeDefIndex: 13097
{

	// Fields
	public uint item_id; // 0x10
	public int item_num; // 0x14
	public int is_stack; // 0x18
	public int is_split; // 0x1C
	public int is_throw_all; // 0x20

	// Methods

	// RVA: 0x5996490 Offset: 0x5996490 VA: 0x5996490
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BagOpenTime // TypeDefIndex: 13098
{

	// Fields
	public int open_time; // 0x10
	public int is_stack; // 0x14

	// Methods

	// RVA: 0x5996498 Offset: 0x5996498 VA: 0x5996498
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AutoFindItemsInfo // TypeDefIndex: 13099
{

	// Fields
	public uint item_id; // 0x10
	public int item_num; // 0x14

	// Methods

	// RVA: 0x59964A0 Offset: 0x59964A0 VA: 0x59964A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlayerNumFPS // TypeDefIndex: 13100
{

	// Fields
	public byte player_num; // 0x10
	public int fps; // 0x14
	public bool ob; // 0x18

	// Methods

	// RVA: 0x59964A8 Offset: 0x59964A8 VA: 0x59964A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventBRDeadInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13101
{

	// Fields
	public ulong match_id; // 0x20
	public int quality; // 0x28
	public uint map_id; // 0x2C
	public uint game_mode; // 0x30
	public uint group_mode; // 0x34
	public uint match_mode; // 0x38
	public int dead_reason; // 0x3C
	public int dead_time; // 0x40

	// Methods

	// RVA: 0x59964B0 Offset: 0x59964B0 VA: 0x59964B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventHighFPSSwitch : EventLogger.EventLoggerBase // TypeDefIndex: 13102
{

	// Fields
	public string device_model; // 0x20
	public bool switch_highfps; // 0x28

	// Methods

	// RVA: 0x59964B8 Offset: 0x59964B8 VA: 0x59964B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGuideTrigger : EventLogger.EventLoggerBase // TypeDefIndex: 13103
{

	// Fields
	public uint guide_id; // 0x20

	// Methods

	// RVA: 0x599650C Offset: 0x599650C VA: 0x599650C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCSGuideTrigger : EventLogger.EventLoggerBase // TypeDefIndex: 13104
{

	// Fields
	public uint guide_id; // 0x20
	public uint tag; // 0x24

	// Methods

	// RVA: 0x5996514 Offset: 0x5996514 VA: 0x5996514
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGuideCloseInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13105
{

	// Fields
	public uint guide_id; // 0x20
	public uint close_type; // 0x24

	// Methods

	// RVA: 0x599651C Offset: 0x599651C VA: 0x599651C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCMapDetailsPopup : EventLogger.EventLoggerBase // TypeDefIndex: 13107
{

	// Fields
	public readonly List<EventLogger.EventTypeUGCMapDetailsPopup.ClickInfo> click_infos; // 0x20

	// Methods

	// RVA: 0x5996524 Offset: 0x5996524 VA: 0x5996524
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClickInfo // TypeDefIndex: 13106
{

	// Fields
	public uint map_scene; // 0x10
	public string workshop_code; // 0x18
	public ulong author_id; // 0x20
	public uint cnt; // 0x28

	// Methods

	// RVA: 0x59965B0 Offset: 0x59965B0 VA: 0x59965B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeOptionalBundleDownload : EventLogger.EventLoggerBase // TypeDefIndex: 13109
{

	// Fields
	public List<EventLogger.EventTypeOptionalBundleDownload.SingleEvent> bundle_download_info; // 0x20

	// Methods

	// RVA: 0x59965B8 Offset: 0x59965B8 VA: 0x59965B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SingleEvent // TypeDefIndex: 13108
{

	// Fields
	public uint bundle_id; // 0x10
	public string package_name; // 0x18
	public uint download_network_status; // 0x20
	public uint[] download_type; // 0x28
	public string complete_result; // 0x30
	public string optional_version; // 0x38
	public bool download_source; // 0x40
	public string download_entry; // 0x48

	// Methods

	// RVA: 0x59965C0 Offset: 0x59965C0 VA: 0x59965C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBundleNotReadyBlock : EventLogger.EventLoggerBase // TypeDefIndex: 13111
{

	// Fields
	public int block_scene; // 0x20
	public List<EventLogger.EventTypeBundleNotReadyBlock.MissingBundleInfo> missing_bundle_info; // 0x28

	// Methods

	// RVA: 0x59965C8 Offset: 0x59965C8 VA: 0x59965C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MissingBundleInfo // TypeDefIndex: 13110
{

	// Fields
	public uint bundle_id; // 0x10
	public string package_name; // 0x18
	public int download_status; // 0x20
	public uint[] download_type; // 0x28
	public string optional_version; // 0x30

	// Methods

	// RVA: 0x59965D0 Offset: 0x59965D0 VA: 0x59965D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypetOptionalBundleDelete : EventLogger.EventLoggerBase // TypeDefIndex: 13112
{

	// Fields
	public uint bundle_id; // 0x20
	public uint[] download_type; // 0x28
	public string optional_version; // 0x30
	public bool delete_recommend; // 0x38

	// Methods

	// RVA: 0x599663C Offset: 0x599663C VA: 0x599663C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeTeamDownload : EventLogger.EventLoggerBase // TypeDefIndex: 13113
{

	// Fields
	public uint member_cnt; // 0x20
	public bool if_team; // 0x24

	// Methods

	// RVA: 0x5996644 Offset: 0x5996644 VA: 0x5996644
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeVehicleHUDSettingChange : EventLogger.EventLoggerBase // TypeDefIndex: 13115
{

	// Fields
	public int mode; // 0x20
	public List<EventLogger.EventTypeVehicleHUDSettingChange.SimpleVehicleHudChange> hud; // 0x28

	// Methods

	// RVA: 0x599664C Offset: 0x599664C VA: 0x599664C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimpleVehicleHudChange // TypeDefIndex: 13114
{

	// Fields
	public string name; // 0x10
	public double size; // 0x18
	public double pos_x; // 0x20
	public double pos_y; // 0x28
	public double opacity; // 0x30

	// Methods

	// RVA: 0x5996654 Offset: 0x5996654 VA: 0x5996654
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeHudSettingChange : EventLogger.EventLoggerBase // TypeDefIndex: 13117
{

	// Fields
	public int pre_preset; // 0x20
	public int cur_preset; // 0x24
	public List<EventLogger.EventTypeHudSettingChange.SimpleHudChange> hud; // 0x28
	public bool is_smart_adjust; // 0x30

	// Methods

	// RVA: 0x599665C Offset: 0x599665C VA: 0x599665C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimpleHudChange // TypeDefIndex: 13116
{

	// Fields
	public string name; // 0x10
	public double size; // 0x18
	public double pos_x; // 0x20
	public double pos_y; // 0x28
	public bool if_hide; // 0x30
	public double opacity; // 0x38
	public bool hide_func_on; // 0x40
	public bool left_aligned_func_on; // 0x41
	public bool separated_func_on; // 0x42

	// Methods

	// RVA: 0x5996664 Offset: 0x5996664 VA: 0x5996664
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventBackMallCount : EventLogger.EventLoggerBase // TypeDefIndex: 13118
{

	// Fields
	public uint back_mall_count; // 0x20

	// Methods

	// RVA: 0x599666C Offset: 0x599666C VA: 0x599666C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventBooyahClickEquip : EventLogger.EventLoggerBase // TypeDefIndex: 13119
{

	// Fields
	public uint after_emote_id; // 0x20
	public uint before_emote_id; // 0x24

	// Methods

	// RVA: 0x5996674 Offset: 0x5996674 VA: 0x5996674
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventBooyahEmotePlay : EventLogger.EventLoggerBase // TypeDefIndex: 13120
{

	// Fields
	public uint emote_id; // 0x20
	public uint play_num; // 0x24

	// Methods

	// RVA: 0x599667C Offset: 0x599667C VA: 0x599667C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventChampionshipClickCount : EventLogger.EventLoggerBase // TypeDefIndex: 13121
{

	// Fields
	public uint championshipType; // 0x20
	public uint championshipID; // 0x24
	public uint teamClick; // 0x28
	public uint entranceClick; // 0x2C

	// Methods

	// RVA: 0x5996684 Offset: 0x5996684 VA: 0x5996684
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventRejectGroupInvite : EventLogger.EventLoggerBase // TypeDefIndex: 13122
{

	// Fields
	public ulong inviter_id; // 0x20
	public ulong group_id; // 0x28
	public uint match_mode; // 0x30
	public uint game_mode; // 0x34
	public uint group_mode; // 0x38
	public uint[] map_ids; // 0x40
	public uint reject_reason; // 0x48

	// Methods

	// RVA: 0x599668C Offset: 0x599668C VA: 0x599668C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventRejectJoinGroup : EventLogger.EventLoggerBase // TypeDefIndex: 13123
{

	// Fields
	public ulong applier_id; // 0x20
	public ulong group_id; // 0x28
	public uint match_mode; // 0x30
	public uint game_mode; // 0x34
	public uint group_mode; // 0x38
	public uint[] map_ids; // 0x40
	public uint group_type; // 0x48
	public uint group_size; // 0x4C

	// Methods

	// RVA: 0x5996694 Offset: 0x5996694 VA: 0x5996694
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventSystemScreenShot : EventLogger.EventLoggerBase // TypeDefIndex: 13124
{

	// Fields
	public List<string> tags; // 0x20

	// Methods

	// RVA: 0x599669C Offset: 0x599669C VA: 0x599669C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventLogScene // TypeDefIndex: 13125
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventLogScene None = 0;
	public const EventLogger.EventLogScene Login = 1;
	public const EventLogger.EventLogScene Lobby = 2;
	public const EventLogger.EventLogScene MatchStart = 3;
	public const EventLogger.EventLogScene InGame = 4;
	public const EventLogger.EventLogScene MatchEnd = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventBroadCastType // TypeDefIndex: 13126
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventBroadCastType None = 0;
	public const EventLogger.EventBroadCastType Friends = 1;
	public const EventLogger.EventBroadCastType LoudSpeaker = 2;
	public const EventLogger.EventBroadCastType Gacha = 3;
	public const EventLogger.EventBroadCastType EP = 4;
	public const EventLogger.EventBroadCastType InGameDrop = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventUGCCoverSettingType // TypeDefIndex: 13127
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventUGCCoverSettingType None = 0;
	public const EventLogger.EventUGCCoverSettingType Scene = 1;
	public const EventLogger.EventUGCCoverSettingType Local = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventUGCCoverActionType // TypeDefIndex: 13128
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventUGCCoverActionType None = 0;
	public const EventLogger.EventUGCCoverActionType Add = 1;
	public const EventLogger.EventUGCCoverActionType Modify = 2;
	public const EventLogger.EventUGCCoverActionType Delete = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventFFAnti : EventLogger.EventLoggerBase // TypeDefIndex: 13129
{

	// Fields
	public uint tick_count; // 0x20
	public string info; // 0x28
	public int scene; // 0x30

	// Methods

	// RVA: 0x59966A4 Offset: 0x59966A4 VA: 0x59966A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePrimeShare : EventLogger.EventLoggerBase // TypeDefIndex: 13130
{

	// Fields
	public ulong other_account_id; // 0x20
	public bool is_share_active; // 0x28
	public bool is_prime; // 0x29
	public bool is_friend; // 0x2A
	public int remain_times; // 0x2C
	public uint[] item_info; // 0x30
	public bool is_social_hub; // 0x38

	// Methods

	// RVA: 0x59966AC Offset: 0x59966AC VA: 0x59966AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePrimeShareSuccess : EventLogger.EventLoggerBase // TypeDefIndex: 13131
{

	// Fields
	public ulong other_account_id; // 0x20
	public bool is_share_active; // 0x28
	public bool is_friend; // 0x29
	public int remain_times; // 0x2C
	public uint[] item_info; // 0x30
	public bool is_social_hub; // 0x38

	// Methods

	// RVA: 0x59966B4 Offset: 0x59966B4 VA: 0x59966B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPrimeCancelSource // TypeDefIndex: 13132
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EPrimeCancelSource Vault = 0;
	public const EventLogger.EPrimeCancelSource AvatarInfo = 1;
	public const EventLogger.EPrimeCancelSource EmotePanel = 2;
	public const EventLogger.EPrimeCancelSource CommonReward = 3;
	public const EventLogger.EPrimeCancelSource EmoteDressUpExchange = 4;
	public const EventLogger.EPrimeCancelSource LeaveGroup = 5;
	public const EventLogger.EPrimeCancelSource SharerLeaveGroup = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePrimeShareCancel : EventLogger.EventLoggerBase // TypeDefIndex: 13133
{

	// Fields
	public int source; // 0x20
	public int remain_times; // 0x24
	public uint[] item_info; // 0x28
	public bool is_social_hub; // 0x30

	// Methods

	// RVA: 0x59966BC Offset: 0x59966BC VA: 0x59966BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventIngameTips : EventLogger.EventLoggerBase // TypeDefIndex: 13134
{

	// Fields
	public uint value; // 0x20

	// Methods

	// RVA: 0x59966C4 Offset: 0x59966C4 VA: 0x59966C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventEnterWaitingIsland : EventLogger.EventEnterGame // TypeDefIndex: 13135
{

	// Methods

	// RVA: 0x59966CC Offset: 0x59966CC VA: 0x59966CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLeaveWaitingIsland : EventLogger.EventLoggerBase // TypeDefIndex: 13136
{

	// Fields
	public ulong match_id; // 0x20
	public uint tick_count; // 0x28
	public uint quality; // 0x2C
	public float enter_battery; // 0x30
	public float leave_battery; // 0x34
	public bool is_charge; // 0x38
	public bool is_battle_started; // 0x39
	public uint resource_load_count; // 0x3C
	public uint game_time; // 0x40
	public uint group_mode; // 0x44
	public int ping; // 0x48
	public int maxping; // 0x4C
	public int ping_total; // 0x50
	public int ping_b500; // 0x54
	public int ping_a500; // 0x58
	public int ping100200; // 0x5C
	public int ping200300; // 0x60
	public int ping300400; // 0x64
	public int ping400500; // 0x68
	public string client_ip; // 0x70
	public string country; // 0x78
	public string gameserver_ip; // 0x80
	public string proxyserver_ip; // 0x88
	public int gameserver_proxy_port; // 0x90

	// Methods

	// RVA: 0x59966D4 Offset: 0x59966D4 VA: 0x59966D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IngameEnterGameData // TypeDefIndex: 13137
{

	// Fields
	public int frameCount; // 0x10
	public float time; // 0x14
	public float realTime; // 0x18

	// Methods

	// RVA: 0x59966DC Offset: 0x59966DC VA: 0x59966DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTrainingLocalGame : EventLogger.EventLoggerBase // TypeDefIndex: 13139
{

	// Fields
	public uint shooting_game_play_time; // 0x20
	public uint ttl_game_play_time; // 0x24
	public uint boxing_game_play_time; // 0x28
	public uint vehicle_speed_game_play_time; // 0x2C
	public uint ice_wall_game_play_time; // 0x30
	public uint ferris_wheel_use_time; // 0x34
	public uint take_photo_time; // 0x38
	public uint game_result_share_time; // 0x3C
	public uint craft_gun_use_time; // 0x40
	public uint zepplin_use_time; // 0x44
	public uint grenade_game_play_time; // 0x48
	public uint video_room_play_time; // 0x4C
	public uint stage_visit_time; // 0x50
	public uint game_mode; // 0x54
	public uint match_mode; // 0x58
	public uint group_mode; // 0x5C
	public uint map_id; // 0x60
	public uint football_game_play_time; // 0x64
	public uint football_game_survival_time; // 0x68
	public uint square_dance_time; // 0x6C
	public List<EventLogger.EventTrainingLocalGame.ShootGameScore> shooting_game_score; // 0x70

	// Methods

	// RVA: 0x59966E4 Offset: 0x59966E4 VA: 0x59966E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ShootGameScore // TypeDefIndex: 13138
{

	// Fields
	public int level; // 0x10
	public uint score; // 0x14

	// Methods

	// RVA: 0x5996770 Offset: 0x5996770 VA: 0x5996770
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventCustomRoomVoiceChat : EventLogger.EventLoggerBase // TypeDefIndex: 13140
{

	// Fields
	public ulong room_id; // 0x20
	public ulong match_id; // 0x28
	public uint room_type; // 0x30
	public uint game_mode; // 0x34
	public uint group_mode; // 0x38
	public bool is_ob; // 0x3C
	public uint click_mic_cnt; // 0x40
	public uint click_horn_cnt; // 0x44
	public bool is_mic_on; // 0x48
	public bool is_horn_on; // 0x49
	public EventLogger.CustomRoomVoiceStats voice_stats; // 0x50

	// Methods

	// RVA: 0x5996778 Offset: 0x5996778 VA: 0x5996778
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventGatewayReportFailed : EventLogger.EventLoggerBase // TypeDefIndex: 13141
{

	// Fields
	public string target; // 0x20
	public string phone_carrier; // 0x28
	public string client_ip; // 0x30
	public List<EventLogger.EventGatewayError> errors; // 0x38

	// Methods

	// RVA: 0x5996780 Offset: 0x5996780 VA: 0x5996780
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventGatewayError // TypeDefIndex: 13142
{

	// Fields
	public string error; // 0x10
	public int cnt; // 0x18

	// Methods

	// RVA: 0x5996788 Offset: 0x5996788 VA: 0x5996788
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventNotificationPopUp : EventLogger.EventLoggerBase // TypeDefIndex: 13143
{

	// Fields
	public List<EventLogger.NoficationPopUpInfo> info; // 0x20

	// Methods

	// RVA: 0x5996790 Offset: 0x5996790 VA: 0x5996790
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NoficationPopUpInfo // TypeDefIndex: 13144
{

	// Fields
	public string window_name; // 0x10
	public uint choice; // 0x18
	public uint cnt; // 0x1C

	// Methods

	// RVA: 0x5996798 Offset: 0x5996798 VA: 0x5996798
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTrialPickUpWeapon : EventLogger.EventLoggerBase // TypeDefIndex: 13145
{

	// Fields
	public uint item_id; // 0x20
	public List<uint> pick_up_weapons; // 0x28
	public int trigger_final_shot_cnt; // 0x30

	// Methods

	// RVA: 0x59967A0 Offset: 0x59967A0 VA: 0x59967A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventWereWolvesGame : EventLogger.EventLoggerBase // TypeDefIndex: 13146
{

	// Fields
	public ulong match_id; // 0x20
	public uint mic_count; // 0x28

	// Methods

	// RVA: 0x59967A8 Offset: 0x59967A8 VA: 0x59967A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLocalNotificationStats : EventLogger.EventLoggerBase // TypeDefIndex: 13149
{

	// Fields
	public bool if_enable; // 0x20
	public List<EventLogger.EventLocalNotificationStats.Channel> channels; // 0x28
	public List<EventLogger.EventLocalNotificationStats.TypeCount> notifies; // 0x30
	public List<EventLogger.EventLocalNotificationStats.TypeCount> clicks; // 0x38

	// Methods

	// RVA: 0x59967B0 Offset: 0x59967B0 VA: 0x59967B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Channel // TypeDefIndex: 13147
{

	// Fields
	public string type; // 0x10
	public bool if_enable; // 0x18

	// Methods

	// RVA: 0x59967B8 Offset: 0x59967B8 VA: 0x59967B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TypeCount // TypeDefIndex: 13148
{

	// Fields
	public string type; // 0x10
	public int cnt; // 0x18

	// Methods

	// RVA: 0x59967C0 Offset: 0x59967C0 VA: 0x59967C0
	public void .ctor(string k, int v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventRemoteNotification : EventLogger.EventLoggerBase // TypeDefIndex: 13150
{

	// Fields
	public string env_name; // 0x20
	public string task_id; // 0x28
	public uint event_push_type; // 0x30

	// Methods

	// RVA: 0x5996808 Offset: 0x5996808 VA: 0x5996808
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventFcmRmtNtfRecv : EventLogger.EventLoggerBase // TypeDefIndex: 13152
{

	// Fields
	public EventLogger.EventFcmRmtNtfRecv.FcmRmtNtf[] notifies; // 0x20

	// Methods

	// RVA: 0x5996810 Offset: 0x5996810 VA: 0x5996810
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FcmRmtNtf // TypeDefIndex: 13151
{

	// Fields
	public string env_name; // 0x10
	public string task_id; // 0x18
	public long recv_time; // 0x20
	public uint event_push_type; // 0x28

	// Methods

	// RVA: 0x5996818 Offset: 0x5996818 VA: 0x5996818
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeEventPushLinkReturn : EventLogger.EventLoggerBase // TypeDefIndex: 13153
{

	// Fields
	public string return_from_url; // 0x20
	public EEventPush.EventPushType event_push_type; // 0x28

	// Methods

	// RVA: 0x5996820 Offset: 0x5996820 VA: 0x5996820
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventRecruitQuickSwitchTeam : EventLogger.EventLoggerBase // TypeDefIndex: 13154
{

	// Methods

	// RVA: 0x5996828 Offset: 0x5996828 VA: 0x5996828
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventReplaySetting : EventLogger.EventLoggerBase // TypeDefIndex: 13155
{

	// Fields
	public bool if_open; // 0x20
	public bool if_available; // 0x21

	// Methods

	// RVA: 0x5996830 Offset: 0x5996830 VA: 0x5996830
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventUniversalLinkGoto : EventLogger.EventLoggerBase // TypeDefIndex: 13156
{

	// Fields
	public string universal_link; // 0x20

	// Methods

	// RVA: 0x5996838 Offset: 0x5996838 VA: 0x5996838
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeNewModeGoto : EventLogger.EventLoggerBase // TypeDefIndex: 13157
{

	// Fields
	public uint game_mode; // 0x20
	public uint match_mode; // 0x24
	public uint group_mode; // 0x28
	public uint from; // 0x2C

	// Methods

	// RVA: 0x5996840 Offset: 0x5996840 VA: 0x5996840
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventUGCLoginInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13158
{

	// Fields
	public uint ugc_level; // 0x20
	public uint ugc_exp; // 0x24

	// Methods

	// RVA: 0x5996848 Offset: 0x5996848 VA: 0x5996848
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeVoiceConnectInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13159
{

	// Fields
	public string channel_id; // 0x20
	public int sdk_tag; // 0x28
	public bool is_for_loading_channel; // 0x2C
	public int call_join_time_stamp; // 0x30
	public int call_leave_time_stamp; // 0x34
	public List<EventLogger.VoiceConnectInfo> info_list; // 0x38

	// Methods

	// RVA: 0x5996850 Offset: 0x5996850 VA: 0x5996850
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VoiceConnectInfo // TypeDefIndex: 13160
{

	// Fields
	public bool is_disconnected; // 0x10
	public int time_stamp; // 0x14

	// Methods

	// RVA: 0x59968DC Offset: 0x59968DC VA: 0x59968DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeFullScreenAnimation : EventLogger.EventLoggerBase // TypeDefIndex: 13161
{

	// Fields
	public uint id; // 0x20
	public uint anim_id; // 0x24
	public uint anim_type; // 0x28
	public uint system_pos; // 0x2C
	public uint go_pos; // 0x30
	public string full_screen_resource_id; // 0x38
	public string skin_resource_list; // 0x40
	public uint lottery_id; // 0x48
	public uint lottery_sub_id; // 0x4C
	public uint season; // 0x50
	public float play_time; // 0x54
	public float animation_time; // 0x58
	public uint is_play_actively; // 0x5C

	// Methods

	// RVA: 0x59968E4 Offset: 0x59968E4 VA: 0x59968E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGuestSAFPermission : EventLogger.EventLoggerBase // TypeDefIndex: 13162
{

	// Fields
	public int migrate_result; // 0x20

	// Methods

	// RVA: 0x59968EC Offset: 0x59968EC VA: 0x59968EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAndroidRegisterStoragePermission : EventLogger.EventLoggerBase // TypeDefIndex: 13163
{

	// Fields
	public string device_id; // 0x20
	public int type; // 0x28
	public int result; // 0x2C

	// Methods

	// RVA: 0x59968F4 Offset: 0x59968F4 VA: 0x59968F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMapSelected : EventLogger.EventLoggerBase // TypeDefIndex: 13164
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public uint[] map_id_list; // 0x28
	public int rank; // 0x30
	public int rankPoints; // 0x34
	public uint level; // 0x38

	// Methods

	// RVA: 0x59968FC Offset: 0x59968FC VA: 0x59968FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMatchMakingCancel : EventLogger.EventLoggerBase // TypeDefIndex: 13165
{

	// Fields
	public uint game_mode; // 0x20
	public uint match_mode; // 0x24
	public uint group_mode; // 0x28
	public float wait_time_secs; // 0x2C

	// Methods

	// RVA: 0x5996904 Offset: 0x5996904 VA: 0x5996904
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBanVoice : EventLogger.EventLoggerBase // TypeDefIndex: 13166
{

	// Fields
	public ulong account_id; // 0x20
	public string region; // 0x28
	public uint behavior_rule_id; // 0x30

	// Methods

	// RVA: 0x599690C Offset: 0x599690C VA: 0x599690C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePopupWindowViewTime : EventLogger.EventLoggerBase // TypeDefIndex: 13168
{

	// Fields
	public List<EventLogger.EventTypePopupWindowViewTime.SinglePopupWindowViewTime> views; // 0x20

	// Methods

	// RVA: 0x5996914 Offset: 0x5996914 VA: 0x5996914
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SinglePopupWindowViewTime // TypeDefIndex: 13167
{

	// Fields
	public string window_name; // 0x10
	public int view_time; // 0x18
	public int cnt; // 0x1C

	// Methods

	// RVA: 0x599691C Offset: 0x599691C VA: 0x599691C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeFriendRecommendPopup : EventLogger.EventLoggerBase // TypeDefIndex: 13169
{

	// Fields
	public ulong recommend_account_id; // 0x20
	public int status; // 0x28

	// Methods

	// RVA: 0x5996924 Offset: 0x5996924 VA: 0x5996924
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGroupReadyRemind : EventLogger.EventLoggerBase // TypeDefIndex: 13170
{

	// Fields
	public ulong group_id; // 0x20
	public uint game_mode; // 0x28
	public uint match_mode; // 0x2C
	public uint group_mode; // 0x30
	public ulong receiver_id; // 0x38
	public uint receiver_type; // 0x40
	public bool is_room_match; // 0x44

	// Methods

	// RVA: 0x599692C Offset: 0x599692C VA: 0x599692C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeClickFunnelEnterUGC : EventLogger.EventLoggerBase // TypeDefIndex: 13172
{

	// Fields
	public ulong session_id; // 0x20
	public List<EventLogger.EventTypeClickFunnelEnterUGC.SessionInfos> session_infos; // 0x28

	// Methods

	// RVA: 0x5996934 Offset: 0x5996934 VA: 0x5996934
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SessionInfos // TypeDefIndex: 13171
{

	// Fields
	public string click_name; // 0x10
	public ulong click_ts; // 0x18

	// Methods

	// RVA: 0x59969C0 Offset: 0x59969C0 VA: 0x59969C0
	public void .ctor(string name, ulong time) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeClickFunnelCreateMap : EventLogger.EventLoggerBase // TypeDefIndex: 13174
{

	// Fields
	public ulong session_id; // 0x20
	public List<EventLogger.EventTypeClickFunnelCreateMap.SessionInfos> session_infos; // 0x28

	// Methods

	// RVA: 0x5996A08 Offset: 0x5996A08 VA: 0x5996A08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SessionInfos // TypeDefIndex: 13173
{

	// Fields
	public string click_name; // 0x10
	public ulong click_ts; // 0x18

	// Methods

	// RVA: 0x5996A94 Offset: 0x5996A94 VA: 0x5996A94
	public void .ctor(string name, ulong time) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECupLoginAnimationType // TypeDefIndex: 13175
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ECupLoginAnimationType BeforeMatchStart = 0;
	public const EventLogger.ECupLoginAnimationType AfterMatchStart = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERecommendPopupStatus // TypeDefIndex: 13176
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ERecommendPopupStatus PopUp = 0;
	public const EventLogger.ERecommendPopupStatus Confirm = 1;
	public const EventLogger.ERecommendPopupStatus Cancle = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGroupAnimMVP : EventLogger.EventLoggerBase // TypeDefIndex: 13177
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public uint group_mode; // 0x28
	public uint map_id; // 0x2C
	public ulong match_id; // 0x30
	public uint anim_id; // 0x38
	public float play_time; // 0x3C
	public int play_type; // 0x40
	public bool is_skip; // 0x44

	// Methods

	// RVA: 0x5996ADC Offset: 0x5996ADC VA: 0x5996ADC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCDNDownloadFail : EventLogger.EventLoggerBase // TypeDefIndex: 13178
{

	// Fields
	public string country; // 0x20
	public uint platform; // 0x28
	public List<EventLogger.CdnErrorRequest> cdn_error_requests; // 0x30

	// Methods

	// RVA: 0x5996AE4 Offset: 0x5996AE4 VA: 0x5996AE4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CdnErrorRequest // TypeDefIndex: 13179
{

	// Fields
	public string target_url; // 0x10
	public string client_ip; // 0x18
	public string network_type; // 0x20
	public int fail_type; // 0x28
	public string fail_reason; // 0x30

	// Methods

	// RVA: 0x5996AEC Offset: 0x5996AEC VA: 0x5996AEC
	public void .ctor(string targetUrl, string clientIP, string networkType, int failType, string failReason) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeProtocolStats : EventLogger.EventLoggerBase // TypeDefIndex: 13180
{

	// Fields
	public List<EventLogger.ProtocolStats> stats; // 0x20

	// Methods

	// RVA: 0x5996B74 Offset: 0x5996B74 VA: 0x5996B74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ProtocolStats // TypeDefIndex: 13181
{

	// Fields
	public string protocol; // 0x10
	public List<EventLogger.ProtocolInfo> protocol_info; // 0x18

	// Methods

	// RVA: 0x5996B7C Offset: 0x5996B7C VA: 0x5996B7C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ProtocolInfo // TypeDefIndex: 13182
{

	// Fields
	public uint return_time; // 0x10
	public uint status_code; // 0x14

	// Methods

	// RVA: 0x5996B84 Offset: 0x5996B84 VA: 0x5996B84
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EKellyRunEndReason // TypeDefIndex: 13183
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EKellyRunEndReason LoadComplete = 1;
	public const EventLogger.EKellyRunEndReason ClickClose = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeKellyRunWebPage : EventLogger.EventLoggerBase // TypeDefIndex: 13184
{

	// Fields
	public List<EventLogger.ClickInfo> click_info; // 0x20
	public long loading_time; // 0x28
	public long open_time; // 0x30
	public uint end_reason; // 0x38
	public string url; // 0x40

	// Methods

	// RVA: 0x5996B8C Offset: 0x5996B8C VA: 0x5996B8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClickInfo // TypeDefIndex: 13185
{

	// Fields
	public string click_name; // 0x10
	public uint cnt; // 0x18

	// Methods

	// RVA: 0x5996C18 Offset: 0x5996C18 VA: 0x5996C18
	public void .ctor(string clickName, uint cnt) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSplashBannerClose : EventLogger.EventLoggerBase // TypeDefIndex: 13186
{

	// Fields
	public uint id; // 0x20
	public bool if_check; // 0x24

	// Methods

	// RVA: 0x5996C60 Offset: 0x5996C60 VA: 0x5996C60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PageType // TypeDefIndex: 13187
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.PageType None = 0;
	public const EventLogger.PageType Lobby = 1;
	public const EventLogger.PageType Group = 2;
	public const EventLogger.PageType Mall = 3;
	public const EventLogger.PageType GameMode = 4;
	public const EventLogger.PageType Gacha = 5;
	public const EventLogger.PageType AvatarProfile = 6;
	public const EventLogger.PageType Vault = 7;
	public const EventLogger.PageType Weapon = 8;
	public const EventLogger.PageType ElitePass = 9;
	public const EventLogger.PageType Pay = 10;
	public const EventLogger.PageType Mail = 11;
	public const EventLogger.PageType Activity = 12;
	public const EventLogger.PageType Task = 13;
	public const EventLogger.PageType Pet = 14;
	public const EventLogger.PageType Lab = 15;
	public const EventLogger.PageType Profile = 16;
	public const EventLogger.PageType Chat = 17;
	public const EventLogger.PageType LeaderBoard = 18;
	public const EventLogger.PageType Friend = 19;
	public const EventLogger.PageType Setting = 20;
	public const EventLogger.PageType Clan = 21;
	public const EventLogger.PageType ESport = 22;
	public const EventLogger.PageType LadderMatch = 23;
	public const EventLogger.PageType Login = 24;
	public const EventLogger.PageType Build = 25;
	public const EventLogger.PageType LobbyV2 = 26;
	public const EventLogger.PageType MallV2 = 27;
	public const EventLogger.PageType Gift = 28;
	public const EventLogger.PageType ClanMainPage = 29;
	public const EventLogger.PageType ClanActive = 30;
	public const EventLogger.PageType ClanMember = 31;
	public const EventLogger.PageType ClanWar1 = 32;
	public const EventLogger.PageType ClanWar2 = 33;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PageInfo // TypeDefIndex: 13188
{

	// Fields
	public uint page_type; // 0x10
	public int avg_fps; // 0x14
	public int min_fps; // 0x18
	public int fps_count; // 0x1C
	public int max_load_time; // 0x20
	public int avg_load_time; // 0x24
	public int load_count; // 0x28
	public float avg_wait_net_time; // 0x2C
	public int max_wait_net_time; // 0x30

	// Methods

	// RVA: 0x5996C68 Offset: 0x5996C68 VA: 0x5996C68
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeScreenShotShareBarTime : EventLogger.EventLoggerBase // TypeDefIndex: 13189
{

	// Fields
	public uint time; // 0x20
	public List<string> tags; // 0x28

	// Methods

	// RVA: 0x5996C70 Offset: 0x5996C70 VA: 0x5996C70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLobbyPerformanceStats : EventLogger.EventLoggerBase // TypeDefIndex: 13190
{

	// Fields
	public List<EventLogger.PageInfo> page_infos; // 0x20
	public string cpu_hardware; // 0x28
	public string gl_render; // 0x30
	public string gl_version; // 0x38
	public string device_model; // 0x40
	public string jank_info; // 0x48

	// Methods

	// RVA: 0x5996C78 Offset: 0x5996C78 VA: 0x5996C78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCDownloadToRecreation : EventLogger.EventLoggerBase // TypeDefIndex: 13191
{

	// Fields
	public string workshop_code; // 0x20
	public ulong author_id; // 0x28
	public uint map_scene; // 0x30
	public uint slot_id; // 0x34

	// Methods

	// RVA: 0x5996C80 Offset: 0x5996C80 VA: 0x5996C80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UGCSurveySceneType // TypeDefIndex: 13192
{

	// Fields
	public uint value__; // 0x0
	public const EventLogger.UGCSurveySceneType PlatformHome = 1;
	public const EventLogger.UGCSurveySceneType EditorModeSetting = 2;
	public const EventLogger.UGCSurveySceneType EditorMoreFeedback = 3;
	public const EventLogger.UGCSurveySceneType EditorSaveErrorFeedback = 4;
	public const EventLogger.UGCSurveySceneType EditorDebugErrorFeedback = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCSurveyFeedback : EventLogger.EventLoggerBase // TypeDefIndex: 13193
{

	// Fields
	public uint issue1_option_id; // 0x20
	public uint[] issue2_option_ids; // 0x28
	public string detail_comments; // 0x30
	public uint survey_scene; // 0x38
	public string[] screenshot_urls; // 0x40
	public string[] video_urls; // 0x48
	public string language; // 0x50
	public string platform; // 0x58
	public string device_model; // 0x60
	public string os_version; // 0x68
	public string project_id; // 0x70
	public string project_name; // 0x78
	public string project_url; // 0x80
	public uint mode_template_id; // 0x88
	public uint group_mode; // 0x8C
	public string editor_version; // 0x90
	public string game_version; // 0x98
	public string resource_version; // 0xA0
	public string network_type; // 0xA8
	public string report_log; // 0xB0

	// Methods

	// RVA: 0x5996C88 Offset: 0x5996C88 VA: 0x5996C88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCMapSurveyURLExposed : EventLogger.EventLoggerBase // TypeDefIndex: 13194
{

	// Fields
	public string workshop_code; // 0x20
	public uint map_scene; // 0x28
	public ulong match_id; // 0x30
	public uint accu_match_cnt; // 0x38
	public uint click_survey_cnt; // 0x3C

	// Methods

	// RVA: 0x5996C90 Offset: 0x5996C90 VA: 0x5996C90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCOutGameMatchResultPage : EventLogger.EventLoggerBase // TypeDefIndex: 13195
{

	// Fields
	public string workshop_code; // 0x20
	public ulong match_id; // 0x28
	public ulong group_id; // 0x30
	public bool is_like; // 0x38
	public bool is_dislike; // 0x39
	public bool is_subs_before; // 0x3A
	public uint subs_action; // 0x3C
	public bool is_click_mapcomment; // 0x40
	public bool is_click_moremaps; // 0x41
	public bool is_click_newgame; // 0x42
	public ulong author_id; // 0x48

	// Methods

	// RVA: 0x5996C98 Offset: 0x5996C98 VA: 0x5996C98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCCreatorNewbieTask : EventLogger.EventLoggerBase // TypeDefIndex: 13196
{

	// Fields
	public string level_id; // 0x20
	public string task_id; // 0x28
	public uint task_status; // 0x30
	public uint duration; // 0x34
	public uint entry_source; // 0x38

	// Methods

	// RVA: 0x5996CA0 Offset: 0x5996CA0 VA: 0x5996CA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeWeaponExpAddFavorites : EventLogger.EventLoggerBase // TypeDefIndex: 13197
{

	// Fields
	public uint weapon_id; // 0x20
	public uint weapon_level; // 0x24
	public uint operation; // 0x28
	public uint oper_view; // 0x2C

	// Methods

	// RVA: 0x5996CA8 Offset: 0x5996CA8 VA: 0x5996CA8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeEmoteChange : EventLogger.EventLoggerBase // TypeDefIndex: 13198
{

	// Fields
	public uint type; // 0x20
	public uint position; // 0x24
	public uint after_emote_id; // 0x28
	public uint before_emote_id; // 0x2C

	// Methods

	// RVA: 0x5996CB0 Offset: 0x5996CB0 VA: 0x5996CB0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSuperEmotePlay : EventLogger.EventLoggerBase // TypeDefIndex: 13199
{

	// Fields
	public ulong match_id; // 0x20
	public uint game_mode; // 0x28
	public uint match_mode; // 0x2C
	public uint super_emote_id; // 0x30
	public float play_time; // 0x34
	public uint type; // 0x38
	public uint join_play_role_num; // 0x3C

	// Methods

	// RVA: 0x5996CB8 Offset: 0x5996CB8 VA: 0x5996CB8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSlopeSlideDownDetection : EventLogger.EventLoggerBase // TypeDefIndex: 13201
{

	// Fields
	public ulong match_id; // 0x20
	public uint game_mode; // 0x28
	public uint match_mode; // 0x2C
	public uint map_id; // 0x30
	public List<EventLogger.EventTypeSlopeSlideDownDetection.SlidePosition> pos_info; // 0x38

	// Methods

	// RVA: 0x5996CC0 Offset: 0x5996CC0 VA: 0x5996CC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SlidePosition // TypeDefIndex: 13200
{

	// Fields
	public float pos_x; // 0x10
	public float pos_y; // 0x14
	public float pos_z; // 0x18

	// Methods

	// RVA: 0x5996D4C Offset: 0x5996D4C VA: 0x5996D4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMMTotalTime : EventLogger.EventLoggerBase // TypeDefIndex: 13202
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public uint group_mode; // 0x28
	public ulong group_id; // 0x30
	public ulong match_id; // 0x38
	public uint team_member_count; // 0x40
	public int ranking_points; // 0x44
	public double start_time; // 0x48
	public int total_time_secs; // 0x50
	public int map_id; // 0x54
	public uint result; // 0x58
	public uint build_game_mode; // 0x5C
	public bool is_cs_special_pool; // 0x60
	public bool is_quick_match; // 0x61
	public uint cs_special_mode_id; // 0x64
	public uint mm_place; // 0x68
	public bool is_fight_on_match; // 0x6C

	// Methods

	// RVA: 0x5996D54 Offset: 0x5996D54 VA: 0x5996D54
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeEnterLeaveLobby : EventLogger.EventLoggerBase // TypeDefIndex: 13203
{

	// Fields
	public int quality; // 0x20
	public int enter_memory; // 0x24
	public int leave_memory; // 0x28
	public int fps; // 0x2C
	private static EventLogger.EventTypeEnterLeaveLobby instance; // 0x0

	// Methods

	// RVA: 0x5996D5C Offset: 0x5996D5C VA: 0x5996D5C
	public static EventLogger.EventTypeEnterLeaveLobby GetInstance() { }

	// RVA: 0x5996E34 Offset: 0x5996E34 VA: 0x5996E34
	public static void EnterLobby() { }

	// RVA: 0x5996ED0 Offset: 0x5996ED0 VA: 0x5996ED0
	public static void LeaveLobby() { }

	// RVA: 0x5996E2C Offset: 0x5996E2C VA: 0x5996E2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLoginTime : EventLogger.EventLoggerBase // TypeDefIndex: 13204
{

	// Fields
	public int engine_startup_time; // 0x20
	public int launcher_loading_time; // 0x24
	public int sdk_login_time; // 0x28
	public int server_login_time; // 0x2C
	public int retrieve_version_time; // 0x30
	public int hotupdate_download_time; // 0x34
	public string system_software; // 0x38
	public string system_hardware; // 0x40
	public string cpu_hardware; // 0x48
	public int memory; // 0x50
	public string gl_render; // 0x58
	public string gl_version; // 0x60
	public string device_model; // 0x68
	public int quality; // 0x70

	// Methods

	// RVA: 0x5A77854 Offset: 0x5A77854 VA: 0x5A77854
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeWebViewMemoryOptimization : EventLogger.EventLoggerBase // TypeDefIndex: 13205
{

	// Fields
	public string err_step; // 0x20
	public string err_msg; // 0x28
	public ulong size; // 0x30
	public long time; // 0x38

	// Methods

	// RVA: 0x5A7785C Offset: 0x5A7785C VA: 0x5A7785C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EventTypeNetworkSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13206
{

	// Fields
	public bool network_multi_session; // 0x20

	// Methods

	// RVA: 0x5A77864 Offset: 0x5A77864 VA: 0x5A77864
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePreloadResourceStaticsInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13208
{

	// Fields
	public int memory_level; // 0x20
	public int game_mode; // 0x24
	public int game_time; // 0x28
	public List<EventLogger.EventTypePreloadResourceStaticsInfo.PreloadResourceInfo> preload_infos; // 0x30

	// Methods

	// RVA: 0x5A7786C Offset: 0x5A7786C VA: 0x5A7786C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PreloadResourceInfo // TypeDefIndex: 13207
{

	// Fields
	public string res_path; // 0x10
	public int get_count; // 0x18

	// Methods

	// RVA: 0x5A778F8 Offset: 0x5A778F8 VA: 0x5A778F8
	public void .ctor(string path, int count) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePoolStaticsInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13210
{

	// Fields
	public int memory_level; // 0x20
	public int game_mode; // 0x24
	public int game_time; // 0x28
	public List<EventLogger.EventTypePoolStaticsInfo.PoolInfo> pool_infos; // 0x30

	// Methods

	// RVA: 0x5A77940 Offset: 0x5A77940 VA: 0x5A77940
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PoolInfo // TypeDefIndex: 13209
{

	// Fields
	public string res_path; // 0x10
	public int init_count; // 0x18
	public int free_count; // 0x1C
	public int get_time; // 0x20
	public int return_time; // 0x24
	public int pool_size; // 0x28
	public int instant_new_time; // 0x2C

	// Methods

	// RVA: 0x5A779CC Offset: 0x5A779CC VA: 0x5A779CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeApplyLoadoutPlan : EventLogger.EventLoggerBase // TypeDefIndex: 13211
{

	// Fields
	public uint plan_type; // 0x20
	public uint plan_id; // 0x24
	public uint avatar_status; // 0x28
	public uint loadout_status; // 0x2C
	public uint pet_status; // 0x30
	public bool if_copy; // 0x34

	// Methods

	// RVA: 0x5A779D4 Offset: 0x5A779D4 VA: 0x5A779D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLoadoutPlanRename : EventLogger.EventLoggerBase // TypeDefIndex: 13212
{

	// Fields
	public string name; // 0x20

	// Methods

	// RVA: 0x5A779DC Offset: 0x5A779DC VA: 0x5A779DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLocTranslationUseInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13213
{

	// Fields
	public int game_mode; // 0x20
	public int game_time; // 0x24
	public List<uint> loc_trans_use_list; // 0x28

	// Methods

	// RVA: 0x5A779E4 Offset: 0x5A779E4 VA: 0x5A779E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeWeaponGlorySetting : EventLogger.EventLoggerBase // TypeDefIndex: 13214
{

	// Fields
	public uint cfg_id; // 0x20
	public ulong leaderboard_id; // 0x28
	public uint weapon_id; // 0x30
	public uint rank; // 0x34
	public bool is_active; // 0x38

	// Methods

	// RVA: 0x5A77A70 Offset: 0x5A77A70 VA: 0x5A77A70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCCustomCoverSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13215
{

	// Fields
	public uint slot_id; // 0x20
	public uint slot_type; // 0x24
	public string workshop_code; // 0x28
	public uint setting_scene; // 0x30
	public uint setting_mode; // 0x34
	public uint action; // 0x38

	// Methods

	// RVA: 0x5A77A78 Offset: 0x5A77A78 VA: 0x5A77A78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCPlatformStudioSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13216
{

	// Fields
	public bool pre_allow_maps_viewed; // 0x20
	public bool cur_allow_maps_viewed; // 0x21

	// Methods

	// RVA: 0x5A77A80 Offset: 0x5A77A80 VA: 0x5A77A80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAITextFuzzySearchDetail : EventLogger.EventLoggerBase // TypeDefIndex: 13218
{

	// Fields
	public string input_text; // 0x20
	public List<uint> output_item_ids; // 0x28
	public uint target_item_id; // 0x30
	public uint target_item_rank; // 0x34
	public uint selection_order; // 0x38
	public List<EventLogger.EventTypeAITextFuzzySearchDetail.SearchInfo> target_item_info; // 0x40
	private static EventLogger.EventTypeAITextFuzzySearchDetail eventLog; // 0x0

	// Methods

	// RVA: 0x5A77A88 Offset: 0x5A77A88 VA: 0x5A77A88
	public static void Record(uint target_item_id, uint target_item_rank) { }

	// RVA: 0x5A77D30 Offset: 0x5A77D30 VA: 0x5A77D30
	public static void SendLog(string input_text, List<uint> output_item_ids) { }

	// RVA: 0x5A77C9C Offset: 0x5A77C9C VA: 0x5A77C9C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SearchInfo // TypeDefIndex: 13217
{

	// Fields
	public uint target_item_id; // 0x10
	public uint target_item_rank; // 0x14

	// Methods

	// RVA: 0x5A77D28 Offset: 0x5A77D28 VA: 0x5A77D28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAIThemeGenerationInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13221
{

	// Fields
	public uint slot_id; // 0x20
	public string workshop_code; // 0x28
	public uint theme_id; // 0x30
	public List<EventLogger.EventTypeAIThemeGenerationInfo.ItemInfo> item_info; // 0x38
	public List<EventLogger.EventTypeAIThemeGenerationInfo.PointInfo> generation_area_info; // 0x40
	public bool is_refreshed; // 0x48
	public uint map_id; // 0x4C
	public uint map_area_id; // 0x50
	public uint plan_slot_id; // 0x54
	public uint slot1_refresh_cnt; // 0x58
	public uint slot2_refresh_cnt; // 0x5C

	// Methods

	// RVA: 0x5A77FAC Offset: 0x5A77FAC VA: 0x5A77FAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemInfo // TypeDefIndex: 13219
{

	// Fields
	public uint item_id; // 0x10
	public string position_x; // 0x18
	public string position_y; // 0x20
	public string position_z; // 0x28

	// Methods

	// RVA: 0x5A7808C Offset: 0x5A7808C VA: 0x5A7808C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PointInfo // TypeDefIndex: 13220
{

	// Fields
	public string point_x; // 0x10
	public string point_y; // 0x18
	public string point_z; // 0x20

	// Methods

	// RVA: 0x5A78094 Offset: 0x5A78094 VA: 0x5A78094
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAIAssistantModeParaTuning : EventLogger.EventLoggerBase // TypeDefIndex: 13224
{

	// Fields
	public List<EventLogger.EventTypeAIAssistantModeParaTuning.ParaNavigateInfo> para_navigate_info; // 0x20

	// Methods

	// RVA: 0x5A7809C Offset: 0x5A7809C VA: 0x5A7809C
	public static void Record(int id, bool parse, bool navigate) { }

	// RVA: 0x5A78420 Offset: 0x5A78420 VA: 0x5A78420
	public static void SendCacheLog() { }

	// RVA: 0x5A78410 Offset: 0x5A78410 VA: 0x5A78410
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ParaNavigateInfo // TypeDefIndex: 13222
{

	// Fields
	public int para_id; // 0x10
	public int para_cnt; // 0x14
	public int navigate_cnt; // 0x18

	// Methods

	// RVA: 0x5A78418 Offset: 0x5A78418 VA: 0x5A78418
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass2_0 // TypeDefIndex: 13223
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x5A78408 Offset: 0x5A78408 VA: 0x5A78408
	public void .ctor() { }

	// RVA: 0x5A785B0 Offset: 0x5A785B0 VA: 0x5A785B0
	internal bool <Record>b__0(EventLogger.EventTypeAIAssistantModeParaTuning.ParaNavigateInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLLMResponseTimeClient : EventLogger.EventLoggerBase // TypeDefIndex: 13226
{

	// Fields
	public string workshop_code; // 0x20
	public ulong match_id; // 0x28
	public string chat_room_id; // 0x30
	public List<EventLogger.EventTypeLLMResponseTimeClient.ResponseInfo> response_info; // 0x38
	private static EventLogger.EventTypeLLMResponseTimeClient eventLog; // 0x0

	// Methods

	// RVA: 0x5A785D4 Offset: 0x5A785D4 VA: 0x5A785D4
	public static void Record(string personaID, int responseTime) { }

	// RVA: 0x5A78890 Offset: 0x5A78890 VA: 0x5A78890
	public static void SendLog(string roomID) { }

	// RVA: 0x5A787FC Offset: 0x5A787FC VA: 0x5A787FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ResponseInfo // TypeDefIndex: 13225
{

	// Fields
	public string persona_id; // 0x10
	public int response_time; // 0x18

	// Methods

	// RVA: 0x5A78888 Offset: 0x5A78888 VA: 0x5A78888
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAITextFuzzySearchDetailBlock : EventLogger.EventLoggerBase // TypeDefIndex: 13228
{

	// Fields
	public string input_text; // 0x20
	public List<string> output_block_names; // 0x28
	public string target_block_name; // 0x30
	public uint target_block_rank; // 0x38
	public uint selection_order; // 0x3C
	public List<EventLogger.EventTypeAITextFuzzySearchDetailBlock.SearchInfo> target_block_info; // 0x40
	private static EventLogger.EventTypeAITextFuzzySearchDetailBlock eventLog; // 0x0

	// Methods

	// RVA: 0x5A78A5C Offset: 0x5A78A5C VA: 0x5A78A5C
	public static void Record(string target_block_name, uint target_block_rank) { }

	// RVA: 0x5A78D18 Offset: 0x5A78D18 VA: 0x5A78D18
	public static void SendLog(string input_text, List<string> output_block_names) { }

	// RVA: 0x5A78C84 Offset: 0x5A78C84 VA: 0x5A78C84
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SearchInfo // TypeDefIndex: 13227
{

	// Fields
	public string target_block_name; // 0x10
	public uint target_block_rank; // 0x18

	// Methods

	// RVA: 0x5A78D10 Offset: 0x5A78D10 VA: 0x5A78D10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCSubscribeToCraftlandUpdate : EventLogger.EventLoggerBase // TypeDefIndex: 13229
{

	// Fields
	public ulong match_id; // 0x20
	public bool if_like; // 0x28
	public bool if_subs; // 0x29
	public int choose; // 0x2C

	// Methods

	// RVA: 0x5A78F94 Offset: 0x5A78F94 VA: 0x5A78F94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCPlatformHomeSettingChange : EventLogger.EventLoggerBase // TypeDefIndex: 13230
{

	// Fields
	public bool pre_subs_to_update; // 0x20
	public bool cur_subs_to_update; // 0x21
	public uint pre_subs_to_update_new; // 0x24
	public uint cur_subs_to_update_new; // 0x28
	public bool pre_translate; // 0x2C
	public bool cur_translate; // 0x2D

	// Methods

	// RVA: 0x5A78F9C Offset: 0x5A78F9C VA: 0x5A78F9C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMicVoiceSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13231
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public uint group_mode; // 0x28
	public ulong match_id; // 0x30
	public int rank; // 0x38
	public uint level; // 0x3C
	public bool if_ingame; // 0x40
	public uint mic_setting; // 0x44
	public uint voice_setting; // 0x48
	public EventLogger.VoiceChangerInfo voice_changer_info; // 0x50

	// Methods

	// RVA: 0x5A78FA4 Offset: 0x5A78FA4 VA: 0x5A78FA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VoiceChangerInfo // TypeDefIndex: 13232
{

	// Fields
	public int is_open; // 0x10
	public int voice_changer; // 0x14

	// Methods

	// RVA: 0x5A78FAC Offset: 0x5A78FAC VA: 0x5A78FAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeRoomStatusChange : EventLogger.EventLoggerBase // TypeDefIndex: 13233
{

	// Fields
	public ulong room_id; // 0x20
	public uint game_mode; // 0x28
	public uint group_mode; // 0x2C
	public uint room_type; // 0x30
	public int pre_active_status; // 0x34
	public int cur_active_status; // 0x38

	// Methods

	// RVA: 0x5A78FB4 Offset: 0x5A78FB4 VA: 0x5A78FB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBuildSystemSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13234
{

	// Fields
	public int build_id; // 0x20
	public bool is_paste; // 0x24
	public bool is_recommend; // 0x25
	public uint recommend_type; // 0x28
	public uint recommend_id; // 0x2C
	public string pre_build_name; // 0x30
	public string cur_build_name; // 0x38
	public uint pre_game_mode; // 0x40
	public uint cur_game_mode; // 0x44
	public uint pre_avatar_id; // 0x48
	public uint cur_avatar_id; // 0x4C
	public uint[] pre_equipped_skills; // 0x50
	public uint[] cur_equipped_skills; // 0x58
	public uint pre_pet_id; // 0x60
	public uint cur_pet_id; // 0x64
	public uint pre_pet_skill; // 0x68
	public uint cur_pet_skill; // 0x6C
	public uint pre_loadout_id; // 0x70
	public uint cur_loadout_id; // 0x74
	public uint recommend_game_mode; // 0x78
	public uint recommend_role; // 0x7C
	public ulong recommend_account_id; // 0x80

	// Methods

	// RVA: 0x5A78FBC Offset: 0x5A78FBC VA: 0x5A78FBC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBuildSystemApply : EventLogger.EventLoggerBase // TypeDefIndex: 13235
{

	// Fields
	public int build_id; // 0x20
	public uint build_game_mode; // 0x24
	public uint avatar_id; // 0x28
	public uint[] equipped_skills; // 0x30
	public uint pet_id; // 0x38
	public uint pet_skill; // 0x3C
	public uint loadout_id; // 0x40

	// Methods

	// RVA: 0x5A78FC4 Offset: 0x5A78FC4 VA: 0x5A78FC4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePackCheckBoxStats : EventLogger.EventLoggerBase // TypeDefIndex: 13236
{

	// Fields
	public bool is_show_in_lobby; // 0x20
	public bool is_show_in_cs_game; // 0x21
	public bool is_show_in_other_game; // 0x22

	// Methods

	// RVA: 0x5A78FCC Offset: 0x5A78FCC VA: 0x5A78FCC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeTrainingStats : EventLogger.EventLoggerBase // TypeDefIndex: 13237
{

	// Fields
	public uint train_time; // 0x20
	public uint target_dmg; // 0x24
	public uint real_target_kills; // 0x28
	public uint real_target_dmg; // 0x2C

	// Methods

	// RVA: 0x5A78FD4 Offset: 0x5A78FD4 VA: 0x5A78FD4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSocialIslandInvite : EventLogger.EventLoggerBase // TypeDefIndex: 13238
{

	// Fields
	public ulong invitee; // 0x20
	public ulong inviter; // 0x28

	// Methods

	// RVA: 0x5A78FDC Offset: 0x5A78FDC VA: 0x5A78FDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeTrainingInvite : EventLogger.EventLoggerBase // TypeDefIndex: 13239
{

	// Fields
	public ulong invitee; // 0x20
	public ulong inviter; // 0x28

	// Methods

	// RVA: 0x5A78FE4 Offset: 0x5A78FE4 VA: 0x5A78FE4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAcceptSocialIslandInvite : EventLogger.EventLoggerBase // TypeDefIndex: 13240
{

	// Fields
	public ulong invitee; // 0x20
	public ulong inviter; // 0x28

	// Methods

	// RVA: 0x5A78FEC Offset: 0x5A78FEC VA: 0x5A78FEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAcceptTrainingInvite : EventLogger.EventLoggerBase // TypeDefIndex: 13241
{

	// Fields
	public ulong invitee; // 0x20
	public ulong inviter; // 0x28

	// Methods

	// RVA: 0x5A78FF4 Offset: 0x5A78FF4 VA: 0x5A78FF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeJoinOtherSocialIsland : EventLogger.EventLoggerBase // TypeDefIndex: 13242
{

	// Fields
	public ulong target_id; // 0x20

	// Methods

	// RVA: 0x5A78FFC Offset: 0x5A78FFC VA: 0x5A78FFC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeJoinOtherTraining : EventLogger.EventLoggerBase // TypeDefIndex: 13243
{

	// Fields
	public ulong target_id; // 0x20

	// Methods

	// RVA: 0x5A79004 Offset: 0x5A79004 VA: 0x5A79004
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeGuildWarCabinPanelViewTime : EventLogger.EventLoggerBase // TypeDefIndex: 13244
{

	// Fields
	public ulong clan_id; // 0x20
	public uint match_mode; // 0x28
	public uint game_mode; // 0x2C
	public uint group_mode; // 0x30
	public ulong group_id; // 0x38
	public ulong match_id; // 0x40
	public ulong view_time; // 0x48

	// Methods

	// RVA: 0x5A7900C Offset: 0x5A7900C VA: 0x5A7900C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeExpansionGroupMode : EventLogger.EventLoggerBase // TypeDefIndex: 13245
{

	// Fields
	public uint game_mode; // 0x20
	public uint match_mode; // 0x24
	public uint before_group_mode; // 0x28
	public uint after_group_mode; // 0x2C
	public uint type; // 0x30
	public ulong receiver_id; // 0x38
	public ulong group_id; // 0x40

	// Methods

	// RVA: 0x5A79014 Offset: 0x5A79014 VA: 0x5A79014
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeOutGameReport : EventLogger.EventLoggerBase // TypeDefIndex: 13246
{

	// Fields
	public uint report_scene; // 0x20
	public ulong reportee; // 0x28
	public uint reason; // 0x30
	public string extra_info; // 0x38

	// Methods

	// RVA: 0x5A7901C Offset: 0x5A7901C VA: 0x5A7901C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeClanReport : EventLogger.EventLoggerBase // TypeDefIndex: 13247
{

	// Fields
	public ulong clan_id; // 0x20
	public string clan_name; // 0x28
	public uint report_reason; // 0x30
	public string slogan; // 0x38

	// Methods

	// RVA: 0x5A79024 Offset: 0x5A79024 VA: 0x5A79024
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeFFAssist : EventLogger.EventLoggerBase // TypeDefIndex: 13248
{

	// Fields
	public List<EventLogger.EventTypeAssistInfos> assist_infos; // 0x20

	// Methods

	// RVA: 0x5A7902C Offset: 0x5A7902C VA: 0x5A7902C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAssistInfos // TypeDefIndex: 13249
{

	// Fields
	public uint name; // 0x10
	public uint type; // 0x14

	// Methods

	// RVA: 0x5A79034 Offset: 0x5A79034 VA: 0x5A79034
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeFFAssistNotice : EventLogger.EventLoggerBase // TypeDefIndex: 13251
{

	// Fields
	public List<EventLogger.EventTypeAssistNoticeInfos> notice_infos; // 0x20

	// Methods

	// RVA: 0x5A7903C Offset: 0x5A7903C VA: 0x5A7903C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAssistTabType // TypeDefIndex: 13250
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType NONE = 0;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType REWARD = 1;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType FRIEND_REQUEST = 2;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType CLAN_INVITE = 3;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType CLAN_REQUEST = 4;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType BUSINESS_TIPS = 5;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType WISHITEM = 6;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType EXPIREDTEAMUP = 7;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType GETGIFT = 8;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType EXPIREDTOURNAMENT = 9;
	public const EventLogger.EventTypeFFAssistNotice.EAssistTabType BATTLE_REPORT = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAssistNoticeInfos // TypeDefIndex: 13252
{

	// Fields
	public uint tab_id; // 0x10
	public uint cnt; // 0x14
	public List<string> id_list; // 0x18

	// Methods

	// RVA: 0x5A79044 Offset: 0x5A79044 VA: 0x5A79044
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLoginSummary : EventLogger.EventLoggerBase // TypeDefIndex: 13253
{

	// Fields
	public int br_ranking_points; // 0x20
	public int cs_ranking_points; // 0x24
	public string br_ranking_name; // 0x28
	public string cs_ranking_name; // 0x30
	public string AHLR; // 0x38
	public string AHLC; // 0x40

	// Methods

	// RVA: 0x5A7904C Offset: 0x5A7904C VA: 0x5A7904C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCCreateRoomParamSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13254
{

	// Fields
	public ulong room_id; // 0x20
	public string workshop_code; // 0x28
	public bool is_locked; // 0x30
	public List<EventLogger.EventLogRoomParamSettingItem> room_param_setting; // 0x38

	// Methods

	// RVA: 0x5A79054 Offset: 0x5A79054 VA: 0x5A79054
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLogRoomParamSettingItem // TypeDefIndex: 13255
{

	// Fields
	public long id; // 0x10
	public int value_type; // 0x18
	public int value_1; // 0x1C
	public float value_2; // 0x20
	public int[] value_3; // 0x28
	public bool value_4; // 0x30

	// Methods

	// RVA: 0x5A7905C Offset: 0x5A7905C VA: 0x5A7905C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCConfirmResDownload : EventLogger.EventLoggerBase // TypeDefIndex: 13256
{

	// Fields
	public uint download_scene; // 0x20
	public uint tag_type_id; // 0x24
	public string workshop_code; // 0x28
	public float res_size; // 0x30

	// Methods

	// RVA: 0x5A79064 Offset: 0x5A79064 VA: 0x5A79064
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeHUDSettingInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13257
{

	// Fields
	public int preset_apply; // 0x20
	public bool is_preset_modify; // 0x24

	// Methods

	// RVA: 0x5A7906C Offset: 0x5A7906C VA: 0x5A7906C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SettingContentBase : EventLogger.EventLoggerBase // TypeDefIndex: 13258
{

	// Fields
	public int local_version; // 0x20
	public int server_version; // 0x24
	public string MD5; // 0x28
	public string base_code; // 0x30

	// Methods

	// RVA: 0x5A79074 Offset: 0x5A79074 VA: 0x5A79074
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeClientSettingDownloadInfo : EventLogger.SettingContentBase // TypeDefIndex: 13259
{

	// Fields
	public int type; // 0x38
	public bool is_success; // 0x3C
	public int reason; // 0x40

	// Methods

	// RVA: 0x5A7907C Offset: 0x5A7907C VA: 0x5A7907C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeClientSettingUploadInfo : EventLogger.SettingContentBase // TypeDefIndex: 13260
{

	// Fields
	public int upload_type; // 0x38
	public bool is_success; // 0x3C
	public int reason; // 0x40

	// Methods

	// RVA: 0x5A79084 Offset: 0x5A79084 VA: 0x5A79084
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeFirstLaunchLocalSetting : EventLogger.SettingContentBase // TypeDefIndex: 13261
{

	// Methods

	// RVA: 0x5A7908C Offset: 0x5A7908C VA: 0x5A7908C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeQuickMessageSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13262
{

	// Fields
	public uint pre_vocal; // 0x20
	public uint cur_vocal; // 0x24
	public List<EventLogger.EventTypeQuickMessageSettingItem> message_info; // 0x28
	public int entrance; // 0x30

	// Methods

	// RVA: 0x5A79094 Offset: 0x5A79094 VA: 0x5A79094
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeQuickMessageSettingItem // TypeDefIndex: 13263
{

	// Fields
	public uint message_game_mode; // 0x10
	public uint[] pre_list_message_ids; // 0x18
	public uint[] cur_list_message_ids; // 0x20
	public uint[] pre_roulette_message_ids; // 0x28
	public uint[] cur_roulette_message_ids; // 0x30

	// Methods

	// RVA: 0x5A7909C Offset: 0x5A7909C VA: 0x5A7909C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeStoreVersion : EventLogger.EventLoggerBase // TypeDefIndex: 13264
{

	// Fields
	public string start_time; // 0x20
	public string end_time; // 0x28

	// Methods

	// RVA: 0x5A790A4 Offset: 0x5A790A4 VA: 0x5A790A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELobbyMessageSceneId // TypeDefIndex: 13265
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ELobbyMessageSceneId Chat = 1;
	public const EventLogger.ELobbyMessageSceneId Team = 2;
	public const EventLogger.ELobbyMessageSceneId TeamInfo = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLobbyMessage : EventLogger.EventLoggerBase // TypeDefIndex: 13266
{

	// Fields
	public uint message_id; // 0x20
	public uint channel_type; // 0x24
	public uint scene_id; // 0x28

	// Methods

	// RVA: 0x5A79118 Offset: 0x5A79118 VA: 0x5A79118
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePlayerSurvey : EventLogger.EventLoggerBase // TypeDefIndex: 13267
{

	// Fields
	public uint game_mode; // 0x20
	public ulong match_id; // 0x28
	public uint type; // 0x30
	public List<EventLogger.EventTypePlayerSurveyIssueInfo> issue1_info; // 0x38
	public List<EventLogger.EventTypePlayerSurveyIssueInfo> issue2_info; // 0x40

	// Methods

	// RVA: 0x5A79120 Offset: 0x5A79120 VA: 0x5A79120
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAntiAddictionBindPhone : EventLogger.EventLoggerBase // TypeDefIndex: 13268
{

	// Fields
	public int oper_type; // 0x20
	public string phone; // 0x28
	public string original_phone; // 0x30
	public string result; // 0x38

	// Methods

	// RVA: 0x5A79128 Offset: 0x5A79128 VA: 0x5A79128
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAntiAddictionChoose : EventLogger.EventLoggerBase // TypeDefIndex: 13269
{

	// Fields
	public bool if_age; // 0x20
	public bool if_first; // 0x21

	// Methods

	// RVA: 0x5A79130 Offset: 0x5A79130 VA: 0x5A79130
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAntiAddictionChooseBR : EventLogger.EventLoggerBase // TypeDefIndex: 13270
{

	// Fields
	public bool is_skipped; // 0x20
	public string age_group; // 0x28
	public string verification_status; // 0x30
	public int trigger_scene; // 0x38
	public string ip_region; // 0x40
	public int age_state; // 0x48
	public bool is_manual; // 0x4C

	// Methods

	// RVA: 0x5A79138 Offset: 0x5A79138 VA: 0x5A79138
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePlatformAgeVerifyBR : EventLogger.EventLoggerBase // TypeDefIndex: 13271
{

	// Fields
	public string ip_region; // 0x20
	public bool is_success; // 0x28
	public string final_result; // 0x30
	public int retry_num; // 0x38

	// Methods

	// RVA: 0x5A79140 Offset: 0x5A79140 VA: 0x5A79140
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAntiAddictionPrecheckIPUS : EventLogger.EventLoggerBase // TypeDefIndex: 13272
{

	// Fields
	public string ip_region; // 0x20
	public bool is_minor; // 0x28
	public bool is_valid_region; // 0x29

	// Methods

	// RVA: 0x5A79148 Offset: 0x5A79148 VA: 0x5A79148
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAntiAddictionChooseIPUS : EventLogger.EventLoggerBase // TypeDefIndex: 13274
{

	// Fields
	public string device_id; // 0x20
	public string ip_region; // 0x28
	public string api_type; // 0x30
	public string install_id; // 0x38
	public string age; // 0x40
	public string result; // 0x48
	public bool is_allowed; // 0x50
	public string extra_info; // 0x58

	// Methods

	// RVA: 0x5A79150 Offset: 0x5A79150 VA: 0x5A79150
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExtraInfo // TypeDefIndex: 13273
{

	// Fields
	public bool is_error_login; // 0x10

	// Methods

	// RVA: 0x5A79158 Offset: 0x5A79158 VA: 0x5A79158
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAntiAddictionBanAckIPUS : EventLogger.EventLoggerBase // TypeDefIndex: 13275
{

	// Fields
	public string ip_region; // 0x20
	public string install_id; // 0x28

	// Methods

	// RVA: 0x5A79160 Offset: 0x5A79160 VA: 0x5A79160
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAntiAddictionBan : EventLogger.EventLoggerBase // TypeDefIndex: 13276
{

	// Fields
	public bool if_play; // 0x20
	public int trigger_scene; // 0x24

	// Methods

	// RVA: 0x5A79168 Offset: 0x5A79168 VA: 0x5A79168
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePlayerSurveyIssueInfo // TypeDefIndex: 13277
{

	// Fields
	public uint pre_question_id; // 0x10
	public uint id; // 0x14
	public uint[] options; // 0x18
	public string text; // 0x20

	// Methods

	// RVA: 0x5A79170 Offset: 0x5A79170 VA: 0x5A79170
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeScanQRCodeInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13278
{

	// Fields
	public uint scan_source; // 0x20
	public uint qr_code_type; // 0x24
	public uint op_result; // 0x28
	public uint qr_code_source; // 0x2C
	public uint qr_code_generation_channel; // 0x30

	// Methods

	// RVA: 0x5A79178 Offset: 0x5A79178 VA: 0x5A79178
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeScanQRCodeStats : EventLogger.EventLoggerBase // TypeDefIndex: 13279
{

	// Fields
	public string decode_backend; // 0x20
	public double duration_s; // 0x28
	public long callback_count; // 0x30
	public bool succeeded; // 0x38
	public double callbacks_per_sec; // 0x40

	// Methods

	// RVA: 0x5A79180 Offset: 0x5A79180 VA: 0x5A79180
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UserActionUI // TypeDefIndex: 13280
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.UserActionUI Inventory = 0;
	public const EventLogger.UserActionUI BigMap = 1;
	public const EventLogger.UserActionUI Setting = 2;
	public const EventLogger.UserActionUI InGameShop = 3;
	public const EventLogger.UserActionUI SwitchOB = 4;
	public const EventLogger.UserActionUI EnterSap = 5;
	public const EventLogger.UserActionUI Leaderboard = 6;
	public const EventLogger.UserActionUI Emote = 7;
	public const EventLogger.UserActionUI Medkit = 8;
	public const EventLogger.UserActionUI RouletteMedkit = 9;
	public const EventLogger.UserActionUI CameraSystem = 10;
	public const EventLogger.UserActionUI PickUpList = 11;
	public const EventLogger.UserActionUI SwitchUIGroup = 12;
	public const EventLogger.UserActionUI TcpHttp = 13;
	public const EventLogger.UserActionUI CSRoundResult = 14;
	public const EventLogger.UserActionUI LuckyDrawBox = 15;
	public const EventLogger.UserActionUI ExecuteSkill = 16;
	public const EventLogger.UserActionUI AIAgent = 17;
	public const EventLogger.UserActionUI CollectionTransformer = 18;
	public const EventLogger.UserActionUI CollectionAction = 19;
	public const EventLogger.UserActionUI Chat = 20;
	public const EventLogger.UserActionUI PetAnim = 21;
	public const EventLogger.UserActionUI ReportFeedBack = 22;
	public const EventLogger.UserActionUI Custom = 23;
	public const EventLogger.UserActionUI HurtHint = 24;
	public const EventLogger.UserActionUI DeadUI = 25;
	public const EventLogger.UserActionUI ReviveUI = 26;
	public const EventLogger.UserActionUI CabinWaitingWish = 27;
	public const EventLogger.UserActionUI VehicleObserverHud = 28;
	public const EventLogger.UserActionUI GameSetting = 29;
	public const EventLogger.UserActionUI KillNotification = 30;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ManualGCReason // TypeDefIndex: 13281
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ManualGCReason Unknown = 0;
	public const EventLogger.ManualGCReason RefreshConfigBeforeDisableAutoGc = 1;
	public const EventLogger.ManualGCReason RefreshConfigBeforeEnableAutoGc = 2;
	public const EventLogger.ManualGCReason HotUpdateDownloadEngine = 3;
	public const EventLogger.ManualGCReason HotUpdateFileLoaderDispose = 4;
	public const EventLogger.ManualGCReason SocialAreaReloadCSVDataBefore = 5;
	public const EventLogger.ManualGCReason SocialAreaReloadCSVDataAfter = 6;
	public const EventLogger.ManualGCReason SocialAreaReloadCSVDataNextFrame = 7;
	public const EventLogger.ManualGCReason FrontReloadCSVDataBefore = 8;
	public const EventLogger.ManualGCReason FrontReloadCSVDataAfter = 9;
	public const EventLogger.ManualGCReason FrontReloadCSVDataNextFrame = 10;
	public const EventLogger.ManualGCReason RemoteConsoleGarbageCollection = 11;
	public const EventLogger.ManualGCReason RemoteConsoleCleanUDPPool = 12;
	public const EventLogger.ManualGCReason MemoryUtilCollect = 13;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum JankStatus // TypeDefIndex: 13282
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.JankStatus CreateShader = 0;
	public const EventLogger.JankStatus ParseShader = 1;
	public const EventLogger.JankStatus UnloadUnusedAssets = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGameTimeType // TypeDefIndex: 13283
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EGameTimeType EnterPVP = 0;
	public const EventLogger.EGameTimeType LeavePVP = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDisconnectionType // TypeDefIndex: 13284
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EDisconnectionType TCP = 0;
	public const EventLogger.EDisconnectionType UDP_ENTER = 1;
	public const EventLogger.EDisconnectionType UDP_INGAME = 2;
	public const EventLogger.EDisconnectionType UDP_LOGIN_GS_LOADING_TIMEOUT = 3;
	public const EventLogger.EDisconnectionType LOADING_SCENE_FAILED = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BuildVariantType // TypeDefIndex: 13285
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.BuildVariantType Normal = 0;
	public const EventLogger.BuildVariantType Max = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLoginInfo // TypeDefIndex: 13286
{

	// Fields
	public ulong account_id; // 0x10
	public string game_server_id; // 0x18
	public string event_time; // 0x20
	public string game_id; // 0x28
	public int plat_id; // 0x30
	public int zone_area_id; // 0x34
	public string client_version; // 0x38
	public string client_version_code; // 0x40
	public string system_software; // 0x48
	public string system_hardware; // 0x50
	public string system_graphics_api; // 0x58
	public uint supported_astc_bitset; // 0x60
	public string telecom_oper; // 0x68
	public string network; // 0x70
	public int screen_width; // 0x78
	public int screen_hight; // 0x7C
	public string dpi; // 0x80
	public string cpu_hardware; // 0x88
	public int memory; // 0x90
	public string gl_render; // 0x98
	public string gl_version; // 0xA0
	public string device_id; // 0xA8
	public string client_ip; // 0xB0
	public string language; // 0xB8
	public string open_id; // 0xC0
	public string open_id_type; // 0xC8
	public string device_type; // 0xD0
	public string device_model; // 0xD8
	public string region; // 0xE0
	public string others; // 0xE8
	public int sdcard_total_storage; // 0xF0
	public int sdcard_avail_storage; // 0xF4
	public int inner_total_storage; // 0xF8
	public int inner_avail_storage; // 0xFC
	public string lib_token; // 0x100
	public bool if_push; // 0x108
	public bool is_vpn; // 0x109
	public uint channel_type; // 0x10C
	public uint cpu_type; // 0x110
	public uint loading_time; // 0x114
	public string extra_info; // 0x118

	// Methods

	// RVA: 0x5A79188 Offset: 0x5A79188 VA: 0x5A79188
	public EventLogger.EventLoginInfo CloneForLogin() { }

	// RVA: 0x5A79244 Offset: 0x5A79244 VA: 0x5A79244
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SharePlatform // TypeDefIndex: 13287
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.SharePlatform None = 0;
	public const EventLogger.SharePlatform Garena = 1;
	public const EventLogger.SharePlatform Facebook = 2;
	public const EventLogger.SharePlatform VKontakte = 3;
	public const EventLogger.SharePlatform Line = 4;
	public const EventLogger.SharePlatform FacebookMessenger = 5;
	public const EventLogger.SharePlatform CopyLink = 6;
	public const EventLogger.SharePlatform WorldChannel = 7;
	public const EventLogger.SharePlatform GuildChannel = 8;
	public const EventLogger.SharePlatform Download = 9;
	public const EventLogger.SharePlatform WhatsApp = 10;
	public const EventLogger.SharePlatform Instagram = 11;
	public const EventLogger.SharePlatform FriendChannel = 12;
	public const EventLogger.SharePlatform CopyShareCode = 13;
	public const EventLogger.SharePlatform TipTok = 14;
	public const EventLogger.SharePlatform System = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ScanIAPInventoryResult // TypeDefIndex: 13288
{

	// Fields
	public string item_identifier; // 0x10
	public string error; // 0x18
	public bool success; // 0x20
	public int amount; // 0x24
	public bool promotion; // 0x28

	// Methods

	// RVA: 0x5A792A8 Offset: 0x5A792A8 VA: 0x5A792A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Obsolete("Use EventLogClickType instead!", false)]
public enum ChampioshipClickType // TypeDefIndex: 13289
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ChampioshipClickType Entrance = 0;
	public const EventLogger.ChampioshipClickType Team = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ClickType // TypeDefIndex: 13290
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ClickType None = 0;
	public const EventLogger.ClickType Setting = 1;
	public const EventLogger.ClickType Pay = 2;
	public const EventLogger.ClickType Lobby = 3;
	public const EventLogger.ClickType Integrate = 4;
	public const EventLogger.ClickType Avatar = 5;
	public const EventLogger.ClickType AvatarProfile = 6;
	public const EventLogger.ClickType Inventory = 7;
	public const EventLogger.ClickType UniversalDebrisWindow = 8;
	public const EventLogger.ClickType Friend = 9;
	public const EventLogger.ClickType Chat = 10;
	public const EventLogger.ClickType IAP = 11;
	public const EventLogger.ClickType Activity = 12;
	public const EventLogger.ClickType ElitePass = 14;
	public const EventLogger.ClickType Mall = 15;
	public const EventLogger.ClickType Gacha = 17;
	public const EventLogger.ClickType WeaponSkinLobby = 19;
	public const EventLogger.ClickType Championship = 20;
	public const EventLogger.ClickType WeaponSkinUpgrader = 21;
	public const EventLogger.ClickType Profile = 22;
	public const EventLogger.ClickType Pet = 25;
	public const EventLogger.ClickType Clan = 26;
	public const EventLogger.ClickType LiveTv = 27;
	public const EventLogger.ClickType LeaderBoard = 29;
	public const EventLogger.ClickType CommonPopMenu = 30;
	public const EventLogger.ClickType Reservation = 31;
	public const EventLogger.ClickType HudVehicleHorn = 32;
	public const EventLogger.ClickType WeaponRack = 33;
	public const EventLogger.ClickType Forge = 34;
	public const EventLogger.ClickType PortraitCloseup = 35;
	public const EventLogger.ClickType DriftBottleAddFriend = 38;
	public const EventLogger.ClickType FFWS = 39;
	public const EventLogger.ClickType CSWebTutorial = 40;
	public const EventLogger.ClickType TokenTips = 42;
	public const EventLogger.ClickType HDVehicleDisplay = 43;
	public const EventLogger.ClickType HDWeaponRack = 44;
	public const EventLogger.ClickType MatchResult = 45;
	public const EventLogger.ClickType CupMatch = 46;
	public const EventLogger.ClickType HDIceWallDisplay = 47;
	public const EventLogger.ClickType Sutorito = 48;
	public const EventLogger.ClickType Workshop = 49;
	public const EventLogger.ClickType FourSymbols = 50;
	public const EventLogger.ClickType TopUpEvent = 53;
	public const EventLogger.ClickType MallPurchaseWnd = 54;
	public const EventLogger.ClickType HDSkyboardDisplay = 56;
	public const EventLogger.ClickType ClanWarRecruit = 57;
	public const EventLogger.ClickType CSWeaponShop = 58;
	public const EventLogger.ClickType Veteran = 59;
	public const EventLogger.ClickType NewPlayer = 60;
	public const EventLogger.ClickType NewVault = 61;
	public const EventLogger.ClickType TutorialInGame = 62;
	public const EventLogger.ClickType AvatarLink = 63;
	public const EventLogger.ClickType DressUp = 64;
	public const EventLogger.ClickType MatchResultReward = 65;
	public const EventLogger.ClickType HudInGame = 66;
	public const EventLogger.ClickType TraningCamp = 67;
	public const EventLogger.ClickType BigEvent = 77;
	public const EventLogger.ClickType BigEventTemplate = 78;
	public const EventLogger.ClickType QuitInGame = 79;
	public const EventLogger.ClickType Mail = 80;
	public const EventLogger.ClickType LadderMatch = 81;
	public const EventLogger.ClickType Preview = 82;
	public const EventLogger.ClickType HyperBook = 83;
	public const EventLogger.ClickType Lab = 84;
	public const EventLogger.ClickType FlashStore = 85;
	public const EventLogger.ClickType SecretMessage = 86;
	public const EventLogger.ClickType Medkit = 87;
	public const EventLogger.ClickType Grenade = 88;
	public const EventLogger.ClickType SingersBMatchMakingType = 89;
	public const EventLogger.ClickType SingersMoiveCamera = 90;
	public const EventLogger.ClickType Replay = 91;
	public const EventLogger.ClickType VirtualBrand = 92;
	public const EventLogger.ClickType WeaponSkinPokedex = 93;
	public const EventLogger.ClickType WebEvent = 94;
	public const EventLogger.ClickType BooyahPass = 95;
	public const EventLogger.ClickType MileStone = 96;
	public const EventLogger.ClickType WeaponProficiency = 97;
	public const EventLogger.ClickType Achievement = 98;
	public const EventLogger.ClickType WorldChannelSloganBubble = 99;
	public const EventLogger.ClickType AntiHackCenter = 100;
	public const EventLogger.ClickType VerticalPreview = 101;
	public const EventLogger.ClickType VerticalPreviewShare = 102;
	public const EventLogger.ClickType Tailor = 103;
	public const EventLogger.ClickType HuntingGround = 104;
	public const EventLogger.ClickType ScreenShotMessageWindow = 105;
	public const EventLogger.ClickType ElitePassChallenge = 106;
	public const EventLogger.ClickType SettingAdvice = 107;
	public const EventLogger.ClickType SettingPage = 108;
	public const EventLogger.ClickType NetworkSettingAdvice = 109;
	public const EventLogger.ClickType Loadout = 110;
	public const EventLogger.ClickType EvoGun = 111;
	public const EventLogger.ClickType SkinModCheck = 112;
	public const EventLogger.ClickType ReplayKit = 113;
	public const EventLogger.ClickType BuildSystem = 114;
	public const EventLogger.ClickType RoomHangup = 115;
	public const EventLogger.ClickType ModeInfo = 116;
	public const EventLogger.ClickType LadderLeaderBoard = 117;
	public const EventLogger.ClickType ReconnectInGame = 118;
	public const EventLogger.ClickType TitleShow = 119;
	public const EventLogger.ClickType LobbyV2 = 120;
	public const EventLogger.ClickType ShoppingMall = 121;
	public const EventLogger.ClickType QuickMatch = 122;
	public const EventLogger.ClickType VeteranReview = 123;
	public const EventLogger.ClickType PatchNote = 124;
	public const EventLogger.ClickType HistoryUpdate = 125;
	public const EventLogger.ClickType TrainShop = 126;
	public const EventLogger.ClickType PreviewComponent = 127;
	public const EventLogger.ClickType DownloadCentre = 128;
	public const EventLogger.ClickType SeasonYear = 129;
	public const EventLogger.ClickType NewPlayerIAP = 130;
	public const EventLogger.ClickType GameAssistantLobbyEntry = 131;
	public const EventLogger.ClickType SeasonReplay = 132;
	public const EventLogger.ClickType VeteranStore = 133;
	public const EventLogger.ClickType WishList = 134;
	public const EventLogger.ClickType FriendReunion = 135;
	public const EventLogger.ClickType NewRecruit = 136;
	public const EventLogger.ClickType UIBigMap = 137;
	public const EventLogger.ClickType LobbyEmote = 138;
	public const EventLogger.ClickType Occupation = 139;
	public const EventLogger.ClickType EvoPass = 140;
	public const EventLogger.ClickType OTP = 141;
	public const EventLogger.ClickType NewPlayerSurveyPop = 142;
	public const EventLogger.ClickType MapLegend = 143;
	public const EventLogger.ClickType LadderMatchTask = 144;
	public const EventLogger.ClickType WeaponSkinCustom = 145;
	public const EventLogger.ClickType HudCDNGuide = 146;
	public const EventLogger.ClickType InGameSocialTrain = 147;
	public const EventLogger.ClickType ProfileCustom = 148;
	public const EventLogger.ClickType NewBieOffer = 149;
	public const EventLogger.ClickType LadderLeaderBoardTitleRewardWnd = 150;
	public const EventLogger.ClickType NBCollection = 151;
	public const EventLogger.ClickType CreateRoom = 152;
	public const EventLogger.ClickType CustomRoom = 153;
	public const EventLogger.ClickType NewCollectionPopWnd = 154;
	public const EventLogger.ClickType WeaponSkinNewbieRecommendWnd = 155;
	public const EventLogger.ClickType AIChat = 156;
	public const EventLogger.ClickType Gift = 157;
	public const EventLogger.ClickType CraftlandMembership = 158;
	public const EventLogger.ClickType UGCPremiumCenterBenefitMap = 159;
	public const EventLogger.ClickType LaunchTag = 160;
	public const EventLogger.ClickType HippoCrisis = 161;
	public const EventLogger.ClickType CollectionTrial = 162;
	public const EventLogger.ClickType Voice = 163;
	public const EventLogger.ClickType RankingTips = 164;
	public const EventLogger.ClickType QRCode = 165;
	public const EventLogger.ClickType Prime = 166;
	public const EventLogger.ClickType CameraMode = 167;
	public const EventLogger.ClickType CSPeakTournament = 168;
	public const EventLogger.ClickType IPCollab = 169;
	public const EventLogger.ClickType GameModeMain = 170;
	public const EventLogger.ClickType RoomList = 171;
	public const EventLogger.ClickType ItemGenMainEntrance = 172;
	public const EventLogger.ClickType ItemGenSlotEntrance = 173;
	public const EventLogger.ClickType TakePhotoGroup = 174;
	public const EventLogger.ClickType KolHud = 175;
	public const EventLogger.ClickType RelayMart = 176;
	public const EventLogger.ClickType TeamParachute = 177;
	public const EventLogger.ClickType DrawShop = 178;
	public const EventLogger.ClickType Rematch = 179;
	public const EventLogger.ClickType HUDShare = 180;
	public const EventLogger.ClickType CollectionCustom = 181;
	public const EventLogger.ClickType PresetPick = 182;
	public const EventLogger.ClickType SparkPet = 183;
	public const EventLogger.ClickType RoomOB = 184;
	public const EventLogger.ClickType BRMatchReview = 185;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventLog_Optional_Operation // TypeDefIndex: 13291
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventLog_Optional_Operation None = 0;
	public const EventLogger.EventLog_Optional_Operation Delete = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventClientPushSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13292
{

	// Fields
	public bool friend_apply_push; // 0x20
	public bool is_support_hardware_decoding; // 0x21
	public int max_login_video; // 0x24
	public int max_lobby; // 0x28
	public int max_lobby_motion; // 0x2C
	public int max_audio_style; // 0x30
	public int max_animation; // 0x34
	public int max_special_effects; // 0x38
	public int max_hd_texture; // 0x3C
	public int max_vehicle_VFX; // 0x40
	public bool is_first_login; // 0x44
	public string device_model; // 0x48

	// Methods

	// RVA: 0x5A792B0 Offset: 0x5A792B0 VA: 0x5A792B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeFriendRecommend : EventLogger.EventLoggerBase // TypeDefIndex: 13293
{

	// Fields
	public int recommend_type; // 0x20
	public ulong recommend_account_id; // 0x28
	public int recommend_account_rank; // 0x30
	public bool if_shield; // 0x34
	public int choose; // 0x38
	public int cur_friend_num; // 0x3C

	// Methods

	// RVA: 0x5A792EC Offset: 0x5A792EC VA: 0x5A792EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMaxLobbyYard : EventLogger.EventLoggerBase // TypeDefIndex: 13294
{

	// Fields
	public int edit_time; // 0x20

	// Methods

	// RVA: 0x5A792F4 Offset: 0x5A792F4 VA: 0x5A792F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMVPInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13295
{

	// Fields
	public ulong match_id; // 0x20
	public string ip_region; // 0x28
	public uint map_id; // 0x30
	public uint game_mode; // 0x34
	public uint group_mode; // 0x38
	public uint match_mode; // 0x3C
	public uint rank; // 0x40
	public bool is_mvp; // 0x44

	// Methods

	// RVA: 0x5A792FC Offset: 0x5A792FC VA: 0x5A792FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeRegisterIntitle : EventLogger.EventLoggerBase // TypeDefIndex: 13296
{

	// Fields
	public uint intitle_time; // 0x20
	public uint source_type; // 0x24

	// Methods

	// RVA: 0x5A79304 Offset: 0x5A79304 VA: 0x5A79304
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeReplaySaveStats : EventLogger.EventLoggerBase // TypeDefIndex: 13297
{

	// Fields
	public bool if_success; // 0x20
	public uint match_mode; // 0x24
	public uint game_mode; // 0x28
	public uint group_mode; // 0x2C
	public byte rank; // 0x30

	// Methods

	// RVA: 0x5A7930C Offset: 0x5A7930C VA: 0x5A7930C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBRTacticalReview : EventLogger.EventLoggerBase // TypeDefIndex: 13298
{

	// Fields
	public ulong match_id; // 0x20
	public int duration_time; // 0x28
	public int review_time; // 0x2C
	public int match_time; // 0x30
	public int channel; // 0x34

	// Methods

	// RVA: 0x5A79314 Offset: 0x5A79314 VA: 0x5A79314
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeHighlightsTrigger : EventLogger.EventLoggerBase // TypeDefIndex: 13299
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public uint group_mode; // 0x28
	public uint map_id; // 0x2C
	public ulong match_id; // 0x30
	public uint time; // 0x38

	// Methods

	// RVA: 0x5A7931C Offset: 0x5A7931C VA: 0x5A7931C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeReplaySaveInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13300
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public uint group_mode; // 0x28
	public uint map_id; // 0x2C
	public ulong match_id; // 0x30
	public uint channel; // 0x38
	public bool if_highlights; // 0x3C
	public uint replay_time; // 0x40
	public uint highlights_time; // 0x44
	public byte rank; // 0x48
	public List<EventLogger.HightlightEventInfoData> highlight_event_info; // 0x50

	// Methods

	// RVA: 0x5A79324 Offset: 0x5A79324 VA: 0x5A79324
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HightlightEventInfoData // TypeDefIndex: 13301
{

	// Fields
	public uint event_type; // 0x10
	public uint time; // 0x14

	// Methods

	// RVA: 0x5A7932C Offset: 0x5A7932C VA: 0x5A7932C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HightlightEventPlayInfoData // TypeDefIndex: 13302
{

	// Fields
	public uint event_type; // 0x10
	public uint play_cnt; // 0x14
	public uint complete_cnt; // 0x18

	// Methods

	// RVA: 0x5A79334 Offset: 0x5A79334 VA: 0x5A79334
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReplayVideoInfo // TypeDefIndex: 13303
{

	// Fields
	public int video_type; // 0x10
	public int total_time; // 0x14
	public int video_time; // 0x18
	public int stop_reason; // 0x1C

	// Methods

	// RVA: 0x5A7933C Offset: 0x5A7933C VA: 0x5A7933C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeReplayPlayInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13304
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public uint group_mode; // 0x28
	public uint map_id; // 0x2C
	public ulong match_id; // 0x30
	public int channel; // 0x38
	public uint play_type; // 0x3C
	public uint view_time; // 0x40
	public uint total_time; // 0x44
	public bool is_clicked_speed_playback; // 0x48
	public bool is_cancel_music; // 0x49
	public List<uint> total_highlight_event_list; // 0x50
	public List<uint> play_highlight_event_list; // 0x58
	public List<EventLogger.HightlightEventPlayInfoData> highlight_event_play_info; // 0x60
	public List<EventLogger.ReplayVideoInfo> video_info; // 0x68
	public bool is_video_met; // 0x70
	public bool is_auto_video; // 0x71

	// Methods

	// RVA: 0x5A79344 Offset: 0x5A79344 VA: 0x5A79344
	public void SetHighlightEvent(List<ReplayHighlightEvent> evtList) { }

	// RVA: 0x5A7959C Offset: 0x5A7959C VA: 0x5A7959C
	public void SetPlayHighlightEvent(HashSet<uint> evtList) { }

	// RVA: 0x5A797A8 Offset: 0x5A797A8 VA: 0x5A797A8
	public void AddVideoInfo(EventLogger.ReplayVideoInfo videoInfo) { }

	// RVA: 0x5A798B0 Offset: 0x5A798B0 VA: 0x5A798B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeHighLightFilterSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13305
{

	// Fields
	public uint event_id; // 0x20
	public ulong match_id; // 0x28
	public bool if_check; // 0x30

	// Methods

	// RVA: 0x5A79A54 Offset: 0x5A79A54 VA: 0x5A79A54
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCupLobbyResult : EventLogger.EventLoggerBase // TypeDefIndex: 13306
{

	// Fields
	public ulong match_id; // 0x20
	public bool if_show; // 0x28
	public bool is_draw; // 0x29

	// Methods

	// RVA: 0x5A79A5C Offset: 0x5A79A5C VA: 0x5A79A5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCDNTransferTrafficMonitor : EventLogger.EventLoggerBase // TypeDefIndex: 13307
{

	// Fields
	public uint type; // 0x20
	public ulong transfer_size; // 0x28
	public uint transfer_time; // 0x30

	// Methods

	// RVA: 0x5A79A64 Offset: 0x5A79A64 VA: 0x5A79A64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeWorkshopSceneEdit : EventLogger.EventLoggerBase // TypeDefIndex: 13314
{

	// Fields
	public uint scene_edit_time; // 0x20
	public uint close_shelf_cnt; // 0x24
	public uint close_shelf_time; // 0x28
	public uint change_camera_cnt; // 0x2C
	public uint free_camera_time; // 0x30
	public uint adjust_floor_up_times; // 0x34
	public uint adjust_floor_down_times; // 0x38
	public float adjust_floor_max_height; // 0x3C
	public uint top_view_time; // 0x40
	public uint top_view_cnt; // 0x44
	public uint max_grouped_cnt; // 0x48
	public uint slot_id; // 0x4C
	public string workshop_code; // 0x50
	public uint game_mode; // 0x58
	public uint debug_time; // 0x5C
	public uint debug_cnt; // 0x60
	public uint save_cnt; // 0x64
	public uint intersection_edit_time; // 0x68
	public List<EventLogger.EventTypeWorkshopSceneEdit.SaveErrorInfo> save_error_infos; // 0x70
	public uint click_console_cnt; // 0x78
	public uint click_console_link_cnt; // 0x7C
	public bool is_new_created; // 0x80
	public bool is_change_items; // 0x81
	public bool is_click_setting; // 0x82
	public bool is_click_mode_setting; // 0x83
	public bool is_enter_eca_edit; // 0x84
	public int eca_edit_time; // 0x88
	public bool is_enter_ui_edit; // 0x8C
	public int ui_edit_time; // 0x90
	public List<EventLogger.EventTypeWorkshopSceneEdit.ExportBlockInfo> export_block_infos; // 0x98
	public List<EventLogger.EventTypeWorkshopSceneEdit.ImportBlockInfo> import_block_infos; // 0xA0
	public uint custom_game_mode; // 0xA8
	public string original_workshop_code; // 0xB0
	public int edit_mode_when_enter; // 0xB8
	public int edit_mode_when_exit; // 0xBC
	public int edit_mode_switch_cnt; // 0xC0
	public int crosshair_edit_time; // 0xC4
	public int pointdrag_edit_time; // 0xC8
	public uint map_id; // 0xCC
	public uint map_area_id; // 0xD0
	public int move_edit_cnt; // 0xD4
	public int zoom_edit_cnt; // 0xD8
	public int rotate_edit_cnt; // 0xDC
	public int copy_btn_cnt; // 0xE0
	public int multi_choose_btn_cnt; // 0xE4
	public int combine_btn_cnt; // 0xE8
	public int uncombine_btn_cnt; // 0xEC
	public int axis_mode_edit_time; // 0xF0
	public int text_display_edit_time; // 0xF4
	public int grid_mode_edit_time; // 0xF8
	public int shelf_item_detail_btn_cnt; // 0xFC
	public int select_mode_btn_cnt; // 0x100
	public int axis_mode_btn_cnt; // 0x104
	public int text_display_btn_cnt; // 0x108
	public int grid_mode_btn_cnt; // 0x10C
	public int mesh_granularity_btn_cnt; // 0x110
	public int team_invite_btn_cnt; // 0x114
	public int free_layout_btn_cnt; // 0x118
	public int combine_mode_btn_cnt; // 0x11C
	public int clear_objects_btn_cnt; // 0x120
	public int team_num_btn_cnt; // 0x124
	public int team_member_btn_cnt; // 0x128
	public int round_num_btn_cnt; // 0x12C
	public int preparation_time_btn_cnt; // 0x130
	public int match_time_btn_cnt; // 0x134
	public int max_hp_btn_cnt; // 0x138
	public int move_speed_btn_cnt; // 0x13C
	public int unlimited_icewalls_btn_cnt; // 0x140
	public int unlimited_ammo_btn_cnt; // 0x144
	public int unlimited_throwables_btn_cnt; // 0x148
	public int passive_skills_btn_cnt; // 0x14C
	public int active_skills_btn_cnt; // 0x150
	public int pet_skills_btn_cnt; // 0x154
	public int more_setting_btn_cnt; // 0x158
	public uint resource_manager_usage_time; // 0x15C
	public uint pre_auto_save_setting; // 0x160
	public uint cur_auto_save_setting; // 0x164
	public uint auto_save_succes_cnt; // 0x168
	public uint auto_save_fail_cnt; // 0x16C
	public uint timeline_asset_cnt; // 0x170
	public List<EventLogger.EventTypeWorkshopSceneEdit.TimelineTrackInfo> timeline_track_info; // 0x178
	public uint timeline_track_edit_time; // 0x180
	public uint timeline_scene_edit_time; // 0x184
	public uint timeline_asset_avg_duration; // 0x188
	public bool is_halfway_join_enabled; // 0x18C
	public List<uint> timeline_switch_camera_track_cnt; // 0x190
	public uint timeline_camera_track_fpv_edit_time; // 0x198
	public uint timeline_camera_track_normal_edit_time; // 0x19C
	public List<EventLogger.EventTypeWorkshopSceneEdit.TimelineAnimationTrackInfo> timeline_animation_track_info; // 0x1A0
	public List<EventLogger.EventTypeWorkshopSceneEdit.TimelineAudioTrackInfo> timeline_audio_track_info; // 0x1A8
	public uint timeline_event_track_send_cnt; // 0x1B0
	public uint timeline_audience_pers_btn_cnt; // 0x1B4

	// Methods

	// RVA: 0x5A79A6C Offset: 0x5A79A6C VA: 0x5A79A6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SaveErrorInfo // TypeDefIndex: 13308
{

	// Fields
	public uint error_type; // 0x10
	public uint cnt; // 0x14

	// Methods

	// RVA: 0x5A79BF4 Offset: 0x5A79BF4 VA: 0x5A79BF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExportBlockInfo // TypeDefIndex: 13309
{

	// Fields
	public string export_id; // 0x10
	public uint block_cnt; // 0x18

	// Methods

	// RVA: 0x5A79BFC Offset: 0x5A79BFC VA: 0x5A79BFC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ImportBlockInfo // TypeDefIndex: 13310
{

	// Fields
	public string import_id; // 0x10
	public uint block_cnt; // 0x18
	public int result; // 0x1C

	// Methods

	// RVA: 0x5A79C04 Offset: 0x5A79C04 VA: 0x5A79C04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TimelineTrackInfo // TypeDefIndex: 13311
{

	// Fields
	public string parent_track_type; // 0x10
	public string child_track_type; // 0x18
	public uint track_count; // 0x20

	// Methods

	// RVA: 0x5A79C0C Offset: 0x5A79C0C VA: 0x5A79C0C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TimelineAnimationTrackInfo // TypeDefIndex: 13312
{

	// Fields
	public string resource_id; // 0x10
	public uint resource_cnt; // 0x18

	// Methods

	// RVA: 0x5A79C14 Offset: 0x5A79C14 VA: 0x5A79C14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TimelineAudioTrackInfo // TypeDefIndex: 13313
{

	// Fields
	public string resource_id; // 0x10
	public uint resource_cnt; // 0x18

	// Methods

	// RVA: 0x5A79C1C Offset: 0x5A79C1C VA: 0x5A79C1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCRequestGameDataURL : EventLogger.EventLoggerBase // TypeDefIndex: 13315
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public string workshop_code; // 0x28
	public ulong match_id; // 0x30
	public bool is_ingame_join; // 0x38
	public int memory; // 0x3C
	public long inner_avail_storage; // 0x40
	public uint quality; // 0x48
	public int retry_times; // 0x4C
	public int request_result; // 0x50
	public ulong pre_match_id; // 0x58
	public string pre_workshop_code; // 0x60

	// Methods

	// RVA: 0x5A79C24 Offset: 0x5A79C24 VA: 0x5A79C24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCLoadingGameDataDownload : EventLogger.EventLoggerBase, IEventContext // TypeDefIndex: 13318
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public string workshop_code; // 0x28
	public ulong match_id; // 0x30
	public bool is_ingame_join; // 0x38
	public bool is_ingame_join_allowed; // 0x39
	public bool is_ingame_join_time_limit; // 0x3A
	public int ingame_join_time_limit; // 0x3C
	public bool is_ingame_join_num_limit; // 0x40
	public int ingame_join_num_limit; // 0x44
	public int memory; // 0x48
	public long inner_avail_storage; // 0x50
	public uint quality; // 0x58
	public int retry_times; // 0x5C
	public ulong downloaded_size; // 0x60
	public bool is_client_cache; // 0x68
	public int downloaded_result; // 0x6C
	public int timeout_errorcode; // 0x70
	public ulong pre_match_id; // 0x78
	public string pre_workshop_code; // 0x80

	// Methods

	// RVA: 0x5A79C2C Offset: 0x5A79C2C VA: 0x5A79C2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DownloadResult // TypeDefIndex: 13316
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCLoadingGameDataDownload.DownloadResult Success = 0;
	public const EventLogger.EventTypeUGCLoadingGameDataDownload.DownloadResult LackOfStorage = 1;
	public const EventLogger.EventTypeUGCLoadingGameDataDownload.DownloadResult NetworkError = 2;
	public const EventLogger.EventTypeUGCLoadingGameDataDownload.DownloadResult Timeout = 3;
	public const EventLogger.EventTypeUGCLoadingGameDataDownload.DownloadResult ForceEnded = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TimeoutErrorCode // TypeDefIndex: 13317
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCLoadingGameDataDownload.TimeoutErrorCode Total = 0;
	public const EventLogger.EventTypeUGCLoadingGameDataDownload.TimeoutErrorCode Connection = 1;
	public const EventLogger.EventTypeUGCLoadingGameDataDownload.TimeoutErrorCode Progress = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCLoadingResDownload : EventLogger.EventLoggerBase // TypeDefIndex: 13320
{

	// Fields
	public uint match_mode; // 0x20
	public uint game_mode; // 0x24
	public string workshop_code; // 0x28
	public ulong match_id; // 0x30
	public bool is_ingame_join; // 0x38
	public bool is_ingame_join_allowed; // 0x39
	public bool is_ingame_join_time_limit; // 0x3A
	public int ingame_join_time_limit; // 0x3C
	public bool is_ingame_join_num_limit; // 0x40
	public int ingame_join_num_limit; // 0x44
	public int memory; // 0x48
	public long inner_avail_storage; // 0x50
	public uint quality; // 0x58
	public int res_size; // 0x5C
	public uint downloaded_result; // 0x60
	public ulong pre_match_id; // 0x68
	public string pre_workshop_code; // 0x70

	// Methods

	// RVA: 0x5A79C34 Offset: 0x5A79C34 VA: 0x5A79C34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DownloadResult // TypeDefIndex: 13319
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCLoadingResDownload.DownloadResult Success = 0;
	public const EventLogger.EventTypeUGCLoadingResDownload.DownloadResult LackOfStorage = 1;
	public const EventLogger.EventTypeUGCLoadingResDownload.DownloadResult Other = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCEnterLoadingSummary : EventLogger.EventLoggerBase // TypeDefIndex: 13323
{

	// Fields
	private const int FAILED = 0;
	private const int SUCCEEDED = 1;
	public ulong match_id; // 0x20
	public string workshop_code; // 0x28
	public string short_workshop_code; // 0x30
	public int bg_source; // 0x38
	public int loading_bg_success; // 0x3C
	public int tips_source; // 0x40
	public int loading_tips_success; // 0x44
	public int initial_tip_index; // 0x48
	public int tip_pool_size; // 0x4C
	public int tip_switch_count; // 0x50
	public int loading_duration_sec; // 0x54
	public int loading_result; // 0x58
	public bool is_cl_source_newbie_flow; // 0x5C
	private EventLogger.EventTypeUGCEnterLoadingSummary.ESource m_ExpectedBgSource; // 0x60
	private bool m_BgDisplayed; // 0x64

	// Methods

	// RVA: 0x5A79C3C Offset: 0x5A79C3C VA: 0x5A79C3C
	public static EventLogger.EventTypeUGCEnterLoadingSummary Begin(string longShareCode, string shareCode, bool isCLSourceNewbieFlow) { }

	// RVA: 0x5A79DA0 Offset: 0x5A79DA0 VA: 0x5A79DA0
	public void RecordTips(EventLogger.EventTypeUGCEnterLoadingSummary.ESource expectedSource, EventLogger.EventTypeUGCEnterLoadingSummary.ESource actualSource, int tipIndex, int tipCount) { }

	// RVA: 0x5A79E40 Offset: 0x5A79E40 VA: 0x5A79E40
	public void ExpectBg(EventLogger.EventTypeUGCEnterLoadingSummary.ESource source) { }

	// RVA: 0x5A79EA0 Offset: 0x5A79EA0 VA: 0x5A79EA0
	public void MarkBgDisplayed() { }

	// RVA: 0x5A79EFC Offset: 0x5A79EFC VA: 0x5A79EFC
	public void MarkTipSwitched() { }

	// RVA: 0x5A79F5C Offset: 0x5A79F5C VA: 0x5A79F5C
	public void Send(bool isSuccess, int loadingDurationSec) { }

	// RVA: 0x5A7A10C Offset: 0x5A7A10C VA: 0x5A7A10C
	private void FillBgResult() { }

	// RVA: 0x5A79D98 Offset: 0x5A79D98 VA: 0x5A79D98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESource // TypeDefIndex: 13321
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCEnterLoadingSummary.ESource None = 0;
	public const EventLogger.EventTypeUGCEnterLoadingSummary.ESource Default = 1;
	public const EventLogger.EventTypeUGCEnterLoadingSummary.ESource Custom = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EResult // TypeDefIndex: 13322
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCEnterLoadingSummary.EResult Success = 1;
	public const EventLogger.EventTypeUGCEnterLoadingSummary.EResult Fail = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCCLSourceNewbieMapFetchResult : EventLogger.EventLoggerBase // TypeDefIndex: 13326
{

	// Fields
	public string workshop_code; // 0x20
	public int fetch_result; // 0x28
	public int fail_reason; // 0x2C

	// Methods

	// RVA: 0x5A7A18C Offset: 0x5A7A18C VA: 0x5A7A18C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EResult // TypeDefIndex: 13324
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCCLSourceNewbieMapFetchResult.EResult Success = 1;
	public const EventLogger.EventTypeUGCCLSourceNewbieMapFetchResult.EResult Fail = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFailReason // TypeDefIndex: 13325
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCCLSourceNewbieMapFetchResult.EFailReason None = 0;
	public const EventLogger.EventTypeUGCCLSourceNewbieMapFetchResult.EFailReason MissingWorkshopCode = 1;
	public const EventLogger.EventTypeUGCCLSourceNewbieMapFetchResult.EFailReason RequestFailed = 2;
	public const EventLogger.EventTypeUGCCLSourceNewbieMapFetchResult.EFailReason MapNotFound = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCCLSourceNewbieResDownloadStatus : EventLogger.EventLoggerBase // TypeDefIndex: 13329
{

	// Fields
	public string workshop_code; // 0x20
	public int download_status; // 0x28
	public int fail_reason; // 0x2C
	public int duration; // 0x30
	public int attempt_cnt; // 0x34

	// Methods

	// RVA: 0x5A7A1F0 Offset: 0x5A7A1F0 VA: 0x5A7A1F0
	public static EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason ToFailReason(ResErrorCode error) { }

	// RVA: 0x5A7A26C Offset: 0x5A7A26C VA: 0x5A7A26C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EStatus // TypeDefIndex: 13327
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EStatus Complete = 1;
	public const EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EStatus Fail = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFailReason // TypeDefIndex: 13328
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason None = 0;
	public const EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason DownloadFailed = 1;
	public const EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason InsufficientStorage = 2;
	public const EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason TimeOut = 3;
	public const EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason FileBroken = 4;
	public const EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason Other = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCCLSourceNewbieFlowFailAction : EventLogger.EventLoggerBase // TypeDefIndex: 13334
{

	// Fields
	public string workshop_code; // 0x20
	public int fail_stage; // 0x28
	public int fail_reason; // 0x2C
	public int action; // 0x30
	public int action_type; // 0x34

	// Methods

	// RVA: 0x5A7A2D0 Offset: 0x5A7A2D0 VA: 0x5A7A2D0
	public static EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason FromResDownloadFailReason(EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason failReason) { }

	// RVA: 0x5A7A330 Offset: 0x5A7A330 VA: 0x5A7A330
	public static EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason FromEnterGameFailedType(LNNELAFKAAI failedType) { }

	// RVA: 0x5A7A3A0 Offset: 0x5A7A3A0 VA: 0x5A7A3A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFailStage // TypeDefIndex: 13330
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailStage ResDownload = 1;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailStage EnterGame = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFailReason // TypeDefIndex: 13331
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason None = 0;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason DownloadFailed = 1;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason InsufficientStorage = 2;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason TimeOut = 3;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason FileBroken = 4;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason DownloadOther = 5;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason SelfResNotReady = 11;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason OtherResNotReady = 12;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EFailReason EnterGameOther = 19;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAction // TypeDefIndex: 13332
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EAction None = 0;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EAction SkipFlow = 1;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EAction RetryDownload = 2;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EAction ReturnToLobby = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EActionType // TypeDefIndex: 13333
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EActionType Manual = 1;
	public const EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EActionType Auto = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCCustomModeMapContent : EventLogger.EventLoggerBase // TypeDefIndex: 13340
{

	// Fields
	public uint slot_id; // 0x20
	public string workshop_code; // 0x28
	public uint map_id; // 0x30
	public uint game_mode; // 0x34
	public uint custom_game_mode; // 0x38
	public readonly List<EventLogger.EventTypeUGCCustomModeMapContent.GraphInfo> graph_infos; // 0x40
	public readonly List<EventLogger.EventTypeUGCCustomModeMapContent.BlockInfo> block_infos; // 0x48
	public readonly List<EventLogger.EventTypeUGCCustomModeMapContent.HudInfo> hud_infos; // 0x50
	public readonly List<EventLogger.EventTypeUGCCustomModeMapContent.ResourceInfo> resource_infos; // 0x58
	public bool is_eco_on; // 0x60

	// Methods

	// RVA: 0x5A7A404 Offset: 0x5A7A404 VA: 0x5A7A404
	public void AddResourceInfo(EventLogger.EventTypeUGCCustomModeMapContent.ResourceInfo info) { }

	// RVA: 0x5A7A5C8 Offset: 0x5A7A5C8 VA: 0x5A7A5C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GraphInfo // TypeDefIndex: 13335
{

	// Fields
	public long entity_type; // 0x10
	public string entity_id; // 0x18
	public string graph_id; // 0x20

	// Methods

	// RVA: 0x5A7A750 Offset: 0x5A7A750 VA: 0x5A7A750
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BlockInfo // TypeDefIndex: 13336
{

	// Fields
	public int block_id; // 0x10
	public int block_cnt; // 0x14
	public string graph_id; // 0x18

	// Methods

	// RVA: 0x5A7A758 Offset: 0x5A7A758 VA: 0x5A7A758
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HudInfo // TypeDefIndex: 13337
{

	// Fields
	public uint hud_id; // 0x10
	public bool is_bind_graph; // 0x14
	public uint image_control_cnt; // 0x18
	public uint text_control_cnt; // 0x1C
	public uint button_control_cnt; // 0x20

	// Methods

	// RVA: 0x5A7A760 Offset: 0x5A7A760 VA: 0x5A7A760
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ResourceType // TypeDefIndex: 13338
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCCustomModeMapContent.ResourceType vfx = 1;
	public const EventLogger.EventTypeUGCCustomModeMapContent.ResourceType audio = 2;
	public const EventLogger.EventTypeUGCCustomModeMapContent.ResourceType icon = 3;
	public const EventLogger.EventTypeUGCCustomModeMapContent.ResourceType item = 4;
	public const EventLogger.EventTypeUGCCustomModeMapContent.ResourceType ugcObject = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ResourceInfo // TypeDefIndex: 13339
{

	// Fields
	public uint resource_type; // 0x10
	public string resource_id; // 0x18
	public uint resource_cnt; // 0x20

	// Methods

	// RVA: 0x5A7A768 Offset: 0x5A7A768 VA: 0x5A7A768
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypePermanentValueToWeaponSkin : EventLogger.EventLoggerBase // TypeDefIndex: 13341
{

	// Fields
	public uint weapon_skin_id; // 0x20
	public uint cur_permanent_value; // 0x24
	public uint acc_permanent_value; // 0x28

	// Methods

	// RVA: 0x5A7A7CC Offset: 0x5A7A7CC VA: 0x5A7A7CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MatchMakingPlaceEnum // TypeDefIndex: 13342
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.MatchMakingPlaceEnum None = 0;
	public const EventLogger.MatchMakingPlaceEnum Lobby = 1;
	public const EventLogger.MatchMakingPlaceEnum SocialArea = 2;
	public const EventLogger.MatchMakingPlaceEnum TrainingArea = 3;
	public const EventLogger.MatchMakingPlaceEnum QuickMatch = 4;
	public const EventLogger.MatchMakingPlaceEnum LobbySocialArea = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CPUFreqRecordType // TypeDefIndex: 13343
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.CPUFreqRecordType ENTERGAME = 0;
	public const EventLogger.CPUFreqRecordType LOCALPLAYERDEAD = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventCPUFreq : EventLogger.EventLoggerBase // TypeDefIndex: 13344
{

	// Fields
	public string device_model; // 0x20
	public bool is_under_clock; // 0x28
	public int cpu_index; // 0x2C
	public List<long> cpu_start_clock; // 0x30
	public List<long> cpu_end_clock; // 0x38

	// Methods

	// RVA: 0x5A7A7D4 Offset: 0x5A7A7D4 VA: 0x5A7A7D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventCPUFreq_RuntimeData // TypeDefIndex: 13345
{

	// Fields
	public static bool EnableLogCPU0or4; // 0x0
	public static readonly int MaxSampleCPUNum; // 0x4
	public static readonly int BigLittleCoreTestNum; // 0x8
	public static readonly int CPUFreqSampleTimes; // 0xC
	public static readonly int CPUFreqSampleIntervalFrames; // 0x10
	public static readonly float FirstSampleDelaySec; // 0x14
	public EventLogger.CPUFreqRecordType RecordType; // 0x10
	public bool Recording; // 0x14
	public bool IsUnderClock; // 0x15
	public int LeftWaitingTimes; // 0x18
	public int SampledCpuNum; // 0x1C
	public List<int> CpuIndices; // 0x20
	public List<List<List<long>>> CpuFrequencies; // 0x28
	public List<List<long>> CurSampleFreq; // 0x30
	public List<uint> DelayCallSampleIDs; // 0x38

	// Methods

	// RVA: 0x5A7A7DC Offset: 0x5A7A7DC VA: 0x5A7A7DC
	public void .ctor() { }

	// RVA: 0x5A7A7E4 Offset: 0x5A7A7E4 VA: 0x5A7A7E4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeScreenRecordSaveStats : EventLogger.EventLoggerBase // TypeDefIndex: 13346
{

	// Fields
	public bool if_success; // 0x20
	public uint match_mode; // 0x24
	public uint game_mode; // 0x28
	public uint group_mode; // 0x2C
	public int video_time; // 0x30
	public int type; // 0x34

	// Methods

	// RVA: 0x5A7A848 Offset: 0x5A7A848 VA: 0x5A7A848
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeScreenRecordSetting : EventLogger.EventLoggerBase // TypeDefIndex: 13347
{

	// Fields
	public bool if_available; // 0x20
	public bool if_replay_voice; // 0x21
	public bool if_gameplay_screen_record; // 0x22
	public bool if_system_screen_record; // 0x23
	public int type; // 0x24

	// Methods

	// RVA: 0x5A7A850 Offset: 0x5A7A850 VA: 0x5A7A850
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeHighPingPopUp : EventLogger.EventLoggerBase // TypeDefIndex: 13348
{

	// Fields
	public int group_mode; // 0x20
	public uint choice; // 0x24

	// Methods

	// RVA: 0x5A7A858 Offset: 0x5A7A858 VA: 0x5A7A858
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeScreenRecordDeleteStats : EventLogger.EventLoggerBase // TypeDefIndex: 13349
{

	// Fields
	public int video_time; // 0x20
	public int type; // 0x24

	// Methods

	// RVA: 0x5A7A860 Offset: 0x5A7A860 VA: 0x5A7A860
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeItemExposed : EventLogger.EventLoggerBase // TypeDefIndex: 13350
{

	// Fields
	public string first_tab; // 0x20
	public List<EventLogger.ExposedItem> items; // 0x28

	// Methods

	// RVA: 0x5A7A868 Offset: 0x5A7A868 VA: 0x5A7A868
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExposedItem // TypeDefIndex: 13351
{

	// Fields
	public uint item_id; // 0x10
	public uint cnt; // 0x14

	// Methods

	// RVA: 0x5A7A870 Offset: 0x5A7A870 VA: 0x5A7A870
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FPSData // TypeDefIndex: 13352
{

	// Fields
	public int fps; // 0x10
	public int step; // 0x14
	public float fps_devi; // 0x18
	public uint fps_data_total_count; // 0x1C
	public uint fps_data_b10_count; // 0x20
	public uint fps_data_b10_conti_count; // 0x24
	public uint fps_data_b20_count; // 0x28
	public int jitter_count; // 0x2C
	public uint jank_count; // 0x30
	public uint big_jank_count; // 0x34
	public float max_jank_game_time; // 0x38
	public float max_jank_duration; // 0x3C
	public float stutter_percent; // 0x40

	// Methods

	// RVA: 0x5A7A878 Offset: 0x5A7A878 VA: 0x5A7A878
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChooseBRTriggerScene // TypeDefIndex: 13353
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ChooseBRTriggerScene None = 0;
	public const EventLogger.ChooseBRTriggerScene Login = 1;
	public const EventLogger.ChooseBRTriggerScene InGame = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AntiAddictionBanTriggerScene // TypeDefIndex: 13354
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.AntiAddictionBanTriggerScene None = 0;
	public const EventLogger.AntiAddictionBanTriggerScene TimeLimit = 1;
	public const EventLogger.AntiAddictionBanTriggerScene PayLimit = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMinorChatReport : EventLogger.EventLoggerBase // TypeDefIndex: 13355
{

	// Fields
	public string nickname; // 0x20
	public int chat_type; // 0x28
	public List<EventLogger.AdultAccounts> adult_accounts; // 0x30

	// Methods

	// RVA: 0x5A7A880 Offset: 0x5A7A880 VA: 0x5A7A880
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AdultAccounts // TypeDefIndex: 13356
{

	// Fields
	public ulong adult_account_id; // 0x10
	public string adult_account_nickname; // 0x18
	public int channel_type; // 0x20
	public ulong time; // 0x28

	// Methods

	// RVA: 0x5A7A960 Offset: 0x5A7A960 VA: 0x5A7A960
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MinorChatType // TypeDefIndex: 13357
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.MinorChatType Text = 1;
	public const EventLogger.MinorChatType Voice = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCCustom : EventLogger.EventLoggerBase // TypeDefIndex: 13358
{

	// Fields
	public ulong match_id; // 0x20
	public uint round_id; // 0x28
	public uint match_mode; // 0x2C
	public uint game_mode; // 0x30
	public uint group_mode; // 0x34
	public uint custom_game_mode; // 0x38
	public uint map_id; // 0x3C
	public string workshop_code; // 0x40
	public string custom_infos; // 0x48

	// Methods

	// RVA: 0x5A7A968 Offset: 0x5A7A968 VA: 0x5A7A968
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCCreativeModeRoundStatsClient : EventLogger.EventLoggerBase // TypeDefIndex: 13359
{

	// Fields
	public ulong match_id; // 0x20
	public uint round_id; // 0x28
	public uint match_mode; // 0x2C
	public uint game_mode; // 0x30
	public uint group_mode; // 0x34
	public uint custom_game_mode; // 0x38
	public uint map_id; // 0x3C
	public string workshop_code; // 0x40
	public string custom_infos; // 0x48

	// Methods

	// RVA: 0x5A7A9DC Offset: 0x5A7A9DC VA: 0x5A7A9DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMetropolisChatSummary : EventLogger.EventLoggerBase // TypeDefIndex: 13360
{

	// Fields
	public ulong match_id; // 0x20
	public uint map_id; // 0x28
	public uint level; // 0x2C
	public uint match_mode; // 0x30
	public uint game_mode; // 0x34
	public uint group_mode; // 0x38
	public ulong group_id; // 0x40
	public uint chat_click_cnt; // 0x48
	public uint police_word_message_cnt; // 0x4C
	public uint criminal_word_message_cnt; // 0x50
	public uint word_channel_shield_cnt; // 0x54
	public uint word_channel_status; // 0x58
	public uint police_message_cnt; // 0x5C
	public uint police_channel_shield_cnt; // 0x60
	public uint police_channel_status; // 0x64
	public uint criminal_message_cnt; // 0x68
	public uint criminal_channel_shield_cnt; // 0x6C
	public uint criminal_channel_status; // 0x70

	// Methods

	// RVA: 0x5A7AA50 Offset: 0x5A7AA50 VA: 0x5A7AA50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CustomRoomVoiceStats // TypeDefIndex: 13361
{

	// Fields
	public uint team_channel_sec; // 0x10
	public uint room_channel_sec; // 0x14
	public List<uint> switch_channel_room_num; // 0x18

	// Methods

	// RVA: 0x5A7AA58 Offset: 0x5A7AA58 VA: 0x5A7AA58
	public void .ctor() { }

	// RVA: 0x5A7AAE4 Offset: 0x5A7AAE4 VA: 0x5A7AAE4
	public void Reset() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventVoiceTimeRecord // TypeDefIndex: 13362
{

	// Fields
	private bool speaking; // 0x10
	private uint speak_on_time; // 0x14
	private ulong speak_start_time; // 0x18
	private bool micing; // 0x20
	private uint mic_on_time; // 0x24
	private ulong mic_start_time; // 0x28

	// Methods

	// RVA: 0x5A7AB70 Offset: 0x5A7AB70 VA: 0x5A7AB70
	public void StopRecord() { }

	// RVA: 0x5A7AD74 Offset: 0x5A7AD74 VA: 0x5A7AD74
	public uint GetMicTime() { }

	// RVA: 0x5A7ADCC Offset: 0x5A7ADCC VA: 0x5A7ADCC
	public uint GetVoiceOnTime() { }

	// RVA: 0x5A7AE24 Offset: 0x5A7AE24 VA: 0x5A7AE24
	public void MicrophoneChange(bool on) { }

	// RVA: 0x5A7AF14 Offset: 0x5A7AF14 VA: 0x5A7AF14
	public void SpeakerChange(bool on) { }

	// RVA: 0x5A7B004 Offset: 0x5A7B004 VA: 0x5A7B004
	public void InitRecordData() { }

	// RVA: 0x5A7B070 Offset: 0x5A7B070 VA: 0x5A7B070
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESocialHubPersonalInfoTriggerSource // TypeDefIndex: 13363
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ESocialHubPersonalInfoTriggerSource None = 0;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource SelectByClick = 1;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource SelectByAim = 2;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource SelectByDistance = 3;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource ActionTriggerFollowEmote = 101;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource ActionTriggerDuoEmote = 102;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource ActionTriggerCooperateEmote = 103;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource ActionTriggerSuperEmote = 104;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource ActionTriggerSeesawOccupied = 105;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource ActionTriggerFollowMoveEmote = 106;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource InteractionDancePool = 201;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource InteractionCarryPlayer = 202;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource InteractionDuoEmote = 203;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource InteractionCooperateEmote = 204;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource InteractionFollowEmote = 205;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource InteractionSuperEmote = 206;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource InteractionSeesaw = 207;
	public const EventLogger.ESocialHubPersonalInfoTriggerSource InteractionFollowMoveEmote = 208;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSocialHubPersonalInfoTrigger : EventLogger.EventLoggerBase // TypeDefIndex: 13365
{

	// Fields
	public ulong match_id; // 0x20
	public List<EventLogger.EventTypeSocialHubPersonalInfoTrigger.TriggerDetail> personal_info_trigger_detail; // 0x28
	public List<EventLogger.EventTypeSocialHubPersonalInfoTrigger.TriggerDetail> add_friend_trigger_detail; // 0x30
	public List<EventLogger.EventTypeSocialHubPersonalInfoTrigger.TriggerDetail> group_invite_trigger_detail; // 0x38

	// Methods

	// RVA: 0x5A7B078 Offset: 0x5A7B078 VA: 0x5A7B078
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TriggerDetail // TypeDefIndex: 13364
{

	// Fields
	public int trigger_source; // 0x10
	public int trigger_num; // 0x14
	public int click_num; // 0x18
	public List<ulong> trigger_account_list; // 0x20
	public List<ulong> click_account_list; // 0x28

	// Methods

	// RVA: 0x5A7B14C Offset: 0x5A7B14C VA: 0x5A7B14C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSocialHubSoftCloseChoice : EventLogger.EventLoggerBase // TypeDefIndex: 13366
{

	// Fields
	public ulong match_id; // 0x20
	public ulong next_match_id; // 0x28
	public bool is_active; // 0x30

	// Methods

	// RVA: 0x5A7B1FC Offset: 0x5A7B1FC VA: 0x5A7B1FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSocialHubOffline : EventLogger.EventLoggerBase // TypeDefIndex: 13367
{

	// Fields
	public ulong enter_ts; // 0x20
	public ulong exit_ts; // 0x28

	// Methods

	// RVA: 0x5A7B204 Offset: 0x5A7B204 VA: 0x5A7B204
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSocialHubLWWatch : EventLogger.EventLoggerBase // TypeDefIndex: 13368
{

	// Fields
	public ulong match_id; // 0x20
	public ulong start_ts; // 0x28
	public ulong end_ts; // 0x30
	public int watch_duration_times; // 0x38

	// Methods

	// RVA: 0x5A7B20C Offset: 0x5A7B20C VA: 0x5A7B20C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSocialHubMicVoiceTime : EventLogger.EventLoggerBase // TypeDefIndex: 13369
{

	// Fields
	public ulong match_id; // 0x20
	public bool is_switch; // 0x28
	public uint nearby_voice_time; // 0x2C
	public uint team_voice_time; // 0x30

	// Methods

	// RVA: 0x5A7B214 Offset: 0x5A7B214 VA: 0x5A7B214
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EventSocialHubMicVoiceTimeRecord // TypeDefIndex: 13370
{

	// Fields
	private EventLogger.EventVoiceTimeRecord m_NearbyVoiceTimeRecord; // 0x10
	private EventLogger.EventVoiceTimeRecord m_TeamVoiceTimeRecord; // 0x18
	private EGameVoiceListenMode m_LastValidMode; // 0x20
	private bool m_IsSwitch; // 0x24

	// Methods

	// RVA: 0x5A7B21C Offset: 0x5A7B21C VA: 0x5A7B21C
	public void MicrophoneChange(EGameVoiceListenMode mode) { }

	// RVA: 0x5A7B2C8 Offset: 0x5A7B2C8 VA: 0x5A7B2C8
	public void StopRecord() { }

	// RVA: 0x5A7B330 Offset: 0x5A7B330 VA: 0x5A7B330
	public uint GetNearbyVoiceTime() { }

	// RVA: 0x5A7B3B4 Offset: 0x5A7B3B4 VA: 0x5A7B3B4
	public uint GetTeamVoiceTime() { }

	// RVA: 0x5A7B438 Offset: 0x5A7B438 VA: 0x5A7B438
	public bool GetIsSwitch() { }

	// RVA: 0x5A7B490 Offset: 0x5A7B490 VA: 0x5A7B490
	public void InitRecordData() { }

	// RVA: 0x5A7B59C Offset: 0x5A7B59C VA: 0x5A7B59C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSocialIsland : EventLogger.EventLoggerBase // TypeDefIndex: 13371
{

	// Fields
	public ulong match_id; // 0x20
	public uint group_mode; // 0x28
	public uint voice_on_time; // 0x2C
	public uint use_mic_time; // 0x30
	public uint block_cnt; // 0x34
	public uint enter_time; // 0x38
	public ulong exit_time; // 0x40
	public uint chat_cnt; // 0x48
	public float vehicle_time; // 0x4C
	public byte use_portal_type; // 0x50

	// Methods

	// RVA: 0x5A7B638 Offset: 0x5A7B638 VA: 0x5A7B638
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSpecialModeDisplayClick : EventLogger.EventLoggerBase // TypeDefIndex: 13372
{

	// Fields
	public ulong match_id; // 0x20
	public EventLogger.EventTypScoreboardClick click; // 0x28

	// Methods

	// RVA: 0x5A7B640 Offset: 0x5A7B640 VA: 0x5A7B640
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypScoreboardClick // TypeDefIndex: 13373
{

	// Fields
	public uint scoreboard_entrance_click; // 0x10
	public uint scoreboard_region_click; // 0x14

	// Methods

	// RVA: 0x5A7B648 Offset: 0x5A7B648 VA: 0x5A7B648
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMicVoiceTime : EventLogger.EventLoggerBase // TypeDefIndex: 13374
{

	// Fields
	public ulong match_id; // 0x20
	public uint map_id; // 0x28
	public uint game_mode; // 0x2C
	public uint group_mode; // 0x30
	public uint match_mode; // 0x34
	public uint survival_time; // 0x38
	public bool voice_service_on; // 0x3C
	public bool is_offline; // 0x3D
	public uint mic_time; // 0x40
	public uint receiver_time; // 0x44
	public int is_choose_hold_talk_group; // 0x48
	public int is_choose_hold_talk_all; // 0x4C
	public uint use_hold_talk_cnt; // 0x50
	public uint low_volume_cnt; // 0x54

	// Methods

	// RVA: 0x5A7B650 Offset: 0x5A7B650 VA: 0x5A7B650
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CooperateEmoteAccountInfo // TypeDefIndex: 13375
{

	// Fields
	public ulong account_id; // 0x10
	public bool if_join_success; // 0x18

	// Methods

	// RVA: 0x5A7B658 Offset: 0x5A7B658 VA: 0x5A7B658
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMultiplayerEmotion : EventLogger.EventLoggerBase // TypeDefIndex: 13376
{

	// Fields
	public int emotion_id; // 0x20
	public int type; // 0x24
	public bool if_success; // 0x28
	public ulong beinvited_account_id; // 0x30
	public EventLogger.CooperateEmoteAccountInfo[] join_account_ids; // 0x38
	public string extra_info; // 0x40

	// Methods

	// RVA: 0x5A7B660 Offset: 0x5A7B660 VA: 0x5A7B660
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MultiplayerEmotionExtraInfo // TypeDefIndex: 13377
{

	// Fields
	public int join_cnt; // 0x10

	// Methods

	// RVA: 0x5A7B668 Offset: 0x5A7B668 VA: 0x5A7B668
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBundleBoxClick : EventLogger.EventLoggerBase // TypeDefIndex: 13378
{

	// Fields
	public uint[] item_id; // 0x20

	// Methods

	// RVA: 0x5A7B670 Offset: 0x5A7B670 VA: 0x5A7B670
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSpecialKill : EventLogger.EventLoggerBase // TypeDefIndex: 13379
{

	// Fields
	public ulong match_id; // 0x20
	public List<EventLogger.SpecialKillEffectInfo> special_kill; // 0x28

	// Methods

	// RVA: 0x5A7B678 Offset: 0x5A7B678 VA: 0x5A7B678
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SpecialKillEffectInfo // TypeDefIndex: 13380
{

	// Fields
	public uint id; // 0x10
	public uint kill_type; // 0x14
	public int cnt; // 0x18

	// Methods

	// RVA: 0x5A7B704 Offset: 0x5A7B704 VA: 0x5A7B704
	public void .ctor(uint i, uint k, int c) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeOTPBind : EventLogger.EventLoggerBase // TypeDefIndex: 13381
{

	// Fields
	public int bind_type; // 0x20
	public string bind_info; // 0x28
	public int oper_type; // 0x30

	// Methods

	// RVA: 0x5A7B744 Offset: 0x5A7B744 VA: 0x5A7B744
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeOTPUnbind : EventLogger.EventLoggerBase // TypeDefIndex: 13382
{

	// Fields
	public int bind_type; // 0x20
	public string bind_info; // 0x28
	public int oper_type; // 0x30

	// Methods

	// RVA: 0x5A7B74C Offset: 0x5A7B74C VA: 0x5A7B74C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeOTPChangeBind : EventLogger.EventLoggerBase // TypeDefIndex: 13383
{

	// Fields
	public int original_bind_type; // 0x20
	public string original_bind_info; // 0x28
	public int bind_type; // 0x30
	public string bind_info; // 0x38
	public int oper_type; // 0x40

	// Methods

	// RVA: 0x5A7B754 Offset: 0x5A7B754 VA: 0x5A7B754
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeOTPAccountRecovery : EventLogger.EventLoggerBase // TypeDefIndex: 13384
{

	// Fields
	public int bind_type; // 0x20

	// Methods

	// RVA: 0x5A7B75C Offset: 0x5A7B75C VA: 0x5A7B75C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMainPlatformChangeBind : EventLogger.EventLoggerBase // TypeDefIndex: 13385
{

	// Fields
	public string open_id; // 0x20
	public uint platform; // 0x28

	// Methods

	// RVA: 0x5A7B764 Offset: 0x5A7B764 VA: 0x5A7B764
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeHippoCrisisPreStart : EventLogger.EventLoggerBase // TypeDefIndex: 13387
{

	// Fields
	public List<EventLogger.EventTypeHippoCrisisPreStart.EquipmentInfo> equipment_info; // 0x20
	public List<int> recommend_equipment; // 0x28
	public bool is_equipment_met; // 0x30
	public List<int> reason; // 0x38

	// Methods

	// RVA: 0x5A7B76C Offset: 0x5A7B76C VA: 0x5A7B76C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EquipmentInfo // TypeDefIndex: 13386
{

	// Fields
	public uint id; // 0x10
	public uint count; // 0x14

	// Methods

	// RVA: 0x5A7B774 Offset: 0x5A7B774 VA: 0x5A7B774
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeBannedPlayerAppeal : EventLogger.EventLoggerBase // TypeDefIndex: 13388
{

	// Fields
	public int level; // 0x20
	public int ban_reason; // 0x24

	// Methods

	// RVA: 0x5A7B77C Offset: 0x5A7B77C VA: 0x5A7B77C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAddMatchMakingBlacklist : EventLogger.EventLoggerBase // TypeDefIndex: 13389
{

	// Fields
	public uint game_mode; // 0x20
	public uint match_mode; // 0x24
	public ulong match_id; // 0x28
	public ulong blacklisted_id; // 0x30
	public uint cur_blacklisted_num; // 0x38
	public bool is_replaced; // 0x3C
	public string blacklisted_start_time; // 0x40
	public string blacklisted_end_time; // 0x48

	// Methods

	// RVA: 0x5A7B784 Offset: 0x5A7B784 VA: 0x5A7B784
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeRemoveBlacklist : EventLogger.EventLoggerBase // TypeDefIndex: 13390
{

	// Fields
	public uint blacklisted_type; // 0x20
	public ulong[] blacklisted_ids; // 0x28
	public uint cur_blacklisted_num; // 0x30

	// Methods

	// RVA: 0x5A7B78C Offset: 0x5A7B78C VA: 0x5A7B78C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCGameDataDownloadOutGame : EventLogger.EventLoggerBase // TypeDefIndex: 13391
{

	// Fields
	public string[] workshop_codes; // 0x20
	public int[] download_sizes; // 0x28
	public uint download_time; // 0x30
	public int download_result; // 0x34

	// Methods

	// RVA: 0x5A7B794 Offset: 0x5A7B794 VA: 0x5A7B794
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCModePageResCheck : EventLogger.EventLoggerBase // TypeDefIndex: 13392
{

	// Fields
	public string[] workshop_codes; // 0x20
	public uint check_time; // 0x28

	// Methods

	// RVA: 0x5A7B79C Offset: 0x5A7B79C VA: 0x5A7B79C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCShowMapDownload : EventLogger.EventLoggerBase // TypeDefIndex: 13393
{

	// Fields
	public string workshop_code; // 0x20
	public float res_size; // 0x28
	public ulong ob_account_id; // 0x30

	// Methods

	// RVA: 0x5A7B7A4 Offset: 0x5A7B7A4 VA: 0x5A7B7A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSetGallery : EventLogger.EventLoggerBase // TypeDefIndex: 13395
{

	// Fields
	public EventLogger.EventTypeSetGallery.GalleryInfo[] gallery; // 0x20
	public bool use_drag; // 0x28
	public bool use_click; // 0x29

	// Methods

	// RVA: 0x5A7B7AC Offset: 0x5A7B7AC VA: 0x5A7B7AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GalleryInfo // TypeDefIndex: 13394
{

	// Fields
	public int info_type; // 0x10
	public string info_detail; // 0x18
	public int side; // 0x20
	public int pos_x; // 0x24
	public int pos_y; // 0x28

	// Methods

	// RVA: 0x5A7B7B4 Offset: 0x5A7B7B4 VA: 0x5A7B7B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandSearchUsageRecord : EventLogger.EventLoggerBase // TypeDefIndex: 13397
{

	// Fields
	public string search_query; // 0x20
	public int search_mode; // 0x28
	public EventLogger.EventTypeCraftlandSearchUsageRecord.SearchResult[] search_results; // 0x30

	// Methods

	// RVA: 0x5A7B7BC Offset: 0x5A7B7BC VA: 0x5A7B7BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SearchResult // TypeDefIndex: 13396
{

	// Fields
	public string workshop_code; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x5A7B7C4 Offset: 0x5A7B7C4 VA: 0x5A7B7C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandMapObjectUsage : EventLogger.EventLoggerBase // TypeDefIndex: 13400
{

	// Fields
	public string workshop_code; // 0x20
	public long map_update_ts; // 0x28
	public List<EventLogger.EventTypeCraftlandMapObjectUsage.AssetInfo> asset_info; // 0x30
	public List<EventLogger.EventTypeCraftlandMapObjectUsage.ItemInfo> item_info; // 0x38

	// Methods

	// RVA: 0x5A7B7CC Offset: 0x5A7B7CC VA: 0x5A7B7CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AssetInfo // TypeDefIndex: 13398
{

	// Fields
	public ulong resource_id; // 0x10
	public int version; // 0x18
	public uint count; // 0x1C

	// Methods

	// RVA: 0x5A7B8AC Offset: 0x5A7B8AC VA: 0x5A7B8AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemInfo // TypeDefIndex: 13399
{

	// Fields
	public uint item_id; // 0x10
	public uint cnt; // 0x14

	// Methods

	// RVA: 0x5A7B8B4 Offset: 0x5A7B8B4 VA: 0x5A7B8B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSocialMediaBindGoto : EventLogger.EventLoggerBase // TypeDefIndex: 13401
{

	// Fields
	public string social_media_type; // 0x20
	public string ip_region; // 0x28

	// Methods

	// RVA: 0x5A7B8BC Offset: 0x5A7B8BC VA: 0x5A7B8BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeSocialMediaBind : EventLogger.EventLoggerBase // TypeDefIndex: 13402
{

	// Fields
	public string social_media_type; // 0x20
	public int op_result; // 0x28
	public string ip_region; // 0x30

	// Methods

	// RVA: 0x5A7B8C4 Offset: 0x5A7B8C4 VA: 0x5A7B8C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum NativeDoneStages // TypeDefIndex: 13403
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.NativeDoneStages kCreateLog = 0;
	public const EventLogger.NativeDoneStages kUnityDeinitApplication = 1;
	public const EventLogger.NativeDoneStages kNotifyPlayerQuit = 2;
	public const EventLogger.NativeDoneStages kPreloadManagerStop = 3;
	public const EventLogger.NativeDoneStages kCleanupEngine = 4;
	public const EventLogger.NativeDoneStages kCleanupAllObjects = 5;
	public const EventLogger.NativeDoneStages kCleanupEngineGraphics = 6;
	public const EventLogger.NativeDoneStages kCleanupBatchDelete = 7;
	public const EventLogger.NativeDoneStages kShutdownJobThreads = 8;
	public const EventLogger.NativeDoneStages kCleanupPersistentManager = 9;
	public const EventLogger.NativeDoneStages kCleanupAsyncReadManager = 10;
	public const EventLogger.NativeDoneStages kCleanupIl2Cpp = 11;
	public const EventLogger.NativeDoneStages kUnityFinalDeinitApplication = 12;
	public const EventLogger.NativeDoneStages kRemoveLog = 13;
	public const EventLogger.NativeDoneStages kNativeDoneStagesMax = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeQuitTimeout : EventLogger.EventLoggerBase // TypeDefIndex: 13404
{

	// Fields
	public bool fail_creating_file; // 0x20
	public bool fail_reading_file; // 0x21
	public int invalid_stage_id; // 0x24
	public float deinit_application_begin; // 0x28
	public float deinit_application_end; // 0x2C
	public float notify_player_quit_begin; // 0x30
	public float notify_player_quit_end; // 0x34
	public float preload_manager_stop_begin; // 0x38
	public float preload_manager_stop_end; // 0x3C
	public float cleanup_engine_begin; // 0x40
	public float cleanup_engine_end; // 0x44
	public float cleanup_all_objects_begin; // 0x48
	public float cleanup_all_objects_end; // 0x4C
	public float cleanup_engine_graphics_begin; // 0x50
	public float cleanup_engine_graphics_end; // 0x54
	public float cleanup_batch_delete_begin; // 0x58
	public float cleanup_batch_delete_end; // 0x5C
	public float shutdown_job_threads_begin; // 0x60
	public float shutdown_job_threads_end; // 0x64
	public float cleanup_persistent_manager_begin; // 0x68
	public float cleanup_persistent_manager_end; // 0x6C
	public float cleanup_async_read_manager_begin; // 0x70
	public float cleanup_async_read_manager_end; // 0x74
	public float cleanup_il2cpp_begin; // 0x78
	public float cleanup_il2cpp_end; // 0x7C
	public float final_deinit_application_begin; // 0x80
	public float final_deinit_application_end; // 0x84

	// Methods

	// RVA: 0x5A7B8CC Offset: 0x5A7B8CC VA: 0x5A7B8CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCMapTranslationFail : EventLogger.EventLoggerBase // TypeDefIndex: 13405
{

	// Fields
	public string workshop_code; // 0x20
	public string lang; // 0x28

	// Methods

	// RVA: 0x5A7B8D4 Offset: 0x5A7B8D4 VA: 0x5A7B8D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAIAssistantFAQ : EventLogger.EventLoggerBase // TypeDefIndex: 13406
{

	// Fields
	public ulong match_id; // 0x20
	public uint game_mode; // 0x28
	public uint match_mode; // 0x2C
	public uint group_mode; // 0x30
	public bool is_ugc; // 0x34
	public uint scene_id; // 0x38
	public uint voice_input_cnt; // 0x3C
	public uint text_input_cnt; // 0x40

	// Methods

	// RVA: 0x5A7B8DC Offset: 0x5A7B8DC VA: 0x5A7B8DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeTargetTractionMission : EventLogger.EventLoggerBase // TypeDefIndex: 13407
{

	// Fields
	public uint game_mode; // 0x20
	public uint cur_rank; // 0x24
	public uint task_id; // 0x28
	public uint reason; // 0x2C

	// Methods

	// RVA: 0x5A7B8E4 Offset: 0x5A7B8E4 VA: 0x5A7B8E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TargetTractionMissionReasonType // TypeDefIndex: 13408
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.TargetTractionMissionReasonType None = 0;
	public const EventLogger.TargetTractionMissionReasonType Login = 1;
	public const EventLogger.TargetTractionMissionReasonType ReturnToLobby = 2;
	public const EventLogger.TargetTractionMissionReasonType LobbyNextMission = 3;
	public const EventLogger.TargetTractionMissionReasonType ChangeMode = 4;
	public const EventLogger.TargetTractionMissionReasonType Observer = 5;
	public const EventLogger.TargetTractionMissionReasonType Booyah = 6;
	public const EventLogger.TargetTractionMissionReasonType MatchResult = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCPlatformMapsExposure : EventLogger.EventLoggerBase // TypeDefIndex: 13410
{

	// Fields
	public List<EventLogger.EventTypeUGCPlatformMapsExposure.ExposureInfo> exposure_info; // 0x20

	// Methods

	// RVA: 0x5A7B8EC Offset: 0x5A7B8EC VA: 0x5A7B8EC
	public static void Record(UINavigationUtil.UINavigationFrom ui_from, string workshopCode, string from_info) { }

	// RVA: 0x5A7BF84 Offset: 0x5A7BF84 VA: 0x5A7BF84
	public static void RecordDuration(UINavigationUtil.UINavigationFrom ui_from, string workshopCode, string from_info, int exposureDurationMs) { }

	// RVA: 0x5A7B96C Offset: 0x5A7B96C VA: 0x5A7B96C
	private static void RecordInternal(UINavigationUtil.UINavigationFrom ui_from, string workshopCode, string from_info, int exposureDurationMs) { }

	// RVA: 0x5A7C034 Offset: 0x5A7C034 VA: 0x5A7C034
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExposureInfo // TypeDefIndex: 13409
{

	// Fields
	public string from; // 0x10
	public string from_info; // 0x18
	public string workshop_code; // 0x20
	public int exposure_cnt; // 0x28
	public List<int> exposure_durations_ms; // 0x30

	// Methods

	// RVA: 0x5A7C100 Offset: 0x5A7C100 VA: 0x5A7C100
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMicAccessPopUp : EventLogger.EventLoggerBase // TypeDefIndex: 13411
{

	// Fields
	public int choice; // 0x20

	// Methods

	// RVA: 0x5A7C108 Offset: 0x5A7C108 VA: 0x5A7C108
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCMonetizationTriggered : EventLogger.EventLoggerBase // TypeDefIndex: 13412
{

	// Fields
	public string workshop_code; // 0x20
	public ulong match_id; // 0x28
	public int iap_store_open_cnt; // 0x30
	public int purchase_ui_cnt; // 0x34
	public List<int> page_open_list; // 0x38

	// Methods

	// RVA: 0x5A7C110 Offset: 0x5A7C110 VA: 0x5A7C110
	public static void Record(string workshopCode, ulong matchId, bool isIapStoreOpen, bool isPurchaseUI, EUGCCommerceIAPLogInfo logInfo = 0) { }

	// RVA: 0x5A7C4AC Offset: 0x5A7C4AC VA: 0x5A7C4AC
	public static void Send() { }

	// RVA: 0x5A7C4A4 Offset: 0x5A7C4A4 VA: 0x5A7C4A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCDNDownloadInfo : EventLogger.EventLoggerBase // TypeDefIndex: 13414
{

	// Fields
	public string client_ip; // 0x20
	public List<EventLogger.EventTypeCDNDownloadInfo.EventTypeCDNDownloadInfoDetail> download_info; // 0x28

	// Methods

	// RVA: 0x5A7C5A8 Offset: 0x5A7C5A8 VA: 0x5A7C5A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCDNDownloadInfoDetail // TypeDefIndex: 13413
{

	// Fields
	public string url; // 0x10
	public uint download_time; // 0x18
	public int status_code; // 0x1C
	public int content_length; // 0x20

	// Methods

	// RVA: 0x5A7C5B0 Offset: 0x5A7C5B0 VA: 0x5A7C5B0
	public void .ctor(string textureUrl, uint downloadTime, int statusCode, int downloadTextureSize) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ENinthAnniversarySceneType // TypeDefIndex: 13415
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ENinthAnniversarySceneType Catapult = 1;
	public const EventLogger.ENinthAnniversarySceneType Seesaw = 2;
	public const EventLogger.ENinthAnniversarySceneType Chair = 3;
	public const EventLogger.ENinthAnniversarySceneType CameraZone = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ENinthAnniversaryInteractionType // TypeDefIndex: 13416
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ENinthAnniversaryInteractionType Use = 1;
	public const EventLogger.ENinthAnniversaryInteractionType FireOrJoin = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventType9AnniversarySceneInteraction : EventLogger.EventLoggerBase // TypeDefIndex: 13417
{

	// Fields
	public int online_status; // 0x20
	public ulong match_id; // 0x28
	public int scene_type; // 0x30
	public uint scene_id; // 0x34
	public int interaction_type; // 0x38

	// Methods

	// RVA: 0x5A7C60C Offset: 0x5A7C60C VA: 0x5A7C60C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventType9AnniversaryPrivilegeItemUse : EventLogger.EventLoggerBase // TypeDefIndex: 13419
{

	// Fields
	public List<EventLogger.EventType9AnniversaryPrivilegeItemUse.ItemClickInfo> item_click_info; // 0x20

	// Methods

	// RVA: 0x5A7C614 Offset: 0x5A7C614 VA: 0x5A7C614
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemClickInfo // TypeDefIndex: 13418
{

	// Fields
	public uint item_id; // 0x10
	public int click_cnt; // 0x14

	// Methods

	// RVA: 0x5A7C61C Offset: 0x5A7C61C VA: 0x5A7C61C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCPreloadTimeout : EventLogger.EventLoggerBase // TypeDefIndex: 13420
{

	// Fields
	public string workshop_code; // 0x20
	public string gameserver_ip; // 0x28
	public string proxyserver_ip; // 0x30
	public int gameserver_proxy_port; // 0x38
	public int preload_phase; // 0x3C
	public int preload_duration; // 0x40
	private static float m_StartTime; // 0x0

	// Methods

	// RVA: 0x5A7C624 Offset: 0x5A7C624 VA: 0x5A7C624
	public static void Start(string workshop_code) { }

	// RVA: 0x5A7C828 Offset: 0x5A7C828 VA: 0x5A7C828
	public static void End(string workshop_code, int phase = 0) { }

	// RVA: 0x5A7C7A4 Offset: 0x5A7C7A4 VA: 0x5A7C7A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCViewMapLeaderboard : EventLogger.EventLoggerBase // TypeDefIndex: 13421
{

	// Fields
	public string workshop_code; // 0x20
	public int request_type; // 0x28
	public int refresh_cnt; // 0x2C
	public uint swipe_lowest_rank; // 0x30

	// Methods

	// RVA: 0x5A7CC00 Offset: 0x5A7CC00 VA: 0x5A7CC00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InviteFriendTopupScene // TypeDefIndex: 13422
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.InviteFriendTopupScene MainPageInvite = 1;
	public const EventLogger.InviteFriendTopupScene ShareWorld = 2;
	public const EventLogger.InviteFriendTopupScene ShareClan = 3;
	public const EventLogger.InviteFriendTopupScene ShareFriend = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeInviteFriendTopup : EventLogger.EventLoggerBase // TypeDefIndex: 13423
{

	// Fields
	public ulong team_id; // 0x20
	public ulong leader_id; // 0x28
	public bool is_private; // 0x30
	public uint attribute; // 0x34
	public ulong invitee_id; // 0x38
	public int scene; // 0x40
	public int event_id; // 0x44

	// Methods

	// RVA: 0x5A7CC08 Offset: 0x5A7CC08 VA: 0x5A7CC08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeAIThreeDimItemGeneration : EventLogger.EventLoggerBase // TypeDefIndex: 13424
{

	// Fields
	public uint slot_id; // 0x20
	public string workshop_code; // 0x28
	public string input_text; // 0x30
	public List<ulong> output_item_ids; // 0x38
	public ulong target_item_id; // 0x40

	// Methods

	// RVA: 0x5A7CC10 Offset: 0x5A7CC10 VA: 0x5A7CC10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandBlockScriptTemplateSave : EventLogger.EventLoggerBase // TypeDefIndex: 13425
{

	// Fields
	public string template_uuid; // 0x20
	public string template_name; // 0x28
	public string template_description; // 0x30

	// Methods

	// RVA: 0x5A7CC18 Offset: 0x5A7CC18 VA: 0x5A7CC18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeCraftlandOperationLoadingDuration : EventLogger.EventLoggerBase // TypeDefIndex: 13430
{

	// Fields
	public uint slot_id; // 0x20
	public string workshop_code; // 0x28
	public int operation_type; // 0x30
	public List<EventLogger.EventTypeCraftlandOperationLoadingDuration.PhaseDuration> duration_details; // 0x38
	public ulong resource_statistics; // 0x40
	public uint block_cnt; // 0x48
	private static Stopwatch s_Watch; // 0x0

	// Methods

	// RVA: 0x5A7CC20 Offset: 0x5A7CC20 VA: 0x5A7CC20
	public void .ctor(uint slotId) { }

	// RVA: 0x5A7CCBC Offset: 0x5A7CCBC VA: 0x5A7CCBC
	public void Reset() { }

	// RVA: 0x5A7CD64 Offset: 0x5A7CD64 VA: 0x5A7CD64
	public static EventLogger.EventTypeCraftlandOperationLoadingDuration Init(uint slotId) { }

	// RVA: 0x5A7CF24 Offset: 0x5A7CF24 VA: 0x5A7CF24
	public static void BeginOperate(EventLogger.EventTypeCraftlandOperationLoadingDuration.OperationType operationType) { }

	// RVA: 0x5A7D038 Offset: 0x5A7D038 VA: 0x5A7D038
	public static void EndOperate() { }

	// RVA: 0x5A7D414 Offset: 0x5A7D414 VA: 0x5A7D414
	public static void BeginPhase(string phase) { }

	// RVA: 0x5A7D5F8 Offset: 0x5A7D5F8 VA: 0x5A7D5F8
	public static void EndPhase(string phase) { }

	// RVA: 0x5A7D7EC Offset: 0x5A7D7EC VA: 0x5A7D7EC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PhaseDuration // TypeDefIndex: 13426
{

	// Fields
	public string phase; // 0x10
	public long duration; // 0x18

	// Methods

	// RVA: 0x5A7D3E0 Offset: 0x5A7D3E0 VA: 0x5A7D3E0
	public void .ctor(string p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PhaseConst // TypeDefIndex: 13427
{

	// Fields
	public const string PHASE_EXPORT_DATA = "export_data_phase";
	public const string PHASE_SAVE_DATA = "save_data_phase";
	public const string PHASE_PROTO_UGC_DEBUG = "proto_ugc_debug_phase";
	public const string PHASE_ENTER_UGC_GAME = "enter_ugc_game_phase";
	public const string PHASE_QUIT_MATCH = "quit_match_phase";
	public const string PHASE_RETURE_LOBBY = "return_lobby_phase";
	public const string PHASE_RE_ENTER_SCENE_EDIT = "re_enter_scene_edit_phase";

	// Methods

	// RVA: 0x5A7D86C Offset: 0x5A7D86C VA: 0x5A7D86C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OperationType // TypeDefIndex: 13428
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeCraftlandOperationLoadingDuration.OperationType EnterSceneEdit = 1;
	public const EventLogger.EventTypeCraftlandOperationLoadingDuration.OperationType EnterGraphEdit = 2;
	public const EventLogger.EventTypeCraftlandOperationLoadingDuration.OperationType EnterDebug = 3;
	public const EventLogger.EventTypeCraftlandOperationLoadingDuration.OperationType ExitDebug = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 13429
{

	// Fields
	public string phase; // 0x10

	// Methods

	// RVA: 0x5A7D7E4 Offset: 0x5A7D7E4 VA: 0x5A7D7E4
	public void .ctor() { }

	// RVA: 0x5A7D874 Offset: 0x5A7D874 VA: 0x5A7D874
	internal bool <EndPhase>b__0(EventLogger.EventTypeCraftlandOperationLoadingDuration.PhaseDuration x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMsdkRegFormClosed : EventLogger.EventLoggerBase // TypeDefIndex: 13431
{

	// Fields
	public int popup_return_type; // 0x20

	// Methods

	// RVA: 0x5A7D898 Offset: 0x5A7D898 VA: 0x5A7D898
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeMsdkRegFormTimeout : EventLogger.EventLoggerBase // TypeDefIndex: 13432
{

	// Fields
	public int before_shown; // 0x20
	public int after_closed; // 0x24

	// Methods

	// RVA: 0x5A7D8A0 Offset: 0x5A7D8A0 VA: 0x5A7D8A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeFightClubInviteDuel : EventLogger.EventLoggerBase // TypeDefIndex: 13433
{

	// Fields
	public ulong match_id; // 0x20
	public uint match_mode; // 0x28
	public uint game_mode; // 0x2C
	public bool is_initiate; // 0x30

	// Methods

	// RVA: 0x5A7D8A8 Offset: 0x5A7D8A8 VA: 0x5A7D8A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeTriggerLuckyRemind : EventLogger.EventLoggerBase // TypeDefIndex: 13435
{

	// Fields
	public uint lottery_id; // 0x20
	public uint lottery_sub_id; // 0x24
	public uint page_type; // 0x28
	public uint lucky_id; // 0x2C

	// Methods

	// RVA: 0x5A7D8B0 Offset: 0x5A7D8B0 VA: 0x5A7D8B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PageType // TypeDefIndex: 13434
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeTriggerLuckyRemind.PageType None = 0;
	public const EventLogger.EventTypeTriggerLuckyRemind.PageType Reward = 1;
	public const EventLogger.EventTypeTriggerLuckyRemind.PageType GachaFeature = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeFileInfoEncrypt : EventLogger.EventLoggerBase // TypeDefIndex: 13436
{

	// Fields
	public List<EventLogger.FileInfoEncryptResult> decrypt_results; // 0x20
	public List<EventLogger.FileInfoEncryptResult> encrypt_results; // 0x28

	// Methods

	// RVA: 0x5A7D8B8 Offset: 0x5A7D8B8 VA: 0x5A7D8B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FileInfoEncryptResult // TypeDefIndex: 13437
{

	// Fields
	public int res_download_type; // 0x10
	public int err_code; // 0x14
	public bool can_parse; // 0x18
	public int version; // 0x1C

	// Methods

	// RVA: 0x5A7D8C0 Offset: 0x5A7D8C0 VA: 0x5A7D8C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCColliderResourceCheck : EventLogger.EventLoggerBase // TypeDefIndex: 13438
{

	// Fields
	public ulong match_id; // 0x20
	public string workshop_code; // 0x28
	public string short_workshop_code; // 0x30
	public int check_result; // 0x38
	public int check_duration_ms; // 0x3C

	// Methods

	// RVA: 0x5A7D8C8 Offset: 0x5A7D8C8 VA: 0x5A7D8C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeRelayMartShareCoupon : EventLogger.EventLoggerBase // TypeDefIndex: 13439
{

	// Fields
	public string coupon_code; // 0x20
	public int relay_mart_id; // 0x28
	public List<ulong> share_account_ids; // 0x30
	public int share_scene; // 0x38

	// Methods

	// RVA: 0x5A7D8D0 Offset: 0x5A7D8D0 VA: 0x5A7D8D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCDownloadCLBasicPackage : EventLogger.EventLoggerBase // TypeDefIndex: 13440
{

	// Methods

	// RVA: 0x5A7D8D8 Offset: 0x5A7D8D8 VA: 0x5A7D8D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCUnlockOfflineMode : EventLogger.EventLoggerBase // TypeDefIndex: 13441
{

	// Methods

	// RVA: 0x5A7D8E0 Offset: 0x5A7D8E0 VA: 0x5A7D8E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCPlayerEnterOfflineMode : EventLogger.EventLoggerBase // TypeDefIndex: 13442
{

	// Fields
	public string device_id; // 0x20
	public int download_map_cnt; // 0x28
	public int enter_ts; // 0x2C

	// Methods

	// RVA: 0x5A7D8E8 Offset: 0x5A7D8E8 VA: 0x5A7D8E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCOfflineMatchStats : EventLogger.EventLoggerBase // TypeDefIndex: 13443
{

	// Fields
	public string workshop_code; // 0x20
	public uint survival_time; // 0x28
	public bool is_drop; // 0x2C
	public long map_update_ts; // 0x30
	public int match_ts; // 0x38

	// Methods

	// RVA: 0x5A7D8F0 Offset: 0x5A7D8F0 VA: 0x5A7D8F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UGCPlatformStartSurveySubmitDetail // TypeDefIndex: 13444
{

	// Fields
	public int question_id; // 0x10
	public int select_id; // 0x14
	public int[] tag_ids; // 0x18
	public int[] genre_ids; // 0x20

	// Methods

	// RVA: 0x5A7D8F8 Offset: 0x5A7D8F8 VA: 0x5A7D8F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventTypeUGCPlatformStartSurveySubmitTriggerReason // TypeDefIndex: 13445
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCPlatformStartSurveySubmitTriggerReason FirstTime = 1;
	public const EventLogger.EventTypeUGCPlatformStartSurveySubmitTriggerReason ReturningUser = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EventTypeUGCPlatformStartSurveySubmitChoice // TypeDefIndex: 13446
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.EventTypeUGCPlatformStartSurveySubmitChoice None = 0;
	public const EventLogger.EventTypeUGCPlatformStartSurveySubmitChoice Left = 1;
	public const EventLogger.EventTypeUGCPlatformStartSurveySubmitChoice Right = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeUGCPlatformStartSurveySubmit : EventLogger.EventLoggerBase // TypeDefIndex: 13447
{

	// Fields
	public EventLogger.UGCPlatformStartSurveySubmitDetail[] select_details; // 0x20
	public int trigger_reason; // 0x28

	// Methods

	// RVA: 0x5A7D900 Offset: 0x5A7D900 VA: 0x5A7D900
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ENewbieTeamFloatingWindowType // TypeDefIndex: 13448
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ENewbieTeamFloatingWindowType TeamRecommend = 1;
	public const EventLogger.ENewbieTeamFloatingWindowType OneKeyRecruit = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeNewbieTeamFloatingWindow : EventLogger.EventLoggerBase // TypeDefIndex: 13449
{

	// Fields
	public int floating_window_type; // 0x20
	public int game_mode; // 0x24
	public int match_mode; // 0x28
	public int group_mode; // 0x2C

	// Methods

	// RVA: 0x5A7D908 Offset: 0x5A7D908 VA: 0x5A7D908
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ENewbieDailyQAResult // TypeDefIndex: 13450
{

	// Fields
	public int value__; // 0x0
	public const EventLogger.ENewbieDailyQAResult Correct = 1;
	public const EventLogger.ENewbieDailyQAResult Wrong = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeNewbieDailyQA : EventLogger.EventLoggerBase // TypeDefIndex: 13451
{

	// Fields
	public int question_id; // 0x20
	public int result; // 0x24

	// Methods

	// RVA: 0x5A7D910 Offset: 0x5A7D910 VA: 0x5A7D910
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NewbieFriendRecommendAccountInfo // TypeDefIndex: 13452
{

	// Fields
	public ulong account_id; // 0x10
	public string recommend_tag; // 0x18

	// Methods

	// RVA: 0x5A7D918 Offset: 0x5A7D918 VA: 0x5A7D918
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeNewbieFriendRecommend : EventLogger.EventLoggerBase // TypeDefIndex: 13453
{

	// Fields
	public int cur_friend_num; // 0x20
	public List<EventLogger.NewbieFriendRecommendAccountInfo> recommend_account_info; // 0x28

	// Methods

	// RVA: 0x5A7D920 Offset: 0x5A7D920 VA: 0x5A7D920
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLBSNearbySearchUse : EventLogger.EventLoggerBase // TypeDefIndex: 13454
{

	// Fields
	public string ip_region; // 0x20
	public int op_type; // 0x28

	// Methods

	// RVA: 0x5A7D928 Offset: 0x5A7D928 VA: 0x5A7D928
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLBSNearbySearchFirstAuth : EventLogger.EventLoggerBase // TypeDefIndex: 13455
{

	// Fields
	public string ip_region; // 0x20
	public int result; // 0x28

	// Methods

	// RVA: 0x5A7D930 Offset: 0x5A7D930 VA: 0x5A7D930
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLBSNearbySearchRecommendInfo // TypeDefIndex: 13456
{

	// Fields
	public ulong account_id; // 0x10
	public string distance; // 0x18
	public string online_status; // 0x20

	// Methods

	// RVA: 0x5A7D938 Offset: 0x5A7D938 VA: 0x5A7D938
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLBSNearbySearchRecommend : EventLogger.EventLoggerBase // TypeDefIndex: 13457
{

	// Fields
	public string ip_region; // 0x20
	public List<EventLogger.EventTypeLBSNearbySearchRecommendInfo> recommend_account_info; // 0x28

	// Methods

	// RVA: 0x5A7D940 Offset: 0x5A7D940 VA: 0x5A7D940
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventTypeLBSLocationPermission : EventLogger.EventLoggerBase // TypeDefIndex: 13458
{

	// Fields
	public string ip_region; // 0x20
	public string platform; // 0x28
	public int system_result; // 0x30
	public int app_result; // 0x34

	// Methods

	// RVA: 0x5A7D948 Offset: 0x5A7D948 VA: 0x5A7D948
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13459
{

	// Fields
	public static readonly EventLogger.<>c <>9; // 0x0
	public static Predicate<EventLogger.EventLogPageDetentionTimeItem> <>9__1008_1; // 0x8
	public static Predicate<EventLogger.EventTypePopupWindowViewTime.SinglePopupWindowViewTime> <>9__1008_0; // 0x10

	// Methods

	// RVA: 0x5A7D950 Offset: 0x5A7D950 VA: 0x5A7D950
	private static void .cctor() { }

	// RVA: 0x5A7D9B4 Offset: 0x5A7D9B4 VA: 0x5A7D9B4
	public void .ctor() { }

	// RVA: 0x5A7D9BC Offset: 0x5A7D9BC VA: 0x5A7D9BC
	internal bool <SendCachedLogs>b__1008_1(EventLogger.EventLogPageDetentionTimeItem item) { }

	// RVA: 0x5A7D9DC Offset: 0x5A7D9DC VA: 0x5A7D9DC
	internal bool <SendCachedLogs>b__1008_0(EventLogger.EventTypePopupWindowViewTime.SinglePopupWindowViewTime item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1018_0 // TypeDefIndex: 13460
{

	// Fields
	public EventLogger.PageType pageType; // 0x10

	// Methods

	// RVA: 0x5A7D9FC Offset: 0x5A7D9FC VA: 0x5A7D9FC
	public void .ctor() { }

	// RVA: 0x5A7DA04 Offset: 0x5A7DA04 VA: 0x5A7DA04
	internal bool <LogLobbyPerformanceStatsLoadTime>b__0(EventLogger.PageInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1019_0 // TypeDefIndex: 13461
{

	// Fields
	public EventLogger.PageType pageType; // 0x10

	// Methods

	// RVA: 0x5A7DA28 Offset: 0x5A7DA28 VA: 0x5A7DA28
	public void .ctor() { }

	// RVA: 0x5A7DA30 Offset: 0x5A7DA30 VA: 0x5A7DA30
	internal bool <LogLobbyPerformanceWaitNetTime>b__0(EventLogger.PageInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1020_0 // TypeDefIndex: 13462
{

	// Fields
	public EventLogger.PageType pageType; // 0x10

	// Methods

	// RVA: 0x5A7DA54 Offset: 0x5A7DA54 VA: 0x5A7DA54
	public void .ctor() { }

	// RVA: 0x5A7DA5C Offset: 0x5A7DA5C VA: 0x5A7DA5C
	internal bool <LogLobbyPerformanceStatsFPS>b__0(EventLogger.PageInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1037_0 // TypeDefIndex: 13463
{

	// Fields
	public int weaponID; // 0x10
	public int executionID; // 0x14

	// Methods

	// RVA: 0x5A7DA80 Offset: 0x5A7DA80 VA: 0x5A7DA80
	public void .ctor() { }

	// RVA: 0x5A7DA88 Offset: 0x5A7DA88 VA: 0x5A7DA88
	internal bool <AddWeaponExecutionTriggerCnt>b__0(EventLogger.WeaponExectuionTrigger e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1087_0 // TypeDefIndex: 13464
{

	// Fields
	public string to; // 0x10
	public string from; // 0x18

	// Methods

	// RVA: 0x5A7DAC4 Offset: 0x5A7DAC4 VA: 0x5A7DAC4
	public void .ctor() { }

	// RVA: 0x5A7DACC Offset: 0x5A7DACC VA: 0x5A7DACC
	internal bool <LogNavigate>b__0(EventLogger.EventNavigateClick e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1088_0 // TypeDefIndex: 13465
{

	// Fields
	public UGCResourceShopMetaData metaData; // 0x10
	public int type_id; // 0x18
	public int event_id; // 0x1C

	// Methods

	// RVA: 0x5A7DB20 Offset: 0x5A7DB20 VA: 0x5A7DB20
	public void .ctor() { }

	// RVA: 0x5A7DB28 Offset: 0x5A7DB28 VA: 0x5A7DB28
	internal bool <LogCraftlandAssetStoreClick>b__0(EventLogger.EventTypeCraftlandAssetStoreClickInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1089_0 // TypeDefIndex: 13466
{

	// Fields
	public UGCResourceShopMetaData metaData; // 0x10
	public int type_id; // 0x18
	public int event_id; // 0x1C

	// Methods

	// RVA: 0x5A7DB84 Offset: 0x5A7DB84 VA: 0x5A7DB84
	public void .ctor() { }

	// RVA: 0x5A7DB8C Offset: 0x5A7DB8C VA: 0x5A7DB8C
	internal bool <LogCraftlandAssetStoreExposure>b__0(EventLogger.EventTypeCraftlandAssetStoreExposureInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1104_0 // TypeDefIndex: 13467
{

	// Fields
	public string page_name; // 0x10

	// Methods

	// RVA: 0x5A7DBE8 Offset: 0x5A7DBE8 VA: 0x5A7DBE8
	public void .ctor() { }

	// RVA: 0x5A7DBF0 Offset: 0x5A7DBF0 VA: 0x5A7DBF0
	internal bool <LogUINavigationClose>b__0(EventLogger.EventLogPageDetentionTimeItem e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1106_0 // TypeDefIndex: 13468
{

	// Fields
	public uint scene; // 0x10
	public string code; // 0x18

	// Methods

	// RVA: 0x5A7DC14 Offset: 0x5A7DC14 VA: 0x5A7DC14
	public void .ctor() { }

	// RVA: 0x5A7DC1C Offset: 0x5A7DC1C VA: 0x5A7DC1C
	internal bool <LogUGCMapDetailsPopup>b__0(EventLogger.EventTypeUGCMapDetailsPopup.ClickInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1107_0 // TypeDefIndex: 13469
{

	// Fields
	public string windowName; // 0x10

	// Methods

	// RVA: 0x5A7DC58 Offset: 0x5A7DC58 VA: 0x5A7DC58
	public void .ctor() { }

	// RVA: 0x5A7DC60 Offset: 0x5A7DC60 VA: 0x5A7DC60
	internal bool <LogPopupWindowClose>b__0(EventLogger.EventTypePopupWindowViewTime.SinglePopupWindowViewTime e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1108_0 // TypeDefIndex: 13470
{

	// Fields
	public SceneEditSlotInfo data; // 0x10

	// Methods

	// RVA: 0x5A7DC84 Offset: 0x5A7DC84 VA: 0x5A7DC84
	public void .ctor() { }

	// RVA: 0x5A7DC8C Offset: 0x5A7DC8C VA: 0x5A7DC8C
	internal bool <LogRecommendList>b__0(EventLogger.RecommendItemLog e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1223_0 // TypeDefIndex: 13471
{

	// Fields
	public string targetUrl; // 0x10
	public int failType; // 0x18
	public string failReason; // 0x20
	public string clientIP; // 0x28
	public string networkType; // 0x30

	// Methods

	// RVA: 0x5A7DCB8 Offset: 0x5A7DCB8 VA: 0x5A7DCB8
	public void .ctor() { }

	// RVA: 0x5A7DCC0 Offset: 0x5A7DCC0 VA: 0x5A7DCC0
	internal bool <CDNDownFail>b__0(EventLogger.CdnErrorRequest e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1224_0 // TypeDefIndex: 13472
{

	// Fields
	public string protocol; // 0x10

	// Methods

	// RVA: 0x5A7DD50 Offset: 0x5A7DD50 VA: 0x5A7DD50
	public void .ctor() { }

	// RVA: 0x5A7DD58 Offset: 0x5A7DD58 VA: 0x5A7DD58
	internal bool <LogProtocolStats>b__0(EventLogger.ProtocolStats s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1237_0 // TypeDefIndex: 13473
{

	// Fields
	public ulong actionAccountID; // 0x10

	// Methods

	// RVA: 0x5A7DD7C Offset: 0x5A7DD7C VA: 0x5A7DD7C
	public void .ctor() { }

	// RVA: 0x5A7DD84 Offset: 0x5A7DD84 VA: 0x5A7DD84
	internal bool <LogEventTypePrimeShare>b__0(GroupMemberInfo member) { }

	// RVA: 0x5A7DDA8 Offset: 0x5A7DDA8 VA: 0x5A7DDA8
	internal bool <LogEventTypePrimeShare>b__1(GroupMemberInfo member) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1258_0 // TypeDefIndex: 13474
{

	// Fields
	public uint itemDataID; // 0x10

	// Methods

	// RVA: 0x5A7DDCC Offset: 0x5A7DDCC VA: 0x5A7DDCC
	public void .ctor() { }

	// RVA: 0x5A7DDD4 Offset: 0x5A7DDD4 VA: 0x5A7DDD4
	internal bool <LogAutoSearchItemInfo>b__0(EventLogger.AutoFindItemsInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1259_0 // TypeDefIndex: 13475
{

	// Fields
	public uint itemDataID; // 0x10

	// Methods

	// RVA: 0x5A7DDF8 Offset: 0x5A7DDF8 VA: 0x5A7DDF8
	public void .ctor() { }

	// RVA: 0x5A7DE00 Offset: 0x5A7DE00 VA: 0x5A7DE00
	internal bool <LogAutoSearchPickInfo>b__0(EventLogger.AutoFindItemsInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1472_0 // TypeDefIndex: 13476
{

	// Fields
	public uint itemId; // 0x10

	// Methods

	// RVA: 0x5A7DE24 Offset: 0x5A7DE24 VA: 0x5A7DE24
	public void .ctor() { }

	// RVA: 0x5A7DE2C Offset: 0x5A7DE2C VA: 0x5A7DE2C
	internal bool <Record9AnniversaryPrivilegeItemUse>b__0(EventLogger.EventType9AnniversaryPrivilegeItemUse.ItemClickInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass946_0 // TypeDefIndex: 13477
{

	// Fields
	public int stage; // 0x10

	// Methods

	// RVA: 0x5A7DE50 Offset: 0x5A7DE50 VA: 0x5A7DE50
	public void .ctor() { }

	// RVA: 0x5A7DE58 Offset: 0x5A7DE58 VA: 0x5A7DE58
	internal bool <LogEnterDeathReplayInfo>b__0(EventLogger.DeathReplayInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass947_0 // TypeDefIndex: 13478
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x5A7DE7C Offset: 0x5A7DE7C VA: 0x5A7DE7C
	public void .ctor() { }

	// RVA: 0x5A7DE84 Offset: 0x5A7DE84 VA: 0x5A7DE84
	internal bool <LogTriggerBotAgent>b__0(EventLogger.BotAgentPlay e) { }

	// RVA: 0x5A7DEA8 Offset: 0x5A7DEA8 VA: 0x5A7DEA8
	internal bool <LogTriggerBotAgent>b__1(EventLogger.BotAgentAction e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass950_0 // TypeDefIndex: 13479
{

	// Fields
	public int stage; // 0x10

	// Methods

	// RVA: 0x5A7DECC Offset: 0x5A7DECC VA: 0x5A7DECC
	public void .ctor() { }

	// RVA: 0x5A7DED4 Offset: 0x5A7DED4 VA: 0x5A7DED4
	internal bool <LogExitDeathReplayInfo>b__0(EventLogger.DeathReplayInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass951_0 // TypeDefIndex: 13480
{

	// Fields
	public int stage; // 0x10

	// Methods

	// RVA: 0x5A7DEF8 Offset: 0x5A7DEF8 VA: 0x5A7DEF8
	public void .ctor() { }

	// RVA: 0x5A7DF00 Offset: 0x5A7DF00 VA: 0x5A7DF00
	internal bool <LogRecoverFromDeathReplay>b__0(EventLogger.DeathReplayInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayFCoroutine>d__1072 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13481
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5A7DF24 Offset: 0x5A7DF24 VA: 0x5A7DF24
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5A7DF50 Offset: 0x5A7DF50 VA: 0x5A7DF50 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5A7DF54 Offset: 0x5A7DF54 VA: 0x5A7DF54 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5A7E0A0 Offset: 0x5A7E0A0 VA: 0x5A7E0A0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5A7E0A8 Offset: 0x5A7E0A8 VA: 0x5A7E0A8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5A7E0E8 Offset: 0x5A7E0E8 VA: 0x5A7E0E8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
