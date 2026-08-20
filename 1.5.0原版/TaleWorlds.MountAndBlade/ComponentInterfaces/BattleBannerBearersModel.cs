using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x02000402 RID: 1026
	public abstract class BattleBannerBearersModel : MBGameModel<BattleBannerBearersModel>
	{
		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06003825 RID: 14373 RVA: 0x000E7913 File Offset: 0x000E5B13
		protected BannerBearerLogic BannerBearerLogic
		{
			get
			{
				return this._bannerBearerLogic;
			}
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x000E791B File Offset: 0x000E5B1B
		public void InitializeModel(BannerBearerLogic bannerBearerLogic)
		{
			this._bannerBearerLogic = bannerBearerLogic;
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x000E7924 File Offset: 0x000E5B24
		public void FinalizeModel()
		{
			this._bannerBearerLogic = null;
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x000E7930 File Offset: 0x000E5B30
		public bool IsFormationBanner(Formation formation, SpawnedItemEntity item)
		{
			if (formation == null)
			{
				return false;
			}
			BannerBearerLogic bannerBearerLogic = this.BannerBearerLogic;
			return bannerBearerLogic != null && bannerBearerLogic.IsFormationBanner(formation, item);
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x000E7958 File Offset: 0x000E5B58
		public bool IsBannerSearchingAgent(Agent agent)
		{
			BannerBearerLogic bannerBearerLogic = this.BannerBearerLogic;
			return bannerBearerLogic != null && bannerBearerLogic.IsBannerSearchingAgent(agent);
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x000E7978 File Offset: 0x000E5B78
		public bool IsInteractableFormationBanner(SpawnedItemEntity item, Agent interactingAgent)
		{
			BannerBearerLogic bannerBearerLogic = this.BannerBearerLogic;
			Formation formation = (bannerBearerLogic != null) ? bannerBearerLogic.GetFormationFromBanner(item) : null;
			return formation == null || formation.Captain == interactingAgent || interactingAgent.Formation == formation || (interactingAgent.IsPlayerControlled && interactingAgent.Team == formation.Team);
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x000E79CA File Offset: 0x000E5BCA
		public bool HasFormationBanner(Formation formation)
		{
			if (formation == null)
			{
				return false;
			}
			BannerBearerLogic bannerBearerLogic = this.BannerBearerLogic;
			return ((bannerBearerLogic != null) ? bannerBearerLogic.GetFormationBanner(formation) : null) != null;
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x000E79E8 File Offset: 0x000E5BE8
		public bool HasBannerOnGround(Formation formation)
		{
			if (formation == null)
			{
				return false;
			}
			BannerBearerLogic bannerBearerLogic = this.BannerBearerLogic;
			return bannerBearerLogic != null && bannerBearerLogic.HasBannerOnGround(formation);
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x000E7A0D File Offset: 0x000E5C0D
		public ItemObject GetFormationBanner(Formation formation)
		{
			if (formation == null)
			{
				return null;
			}
			BannerBearerLogic bannerBearerLogic = this.BannerBearerLogic;
			if (bannerBearerLogic == null)
			{
				return null;
			}
			return bannerBearerLogic.GetFormationBanner(formation);
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x000E7A28 File Offset: 0x000E5C28
		public List<Agent> GetFormationBannerBearers(Formation formation)
		{
			if (formation == null)
			{
				return new List<Agent>();
			}
			BannerBearerLogic bannerBearerLogic = this.BannerBearerLogic;
			if (bannerBearerLogic != null)
			{
				return bannerBearerLogic.GetFormationBannerBearers(formation);
			}
			return new List<Agent>();
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x000E7A55 File Offset: 0x000E5C55
		public BannerComponent GetActiveBanner(Formation formation)
		{
			if (formation == null)
			{
				return null;
			}
			BannerBearerLogic bannerBearerLogic = this.BannerBearerLogic;
			if (bannerBearerLogic == null)
			{
				return null;
			}
			return bannerBearerLogic.GetActiveBanner(formation);
		}

		// Token: 0x06003830 RID: 14384
		public abstract int GetMinimumFormationTroopCountToBearBanners();

		// Token: 0x06003831 RID: 14385
		public abstract float GetBannerInteractionDistance(Agent interactingAgent);

		// Token: 0x06003832 RID: 14386
		public abstract bool CanBannerBearerProvideEffectToFormation(Agent agent, Formation formation);

		// Token: 0x06003833 RID: 14387
		public abstract bool CanAgentPickUpAnyBanner(Agent agent);

		// Token: 0x06003834 RID: 14388
		public abstract bool CanAgentBecomeBannerBearer(Agent agent);

		// Token: 0x06003835 RID: 14389
		public abstract int GetAgentBannerBearingPriority(Agent agent);

		// Token: 0x06003836 RID: 14390
		public abstract bool CanFormationDeployBannerBearers(Formation formation);

		// Token: 0x06003837 RID: 14391
		public abstract int GetDesiredNumberOfBannerBearersForFormation(Formation formation);

		// Token: 0x06003838 RID: 14392
		public abstract ItemObject GetBannerBearerReplacementWeapon(BasicCharacterObject agentCharacter);

		// Token: 0x0400180F RID: 6159
		public const float DefaultDetachmentCostMultiplier = 10f;

		// Token: 0x04001810 RID: 6160
		private BannerBearerLogic _bannerBearerLogic;
	}
}
