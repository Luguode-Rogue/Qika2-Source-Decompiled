using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000205 RID: 517
	public class MultiplayerBattleBannerBearersModel : BattleBannerBearersModel
	{
		// Token: 0x06001E45 RID: 7749 RVA: 0x00068644 File Offset: 0x00066844
		public override int GetMinimumFormationTroopCountToBearBanners()
		{
			return int.MaxValue;
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x0006864B File Offset: 0x0006684B
		public override float GetBannerInteractionDistance(Agent interactingAgent)
		{
			return float.MaxValue;
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x00068652 File Offset: 0x00066852
		public override bool CanAgentPickUpAnyBanner(Agent agent)
		{
			return false;
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x00068655 File Offset: 0x00066855
		public override bool CanBannerBearerProvideEffectToFormation(Agent agent, Formation formation)
		{
			return false;
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x00068658 File Offset: 0x00066858
		public override bool CanAgentBecomeBannerBearer(Agent agent)
		{
			return false;
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x0006865B File Offset: 0x0006685B
		public override int GetAgentBannerBearingPriority(Agent agent)
		{
			return 0;
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x0006865E File Offset: 0x0006685E
		public override bool CanFormationDeployBannerBearers(Formation formation)
		{
			return false;
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x00068661 File Offset: 0x00066861
		public override int GetDesiredNumberOfBannerBearersForFormation(Formation formation)
		{
			return 0;
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x00068664 File Offset: 0x00066864
		public override ItemObject GetBannerBearerReplacementWeapon(BasicCharacterObject agentCharacter)
		{
			return null;
		}
	}
}
