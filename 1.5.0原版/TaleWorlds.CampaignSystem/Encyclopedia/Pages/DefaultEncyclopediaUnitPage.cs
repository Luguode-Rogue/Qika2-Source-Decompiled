using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Encyclopedia.Pages
{
	// Token: 0x0200018D RID: 397
	[EncyclopediaModel(new Type[]
	{
		typeof(CharacterObject)
	})]
	public class DefaultEncyclopediaUnitPage : EncyclopediaPage
	{
		// Token: 0x06001C6B RID: 7275 RVA: 0x00092210 File Offset: 0x00090410
		public DefaultEncyclopediaUnitPage()
		{
			base.HomePageOrderIndex = 300;
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x00092223 File Offset: 0x00090423
		protected override IEnumerable<EncyclopediaListItem> InitializeListItems()
		{
			using (List<CharacterObject>.Enumerator enumerator = CharacterObject.All.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CharacterObject character = enumerator.Current;
					if (this.IsValidEncyclopediaItem(character))
					{
						yield return new EncyclopediaListItem(character, character.Name.ToString(), "", character.StringId, base.GetIdentifier(typeof(CharacterObject)), true, delegate()
						{
							InformationManager.ShowTooltip(typeof(CharacterObject), new object[]
							{
								character
							});
						});
					}
				}
			}
			List<CharacterObject>.Enumerator enumerator = default(List<CharacterObject>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00092234 File Offset: 0x00090434
		protected override IEnumerable<EncyclopediaFilterGroup> InitializeFilterItems()
		{
			List<EncyclopediaFilterGroup> list = new List<EncyclopediaFilterGroup>();
			List<EncyclopediaFilterItem> typeFilterItems = this.GetTypeFilterItems();
			list.Add(new EncyclopediaFilterGroup(typeFilterItems, new TextObject("{=zMMqgxb1}Type", null)));
			List<EncyclopediaFilterItem> occupationFilterItems = this.GetOccupationFilterItems();
			list.Add(new EncyclopediaFilterGroup(occupationFilterItems, new TextObject("{=GZxFIeiJ}Occupation", null)));
			List<EncyclopediaFilterItem> cultureFilterItems = this.GetCultureFilterItems();
			list.Add(new EncyclopediaFilterGroup(cultureFilterItems, GameTexts.FindText("str_culture", null)));
			List<EncyclopediaFilterItem> outlawFilterItems = this.GetOutlawFilterItems();
			list.Add(new EncyclopediaFilterGroup(outlawFilterItems, GameTexts.FindText("str_outlaw", null)));
			return list;
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x000922C0 File Offset: 0x000904C0
		protected virtual List<EncyclopediaFilterItem> GetTypeFilterItems()
		{
			List<EncyclopediaFilterItem> list = new List<EncyclopediaFilterItem>();
			list.Add(new EncyclopediaFilterItem(new TextObject("{=1Bm1Wk1v}Infantry", null), (object s) => ((CharacterObject)s).IsInfantry));
			list.Add(new EncyclopediaFilterItem(new TextObject("{=bIiBytSB}Archers", null), (object s) => ((CharacterObject)s).IsRanged && !((CharacterObject)s).IsMounted));
			list.Add(new EncyclopediaFilterItem(new TextObject("{=YVGtcLHF}Cavalry", null), (object s) => ((CharacterObject)s).IsMounted && !((CharacterObject)s).IsRanged));
			list.Add(new EncyclopediaFilterItem(new TextObject("{=I1CMeL9R}Mounted Archers", null), (object s) => ((CharacterObject)s).IsRanged && ((CharacterObject)s).IsMounted));
			return list;
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x000923A8 File Offset: 0x000905A8
		protected virtual List<EncyclopediaFilterItem> GetOccupationFilterItems()
		{
			List<EncyclopediaFilterItem> list = new List<EncyclopediaFilterItem>();
			list.Add(new EncyclopediaFilterItem(GameTexts.FindText("str_occupation", "Soldier"), (object s) => ((CharacterObject)s).Occupation == Occupation.Soldier));
			list.Add(new EncyclopediaFilterItem(GameTexts.FindText("str_occupation", "Mercenary"), (object s) => ((CharacterObject)s).Occupation == Occupation.Mercenary));
			list.Add(new EncyclopediaFilterItem(GameTexts.FindText("str_occupation", "Bandit"), (object s) => ((CharacterObject)s).Occupation == Occupation.Bandit));
			return list;
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x00092468 File Offset: 0x00090668
		protected virtual List<EncyclopediaFilterItem> GetCultureFilterItems()
		{
			List<EncyclopediaFilterItem> list = new List<EncyclopediaFilterItem>();
			using (List<CultureObject>.Enumerator enumerator = (from x in Game.Current.ObjectManager.GetObjectTypeList<CultureObject>()
			where x.IsMainCulture
			select x into f
			orderby f.Name.ToString()
			select f).ToList<CultureObject>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CultureObject culture = enumerator.Current;
					if (!culture.IsBandit && culture.StringId != "neutral_culture")
					{
						list.Add(new EncyclopediaFilterItem(culture.Name, (object c) => ((CharacterObject)c).Culture == culture));
					}
				}
			}
			return list;
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x00092564 File Offset: 0x00090764
		protected virtual List<EncyclopediaFilterItem> GetOutlawFilterItems()
		{
			List<EncyclopediaFilterItem> list = new List<EncyclopediaFilterItem>();
			using (List<CultureObject>.Enumerator enumerator = (from x in Game.Current.ObjectManager.GetObjectTypeList<CultureObject>()
			orderby !x.IsMainCulture descending
			select x).ThenBy((CultureObject f) => f.Name.ToString()).ToList<CultureObject>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CultureObject culture = enumerator.Current;
					if (culture.IsBandit)
					{
						list.Add(new EncyclopediaFilterItem(culture.Name, (object c) => ((CharacterObject)c).Culture == culture));
					}
				}
			}
			return list;
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x00092648 File Offset: 0x00090848
		protected override IEnumerable<EncyclopediaSortController> InitializeSortControllers()
		{
			return new List<EncyclopediaSortController>
			{
				new EncyclopediaSortController(new TextObject("{=cc1d7mkq}Tier", null), new DefaultEncyclopediaUnitPage.EncyclopediaListUnitTierComparer()),
				new EncyclopediaSortController(GameTexts.FindText("str_level_tag", null), new DefaultEncyclopediaUnitPage.EncyclopediaListUnitLevelComparer())
			};
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x00092685 File Offset: 0x00090885
		public override string GetViewFullyQualifiedName()
		{
			return "EncyclopediaUnitPage";
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x0009268C File Offset: 0x0009088C
		public override TextObject GetName()
		{
			return GameTexts.FindText("str_encyclopedia_troops", null);
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x00092699 File Offset: 0x00090899
		public override TextObject GetDescriptionText()
		{
			return GameTexts.FindText("str_unit_description", null);
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x000926A6 File Offset: 0x000908A6
		public override string GetStringID()
		{
			return "EncyclopediaUnit";
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000926B0 File Offset: 0x000908B0
		public override bool IsValidEncyclopediaItem(object o)
		{
			CharacterObject characterObject = o as CharacterObject;
			return characterObject != null && !characterObject.IsTemplate && characterObject != null && !characterObject.HiddenInEncyclopedia && ((characterObject != null) ? characterObject.HeroObject : null) == null && (characterObject.Occupation == Occupation.Soldier || characterObject.Occupation == Occupation.Mercenary || characterObject.Occupation == Occupation.Bandit || characterObject.Occupation == Occupation.Gangster || characterObject.Occupation == Occupation.CaravanGuard || (characterObject.Occupation == Occupation.Villager && characterObject.UpgradeTargets.Length != 0));
		}

		// Token: 0x0200061A RID: 1562
		private class EncyclopediaListUnitTierComparer : DefaultEncyclopediaUnitPage.EncyclopediaListUnitComparer
		{
			// Token: 0x060052F1 RID: 21233 RVA: 0x00193833 File Offset: 0x00191A33
			public override int Compare(EncyclopediaListItem x, EncyclopediaListItem y)
			{
				return base.CompareUnits(x, y, DefaultEncyclopediaUnitPage.EncyclopediaListUnitTierComparer._comparison);
			}

			// Token: 0x060052F2 RID: 21234 RVA: 0x00193844 File Offset: 0x00191A44
			public override string GetComparedValueText(EncyclopediaListItem item)
			{
				CharacterObject characterObject;
				if ((characterObject = (item.Object as CharacterObject)) != null)
				{
					return characterObject.Tier.ToString();
				}
				Debug.FailedAssert("Unable to get the tier of a non-character object.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Encyclopedia\\Pages\\DefaultEncyclopediaUnitPage.cs", "GetComparedValueText", 175);
				return "";
			}

			// Token: 0x040019DC RID: 6620
			private static Func<CharacterObject, CharacterObject, int> _comparison = (CharacterObject c1, CharacterObject c2) => c1.Tier.CompareTo(c2.Tier);
		}

		// Token: 0x0200061B RID: 1563
		private class EncyclopediaListUnitLevelComparer : DefaultEncyclopediaUnitPage.EncyclopediaListUnitComparer
		{
			// Token: 0x060052F5 RID: 21237 RVA: 0x001938AC File Offset: 0x00191AAC
			public override int Compare(EncyclopediaListItem x, EncyclopediaListItem y)
			{
				return base.CompareUnits(x, y, DefaultEncyclopediaUnitPage.EncyclopediaListUnitLevelComparer._comparison);
			}

			// Token: 0x060052F6 RID: 21238 RVA: 0x001938BC File Offset: 0x00191ABC
			public override string GetComparedValueText(EncyclopediaListItem item)
			{
				CharacterObject characterObject;
				if ((characterObject = (item.Object as CharacterObject)) != null)
				{
					return characterObject.Level.ToString();
				}
				Debug.FailedAssert("Unable to get the level of a non-character object.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Encyclopedia\\Pages\\DefaultEncyclopediaUnitPage.cs", "GetComparedValueText", 196);
				return "";
			}

			// Token: 0x040019DD RID: 6621
			private static Func<CharacterObject, CharacterObject, int> _comparison = (CharacterObject c1, CharacterObject c2) => c1.Level.CompareTo(c2.Level);
		}

		// Token: 0x0200061C RID: 1564
		public abstract class EncyclopediaListUnitComparer : EncyclopediaListItemComparerBase
		{
			// Token: 0x060052F9 RID: 21241 RVA: 0x00193924 File Offset: 0x00191B24
			public int CompareUnits(EncyclopediaListItem x, EncyclopediaListItem y, Func<CharacterObject, CharacterObject, int> comparison)
			{
				CharacterObject arg;
				CharacterObject arg2;
				if ((arg = (x.Object as CharacterObject)) == null || (arg2 = (y.Object as CharacterObject)) == null)
				{
					Debug.FailedAssert("Both objects should be character objects.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Encyclopedia\\Pages\\DefaultEncyclopediaUnitPage.cs", "CompareUnits", 211);
					return 0;
				}
				int num = comparison(arg, arg2) * (base.IsAscending ? 1 : -1);
				if (num == 0)
				{
					return base.ResolveEquality(x, y);
				}
				return num;
			}
		}
	}
}
