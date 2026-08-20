using System;
using System.Linq;
using NetworkMessages.FromClient;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.FactionBanVote
{
	// Token: 0x0200009D RID: 157
	public class MultiplayerFactionBanVM : ViewModel
	{
		// Token: 0x06000F2E RID: 3886 RVA: 0x0002EC98 File Offset: 0x0002CE98
		public MultiplayerFactionBanVM()
		{
			this.SelectTitle = "SELECT FACTION";
			this.BanTitle = "BAN FACTION";
			this._banList = new MBBindingList<MultiplayerFactionBanVoteVM>();
			foreach (BasicCultureObject culture in MultiplayerClassDivisions.AvailableCultures)
			{
				this._banList.Add(new MultiplayerFactionBanVoteVM(culture, new Action<MultiplayerFactionBanVoteVM>(this.OnBanFaction)));
			}
			this._selectList = new MBBindingList<MultiplayerFactionBanVoteVM>();
			foreach (BasicCultureObject culture2 in MultiplayerClassDivisions.AvailableCultures)
			{
				this._selectList.Add(new MultiplayerFactionBanVoteVM(culture2, new Action<MultiplayerFactionBanVoteVM>(this.OnSelectFaction)));
			}
			foreach (MultiplayerFactionBanVoteVM multiplayerFactionBanVoteVM in this._selectList)
			{
				if (multiplayerFactionBanVoteVM.IsEnabled)
				{
					multiplayerFactionBanVoteVM.IsSelected = true;
					break;
				}
			}
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0002EDC8 File Offset: 0x0002CFC8
		public override void RefreshValues()
		{
			base.RefreshValues();
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0002EDD0 File Offset: 0x0002CFD0
		public override void OnFinalize()
		{
			base.OnFinalize();
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0002EDD8 File Offset: 0x0002CFD8
		private void OnSelectFaction(MultiplayerFactionBanVoteVM vote)
		{
			MultiplayerFactionBanVM.VoteForCulture(CultureVoteTypes.Select, vote.Culture);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0002EDE6 File Offset: 0x0002CFE6
		private void OnBanFaction(MultiplayerFactionBanVoteVM vote)
		{
			MultiplayerFactionBanVM.VoteForCulture(CultureVoteTypes.Ban, vote.Culture);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0002EDF4 File Offset: 0x0002CFF4
		private void Refresh()
		{
			foreach (MultiplayerFactionBanVoteVM multiplayerFactionBanVoteVM in this._banList)
			{
				multiplayerFactionBanVoteVM.IsSelected = false;
				multiplayerFactionBanVoteVM.IsEnabled = false;
			}
			MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
			bool flag = false;
			foreach (MultiplayerFactionBanVoteVM multiplayerFactionBanVoteVM2 in this._selectList)
			{
				if (flag)
				{
					multiplayerFactionBanVoteVM2.IsSelected = true;
					flag = false;
					break;
				}
				if (component.VotedForBan == multiplayerFactionBanVoteVM2.Culture)
				{
					multiplayerFactionBanVoteVM2.IsEnabled = false;
					if (multiplayerFactionBanVoteVM2.IsSelected)
					{
						multiplayerFactionBanVoteVM2.IsSelected = false;
						flag = true;
					}
				}
			}
			if (flag)
			{
				MultiplayerFactionBanVoteVM multiplayerFactionBanVoteVM3 = this._selectList.FirstOrDefault((MultiplayerFactionBanVoteVM s) => s.IsEnabled);
				if (multiplayerFactionBanVoteVM3 != null)
				{
					multiplayerFactionBanVoteVM3.IsSelected = true;
				}
			}
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x0002EEF8 File Offset: 0x0002D0F8
		private static void VoteForCulture(CultureVoteTypes voteType, BasicCultureObject culture)
		{
			MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
			if (GameNetwork.IsServer)
			{
				component.HandleVoteChange(voteType, culture);
				return;
			}
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new CultureVoteClient(voteType, culture));
				GameNetwork.EndModuleEventAsClient();
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x0002EF3D File Offset: 0x0002D13D
		// (set) Token: 0x06000F36 RID: 3894 RVA: 0x0002EF45 File Offset: 0x0002D145
		[DataSourceProperty]
		public MBBindingList<MultiplayerFactionBanVoteVM> SelectList
		{
			get
			{
				return this._selectList;
			}
			set
			{
				if (value != this._selectList)
				{
					this._selectList = value;
					base.OnPropertyChangedWithValue<MBBindingList<MultiplayerFactionBanVoteVM>>(value, "SelectList");
				}
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x0002EF63 File Offset: 0x0002D163
		// (set) Token: 0x06000F38 RID: 3896 RVA: 0x0002EF6B File Offset: 0x0002D16B
		[DataSourceProperty]
		public MBBindingList<MultiplayerFactionBanVoteVM> BanList
		{
			get
			{
				return this._banList;
			}
			set
			{
				if (value != this._banList)
				{
					this._banList = value;
					base.OnPropertyChangedWithValue<MBBindingList<MultiplayerFactionBanVoteVM>>(value, "BanList");
				}
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x0002EF89 File Offset: 0x0002D189
		// (set) Token: 0x06000F3A RID: 3898 RVA: 0x0002EF91 File Offset: 0x0002D191
		[DataSourceProperty]
		public string SelectTitle
		{
			get
			{
				return this._selectTitle;
			}
			set
			{
				if (value != this._selectTitle)
				{
					this._selectTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "SelectTitle");
				}
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x0002EFB4 File Offset: 0x0002D1B4
		// (set) Token: 0x06000F3C RID: 3900 RVA: 0x0002EFBC File Offset: 0x0002D1BC
		[DataSourceProperty]
		public string BanTitle
		{
			get
			{
				return this._banTitle;
			}
			set
			{
				if (value != this._banTitle)
				{
					this._banTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "BanTitle");
				}
			}
		}

		// Token: 0x04000701 RID: 1793
		private MBBindingList<MultiplayerFactionBanVoteVM> _banList;

		// Token: 0x04000702 RID: 1794
		private MBBindingList<MultiplayerFactionBanVoteVM> _selectList;

		// Token: 0x04000703 RID: 1795
		private string _selectTitle;

		// Token: 0x04000704 RID: 1796
		private string _banTitle;
	}
}
