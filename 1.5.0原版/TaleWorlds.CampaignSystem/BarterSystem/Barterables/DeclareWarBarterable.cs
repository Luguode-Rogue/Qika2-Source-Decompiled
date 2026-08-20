using System;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.BarterSystem.Barterables
{
	// Token: 0x020004A2 RID: 1186
	public class DeclareWarBarterable : Barterable
	{
		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06004BF8 RID: 19448 RVA: 0x001817FE File Offset: 0x0017F9FE
		public override string StringID
		{
			get
			{
				return "declare_war_barterable";
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06004BF9 RID: 19449 RVA: 0x00181805 File Offset: 0x0017FA05
		// (set) Token: 0x06004BFA RID: 19450 RVA: 0x0018180D File Offset: 0x0017FA0D
		public IFaction DeclaringFaction { get; private set; }

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06004BFB RID: 19451 RVA: 0x00181816 File Offset: 0x0017FA16
		// (set) Token: 0x06004BFC RID: 19452 RVA: 0x0018181E File Offset: 0x0017FA1E
		public IFaction OtherFaction { get; private set; }

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06004BFD RID: 19453 RVA: 0x00181827 File Offset: 0x0017FA27
		public override TextObject Name
		{
			get
			{
				TextObject textObject = new TextObject("{=GZwNgIon}Declare war against {OTHER_FACTION}", null);
				textObject.SetTextVariable("OTHER_FACTION", this.OtherFaction.Name);
				return textObject;
			}
		}

		// Token: 0x06004BFE RID: 19454 RVA: 0x0018184B File Offset: 0x0017FA4B
		public DeclareWarBarterable(IFaction declaringFaction, IFaction otherFaction) : base(declaringFaction.Leader, null)
		{
			this.DeclaringFaction = declaringFaction;
			this.OtherFaction = otherFaction;
		}

		// Token: 0x06004BFF RID: 19455 RVA: 0x00181868 File Offset: 0x0017FA68
		public override void Apply()
		{
			DeclareWarAction.ApplyByDefault(base.OriginalOwner.MapFaction, this.OtherFaction.MapFaction);
		}

		// Token: 0x06004C00 RID: 19456 RVA: 0x00181888 File Offset: 0x0017FA88
		public override int GetUnitValueForFaction(IFaction faction)
		{
			int result = 0;
			Clan evaluatingClan = (faction is Clan) ? ((Clan)faction) : ((Kingdom)faction).RulingClan;
			if (faction.MapFaction == base.OriginalOwner.MapFaction)
			{
				TextObject textObject;
				result = (int)Campaign.Current.Models.DiplomacyModel.GetScoreOfDeclaringWar(base.OriginalOwner.MapFaction, this.OtherFaction.MapFaction, evaluatingClan, out textObject, false);
			}
			else if (faction.MapFaction == this.OtherFaction.MapFaction)
			{
				TextObject textObject;
				result = (int)Campaign.Current.Models.DiplomacyModel.GetScoreOfDeclaringWar(this.OtherFaction.MapFaction, base.OriginalOwner.MapFaction, evaluatingClan, out textObject, false);
			}
			return result;
		}

		// Token: 0x06004C01 RID: 19457 RVA: 0x0018193C File Offset: 0x0017FB3C
		public override ImageIdentifier GetVisualIdentifier()
		{
			return null;
		}
	}
}
