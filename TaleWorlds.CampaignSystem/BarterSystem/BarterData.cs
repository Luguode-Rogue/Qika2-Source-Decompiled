using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.BarterSystem
{
	// Token: 0x02000497 RID: 1175
	public class BarterData
	{
		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06004B9C RID: 19356 RVA: 0x00180C35 File Offset: 0x0017EE35
		public IFaction OffererMapFaction
		{
			get
			{
				Hero offererHero = this.OffererHero;
				return ((offererHero != null) ? offererHero.MapFaction : null) ?? this.OffererParty.MapFaction;
			}
		}

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06004B9D RID: 19357 RVA: 0x00180C58 File Offset: 0x0017EE58
		public IFaction OtherMapFaction
		{
			get
			{
				Hero otherHero = this.OtherHero;
				return ((otherHero != null) ? otherHero.MapFaction : null) ?? this.OtherParty.MapFaction;
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06004B9E RID: 19358 RVA: 0x00180C7B File Offset: 0x0017EE7B
		public bool IsAiBarter { get; }

		// Token: 0x06004B9F RID: 19359 RVA: 0x00180C84 File Offset: 0x0017EE84
		public BarterData(Hero offerer, Hero other, PartyBase offererParty, PartyBase otherParty, BarterManager.BarterContextInitializer contextInitializer = null, int persuasionCostReduction = 0, bool isAiBarter = false)
		{
			this.OffererParty = offererParty;
			this.OtherParty = otherParty;
			this.OffererHero = offerer;
			this.OtherHero = other;
			this.ContextInitializer = contextInitializer;
			this.PersuasionCostReduction = persuasionCostReduction;
			this._barterables = new List<Barterable>(16);
			this._barterGroups = Campaign.Current.Models.DiplomacyModel.GetBarterGroups().ToList<BarterGroup>();
			this.IsAiBarter = isAiBarter;
		}

		// Token: 0x06004BA0 RID: 19360 RVA: 0x00180CF8 File Offset: 0x0017EEF8
		public void AddBarterable<T>(Barterable barterable, bool isContextDependent = false)
		{
			foreach (BarterGroup barterGroup in this._barterGroups)
			{
				if (barterGroup is T)
				{
					barterable.Initialize(barterGroup, isContextDependent);
					this._barterables.Add(barterable);
					break;
				}
			}
		}

		// Token: 0x06004BA1 RID: 19361 RVA: 0x00180D64 File Offset: 0x0017EF64
		public void AddBarterGroup(BarterGroup barterGroup)
		{
			this._barterGroups.Add(barterGroup);
		}

		// Token: 0x06004BA2 RID: 19362 RVA: 0x00180D72 File Offset: 0x0017EF72
		public List<BarterGroup> GetBarterGroups()
		{
			return this._barterGroups;
		}

		// Token: 0x06004BA3 RID: 19363 RVA: 0x00180D7A File Offset: 0x0017EF7A
		public List<Barterable> GetBarterables()
		{
			return this._barterables;
		}

		// Token: 0x06004BA4 RID: 19364 RVA: 0x00180D84 File Offset: 0x0017EF84
		public BarterGroup GetBarterGroup<T>()
		{
			IEnumerable<T> source = this._barterGroups.OfType<T>();
			if (source.IsEmpty<T>())
			{
				return null;
			}
			return source.First<T>() as BarterGroup;
		}

		// Token: 0x06004BA5 RID: 19365 RVA: 0x00180DB7 File Offset: 0x0017EFB7
		public List<Barterable> GetOfferedBarterables()
		{
			return (from barterable in this.GetBarterables()
			where barterable.IsOffered
			select barterable).ToList<Barterable>();
		}

		// Token: 0x04001505 RID: 5381
		public readonly Hero OffererHero;

		// Token: 0x04001506 RID: 5382
		public readonly Hero OtherHero;

		// Token: 0x04001507 RID: 5383
		public readonly PartyBase OffererParty;

		// Token: 0x04001508 RID: 5384
		public readonly PartyBase OtherParty;

		// Token: 0x04001509 RID: 5385
		private List<Barterable> _barterables;

		// Token: 0x0400150A RID: 5386
		private List<BarterGroup> _barterGroups;

		// Token: 0x0400150B RID: 5387
		public readonly BarterManager.BarterContextInitializer ContextInitializer;

		// Token: 0x0400150C RID: 5388
		public readonly int PersuasionCostReduction;
	}
}
