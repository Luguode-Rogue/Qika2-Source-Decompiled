using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.SceneInformationPopupTypes
{
	// Token: 0x020000CC RID: 204
	public class MarriageSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x0006101D File Offset: 0x0005F21D
		public Hero GroomHero { get; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x00061025 File Offset: 0x0005F225
		public Hero BrideHero { get; }

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x0006102D File Offset: 0x0005F22D
		public override string SceneID
		{
			get
			{
				return "scn_cutscene_wedding";
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x00061034 File Offset: 0x0005F234
		public override TextObject TitleText
		{
			get
			{
				GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(this._creationCampaignTime));
				GameTexts.SetVariable("YEAR", this._creationCampaignTime.GetYear);
				Hero hero = (this.GroomHero == Hero.MainHero) ? this.GroomHero : this.BrideHero;
				Hero hero2 = (hero == this.GroomHero) ? this.BrideHero : this.GroomHero;
				GameTexts.SetVariable("FIRST_HERO", hero.Name);
				GameTexts.SetVariable("SECOND_HERO", hero2.Name);
				return GameTexts.FindText("str_marriage_notification", null);
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x000610CD File Offset: 0x0005F2CD
		public override SceneNotificationData.RelevantContextType RelevantContext { get; }

		// Token: 0x060014BD RID: 5309 RVA: 0x000610D8 File Offset: 0x0005F2D8
		public override Banner[] GetBanners()
		{
			return new Banner[]
			{
				(this.GroomHero.Father != null) ? this.GroomHero.Father.ClanBanner : this.GroomHero.ClanBanner,
				(this.BrideHero.Father != null) ? this.BrideHero.Father.ClanBanner : this.BrideHero.ClanBanner,
				(this.GroomHero.Father != null) ? this.GroomHero.Father.ClanBanner : this.GroomHero.ClanBanner,
				(this.BrideHero.Father != null) ? this.BrideHero.Father.ClanBanner : this.BrideHero.ClanBanner
			};
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x000611A0 File Offset: 0x0005F3A0
		public override SceneNotificationData.SceneNotificationCharacter[] GetSceneNotificationCharacters()
		{
			List<SceneNotificationData.SceneNotificationCharacter> list = new List<SceneNotificationData.SceneNotificationCharacter>();
			Equipment overridenEquipment = this.GroomHero.CivilianEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment, false, false);
			list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(this.GroomHero, overridenEquipment, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
			Equipment overridenEquipment2;
			if (this.BrideHero.Culture.MarriageBrideEquipmentRoster != null)
			{
				overridenEquipment2 = this.BrideHero.Culture.MarriageBrideEquipmentRoster.DefaultEquipment.Clone(false);
			}
			else
			{
				overridenEquipment2 = MBEquipmentRoster.EmptyEquipment.Clone(false);
				Debug.FailedAssert("Could not find marriage equipment for culture: " + this.BrideHero.Culture.StringId + ".", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\SceneInformationPopupTypes\\MarriageSceneNotificationItem.cs", "GetSceneNotificationCharacters", 61);
			}
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment2, false, false);
			list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(this.BrideHero, overridenEquipment2, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("cutscene_monk");
			Equipment overriddenEquipment = @object.Equipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overriddenEquipment, false, false);
			list.Add(new SceneNotificationData.SceneNotificationCharacter(@object, overriddenEquipment, default(BodyProperties), false, uint.MaxValue, uint.MaxValue, false));
			List<Hero> audienceMembers = this.GetAudienceMembers(this.BrideHero, this.GroomHero);
			for (int i = 0; i < audienceMembers.Count; i++)
			{
				Hero hero = audienceMembers[i];
				if (hero != null)
				{
					Equipment overridenEquipment3 = hero.CivilianEquipment.Clone(false);
					CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment3, false, false);
					list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(hero, overridenEquipment3, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
				}
				else
				{
					list.Add(new SceneNotificationData.SceneNotificationCharacter(null, null, default(BodyProperties), false, uint.MaxValue, uint.MaxValue, false));
				}
			}
			return list.ToArray();
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x00061357 File Offset: 0x0005F557
		public MarriageSceneNotificationItem(Hero groomHero, Hero brideHero, CampaignTime creationTime, SceneNotificationData.RelevantContextType relevantContextType = SceneNotificationData.RelevantContextType.Any)
		{
			this.GroomHero = groomHero;
			this.BrideHero = brideHero;
			this.RelevantContext = relevantContextType;
			this._creationCampaignTime = creationTime;
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x0006137C File Offset: 0x0005F57C
		private List<Hero> GetAudienceMembers(Hero brideHero, Hero groomHero)
		{
			Queue<Hero> groomSide = new Queue<Hero>();
			Queue<Hero> brideSide = new Queue<Hero>();
			List<Hero> list = new List<Hero>();
			Hero mother = groomHero.Mother;
			if (mother != null && mother.IsAlive)
			{
				groomSide.Enqueue(groomHero.Mother);
			}
			Hero father = groomHero.Father;
			if (father != null && father.IsAlive)
			{
				groomSide.Enqueue(groomHero.Father);
			}
			if (groomHero.Siblings != null)
			{
				foreach (Hero item in from s in groomHero.Siblings
				where s.IsAlive && !s.IsChild
				select s)
				{
					groomSide.Enqueue(item);
				}
			}
			if (groomHero.Children != null)
			{
				foreach (Hero item2 in from s in groomHero.Children
				where s.IsAlive && !s.IsChild
				select s)
				{
					groomSide.Enqueue(item2);
				}
			}
			Hero mother2 = brideHero.Mother;
			if (mother2 != null && mother2.IsAlive)
			{
				brideSide.Enqueue(brideHero.Mother);
			}
			Hero father2 = brideHero.Father;
			if (father2 != null && father2.IsAlive)
			{
				brideSide.Enqueue(brideHero.Father);
			}
			if (brideHero.Siblings != null)
			{
				foreach (Hero item3 in from s in brideHero.Siblings
				where s.IsAlive && !s.IsChild
				select s)
				{
					brideSide.Enqueue(item3);
				}
			}
			if (brideHero.Children != null)
			{
				foreach (Hero item4 in from s in brideHero.Children
				where s.IsAlive && !s.IsChild
				select s)
				{
					brideSide.Enqueue(item4);
				}
			}
			if (groomSide.Count < 3)
			{
				IEnumerable<Hero> allAliveHeroes = Hero.AllAliveHeroes;
				Func<Hero, bool> <>9__4;
				Func<Hero, bool> predicate;
				if ((predicate = <>9__4) == null)
				{
					predicate = (<>9__4 = ((Hero h) => h.IsLord && !h.IsChild && h != groomHero && h != brideHero && h.IsFriend(groomHero) && !brideSide.Contains(h)));
				}
				foreach (Hero item5 in allAliveHeroes.Where(predicate).Take(MathF.Ceiling(3f - (float)groomSide.Count)))
				{
					groomSide.Enqueue(item5);
				}
			}
			if (brideSide.Count < 3)
			{
				IEnumerable<Hero> allAliveHeroes2 = Hero.AllAliveHeroes;
				Func<Hero, bool> <>9__5;
				Func<Hero, bool> predicate2;
				if ((predicate2 = <>9__5) == null)
				{
					predicate2 = (<>9__5 = ((Hero h) => h.IsLord && !h.IsChild && h != brideHero && h != groomHero && h.IsFriend(brideHero) && !groomSide.Contains(h)));
				}
				foreach (Hero item6 in allAliveHeroes2.Where(predicate2).Take(MathF.Ceiling(3f - (float)brideSide.Count)))
				{
					brideSide.Enqueue(item6);
				}
			}
			for (int i = 0; i < 6; i++)
			{
				bool flag = i <= 1 || i == 4;
				Queue<Hero> queue = flag ? brideSide : groomSide;
				if (queue.Count > 0 && queue.Peek() != null)
				{
					list.Add(queue.Dequeue());
				}
				else
				{
					list.Add(null);
				}
			}
			return list;
		}

		// Token: 0x040006D7 RID: 1751
		private const int NumberOfAudienceHeroes = 6;

		// Token: 0x040006DB RID: 1755
		private readonly CampaignTime _creationCampaignTime;
	}
}
