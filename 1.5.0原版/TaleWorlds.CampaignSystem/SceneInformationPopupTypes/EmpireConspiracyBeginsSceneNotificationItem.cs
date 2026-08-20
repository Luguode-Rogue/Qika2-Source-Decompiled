using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.SceneInformationPopupTypes
{
	// Token: 0x020000BD RID: 189
	public class EmpireConspiracyBeginsSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x0005F621 File Offset: 0x0005D821
		public Hero PlayerHero { get; }

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001449 RID: 5193 RVA: 0x0005F629 File Offset: 0x0005D829
		public Kingdom Empire { get; }

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x0005F631 File Offset: 0x0005D831
		public bool IsConspiracyAgainstEmpire { get; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x0600144B RID: 5195 RVA: 0x0005F639 File Offset: 0x0005D839
		public override string SceneID
		{
			get
			{
				return "scn_empire_conspiracy_start_notification";
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x0005F640 File Offset: 0x0005D840
		public override TextObject TitleText
		{
			get
			{
				GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(this._creationCampaignTime));
				GameTexts.SetVariable("YEAR", this._creationCampaignTime.GetYear);
				if (this.IsConspiracyAgainstEmpire)
				{
					return GameTexts.FindText("str_empire_conspiracy_begins_antiempire", null);
				}
				return GameTexts.FindText("str_empire_conspiracy_begins_proempire", null);
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x0005F699 File Offset: 0x0005D899
		public override Banner[] GetBanners()
		{
			return new Banner[]
			{
				this.Empire.Banner
			};
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x0005F6B0 File Offset: 0x0005D8B0
		public override SceneNotificationData.SceneNotificationCharacter[] GetSceneNotificationCharacters()
		{
			List<SceneNotificationData.SceneNotificationCharacter> list = new List<SceneNotificationData.SceneNotificationCharacter>();
			for (int i = 0; i < 8; i++)
			{
				Equipment equipment = MBObjectManager.Instance.GetObject<MBEquipmentRoster>("conspirator_cutscene_template").DefaultEquipment.Clone(false);
				CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref equipment, false, false);
				CharacterObject facePropertiesFromAudienceIndex = this.GetFacePropertiesFromAudienceIndex(false, i);
				BodyProperties bodyProperties = facePropertiesFromAudienceIndex.GetBodyProperties(equipment, MBRandom.RandomInt(100));
				uint customColor = this._audienceColors[MBRandom.RandomInt(this._audienceColors.Length)];
				uint customColor2 = this._audienceColors[MBRandom.RandomInt(this._audienceColors.Length)];
				list.Add(new SceneNotificationData.SceneNotificationCharacter(facePropertiesFromAudienceIndex, equipment, bodyProperties, false, customColor, customColor2, false));
			}
			return list.ToArray();
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x0005F759 File Offset: 0x0005D959
		public EmpireConspiracyBeginsSceneNotificationItem(Hero playerHero, Kingdom empire, bool isConspiracyAgainstEmpire)
		{
			this.PlayerHero = playerHero;
			this.Empire = empire;
			this.IsConspiracyAgainstEmpire = isConspiracyAgainstEmpire;
			this._creationCampaignTime = CampaignTime.Now;
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x0005F798 File Offset: 0x0005D998
		private CharacterObject GetFacePropertiesFromAudienceIndex(bool playerWantsRestore, int audienceMemberIndex)
		{
			if (!playerWantsRestore)
			{
				return MBObjectManager.Instance.GetObject<CharacterObject>("villager_empire");
			}
			string objectName;
			switch (audienceMemberIndex % 8)
			{
			case 0:
				objectName = "villager_battania";
				break;
			case 1:
				objectName = "villager_khuzait";
				break;
			case 2:
				objectName = "villager_vlandia";
				break;
			case 3:
				objectName = "villager_aserai";
				break;
			case 4:
				objectName = "villager_battania";
				break;
			case 5:
				objectName = "villager_sturgia";
				break;
			default:
				objectName = "villager_battania";
				break;
			}
			return MBObjectManager.Instance.GetObject<CharacterObject>(objectName);
		}

		// Token: 0x0400069C RID: 1692
		private const int AudienceNumber = 8;

		// Token: 0x0400069D RID: 1693
		private readonly uint[] _audienceColors = new uint[]
		{
			4278914065U,
			4284308292U,
			4281543757U,
			4282199842U
		};

		// Token: 0x040006A1 RID: 1697
		private readonly CampaignTime _creationCampaignTime;
	}
}
