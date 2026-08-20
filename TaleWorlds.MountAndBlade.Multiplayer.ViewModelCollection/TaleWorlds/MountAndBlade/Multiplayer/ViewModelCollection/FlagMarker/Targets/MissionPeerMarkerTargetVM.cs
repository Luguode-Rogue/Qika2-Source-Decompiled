using System;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.FlagMarker.Targets
{
	// Token: 0x0200009B RID: 155
	public class MissionPeerMarkerTargetVM : MissionMarkerTargetVM
	{
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x0002E9C7 File Offset: 0x0002CBC7
		// (set) Token: 0x06000F21 RID: 3873 RVA: 0x0002E9CF File Offset: 0x0002CBCF
		public MissionPeer TargetPeer { get; private set; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x0002E9D8 File Offset: 0x0002CBD8
		public override Vec3 WorldPosition
		{
			get
			{
				MissionPeer targetPeer = this.TargetPeer;
				if (((targetPeer != null) ? targetPeer.ControlledAgent : null) != null)
				{
					return this.TargetPeer.ControlledAgent.Position + new Vec3(0f, 0f, this.TargetPeer.ControlledAgent.GetEyeGlobalHeight(), -1f);
				}
				Debug.FailedAssert("No target found!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\FlagMarker\\Targets\\MissionPeerMarkerTargetVM.cs", "WorldPosition", 27);
				return Vec3.One;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0002EA4E File Offset: 0x0002CC4E
		protected override float HeightOffset
		{
			get
			{
				return 0.75f;
			}
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0002EA55 File Offset: 0x0002CC55
		public MissionPeerMarkerTargetVM(MissionPeer peer, bool isFriend) : base(MissionMarkerType.Peer)
		{
			this.TargetPeer = peer;
			this._isFriend = isFriend;
			base.Name = peer.DisplayedName;
			this.SetVisual();
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0002EA80 File Offset: 0x0002CC80
		private void SetVisual()
		{
			string color = "#FFFFFFFF";
			if (NetworkMain.GameClient.IsInParty && NetworkMain.GameClient.PlayersInParty.Any((PartyPlayerInLobbyClient p) => p.PlayerId.Equals(this.TargetPeer.Peer.Id)))
			{
				color = "#00FF00FF";
			}
			else if (this._isFriend)
			{
				color = "#FFFF00FF";
			}
			else if (NetworkMain.GameClient.IsInClan && NetworkMain.GameClient.PlayersInClan.Any((ClanPlayer p) => p.PlayerId.Equals(this.TargetPeer.Peer.Id)))
			{
				color = "#00FFFFFF";
			}
			uint color2 = TaleWorlds.Library.Color.ConvertStringToColor("#FFFFFFFF").ToUnsignedInteger();
			uint color3 = TaleWorlds.Library.Color.ConvertStringToColor(color).ToUnsignedInteger();
			base.RefreshColor(color2, color3);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0002EB2D File Offset: 0x0002CD2D
		public override void UpdateScreenPosition(Camera missionCamera)
		{
			MissionPeer targetPeer = this.TargetPeer;
			if (((targetPeer != null) ? targetPeer.ControlledAgent : null) == null)
			{
				return;
			}
			base.UpdateScreenPosition(missionCamera);
		}

		// Token: 0x040006FA RID: 1786
		private const string _partyMemberColor = "#00FF00FF";

		// Token: 0x040006FB RID: 1787
		private const string _friendColor = "#FFFF00FF";

		// Token: 0x040006FC RID: 1788
		private const string _clanMemberColor = "#00FFFFFF";

		// Token: 0x040006FD RID: 1789
		private bool _isFriend;
	}
}
