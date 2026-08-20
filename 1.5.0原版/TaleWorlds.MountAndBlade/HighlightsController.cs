using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000288 RID: 648
	public class HighlightsController : MissionLogic
	{
		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06002452 RID: 9298 RVA: 0x000835B7 File Offset: 0x000817B7
		// (set) Token: 0x06002453 RID: 9299 RVA: 0x000835BE File Offset: 0x000817BE
		private protected static List<HighlightsController.HighlightType> HighlightTypes { protected get; private set; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06002454 RID: 9300 RVA: 0x000835C6 File Offset: 0x000817C6
		// (set) Token: 0x06002455 RID: 9301 RVA: 0x000835CD File Offset: 0x000817CD
		public static bool IsHighlightsInitialized { get; private set; }

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06002456 RID: 9302 RVA: 0x000835D5 File Offset: 0x000817D5
		public bool IsAnyHighlightSaved
		{
			get
			{
				return this._savedHighlightGroups.Count > 0;
			}
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x000835E8 File Offset: 0x000817E8
		public static void RemoveHighlights()
		{
			if (HighlightsController.IsHighlightsInitialized)
			{
				foreach (HighlightsController.HighlightType highlightType in HighlightsController.HighlightTypes)
				{
					Highlights.RemoveHighlight(highlightType.Id);
				}
			}
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x00083648 File Offset: 0x00081848
		public HighlightsController.HighlightType GetHighlightTypeWithId(string highlightId)
		{
			return HighlightsController.HighlightTypes.First((HighlightsController.HighlightType h) => h.Id == highlightId);
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x00083678 File Offset: 0x00081878
		private void SaveVideo(string highlightID, string groupID, int startDelta, int endDelta)
		{
			Highlights.SaveVideo(highlightID, groupID, startDelta, endDelta);
			if (!this._savedHighlightGroups.Contains(groupID))
			{
				this._savedHighlightGroups.Add(groupID);
			}
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x000836A0 File Offset: 0x000818A0
		public override void AfterStart()
		{
			if (!HighlightsController.IsHighlightsInitialized)
			{
				HighlightsController.HighlightTypes = new List<HighlightsController.HighlightType>
				{
					new HighlightsController.HighlightType("hlid_killing_spree", "Killing Spree", "grpid_incidents", -2010, 3000, 0.25f, float.MaxValue, true),
					new HighlightsController.HighlightType("hlid_high_ranged_shot_difficulty", "Sharpshooter", "grpid_incidents", -5000, 3000, 0.25f, float.MaxValue, true),
					new HighlightsController.HighlightType("hlid_archer_salvo_kills", "Death from Above", "grpid_incidents", -5004, 3000, 0.5f, 150f, false),
					new HighlightsController.HighlightType("hlid_couched_lance_against_mounted_opponent", "Lance A Lot", "grpid_incidents", -5000, 3000, 0.25f, float.MaxValue, true),
					new HighlightsController.HighlightType("hlid_cavalry_charge_first_impact", "Cavalry Charge First Impact", "grpid_incidents", -5000, 5000, 0.25f, float.MaxValue, false),
					new HighlightsController.HighlightType("hlid_headshot_kill", "Headshot!", "grpid_incidents", -5000, 3000, 0.25f, 150f, true),
					new HighlightsController.HighlightType("hlid_burning_ammunition_kill", "Burn Baby", "grpid_incidents", -5000, 3000, 0.25f, 100f, true),
					new HighlightsController.HighlightType("hlid_throwing_weapon_kill_against_charging_enemy", "Throwing Weapon Kill Against Charging Enemy", "grpid_incidents", -5000, 3000, 0.25f, 150f, true)
				};
				Highlights.Initialize();
				foreach (HighlightsController.HighlightType highlightType in HighlightsController.HighlightTypes)
				{
					Highlights.AddHighlight(highlightType.Id, highlightType.Description);
				}
				HighlightsController.IsHighlightsInitialized = true;
			}
			foreach (string id in this._highlightGroupIds)
			{
				Highlights.OpenGroup(id);
			}
			this._highlightSaveQueue = new List<HighlightsController.Highlight>();
			this._playerKillTimes = new List<float>();
			this._archerSalvoKillTimes = new List<float>();
			this._cavalryChargeHitTimes = new List<float>();
			this._savedHighlightGroups = new List<string>();
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x0008390C File Offset: 0x00081B0C
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			if (affectorAgent != null && affectedAgent != null && affectorAgent.IsHuman && affectedAgent.IsHuman && (agentState == AgentState.Killed || agentState == AgentState.Unconscious))
			{
				bool flag = affectorAgent.Team != null && affectorAgent.Team.IsPlayerTeam;
				bool isMainAgent = affectorAgent.IsMainAgent;
				if ((((isMainAgent || flag) && !affectedAgent.Team.IsPlayerAlly && killingBlow.WeaponClass == 12) || killingBlow.WeaponClass == 13) && this.CanSaveHighlight(this.GetHighlightTypeWithId("hlid_archer_salvo_kills"), affectedAgent.Position))
				{
					if (!this._isArcherSalvoHappening)
					{
						this._archerSalvoKillTimes.RemoveAll((float ht) => ht + 4f < Mission.Current.CurrentTime);
					}
					this._archerSalvoKillTimes.Add(Mission.Current.CurrentTime);
					if (this._archerSalvoKillTimes.Count >= 5)
					{
						this._isArcherSalvoHappening = true;
					}
				}
				if (isMainAgent && this.CanSaveHighlight(this.GetHighlightTypeWithId("hlid_killing_spree"), affectedAgent.Position))
				{
					if (!this._isKillingSpreeHappening)
					{
						this._playerKillTimes.RemoveAll((float ht) => ht + 10f < Mission.Current.CurrentTime);
					}
					this._playerKillTimes.Add(Mission.Current.CurrentTime);
					if (this._playerKillTimes.Count >= 4)
					{
						this._isKillingSpreeHappening = true;
					}
				}
				HighlightsController.Highlight highlight = default(HighlightsController.Highlight);
				highlight.Start = Mission.Current.CurrentTime;
				highlight.End = Mission.Current.CurrentTime;
				bool flag2 = false;
				if (isMainAgent && killingBlow.WeaponRecordWeaponFlags.HasAllFlags(WeaponFlags.Burning))
				{
					highlight.HighlightType = this.GetHighlightTypeWithId("hlid_burning_ammunition_kill");
					flag2 = true;
				}
				if (isMainAgent && killingBlow.IsMissile && killingBlow.IsHeadShot())
				{
					highlight.HighlightType = this.GetHighlightTypeWithId("hlid_headshot_kill");
					flag2 = true;
				}
				if (isMainAgent && killingBlow.IsMissile && affectedAgent.HasMount && affectedAgent.IsDoingPassiveAttack && (killingBlow.WeaponClass == 21 || killingBlow.WeaponClass == 22))
				{
					highlight.HighlightType = this.GetHighlightTypeWithId("hlid_throwing_weapon_kill_against_charging_enemy");
					flag2 = true;
				}
				if (this._isFirstImpact && affectorAgent.Formation != null && affectorAgent.Formation.PhysicalClass.IsMeleeCavalry() && affectorAgent.Formation.GetReadonlyMovementOrderReference() == MovementOrder.MovementOrderCharge && this.CanSaveHighlight(this.GetHighlightTypeWithId("hlid_cavalry_charge_first_impact"), affectedAgent.Position))
				{
					this._cavalryChargeHitTimes.RemoveAll((float ht) => ht + 3f < Mission.Current.CurrentTime);
					this._cavalryChargeHitTimes.Add(Mission.Current.CurrentTime);
					if (this._cavalryChargeHitTimes.Count >= 5)
					{
						highlight.HighlightType = this.GetHighlightTypeWithId("hlid_cavalry_charge_first_impact");
						highlight.Start = this._cavalryChargeHitTimes[0];
						highlight.End = this._cavalryChargeHitTimes[this._cavalryChargeHitTimes.Count - 1];
						flag2 = true;
						this._isFirstImpact = false;
						this._cavalryChargeHitTimes.Clear();
					}
				}
				if (flag2)
				{
					this.SaveHighlight(highlight, affectedAgent.Position);
				}
			}
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x00083C58 File Offset: 0x00081E58
		public override void OnScoreHit(Agent affectedAgent, Agent affectorAgent, WeaponComponentData attackerWeapon, bool isBlocked, bool isSiegeEngineHit, in Blow blow, in AttackCollisionData collisionData, float damagedHp, float hitDistance, float shotDifficulty)
		{
			if (affectorAgent != null && affectedAgent != null && affectorAgent.IsHuman && affectedAgent.IsHuman)
			{
				bool isMainAgent = affectorAgent.IsMainAgent;
				HighlightsController.Highlight highlight = default(HighlightsController.Highlight);
				highlight.Start = Mission.Current.CurrentTime;
				highlight.End = Mission.Current.CurrentTime;
				bool flag = false;
				if (isMainAgent && shotDifficulty >= 7.5f)
				{
					highlight.HighlightType = this.GetHighlightTypeWithId("hlid_high_ranged_shot_difficulty");
					flag = true;
				}
				if (isMainAgent && affectedAgent.HasMount && blow.AttackType == AgentAttackType.Standard && affectorAgent.HasMount && affectorAgent.IsDoingPassiveAttack)
				{
					highlight.HighlightType = this.GetHighlightTypeWithId("hlid_couched_lance_against_mounted_opponent");
					flag = true;
				}
				if (this._isFirstImpact && affectorAgent.Formation != null && affectorAgent.Formation.PhysicalClass.IsMeleeCavalry() && affectorAgent.Formation.GetReadonlyMovementOrderReference() == MovementOrder.MovementOrderCharge && this.CanSaveHighlight(this.GetHighlightTypeWithId("hlid_cavalry_charge_first_impact"), affectedAgent.Position))
				{
					this._cavalryChargeHitTimes.RemoveAll((float ht) => ht + 3f < Mission.Current.CurrentTime);
					this._cavalryChargeHitTimes.Add(Mission.Current.CurrentTime);
					if (this._cavalryChargeHitTimes.Count >= 5)
					{
						highlight.HighlightType = this.GetHighlightTypeWithId("hlid_cavalry_charge_first_impact");
						highlight.Start = this._cavalryChargeHitTimes[0];
						highlight.End = this._cavalryChargeHitTimes[this._cavalryChargeHitTimes.Count - 1];
						flag = true;
						this._isFirstImpact = false;
						this._cavalryChargeHitTimes.Clear();
					}
				}
				if (flag)
				{
					this.SaveHighlight(highlight, affectedAgent.Position);
				}
			}
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x00083E28 File Offset: 0x00082028
		public override void OnMissionTick(float dt)
		{
			if (this._isArcherSalvoHappening && this._archerSalvoKillTimes[0] + 4f < Mission.Current.CurrentTime)
			{
				HighlightsController.Highlight highlight;
				highlight.HighlightType = this.GetHighlightTypeWithId("hlid_archer_salvo_kills");
				highlight.Start = this._archerSalvoKillTimes[0];
				highlight.End = this._archerSalvoKillTimes[this._archerSalvoKillTimes.Count - 1];
				this.SaveHighlight(highlight);
				this._isArcherSalvoHappening = false;
				this._archerSalvoKillTimes.Clear();
			}
			if (this._isKillingSpreeHappening && this._playerKillTimes[0] + 10f < Mission.Current.CurrentTime)
			{
				HighlightsController.Highlight highlight2;
				highlight2.HighlightType = this.GetHighlightTypeWithId("hlid_killing_spree");
				highlight2.Start = this._playerKillTimes[0];
				highlight2.End = this._playerKillTimes[this._playerKillTimes.Count - 1];
				this.SaveHighlight(highlight2);
				this._isKillingSpreeHappening = false;
				this._playerKillTimes.Clear();
			}
			this.TickHighlightsToBeSaved();
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x00083F44 File Offset: 0x00082144
		protected override void OnEndMission()
		{
			base.OnEndMission();
			foreach (string id in this._highlightGroupIds)
			{
				Highlights.CloseGroup(id, false);
			}
			this._highlightSaveQueue = null;
			this._lastSavedHighlightData = null;
			this._playerKillTimes = null;
			this._archerSalvoKillTimes = null;
			this._cavalryChargeHitTimes = null;
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x00083FC0 File Offset: 0x000821C0
		public static void AddHighlightType(HighlightsController.HighlightType highlightType)
		{
			if (!HighlightsController.HighlightTypes.Any((HighlightsController.HighlightType h) => h.Id == highlightType.Id))
			{
				if (HighlightsController.IsHighlightsInitialized)
				{
					Highlights.AddHighlight(highlightType.Id, highlightType.Description);
				}
				HighlightsController.HighlightTypes.Add(highlightType);
			}
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x00084024 File Offset: 0x00082224
		public void SaveHighlight(HighlightsController.Highlight highlight)
		{
			this._highlightSaveQueue.Add(highlight);
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x00084032 File Offset: 0x00082232
		public void SaveHighlight(HighlightsController.Highlight highlight, Vec3 position)
		{
			if (this.CanSaveHighlight(highlight.HighlightType, position))
			{
				this._highlightSaveQueue.Add(highlight);
			}
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x00084050 File Offset: 0x00082250
		public bool CanSaveHighlight(HighlightsController.HighlightType highlightType, Vec3 position)
		{
			return highlightType.MaxHighlightDistance >= Mission.Current.Scene.LastFinalRenderCameraFrame.origin.Distance(position) && highlightType.MinVisibilityScore <= this.GetPlayerIsLookingAtPositionScore(position) && (!highlightType.IsVisibilityRequired || this.CanSeePosition(position));
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x000840A8 File Offset: 0x000822A8
		public float GetPlayerIsLookingAtPositionScore(Vec3 position)
		{
			Vec3 vec = -Mission.Current.Scene.LastFinalRenderCameraFrame.rotation.u;
			Vec3 origin = Mission.Current.Scene.LastFinalRenderCameraFrame.origin;
			return MathF.Max(Vec3.DotProduct(vec.NormalizedCopy(), (position - origin).NormalizedCopy()), 0f);
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x00084110 File Offset: 0x00082310
		public bool CanSeePosition(Vec3 position)
		{
			Vec3 origin = Mission.Current.Scene.LastFinalRenderCameraFrame.origin;
			float num;
			return !Mission.Current.Scene.RayCastForClosestEntityOrTerrain(origin, position, out num, 0.01f, BodyFlags.CameraCollisionRayCastExludeFlags) || MathF.Abs(position.Distance(origin) - num) < 0.1f;
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x00084169 File Offset: 0x00082369
		public void ShowSummary()
		{
			if (this.IsAnyHighlightSaved)
			{
				Highlights.OpenSummary(this._savedHighlightGroups);
			}
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x00084180 File Offset: 0x00082380
		private void TickHighlightsToBeSaved()
		{
			if (this._highlightSaveQueue != null)
			{
				if (this._lastSavedHighlightData != null && this._highlightSaveQueue.Count > 0)
				{
					float item = this._lastSavedHighlightData.Item1;
					float item2 = this._lastSavedHighlightData.Item2;
					float num = item2 - (item2 - item) * 0.5f;
					for (int i = 0; i < this._highlightSaveQueue.Count; i++)
					{
						float start = this._highlightSaveQueue[i].Start;
						HighlightsController.Highlight highlight = this._highlightSaveQueue[i];
						if (start - (float)highlight.HighlightType.StartDelta < num)
						{
							this._highlightSaveQueue.Remove(this._highlightSaveQueue[i]);
							i--;
						}
					}
				}
				if (this._highlightSaveQueue.Count > 0)
				{
					float start2 = this._highlightSaveQueue[0].Start;
					HighlightsController.Highlight highlight = this._highlightSaveQueue[0];
					float num2 = start2 + (float)(highlight.HighlightType.StartDelta / 1000);
					float end = this._highlightSaveQueue[0].End;
					highlight = this._highlightSaveQueue[0];
					float num3 = end + (float)(highlight.HighlightType.EndDelta / 1000);
					for (int j = 1; j < this._highlightSaveQueue.Count; j++)
					{
						float start3 = this._highlightSaveQueue[j].Start;
						highlight = this._highlightSaveQueue[j];
						float num4 = start3 + (float)(highlight.HighlightType.StartDelta / 1000);
						float end2 = this._highlightSaveQueue[j].End;
						highlight = this._highlightSaveQueue[j];
						float num5 = end2 + (float)(highlight.HighlightType.EndDelta / 1000);
						if (num4 < num2)
						{
							num2 = num4;
						}
						if (num5 > num3)
						{
							num3 = num5;
						}
					}
					highlight = this._highlightSaveQueue[0];
					string id = highlight.HighlightType.Id;
					highlight = this._highlightSaveQueue[0];
					this.SaveVideo(id, highlight.HighlightType.GroupId, (int)(num2 - Mission.Current.CurrentTime) * 1000, (int)(num3 - Mission.Current.CurrentTime) * 1000);
					this._lastSavedHighlightData = new Tuple<float, float>(num2, num3);
					this._highlightSaveQueue.Clear();
				}
			}
		}

		// Token: 0x04000DF5 RID: 3573
		private bool _isKillingSpreeHappening;

		// Token: 0x04000DF6 RID: 3574
		private List<float> _playerKillTimes;

		// Token: 0x04000DF7 RID: 3575
		private const int MinKillingSpreeKills = 4;

		// Token: 0x04000DF8 RID: 3576
		private const float MaxKillingSpreeDuration = 10f;

		// Token: 0x04000DF9 RID: 3577
		private const float HighShotDifficultyThreshold = 7.5f;

		// Token: 0x04000DFA RID: 3578
		private bool _isArcherSalvoHappening;

		// Token: 0x04000DFB RID: 3579
		private List<float> _archerSalvoKillTimes;

		// Token: 0x04000DFC RID: 3580
		private const int MinArcherSalvoKills = 5;

		// Token: 0x04000DFD RID: 3581
		private const float MaxArcherSalvoDuration = 4f;

		// Token: 0x04000DFE RID: 3582
		private bool _isFirstImpact = true;

		// Token: 0x04000DFF RID: 3583
		private List<float> _cavalryChargeHitTimes;

		// Token: 0x04000E00 RID: 3584
		private const float CavalryChargeImpactTimeFrame = 3f;

		// Token: 0x04000E01 RID: 3585
		private const int MinCavalryChargeHits = 5;

		// Token: 0x04000E02 RID: 3586
		private Tuple<float, float> _lastSavedHighlightData;

		// Token: 0x04000E03 RID: 3587
		private List<HighlightsController.Highlight> _highlightSaveQueue;

		// Token: 0x04000E04 RID: 3588
		private const float IgnoreIfOverlapsLastVideoPercent = 0.5f;

		// Token: 0x04000E05 RID: 3589
		private List<string> _savedHighlightGroups;

		// Token: 0x04000E06 RID: 3590
		private List<string> _highlightGroupIds = new List<string>
		{
			"grpid_incidents",
			"grpid_achievements"
		};

		// Token: 0x02000561 RID: 1377
		public struct HighlightType
		{
			// Token: 0x17000A75 RID: 2677
			// (get) Token: 0x06003D72 RID: 15730 RVA: 0x000F50BB File Offset: 0x000F32BB
			// (set) Token: 0x06003D73 RID: 15731 RVA: 0x000F50C3 File Offset: 0x000F32C3
			public string Id { get; private set; }

			// Token: 0x17000A76 RID: 2678
			// (get) Token: 0x06003D74 RID: 15732 RVA: 0x000F50CC File Offset: 0x000F32CC
			// (set) Token: 0x06003D75 RID: 15733 RVA: 0x000F50D4 File Offset: 0x000F32D4
			public string Description { get; private set; }

			// Token: 0x17000A77 RID: 2679
			// (get) Token: 0x06003D76 RID: 15734 RVA: 0x000F50DD File Offset: 0x000F32DD
			// (set) Token: 0x06003D77 RID: 15735 RVA: 0x000F50E5 File Offset: 0x000F32E5
			public string GroupId { get; private set; }

			// Token: 0x17000A78 RID: 2680
			// (get) Token: 0x06003D78 RID: 15736 RVA: 0x000F50EE File Offset: 0x000F32EE
			// (set) Token: 0x06003D79 RID: 15737 RVA: 0x000F50F6 File Offset: 0x000F32F6
			public int StartDelta { get; private set; }

			// Token: 0x17000A79 RID: 2681
			// (get) Token: 0x06003D7A RID: 15738 RVA: 0x000F50FF File Offset: 0x000F32FF
			// (set) Token: 0x06003D7B RID: 15739 RVA: 0x000F5107 File Offset: 0x000F3307
			public int EndDelta { get; private set; }

			// Token: 0x17000A7A RID: 2682
			// (get) Token: 0x06003D7C RID: 15740 RVA: 0x000F5110 File Offset: 0x000F3310
			// (set) Token: 0x06003D7D RID: 15741 RVA: 0x000F5118 File Offset: 0x000F3318
			public float MinVisibilityScore { get; private set; }

			// Token: 0x17000A7B RID: 2683
			// (get) Token: 0x06003D7E RID: 15742 RVA: 0x000F5121 File Offset: 0x000F3321
			// (set) Token: 0x06003D7F RID: 15743 RVA: 0x000F5129 File Offset: 0x000F3329
			public float MaxHighlightDistance { get; private set; }

			// Token: 0x17000A7C RID: 2684
			// (get) Token: 0x06003D80 RID: 15744 RVA: 0x000F5132 File Offset: 0x000F3332
			// (set) Token: 0x06003D81 RID: 15745 RVA: 0x000F513A File Offset: 0x000F333A
			public bool IsVisibilityRequired { get; private set; }

			// Token: 0x06003D82 RID: 15746 RVA: 0x000F5143 File Offset: 0x000F3343
			public HighlightType(string id, string description, string groupId, int startDelta, int endDelta, float minVisibilityScore, float maxHighlightDistance, bool isVisibilityRequired)
			{
				this.Id = id;
				this.Description = description;
				this.GroupId = groupId;
				this.StartDelta = startDelta;
				this.EndDelta = endDelta;
				this.MinVisibilityScore = minVisibilityScore;
				this.MaxHighlightDistance = maxHighlightDistance;
				this.IsVisibilityRequired = isVisibilityRequired;
			}
		}

		// Token: 0x02000562 RID: 1378
		public struct Highlight
		{
			// Token: 0x04001E3F RID: 7743
			public HighlightsController.HighlightType HighlightType;

			// Token: 0x04001E40 RID: 7744
			public float Start;

			// Token: 0x04001E41 RID: 7745
			public float End;
		}
	}
}
