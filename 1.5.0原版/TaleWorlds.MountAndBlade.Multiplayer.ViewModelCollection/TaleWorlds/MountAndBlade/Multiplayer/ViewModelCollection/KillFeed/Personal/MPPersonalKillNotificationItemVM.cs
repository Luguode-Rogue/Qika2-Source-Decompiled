using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.KillFeed.Personal
{
	// Token: 0x0200008A RID: 138
	public class MPPersonalKillNotificationItemVM : ViewModel
	{
		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x00029491 File Offset: 0x00027691
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x00029499 File Offset: 0x00027699
		private MPPersonalKillNotificationItemVM.ItemTypes ItemTypeAsEnum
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

		// Token: 0x06000D73 RID: 3443 RVA: 0x000294AC File Offset: 0x000276AC
		public MPPersonalKillNotificationItemVM(int amount, bool isFatal, bool isMountDamage, bool isFriendlyFire, bool isHeadshot, string killedAgentName, Action<MPPersonalKillNotificationItemVM> onRemoveItem)
		{
			this._onRemoveItem = onRemoveItem;
			this.Amount = amount;
			if (isFriendlyFire)
			{
				this.ItemTypeAsEnum = (isFatal ? MPPersonalKillNotificationItemVM.ItemTypes.FriendlyFireKill : MPPersonalKillNotificationItemVM.ItemTypes.FriendlyFireDamage);
				this.Message = killedAgentName;
				return;
			}
			if (isMountDamage)
			{
				this.ItemTypeAsEnum = MPPersonalKillNotificationItemVM.ItemTypes.MountDamage;
				this.Message = GameTexts.FindText("str_damage_delivered_message", null).ToString();
				return;
			}
			if (isFatal)
			{
				this.ItemTypeAsEnum = (isHeadshot ? MPPersonalKillNotificationItemVM.ItemTypes.HeadshotKill : MPPersonalKillNotificationItemVM.ItemTypes.NormalKill);
				this.Message = killedAgentName;
				return;
			}
			this.ItemTypeAsEnum = MPPersonalKillNotificationItemVM.ItemTypes.NormalDamage;
			this.Message = GameTexts.FindText("str_damage_delivered_message", null).ToString();
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x00029540 File Offset: 0x00027740
		public MPPersonalKillNotificationItemVM(int amount, GoldGainFlags reasonType, Action<MPPersonalKillNotificationItemVM> onRemoveItem)
		{
			this._onRemoveItem = onRemoveItem;
			this.ItemTypeAsEnum = MPPersonalKillNotificationItemVM.ItemTypes.GoldChange;
			if (reasonType <= GoldGainFlags.TenthKill)
			{
				if (reasonType <= GoldGainFlags.SecondAssist)
				{
					switch (reasonType)
					{
					case GoldGainFlags.FirstRangedKill:
						this.Message = GameTexts.FindText("str_gold_gain_first_ranged_kill", null).ToString();
						goto IL_200;
					case GoldGainFlags.FirstMeleeKill:
						this.Message = GameTexts.FindText("str_gold_gain_first_melee_kill", null).ToString();
						goto IL_200;
					case GoldGainFlags.FirstRangedKill | GoldGainFlags.FirstMeleeKill:
						break;
					case GoldGainFlags.FirstAssist:
						this.Message = GameTexts.FindText("str_gold_gain_first_assist", null).ToString();
						goto IL_200;
					default:
						if (reasonType == GoldGainFlags.SecondAssist)
						{
							this.Message = GameTexts.FindText("str_gold_gain_second_assist", null).ToString();
							goto IL_200;
						}
						break;
					}
				}
				else
				{
					if (reasonType == GoldGainFlags.ThirdAssist)
					{
						this.Message = GameTexts.FindText("str_gold_gain_third_assist", null).ToString();
						goto IL_200;
					}
					if (reasonType == GoldGainFlags.FifthKill)
					{
						this.Message = GameTexts.FindText("str_gold_gain_fifth_kill", null).ToString();
						goto IL_200;
					}
					if (reasonType == GoldGainFlags.TenthKill)
					{
						this.Message = GameTexts.FindText("str_gold_gain_tenth_kill", null).ToString();
						goto IL_200;
					}
				}
			}
			else if (reasonType <= GoldGainFlags.DefaultAssist)
			{
				if (reasonType == GoldGainFlags.DefaultKill)
				{
					this.Message = GameTexts.FindText("str_gold_gain_default_kill", null).ToString();
					goto IL_200;
				}
				if (reasonType == GoldGainFlags.DefaultAssist)
				{
					this.Message = GameTexts.FindText("str_gold_gain_default_assist", null).ToString();
					goto IL_200;
				}
			}
			else
			{
				if (reasonType == GoldGainFlags.ObjectiveCompleted)
				{
					this.Message = GameTexts.FindText("str_gold_gain_objective_completed", null).ToString();
					goto IL_200;
				}
				if (reasonType == GoldGainFlags.ObjectiveDestroyed)
				{
					this.Message = GameTexts.FindText("str_gold_gain_objective_destroyed", null).ToString();
					goto IL_200;
				}
				if (reasonType == GoldGainFlags.PerkBonus)
				{
					this.Message = GameTexts.FindText("str_gold_gain_perk_bonus", null).ToString();
					goto IL_200;
				}
			}
			Debug.FailedAssert("Undefined gold change type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\KillFeed\\Personal\\MPPersonalKillNotificationItemVM.cs", ".ctor", 117);
			this.Message = "";
			IL_200:
			this.Amount = amount;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00029754 File Offset: 0x00027954
		public MPPersonalKillNotificationItemVM(string victimAgentName, Action<MPPersonalKillNotificationItemVM> onRemoveItem)
		{
			this._onRemoveItem = onRemoveItem;
			this.Amount = -1;
			this.Message = victimAgentName;
			this.ItemTypeAsEnum = MPPersonalKillNotificationItemVM.ItemTypes.Assist;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00029778 File Offset: 0x00027978
		public void ExecuteRemove()
		{
			this._onRemoveItem(this);
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x00029786 File Offset: 0x00027986
		// (set) Token: 0x06000D78 RID: 3448 RVA: 0x0002978E File Offset: 0x0002798E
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

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x000297B1 File Offset: 0x000279B1
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x000297B9 File Offset: 0x000279B9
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

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x000297D7 File Offset: 0x000279D7
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x000297DF File Offset: 0x000279DF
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

		// Token: 0x04000623 RID: 1571
		private Action<MPPersonalKillNotificationItemVM> _onRemoveItem;

		// Token: 0x04000624 RID: 1572
		private MPPersonalKillNotificationItemVM.ItemTypes _itemTypeAsEnum;

		// Token: 0x04000625 RID: 1573
		private string _message;

		// Token: 0x04000626 RID: 1574
		private int _amount;

		// Token: 0x04000627 RID: 1575
		private int _itemType;

		// Token: 0x0200017E RID: 382
		private enum ItemTypes
		{
			// Token: 0x04000A36 RID: 2614
			NormalDamage,
			// Token: 0x04000A37 RID: 2615
			FriendlyFireDamage,
			// Token: 0x04000A38 RID: 2616
			FriendlyFireKill,
			// Token: 0x04000A39 RID: 2617
			MountDamage,
			// Token: 0x04000A3A RID: 2618
			NormalKill,
			// Token: 0x04000A3B RID: 2619
			Assist,
			// Token: 0x04000A3C RID: 2620
			GoldChange,
			// Token: 0x04000A3D RID: 2621
			HeadshotKill
		}
	}
}
