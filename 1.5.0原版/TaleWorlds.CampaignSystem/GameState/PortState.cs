using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003B7 RID: 951
	public class PortState : GameState
	{
		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x0600374C RID: 14156 RVA: 0x000DF80A File Offset: 0x000DDA0A
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x000DF80D File Offset: 0x000DDA0D
		public PortState()
		{
			Debug.FailedAssert("do not use parameterless constructor.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\GameState\\PortState.cs", ".ctor", 38);
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x000DF82C File Offset: 0x000DDA2C
		public PortState(PartyBase leftOwner, PartyBase rightOwner, PortScreenModes portScreenMode)
		{
			this.PortScreenMode = portScreenMode;
			this.LeftOwner = leftOwner;
			this.RightOwner = rightOwner;
			this.LeftShips = ((leftOwner != null) ? leftOwner.Ships : null);
			this.RightShips = ((rightOwner != null) ? rightOwner.Ships : null);
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x000DF878 File Offset: 0x000DDA78
		public PortState(PartyBase leftOwner, PartyBase rightOwner, Action onEndAction, PortScreenModes portScreenMode)
		{
			this.PortScreenMode = portScreenMode;
			this.LeftOwner = leftOwner;
			this.RightOwner = rightOwner;
			this.LeftShips = ((leftOwner != null) ? leftOwner.Ships : null);
			this.RightShips = ((rightOwner != null) ? rightOwner.Ships : null);
			this.OnEndAction = onEndAction;
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x000DF8CC File Offset: 0x000DDACC
		public PortState(MBReadOnlyList<Ship> leftShips, MBReadOnlyList<Ship> rightShips, PortScreenModes portScreenMode)
		{
			this.PortScreenMode = portScreenMode;
			this.LeftOwner = null;
			this.RightOwner = null;
			this.LeftShips = leftShips;
			this.RightShips = rightShips;
		}

		// Token: 0x06003751 RID: 14161 RVA: 0x000DF8F7 File Offset: 0x000DDAF7
		public PortState(PartyBase leftOwner, PartyBase rightOwner, MBReadOnlyList<Ship> leftShips, MBReadOnlyList<Ship> rightShips, PortScreenModes portScreenMode)
		{
			this.PortScreenMode = portScreenMode;
			this.LeftOwner = leftOwner;
			this.RightOwner = rightOwner;
			this.LeftShips = leftShips;
			this.RightShips = rightShips;
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x000DF924 File Offset: 0x000DDB24
		public PortState(PartyBase leftOwner, PartyBase rightOwner, MBReadOnlyList<Ship> leftShips, MBReadOnlyList<Ship> rightShips, Action onEndAction, PortScreenModes portScreenMode)
		{
			this.PortScreenMode = portScreenMode;
			this.LeftOwner = leftOwner;
			this.RightOwner = rightOwner;
			this.LeftShips = leftShips;
			this.RightShips = rightShips;
			this.OnEndAction = onEndAction;
		}

		// Token: 0x06003753 RID: 14163 RVA: 0x000DF959 File Offset: 0x000DDB59
		public PortState(Settlement settlement, PartyBase rightOwner, PortScreenModes portScreenMode)
		{
			this.PortScreenMode = portScreenMode;
			this.LeftOwner = settlement.Party;
			this.RightOwner = rightOwner;
			this.LeftShips = settlement.Party.Ships;
			this.RightShips = rightOwner.Ships;
		}

		// Token: 0x06003754 RID: 14164 RVA: 0x000DF998 File Offset: 0x000DDB98
		protected override void OnFinalize()
		{
			base.OnFinalize();
			Action onEndAction = this.OnEndAction;
			if (onEndAction == null)
			{
				return;
			}
			onEndAction();
		}

		// Token: 0x04000F7A RID: 3962
		public readonly PortScreenModes PortScreenMode;

		// Token: 0x04000F7B RID: 3963
		public readonly PartyBase LeftOwner;

		// Token: 0x04000F7C RID: 3964
		public readonly PartyBase RightOwner;

		// Token: 0x04000F7D RID: 3965
		public readonly MBReadOnlyList<Ship> LeftShips;

		// Token: 0x04000F7E RID: 3966
		public readonly MBReadOnlyList<Ship> RightShips;

		// Token: 0x04000F7F RID: 3967
		public readonly Action OnEndAction;
	}
}
