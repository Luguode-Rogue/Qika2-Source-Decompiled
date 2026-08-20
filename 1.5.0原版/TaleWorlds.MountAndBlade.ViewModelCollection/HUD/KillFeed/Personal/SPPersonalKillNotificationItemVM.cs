using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD.KillFeed.Personal
{
	// Token: 0x0200005D RID: 93
	public class SPPersonalKillNotificationItemVM : ViewModel
	{
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0001A499 File Offset: 0x00018699
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x0001A4A1 File Offset: 0x000186A1
		private SPPersonalKillNotificationItemVM.ItemTypes ItemTypeAsEnum
		{
			get
			{
				return this._itemTypeAsEnum;
			}
			set
			{
				this._itemType = (int)value;
				this._itemTypeAsEnum = value;
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0001A4B4 File Offset: 0x000186B4
		public SPPersonalKillNotificationItemVM(int damageAmount, bool isMountDamage, bool isFriendlyFire, bool isHeadshot, string killedAgentName, bool isUnconscious, Action<SPPersonalKillNotificationItemVM> onRemoveItem)
		{
			this._onRemoveItem = onRemoveItem;
			this.Amount = damageAmount;
			if (isFriendlyFire)
			{
				this.ItemTypeAsEnum = SPPersonalKillNotificationItemVM.ItemTypes.FriendlyFireKill;
				this.Message = killedAgentName;
				return;
			}
			if (isMountDamage)
			{
				this.ItemTypeAsEnum = SPPersonalKillNotificationItemVM.ItemTypes.MountDamage;
				this.Message = GameTexts.FindText("str_damage_delivered_message", null).ToString();
				return;
			}
			this.ItemTypeAsEnum = (isUnconscious ? (isHeadshot ? SPPersonalKillNotificationItemVM.ItemTypes.MakeUnconsciousHeadshot : SPPersonalKillNotificationItemVM.ItemTypes.MakeUnconscious) : (isHeadshot ? SPPersonalKillNotificationItemVM.ItemTypes.NormalKillHeadshot : SPPersonalKillNotificationItemVM.ItemTypes.NormalKill));
			this.Message = killedAgentName;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0001A530 File Offset: 0x00018730
		public SPPersonalKillNotificationItemVM(int amount, bool isMountDamage, bool isFriendlyFire, string killedAgentName, Action<SPPersonalKillNotificationItemVM> onRemoveItem)
		{
			this._onRemoveItem = onRemoveItem;
			this.Amount = amount;
			if (isFriendlyFire)
			{
				this.ItemTypeAsEnum = SPPersonalKillNotificationItemVM.ItemTypes.FriendlyFireDamage;
				this.Message = killedAgentName;
				return;
			}
			if (isMountDamage)
			{
				this.ItemTypeAsEnum = SPPersonalKillNotificationItemVM.ItemTypes.MountDamage;
				this.Message = GameTexts.FindText("str_damage_delivered_message", null).ToString();
				return;
			}
			this.ItemTypeAsEnum = SPPersonalKillNotificationItemVM.ItemTypes.NormalDamage;
			this.Message = GameTexts.FindText("str_damage_delivered_message", null).ToString();
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0001A5A3 File Offset: 0x000187A3
		public SPPersonalKillNotificationItemVM(string victimAgentName, Action<SPPersonalKillNotificationItemVM> onRemoveItem)
		{
			this._onRemoveItem = onRemoveItem;
			this.Amount = -1;
			this.Message = victimAgentName;
			this.ItemTypeAsEnum = SPPersonalKillNotificationItemVM.ItemTypes.Message;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001A5C8 File Offset: 0x000187C8
		public void ExecuteRemove()
		{
			this._onRemoveItem(this);
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x0001A5D6 File Offset: 0x000187D6
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x0001A5DE File Offset: 0x000187DE
		[DataSourceProperty]
		public string VictimType
		{
			get
			{
				return this._victimType;
			}
			set
			{
				if (value != this._victimType)
				{
					this._victimType = value;
					base.OnPropertyChangedWithValue<string>(value, "VictimType");
				}
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x0001A601 File Offset: 0x00018801
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x0001A609 File Offset: 0x00018809
		[DataSourceProperty]
		public string Message
		{
			get
			{
				return this._message;
			}
			set
			{
				if (value != this._message)
				{
					this._message = value;
					base.OnPropertyChangedWithValue<string>(value, "Message");
				}
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0001A62C File Offset: 0x0001882C
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x0001A634 File Offset: 0x00018834
		[DataSourceProperty]
		public int ItemType
		{
			get
			{
				return this._itemType;
			}
			set
			{
				if (value != this._itemType)
				{
					this._itemType = value;
					base.OnPropertyChangedWithValue(value, "ItemType");
				}
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0001A652 File Offset: 0x00018852
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x0001A65A File Offset: 0x0001885A
		[DataSourceProperty]
		public int Amount
		{
			get
			{
				return this._amount;
			}
			set
			{
				if (value != this._amount)
				{
					this._amount = value;
					base.OnPropertyChangedWithValue(value, "Amount");
				}
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x0001A678 File Offset: 0x00018878
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x0001A680 File Offset: 0x00018880
		[DataSourceProperty]
		public bool IsPaused
		{
			get
			{
				return this._isPaused;
			}
			set
			{
				if (value != this._isPaused)
				{
					this._isPaused = value;
					base.OnPropertyChangedWithValue(value, "IsPaused");
				}
			}
		}

		// Token: 0x0400034B RID: 843
		private Action<SPPersonalKillNotificationItemVM> _onRemoveItem;

		// Token: 0x0400034C RID: 844
		private SPPersonalKillNotificationItemVM.ItemTypes _itemTypeAsEnum;

		// Token: 0x0400034D RID: 845
		private string _message;

		// Token: 0x0400034E RID: 846
		private string _victimType;

		// Token: 0x0400034F RID: 847
		private int _amount;

		// Token: 0x04000350 RID: 848
		private int _itemType;

		// Token: 0x04000351 RID: 849
		private bool _isPaused;

		// Token: 0x020000F0 RID: 240
		private enum ItemTypes
		{
			// Token: 0x0400067A RID: 1658
			NormalDamage,
			// Token: 0x0400067B RID: 1659
			FriendlyFireDamage,
			// Token: 0x0400067C RID: 1660
			FriendlyFireKill,
			// Token: 0x0400067D RID: 1661
			MountDamage,
			// Token: 0x0400067E RID: 1662
			NormalKill,
			// Token: 0x0400067F RID: 1663
			Assist,
			// Token: 0x04000680 RID: 1664
			MakeUnconscious,
			// Token: 0x04000681 RID: 1665
			NormalKillHeadshot,
			// Token: 0x04000682 RID: 1666
			MakeUnconsciousHeadshot,
			// Token: 0x04000683 RID: 1667
			Message
		}
	}
}
