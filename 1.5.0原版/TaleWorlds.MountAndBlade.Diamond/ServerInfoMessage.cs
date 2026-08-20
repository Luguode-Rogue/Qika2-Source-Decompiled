using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000159 RID: 345
	public enum ServerInfoMessage
	{
		// Token: 0x04000428 RID: 1064
		Success,
		// Token: 0x04000429 RID: 1065
		LoginMuted,
		// Token: 0x0400042A RID: 1066
		DestroySessionPremadeGameCancellation,
		// Token: 0x0400042B RID: 1067
		DestroySessionPartyInvitationCancellation,
		// Token: 0x0400042C RID: 1068
		DestroySessionPartyAutoDisband,
		// Token: 0x0400042D RID: 1069
		PlayerNotFound,
		// Token: 0x0400042E RID: 1070
		PlayerNotInLobby,
		// Token: 0x0400042F RID: 1071
		MustBeInLobby,
		// Token: 0x04000430 RID: 1072
		NoTextGiven,
		// Token: 0x04000431 RID: 1073
		TextTooLong,
		// Token: 0x04000432 RID: 1074
		FindGameBlockedFromMatchmaking,
		// Token: 0x04000433 RID: 1075
		FindGamePartyMemberBlockedFromMatchmaking,
		// Token: 0x04000434 RID: 1076
		FindGameNoGameTypeSelected,
		// Token: 0x04000435 RID: 1077
		FindGameDisabledGameTypesSelected,
		// Token: 0x04000436 RID: 1078
		FindGamePlayerCountNotAllowed,
		// Token: 0x04000437 RID: 1079
		FindGameNotPartyLeader,
		// Token: 0x04000438 RID: 1080
		FindGameNotAllPlayersReady,
		// Token: 0x04000439 RID: 1081
		FindGameRegionNotAvailable,
		// Token: 0x0400043A RID: 1082
		FindGamePunished,
		// Token: 0x0400043B RID: 1083
		RejoinGame,
		// Token: 0x0400043C RID: 1084
		RejoinGameNotFound,
		// Token: 0x0400043D RID: 1085
		RejoinGameNotAllowed,
		// Token: 0x0400043E RID: 1086
		AddFriendCantAddSelf,
		// Token: 0x0400043F RID: 1087
		AddFriendRequestSent,
		// Token: 0x04000440 RID: 1088
		AddFriendRequestReceived,
		// Token: 0x04000441 RID: 1089
		AddFriendAlreadyFriends,
		// Token: 0x04000442 RID: 1090
		AddFriendRequestPending,
		// Token: 0x04000443 RID: 1091
		AddFriendRequestAccepted,
		// Token: 0x04000444 RID: 1092
		AddFriendRequestDeclined,
		// Token: 0x04000445 RID: 1093
		AddFriendRequestBlocked,
		// Token: 0x04000446 RID: 1094
		RemoveFriendSuccess,
		// Token: 0x04000447 RID: 1095
		FriendRequestAccepted,
		// Token: 0x04000448 RID: 1096
		FriendRequestDeclined,
		// Token: 0x04000449 RID: 1097
		FriendRequestNotFound,
		// Token: 0x0400044A RID: 1098
		MustBeInParty,
		// Token: 0x0400044B RID: 1099
		MustBePartyLeader,
		// Token: 0x0400044C RID: 1100
		InvitePartyHasModules,
		// Token: 0x0400044D RID: 1101
		InvitePartyOtherPlayerHasModules,
		// Token: 0x0400044E RID: 1102
		InvitePartyCantInviteSelf,
		// Token: 0x0400044F RID: 1103
		InvitePartyOtherPlayerAlreadyInParty,
		// Token: 0x04000450 RID: 1104
		InvitePartyPartyIsFull,
		// Token: 0x04000451 RID: 1105
		InvitePartyOnlyLeaderCanInvite,
		// Token: 0x04000452 RID: 1106
		InvitePartySuccess,
		// Token: 0x04000453 RID: 1107
		SuggestPartyMustBeInParty,
		// Token: 0x04000454 RID: 1108
		SuggestPartyMustBeMember,
		// Token: 0x04000455 RID: 1109
		SuggestPartyCantSuggestSelf,
		// Token: 0x04000456 RID: 1110
		SuggestPartyOtherPlayerAlreadyInParty,
		// Token: 0x04000457 RID: 1111
		SuggestPartySuccess,
		// Token: 0x04000458 RID: 1112
		DisbandPartySuccess,
		// Token: 0x04000459 RID: 1113
		KickPlayerOtherPlayerMustBeInParty,
		// Token: 0x0400045A RID: 1114
		KickPartyPlayerMustBeLeader,
		// Token: 0x0400045B RID: 1115
		PromotePartyLeaderOngoingClanCreation,
		// Token: 0x0400045C RID: 1116
		PromotePartyLeaderCantPromoteSelf,
		// Token: 0x0400045D RID: 1117
		PromotePartyLeaderCantPromoteNonMember,
		// Token: 0x0400045E RID: 1118
		PromotePartyLeaderMustBeLeader,
		// Token: 0x0400045F RID: 1119
		PromotePartyLeaderSuccess,
		// Token: 0x04000460 RID: 1120
		PromotePartyLeaderAuto,
		// Token: 0x04000461 RID: 1121
		MustBeInClan,
		// Token: 0x04000462 RID: 1122
		MustBeClanLeader,
		// Token: 0x04000463 RID: 1123
		MustBePrivilegedClanMember,
		// Token: 0x04000464 RID: 1124
		ClanCreationNameIsInvalid,
		// Token: 0x04000465 RID: 1125
		ClanCreationTagIsInvalid,
		// Token: 0x04000466 RID: 1126
		ClanCreationSigilIsInvalid,
		// Token: 0x04000467 RID: 1127
		ClanCreationCultureIsInvalid,
		// Token: 0x04000468 RID: 1128
		ClanCreationNotAllPlayersReady,
		// Token: 0x04000469 RID: 1129
		ClanCreationNotEnoughPlayers,
		// Token: 0x0400046A RID: 1130
		ClanCreationAlreadyInAClan,
		// Token: 0x0400046B RID: 1131
		ClanCreationHaveToBeInAParty,
		// Token: 0x0400046C RID: 1132
		SetClanInformationSuccess,
		// Token: 0x0400046D RID: 1133
		AddClanAnnouncementSuccess,
		// Token: 0x0400046E RID: 1134
		EditClanAnnouncementNotFound,
		// Token: 0x0400046F RID: 1135
		EditClanAnnouncementSuccess,
		// Token: 0x04000470 RID: 1136
		DeleteClanAnnouncementNotFound,
		// Token: 0x04000471 RID: 1137
		DeleteClanAnnouncementSuccess,
		// Token: 0x04000472 RID: 1138
		ChangeClanSigilInvalid,
		// Token: 0x04000473 RID: 1139
		ChangeClanSigilSuccess,
		// Token: 0x04000474 RID: 1140
		ChangeClanCultureSuccess,
		// Token: 0x04000475 RID: 1141
		InviteClanPlayerAlreadyInvited,
		// Token: 0x04000476 RID: 1142
		InviteClanPlayerAlreadyInClan,
		// Token: 0x04000477 RID: 1143
		InviteClanPlayerIsNotOnline,
		// Token: 0x04000478 RID: 1144
		InviteClanPlayerFeatureNotSupported,
		// Token: 0x04000479 RID: 1145
		InviteClanCantInviteSelf,
		// Token: 0x0400047A RID: 1146
		InviteClanSuccess,
		// Token: 0x0400047B RID: 1147
		AcceptClanInvitationSuccess,
		// Token: 0x0400047C RID: 1148
		DeclineClanInvitationSuccess,
		// Token: 0x0400047D RID: 1149
		PromoteClanRolePlayerNotInClan,
		// Token: 0x0400047E RID: 1150
		PromoteClanLeaderCantPromoteSelf,
		// Token: 0x0400047F RID: 1151
		PromoteClanLeaderSuccess,
		// Token: 0x04000480 RID: 1152
		PromoteClanOfficerRoleLimitReached,
		// Token: 0x04000481 RID: 1153
		PromoteClanOfficerCantPromoteSelf,
		// Token: 0x04000482 RID: 1154
		PromoteClanOfficerSuccess,
		// Token: 0x04000483 RID: 1155
		RemoveClanOfficerMustBeOfficerToMember,
		// Token: 0x04000484 RID: 1156
		RemoveClanOfficerMustBeOfficerToLeader,
		// Token: 0x04000485 RID: 1157
		RemoveClanOfficerSuccessFromLeader,
		// Token: 0x04000486 RID: 1158
		RemoveClanOfficerSuccessFromMember,
		// Token: 0x04000487 RID: 1159
		RemoveClanMemberToMember,
		// Token: 0x04000488 RID: 1160
		RemoveClanMemberToLeader,
		// Token: 0x04000489 RID: 1161
		RemoveClanMemberLeaderCantLeave,
		// Token: 0x0400048A RID: 1162
		PremadeGameCreationCanceled,
		// Token: 0x0400048B RID: 1163
		PremadeGameCreationMustBeCreating,
		// Token: 0x0400048C RID: 1164
		PremadeGameCreationMapNotAvailable,
		// Token: 0x0400048D RID: 1165
		PremadeGameCreationPartyNotEligible,
		// Token: 0x0400048E RID: 1166
		PremadeGameCreationInvalidGameType,
		// Token: 0x0400048F RID: 1167
		PremadeGameJoinIncorrectPassword,
		// Token: 0x04000490 RID: 1168
		PremadeGameJoinGameNotFound,
		// Token: 0x04000491 RID: 1169
		PremadeGameJoinPartyNotEligible,
		// Token: 0x04000492 RID: 1170
		GetPremadeGameListNotEligible,
		// Token: 0x04000493 RID: 1171
		ReportPlayerGameNotFound,
		// Token: 0x04000494 RID: 1172
		ReportPlayerPlayerNotFound,
		// Token: 0x04000495 RID: 1173
		ReportPlayerServerIsUnofficial,
		// Token: 0x04000496 RID: 1174
		ReportPlayerSuccess,
		// Token: 0x04000497 RID: 1175
		ChangeBannerlordIDFailure,
		// Token: 0x04000498 RID: 1176
		ChangeBannerlordIDSuccess,
		// Token: 0x04000499 RID: 1177
		ChangeBannerlordIDEmpty,
		// Token: 0x0400049A RID: 1178
		ChangeBannerlordIDTooShort,
		// Token: 0x0400049B RID: 1179
		ChangeBannerlordIDTooLong,
		// Token: 0x0400049C RID: 1180
		ChangeBannerlordIDInvalidCharacters,
		// Token: 0x0400049D RID: 1181
		ChangeBannerlordIDProfanity,
		// Token: 0x0400049E RID: 1182
		GameInvitationCantInviteSelf,
		// Token: 0x0400049F RID: 1183
		GameInvitationPlayerAlreadyInGame,
		// Token: 0x040004A0 RID: 1184
		GameInvitationSuccess,
		// Token: 0x040004A1 RID: 1185
		ChangeRegionFailed,
		// Token: 0x040004A2 RID: 1186
		ChangeGameModeFailed,
		// Token: 0x040004A3 RID: 1187
		BattleServerKickFriendlyFire,
		// Token: 0x040004A4 RID: 1188
		ChatServerDisconnectedFromRoom,
		// Token: 0x040004A5 RID: 1189
		CustomizationServiceIsUnavailable,
		// Token: 0x040004A6 RID: 1190
		CustomizationNotEnoughLoot,
		// Token: 0x040004A7 RID: 1191
		CustomizationItemIsUnavailable,
		// Token: 0x040004A8 RID: 1192
		CustomizationItemIsFree,
		// Token: 0x040004A9 RID: 1193
		CustomizationItemAlreadyOwned,
		// Token: 0x040004AA RID: 1194
		CustomizationItemIsNotOwned,
		// Token: 0x040004AB RID: 1195
		CustomizationChangeSigilSuccess,
		// Token: 0x040004AC RID: 1196
		CustomizationTroopIsNotValid,
		// Token: 0x040004AD RID: 1197
		CustomizationCantUseMoreThanOneForSingleSlot,
		// Token: 0x040004AE RID: 1198
		CustomizationCantUpdateBadge,
		// Token: 0x040004AF RID: 1199
		CustomizationInvalidBadge,
		// Token: 0x040004B0 RID: 1200
		CustomizationCantDowngradeBadge,
		// Token: 0x040004B1 RID: 1201
		CustomizationBadgeNotAvailable
	}
}
