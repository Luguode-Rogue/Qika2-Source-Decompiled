using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.Encyclopedia.Pages
{
	// Token: 0x0200018C RID: 396
	[EncyclopediaModel(new Type[]
	{
		typeof(ShipHull)
	})]
	public class DefaultEncyclopediaShipPage : EncyclopediaPage
	{
		// Token: 0x06001C5C RID: 7260 RVA: 0x00091D9C File Offset: 0x0008FF9C
		public DefaultEncyclopediaShipPage()
		{
			base.HomePageOrderIndex = 200;
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x00091DB0 File Offset: 0x0008FFB0
		public override bool IsRelevant()
		{
			MBObjectManager instance = MBObjectManager.Instance;
			if (instance == null)
			{
				return false;
			}
			MBReadOnlyList<ShipHull> objectTypeList = instance.GetObjectTypeList<ShipHull>();
			int? num = (objectTypeList != null) ? new int?(objectTypeList.Count) : null;
			int num2 = 0;
			return num.GetValueOrDefault() > num2 & num != null;
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x00091DFB File Offset: 0x0008FFFB
		protected override IEnumerable<EncyclopediaListItem> InitializeListItems()
		{
			List<ShipHull> list = new List<ShipHull>();
			foreach (CultureObject cultureObject in MBObjectManager.Instance.GetObjectTypeList<CultureObject>())
			{
				if (cultureObject.IsMainCulture && cultureObject.AvailableShipHulls.Count > 0)
				{
					list.AddRange(cultureObject.AvailableShipHulls);
				}
			}
			MBReadOnlyList<ShipHull> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<ShipHull>();
			list.AddRange(from x in objectTypeList
			where x.StringId == "fishing_ship" || x.StringId == "southern_fishing_ship"
			select x);
			using (IEnumerator<ShipHull> enumerator2 = list.Distinct<ShipHull>().GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ShipHull shipHull = enumerator2.Current;
					TextObject textObject = null;
					if (this.IsValidEncyclopediaItem(shipHull))
					{
						textObject = shipHull.Name;
					}
					string name = ((textObject != null) ? textObject.ToString() : null) ?? string.Empty;
					yield return new EncyclopediaListItem(shipHull, name, "", shipHull.StringId, base.GetIdentifier(typeof(ShipHull)), DefaultEncyclopediaShipPage.CanPlayerSeeValuesOf(shipHull), delegate()
					{
						InformationManager.ShowTooltip(typeof(ShipHull), new object[]
						{
							shipHull
						});
					});
				}
			}
			IEnumerator<ShipHull> enumerator2 = null;
			yield break;
			yield break;
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x00091E0C File Offset: 0x0009000C
		protected override IEnumerable<EncyclopediaFilterGroup> InitializeFilterItems()
		{
			List<EncyclopediaFilterGroup> list = new List<EncyclopediaFilterGroup>();
			List<EncyclopediaFilterItem> list2 = new List<EncyclopediaFilterItem>();
			using (List<CultureObject>.Enumerator enumerator = (from x in Game.Current.ObjectManager.GetObjectTypeList<CultureObject>()
			where x.IsMainCulture
			select x into f
			orderby f.Name.ToString()
			select f).ToList<CultureObject>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CultureObject culture = enumerator.Current;
					if (culture.StringId != "neutral_culture" && culture.CanHaveSettlement)
					{
						list2.Add(new EncyclopediaFilterItem(culture.Name, (object c) => culture.AvailableShipHulls.Contains((ShipHull)c)));
					}
				}
			}
			list.Add(new EncyclopediaFilterGroup(list2, GameTexts.FindText("str_culture", null)));
			List<EncyclopediaFilterItem> list3 = new List<EncyclopediaFilterItem>();
			list3.Add(new EncyclopediaFilterItem(GameTexts.FindText("str_ship_type", "heavy"), delegate(object s)
			{
				ShipHull shipHull;
				return (shipHull = (s as ShipHull)) != null && shipHull.Type == ShipHull.ShipType.Heavy;
			}));
			list3.Add(new EncyclopediaFilterItem(GameTexts.FindText("str_ship_type", "medium"), delegate(object s)
			{
				ShipHull shipHull;
				return (shipHull = (s as ShipHull)) != null && shipHull.Type == ShipHull.ShipType.Medium;
			}));
			list3.Add(new EncyclopediaFilterItem(GameTexts.FindText("str_ship_type", "light"), delegate(object s)
			{
				ShipHull shipHull;
				return (shipHull = (s as ShipHull)) != null && shipHull.Type == ShipHull.ShipType.Light;
			}));
			List<EncyclopediaFilterItem> filters = list3;
			list.Add(new EncyclopediaFilterGroup(filters, new TextObject("{=sqdzHOPe}Class", null)));
			List<EncyclopediaFilterItem> filters2 = new List<EncyclopediaFilterItem>
			{
				new EncyclopediaFilterItem(new TextObject("{=bXJLb0BE}Hybrid", null), delegate(object s)
				{
					ShipHull shipHull;
					MissionShipObject @object;
					return (shipHull = (s as ShipHull)) != null && (@object = MBObjectManager.Instance.GetObject<MissionShipObject>(shipHull.MissionShipObjectId)) != null && this.HasSailOfType(@object, SailType.Square) && this.HasSailOfType(@object, SailType.Lateen);
				}),
				new EncyclopediaFilterItem(new TextObject("{=kNxD2oer}Lateen", null), delegate(object s)
				{
					ShipHull shipHull;
					return (shipHull = (s as ShipHull)) != null && this.HasSailOfType(MBObjectManager.Instance.GetObject<MissionShipObject>(shipHull.MissionShipObjectId), SailType.Lateen);
				}),
				new EncyclopediaFilterItem(new TextObject("{=squareSail}Square", null), delegate(object s)
				{
					ShipHull shipHull;
					return (shipHull = (s as ShipHull)) != null && this.HasSailOfType(MBObjectManager.Instance.GetObject<MissionShipObject>(shipHull.MissionShipObjectId), SailType.Square);
				})
			};
			list.Add(new EncyclopediaFilterGroup(filters2, new TextObject("{=UIb3IW3f}Sail Type", null)));
			return list;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00092078 File Offset: 0x00090278
		private bool HasSailOfType(MissionShipObject ship, SailType sailType)
		{
			return ship != null && ship.HasSails && ship.Sails.Any((ShipSail x) => x.Type == sailType);
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x000920B8 File Offset: 0x000902B8
		protected override IEnumerable<EncyclopediaSortController> InitializeSortControllers()
		{
			return new List<EncyclopediaSortController>
			{
				new EncyclopediaSortController(new TextObject("{=sqdzHOPe}Class", null), new DefaultEncyclopediaShipPage.EncyclopediaListShipClassComparer()),
				new EncyclopediaSortController(new TextObject("{=UbZL2BJQ}Hitpoints", null), new DefaultEncyclopediaShipPage.EncyclopediaListShipHealthComparer()),
				new EncyclopediaSortController(new TextObject("{=FQ2m5e5E}Slots", null), new DefaultEncyclopediaShipPage.EncyclopediaListShipSlotCountComparer())
			};
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x0009211B File Offset: 0x0009031B
		public override string GetViewFullyQualifiedName()
		{
			return "EncyclopediaShipPage";
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x00092122 File Offset: 0x00090322
		public override string GetStringID()
		{
			return "EncyclopediaShip";
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x00092129 File Offset: 0x00090329
		public override TextObject GetName()
		{
			return GameTexts.FindText("str_encyclopedia_ships", null);
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x00092136 File Offset: 0x00090336
		public override MBObjectBase GetObject(string typeName, string stringID)
		{
			return MBObjectManager.Instance.GetObject<ShipHull>(stringID);
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00092144 File Offset: 0x00090344
		public override bool IsValidEncyclopediaItem(object o)
		{
			ShipHull shipHull;
			return (shipHull = (o as ShipHull)) != null && shipHull.IsReady && shipHull.IsInitialized;
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x0009216D File Offset: 0x0009036D
		private static bool CanPlayerSeeValuesOf(ShipHull shipHull)
		{
			return true;
		}

		// Token: 0x02000611 RID: 1553
		private class EncyclopediaListShipClassComparer : DefaultEncyclopediaShipPage.EncyclopediaListShipComparer
		{
			// Token: 0x060052CB RID: 21195 RVA: 0x001931A4 File Offset: 0x001913A4
			public override int Compare(EncyclopediaListItem x, EncyclopediaListItem y)
			{
				return base.CompareShips(x, y, DefaultEncyclopediaShipPage.EncyclopediaListShipClassComparer._comparison);
			}

			// Token: 0x060052CC RID: 21196 RVA: 0x001931B4 File Offset: 0x001913B4
			public override string GetComparedValueText(EncyclopediaListItem item)
			{
				ShipHull shipHull;
				if ((shipHull = (item.Object as ShipHull)) == null)
				{
					Debug.FailedAssert("Unable to get the class of a ship object.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Encyclopedia\\Pages\\DefaultEncyclopediaShipPage.cs", "GetComparedValueText", 164);
					return "";
				}
				if (!DefaultEncyclopediaShipPage.CanPlayerSeeValuesOf(shipHull))
				{
					return this._missingValue.ToString();
				}
				return shipHull.Type.ToString();
			}

			// Token: 0x040019CA RID: 6602
			private static Func<ShipHull, ShipHull, int> _comparison = (ShipHull s1, ShipHull s2) => s1.Type.CompareTo(s2.Type);
		}

		// Token: 0x02000612 RID: 1554
		private class EncyclopediaListShipSlotCountComparer : DefaultEncyclopediaShipPage.EncyclopediaListShipComparer
		{
			// Token: 0x060052CF RID: 21199 RVA: 0x00193236 File Offset: 0x00191436
			public override int Compare(EncyclopediaListItem x, EncyclopediaListItem y)
			{
				return base.CompareShips(x, y, DefaultEncyclopediaShipPage.EncyclopediaListShipSlotCountComparer._comparison);
			}

			// Token: 0x060052D0 RID: 21200 RVA: 0x00193248 File Offset: 0x00191448
			public override string GetComparedValueText(EncyclopediaListItem item)
			{
				ShipHull shipHull;
				if ((shipHull = (item.Object as ShipHull)) == null)
				{
					Debug.FailedAssert("Unable to get the availableSlotCount of a ship object.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Encyclopedia\\Pages\\DefaultEncyclopediaShipPage.cs", "GetComparedValueText", 192);
					return "";
				}
				if (!DefaultEncyclopediaShipPage.CanPlayerSeeValuesOf(shipHull))
				{
					return this._missingValue.ToString();
				}
				return shipHull.AvailableSlots.Count.ToString();
			}

			// Token: 0x040019CB RID: 6603
			private static Func<ShipHull, ShipHull, int> _comparison = (ShipHull s1, ShipHull s2) => s1.AvailableSlots.Count.CompareTo(s2.AvailableSlots.Count);
		}

		// Token: 0x02000613 RID: 1555
		private class EncyclopediaListShipHealthComparer : DefaultEncyclopediaShipPage.EncyclopediaListShipComparer
		{
			// Token: 0x060052D3 RID: 21203 RVA: 0x001932C9 File Offset: 0x001914C9
			public override int Compare(EncyclopediaListItem x, EncyclopediaListItem y)
			{
				return base.CompareShips(x, y, DefaultEncyclopediaShipPage.EncyclopediaListShipHealthComparer._comparison);
			}

			// Token: 0x060052D4 RID: 21204 RVA: 0x001932D8 File Offset: 0x001914D8
			public override string GetComparedValueText(EncyclopediaListItem item)
			{
				ShipHull shipHull;
				if ((shipHull = (item.Object as ShipHull)) == null)
				{
					Debug.FailedAssert("Unable to get the hitPoints between a ship object and the player.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Encyclopedia\\Pages\\DefaultEncyclopediaShipPage.cs", "GetComparedValueText", 222);
					return "";
				}
				if (!DefaultEncyclopediaShipPage.CanPlayerSeeValuesOf(shipHull))
				{
					return this._missingValue.ToString();
				}
				int maxHitPoints = shipHull.MaxHitPoints;
				MBTextManager.SetTextVariable("NUMBER", maxHitPoints);
				return maxHitPoints.ToString();
			}

			// Token: 0x040019CC RID: 6604
			private static Func<ShipHull, ShipHull, int> _comparison = (ShipHull s1, ShipHull s2) => s1.MaxHitPoints.CompareTo(s2.MaxHitPoints);
		}

		// Token: 0x02000614 RID: 1556
		public abstract class EncyclopediaListShipComparer : EncyclopediaListItemComparerBase
		{
			// Token: 0x060052D7 RID: 21207 RVA: 0x00193360 File Offset: 0x00191560
			protected bool CompareVisibility(ShipHull s1, ShipHull s2, out int comparisonResult)
			{
				bool flag = DefaultEncyclopediaShipPage.CanPlayerSeeValuesOf(s1);
				bool flag2 = DefaultEncyclopediaShipPage.CanPlayerSeeValuesOf(s2);
				if (!flag && !flag2)
				{
					comparisonResult = 0;
					return true;
				}
				if (!flag)
				{
					comparisonResult = (base.IsAscending ? 1 : -1);
					return true;
				}
				if (!flag2)
				{
					comparisonResult = (base.IsAscending ? -1 : 1);
					return true;
				}
				comparisonResult = 0;
				return false;
			}

			// Token: 0x060052D8 RID: 21208 RVA: 0x001933B0 File Offset: 0x001915B0
			protected int CompareShips(EncyclopediaListItem x, EncyclopediaListItem y, Func<ShipHull, ShipHull, int> comparison)
			{
				ShipHull shipHull;
				ShipHull shipHull2;
				if ((shipHull = (x.Object as ShipHull)) == null || (shipHull2 = (y.Object as ShipHull)) == null)
				{
					Debug.FailedAssert("Both objects should be shipHull.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Encyclopedia\\Pages\\DefaultEncyclopediaShipPage.cs", "CompareShips", 271);
					return 0;
				}
				int num;
				if (this.CompareVisibility(shipHull, shipHull2, out num))
				{
					if (num == 0)
					{
						return base.ResolveEquality(x, y);
					}
					return num * (base.IsAscending ? 1 : -1);
				}
				else
				{
					int num2 = comparison(shipHull, shipHull2) * (base.IsAscending ? 1 : -1);
					if (num2 == 0)
					{
						return base.ResolveEquality(x, y);
					}
					return num2;
				}
			}

			// Token: 0x0200090F RID: 2319
			// (Invoke) Token: 0x06006CDD RID: 27869
			protected delegate bool ShipVisibilityComparerDelegate(ShipHull s1, ShipHull s2, out int comparisonResult);
		}
	}
}
