using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Party
{
	// Token: 0x0200002F RID: 47
	public class PlayerMoveTroopEvent : EventBase
	{
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0001BFFE File Offset: 0x0001A1FE
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x0001C006 File Offset: 0x0001A206
		public CharacterObject Troop { get; private set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0001C00F File Offset: 0x0001A20F
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x0001C017 File Offset: 0x0001A217
		public int Amount { get; private set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0001C020 File Offset: 0x0001A220
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x0001C028 File Offset: 0x0001A228
		public bool IsPrisoner { get; private set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x0001C031 File Offset: 0x0001A231
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x0001C039 File Offset: 0x0001A239
		public PartyScreenLogic.PartyRosterSide FromSide { get; private set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0001C042 File Offset: 0x0001A242
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x0001C04A File Offset: 0x0001A24A
		public PartyScreenLogic.PartyRosterSide ToSide { get; private set; }

		// Token: 0x060004BE RID: 1214 RVA: 0x0001C053 File Offset: 0x0001A253
		public PlayerMoveTroopEvent(CharacterObject troop, PartyScreenLogic.PartyRosterSide fromSide, PartyScreenLogic.PartyRosterSide toSide, int amount, bool isPrisoner)
		{
			this.Troop = troop;
			this.FromSide = fromSide;
			this.ToSide = toSide;
			this.IsPrisoner = isPrisoner;
			this.Amount = amount;
		}
	}
}
