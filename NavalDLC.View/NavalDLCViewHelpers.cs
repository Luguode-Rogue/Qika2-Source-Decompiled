using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.Missions.Objects;
using NavalDLC.View.Map.Visuals;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.View
{
	// Token: 0x02000006 RID: 6
	public class NavalDLCViewHelpers
	{
		// Token: 0x02000044 RID: 68
		public static class ShipVisualHelper
		{
			// Token: 0x060001F4 RID: 500 RVA: 0x0000E7B0 File Offset: 0x0000C9B0
			public static GameEntity GetFlagshipEntity(PartyBase party, Scene scene)
			{
				if (party.Ships.Count > 0)
				{
					Ship flagShip = party.FlagShip;
					return NavalDLCViewHelpers.ShipVisualHelper.GetShipEntityForCampaign(flagShip, scene, flagShip.GetShipVisualSlotInfos());
				}
				float scaleAmount = 0.4f;
				MatrixFrame identity = MatrixFrame.Identity;
				GameEntity gameEntity = GameEntity.CreateEmpty(scene, true, true, true);
				gameEntity.AddMultiMesh(MetaMesh.GetCopy("boat_sail_on", true, false), true);
				identity.rotation.ApplyScaleLocal(scaleAmount);
				gameEntity.SetFrame(ref identity, true);
				return gameEntity;
			}

			// Token: 0x060001F5 RID: 501 RVA: 0x0000E820 File Offset: 0x0000CA20
			public static GameEntity GetShipEntity(Ship ship, Scene scene, List<ShipVisualSlotInfo> selectedPieces, bool createPhysics = false)
			{
				MissionShipObject @object = MBObjectManager.Instance.GetObject<MissionShipObject>(ship.ShipHull.MissionShipObjectId);
				int randomValue = ship.RandomValue;
				float mapVisualScale = ship.ShipHull.MapVisualScale;
				string shipPrefab = (@object != null) ? @object.Prefab : null;
				ValueTuple<uint, uint> valueTuple;
				ShipHelper.TryGetSailColors(ship, out valueTuple, null);
				GameEntity gameEntity = VisualShipFactory.CreateVisualShip(shipPrefab, scene, selectedPieces, randomValue, ship.HitPoints / ship.MaxHitPoints, valueTuple.Item1, valueTuple.Item2, createPhysics, ship.ShipHull.FloatingForceMultiplier, false);
				ShipVisual firstScriptOfType = gameEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null && sailVisual.SailTopBannerEntity != null && sailVisual.SailTopBannerEntity.HasTag("banner_with_faction_color"))
							{
								GameEntity sailTopBannerEntity = sailVisual.SailTopBannerEntity;
								Banner banner;
								ShipHelper.TryGetShipBanner(ship, out banner, null);
								NavalDLCViewHelpers.ShipVisualHelper.SetBanner(sailTopBannerEntity, banner, false);
							}
						}
					}
				}
				if (gameEntity != null)
				{
					gameEntity.SetPhysicsState(false, true);
				}
				gameEntity.SetBodyFlags(BodyFlags.Moveable | BodyFlags.OnlyCollideWithRaycast);
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.ApplyScaleLocal(mapVisualScale);
				gameEntity.SetFrame(ref identity, true);
				return gameEntity;
			}

			// Token: 0x060001F6 RID: 502 RVA: 0x0000E960 File Offset: 0x0000CB60
			public static GameEntity GetShipEntityForCampaign(Ship ship, Scene scene, List<ShipVisualSlotInfo> selectedPieces)
			{
				MissionShipObject @object = MBObjectManager.Instance.GetObject<MissionShipObject>(ship.ShipHull.MissionShipObjectId);
				int randomValue = ship.RandomValue;
				string customSailPatternId = ship.CustomSailPatternId;
				float mapVisualScale = ship.ShipHull.MapVisualScale;
				string shipPrefab = (@object != null) ? @object.Prefab : null;
				ValueTuple<uint, uint> valueTuple;
				ShipHelper.TryGetSailColors(ship, out valueTuple, null);
				GameEntity gameEntity = VisualShipFactory.CreateVisualShipForCampaign(shipPrefab, scene, selectedPieces, randomValue, customSailPatternId, valueTuple.Item1, valueTuple.Item2);
				ShipVisual firstScriptOfType = gameEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null && sailVisual.SailTopBannerEntity != null && sailVisual.SailTopBannerEntity.HasTag("banner_with_faction_color"))
							{
								GameEntity sailTopBannerEntity = sailVisual.SailTopBannerEntity;
								Banner banner;
								ShipHelper.TryGetShipBanner(ship, out banner, null);
								NavalDLCViewHelpers.ShipVisualHelper.SetBanner(sailTopBannerEntity, banner, false);
							}
						}
					}
				}
				if (gameEntity != null)
				{
					gameEntity.SetPhysicsState(false, true);
				}
				gameEntity.SetBodyFlags(BodyFlags.Moveable | BodyFlags.OnlyCollideWithRaycast);
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.ApplyScaleLocal(mapVisualScale);
				gameEntity.SetFrame(ref identity, true);
				return gameEntity;
			}

			// Token: 0x060001F7 RID: 503 RVA: 0x0000EA94 File Offset: 0x0000CC94
			public static void CollectSailVisuals(WeakGameEntity shipEntity, List<SailVisual> sailVisuals)
			{
				sailVisuals.Clear();
				ShipVisual firstScriptOfType = shipEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null)
							{
								sailVisual.SailEnabled = false;
								sailVisual.SetFoldSailStepMultiplier(0.3f);
								sailVisual.SetFoldSailDuration(0.4f);
								sailVisual.SetUnfoldSailDuration(0.2f);
								sailVisual.FoldAnimationEnabled = false;
								sailVisuals.Add(sailVisual);
							}
						}
					}
				}
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x0000EB30 File Offset: 0x0000CD30
			public static void FoldSails(List<SailVisual> sailVisuals)
			{
				foreach (SailVisual sailVisual in sailVisuals)
				{
					sailVisual.SailEnabled = false;
				}
			}

			// Token: 0x060001F9 RID: 505 RVA: 0x0000EB7C File Offset: 0x0000CD7C
			public static void UnfoldSails(List<SailVisual> sailVisuals)
			{
				foreach (SailVisual sailVisual in sailVisuals)
				{
					sailVisual.SailEnabled = true;
				}
			}

			// Token: 0x060001FA RID: 506 RVA: 0x0000EBC8 File Offset: 0x0000CDC8
			public static void RefreshShipVisuals(WeakGameEntity shipEntity, Ship ship, List<SailVisual> sailVisuals)
			{
				VisualShipFactory.RefreshUpgrades(shipEntity, ship.GetShipVisualSlotInfos());
				ValueTuple<uint, uint> valueTuple;
				ShipHelper.TryGetSailColors(ship, out valueTuple, null);
				foreach (SailVisual sailVisual in sailVisuals)
				{
					sailVisual.ShipVisual.UpdateParameters(new float?(ship.HitPoints / ship.MaxHitPoints), new ValueTuple<uint, uint>?(valueTuple), null);
					sailVisual.RefreshSailVisual();
				}
				Banner banner;
				ShipHelper.TryGetShipBanner(ship, out banner, null);
				NavalDLCViewHelpers.ShipVisualHelper.UpdateBanner(banner, sailVisuals);
				foreach (Mesh mesh in shipEntity.GetAllMeshesWithTag("faction_color"))
				{
					mesh.Color = valueTuple.Item1;
					mesh.Color2 = valueTuple.Item2;
				}
			}

			// Token: 0x060001FB RID: 507 RVA: 0x0000ECBC File Offset: 0x0000CEBC
			public static void RefreshShipVisuals(GameEntity shipEntity, List<ShipVisualSlotInfo> selectedPieces, uint sailColor1, uint sailColor2, Banner banner, float healthPercent)
			{
				VisualShipFactory.RefreshUpgrades(shipEntity.WeakEntity, selectedPieces);
				ShipVisual firstScriptOfType = shipEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					firstScriptOfType.UpdateParameters(new float?(healthPercent), new ValueTuple<uint, uint>?(new ValueTuple<uint, uint>(sailColor1, sailColor2)), null);
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null)
							{
								if (sailVisual.SailTopBannerEntity != null && sailVisual.SailTopBannerEntity.HasTag("banner_with_faction_color"))
								{
									NavalDLCViewHelpers.ShipVisualHelper.SetBanner(sailVisual.SailTopBannerEntity, banner, false);
								}
								sailVisual.RefreshSailVisual();
							}
						}
					}
				}
				foreach (Mesh mesh in shipEntity.WeakEntity.GetAllMeshesWithTag("faction_color"))
				{
					mesh.Color = sailColor1;
					mesh.Color2 = sailColor2;
				}
			}

			// Token: 0x060001FC RID: 508 RVA: 0x0000EDD4 File Offset: 0x0000CFD4
			public static ShipHull GetFerryShipHullForSettlement(Settlement settlement)
			{
				string stringId = settlement.Culture.StringId;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(stringId);
				string objectName;
				if (num <= 2848701557U)
				{
					if (num != 744444005U)
					{
						if (num != 1759932477U)
						{
							if (num == 2848701557U)
							{
								if (stringId == "khuzait")
								{
									objectName = "eastern_trade_ship";
									goto IL_120;
								}
							}
						}
						else if (stringId == "battania")
						{
							objectName = "northern_trade_ship";
							goto IL_120;
						}
					}
					else if (stringId == "empire")
					{
						objectName = "empire_trade_ship";
						goto IL_120;
					}
				}
				else if (num <= 3015521580U)
				{
					if (num != 2894801972U)
					{
						if (num == 3015521580U)
						{
							if (stringId == "aserai")
							{
								objectName = "central_light_ship";
								goto IL_120;
							}
						}
					}
					else if (stringId == "nord")
					{
						objectName = "northern_trade_ship";
						goto IL_120;
					}
				}
				else if (num != 3311783860U)
				{
					if (num == 4214512470U)
					{
						if (stringId == "vlandia")
						{
							objectName = "western_trade_ship";
							goto IL_120;
						}
					}
				}
				else if (stringId == "sturgia")
				{
					objectName = "northern_trade_ship";
					goto IL_120;
				}
				objectName = "northern_trade_ship";
				IL_120:
				return MBObjectManager.Instance.GetObject<ShipHull>(objectName);
			}

			// Token: 0x060001FD RID: 509 RVA: 0x0000EF0C File Offset: 0x0000D10C
			private static void UpdateBanner(Banner banner, List<SailVisual> sailVisuals)
			{
				foreach (SailVisual sailVisual in sailVisuals)
				{
					if (sailVisual.SailTopBannerEntity != null && sailVisual.SailTopBannerEntity.HasTag("banner_with_faction_color"))
					{
						NavalDLCViewHelpers.ShipVisualHelper.SetBanner(sailVisual.SailTopBannerEntity, banner, true);
					}
				}
			}

			// Token: 0x060001FE RID: 510 RVA: 0x0000EF80 File Offset: 0x0000D180
			private static void SetBanner(GameEntity bannerEntity, Banner banner, bool isUpdated = false)
			{
				NavalDLCViewHelpers.ShipVisualHelper.<>c__DisplayClass12_0 CS$<>8__locals1 = new NavalDLCViewHelpers.ShipVisualHelper.<>c__DisplayClass12_0();
				CS$<>8__locals1.bannerEntity = bannerEntity;
				CS$<>8__locals1.isUpdated = isUpdated;
				BannerDebugInfo bannerDebugInfo = BannerDebugInfo.CreateManual("SetBanner");
				banner.GetTableauTextureLarge(bannerDebugInfo, new Action<Texture>(CS$<>8__locals1.<SetBanner>g__onTextureRendered|0));
			}

			// Token: 0x040000F3 RID: 243
			private const string BannerTag = "banner_with_faction_color";

			// Token: 0x040000F4 RID: 244
			private const float AnimationSpeedMultiplier = 0.1f;
		}

		// Token: 0x02000045 RID: 69
		public static class BlockadeVisualHelper
		{
			// Token: 0x060001FF RID: 511 RVA: 0x0000EFC4 File Offset: 0x0000D1C4
			public static List<Vec3> GetPositionsOnBlockadeArc(Settlement settlement, int numberOfArcs, int numberOfPositions, float angle, float distanceBetweenArcs)
			{
				CampaignVec2 portPosition = settlement.PortPosition;
				Vec2 vec = settlement.PortPosition.ToVec2() - settlement.Position.ToVec2();
				List<Vec3> list = new List<Vec3>();
				Vec2 vec2 = vec.Normalized();
				vec2.RotateCCW(-angle / 2f);
				Vec2 v = vec2;
				int num = 1;
				while (numberOfArcs >= num && numberOfPositions > 0)
				{
					int num2 = MathF.Min(num, numberOfPositions);
					for (int i = 0; i < num2; i++)
					{
						Vec3 item = ((num == 1) ? portPosition : (portPosition + v * (float)(num - 1) * distanceBetweenArcs)).AsVec3();
						v.RotateCCW(angle / (float)MathF.Max(1, num2 - 1));
						list.Add(item);
					}
					v = vec2;
					numberOfPositions -= num;
					num++;
				}
				return list;
			}

			// Token: 0x06000200 RID: 512 RVA: 0x0000F0A0 File Offset: 0x0000D2A0
			public static void AddBlockadeVisuals(Dictionary<Ship, NavalMobilePartyVisual.BlockadeShipVisual> shipToBlockadeShipVisualCache, PartyBase party, GameEntity strategicEntity)
			{
				int num = 0;
				int num2 = 0;
				SiegeEvent siegeEvent = party.MobileParty.SiegeEvent;
				Settlement besiegedSettlement = siegeEvent.BesiegedSettlement;
				BlockadePositionScript firstScriptOfType = SettlementVisualManager.Current.GetSettlementVisual(besiegedSettlement).StrategicEntity.GetFirstScriptOfType<BlockadePositionScript>();
				IEnumerable<PartyBase> involvedPartiesForEventType = siegeEvent.BesiegerCamp.GetInvolvedPartiesForEventType(MapEvent.BattleTypes.Siege);
				MobileParty leaderParty = siegeEvent.BesiegerCamp.LeaderParty;
				if (firstScriptOfType != null)
				{
					if (!shipToBlockadeShipVisualCache.IsEmpty<KeyValuePair<Ship, NavalMobilePartyVisual.BlockadeShipVisual>>())
					{
						foreach (KeyValuePair<Ship, NavalMobilePartyVisual.BlockadeShipVisual> keyValuePair in shipToBlockadeShipVisualCache)
						{
							keyValuePair.Value.ShipEntity.SetVisibilityExcludeParents(false);
						}
					}
					Vec3 centerOfArc;
					List<List<Vec3>> blockadeArc = firstScriptOfType.GetBlockadeArc(involvedPartiesForEventType.Sum((PartyBase p) => p.Ships.Count), out centerOfArc);
					int num3 = (leaderParty.Ships.Count > 0) ? (blockadeArc[0].Count / 2) : -1;
					foreach (PartyBase partyBase in involvedPartiesForEventType)
					{
						if (num == blockadeArc.Count)
						{
							break;
						}
						if (!partyBase.Ships.IsEmpty<Ship>())
						{
							Ship flagShip = partyBase.FlagShip;
							if (leaderParty.Party == partyBase)
							{
								if (partyBase == party)
								{
									NavalMobilePartyVisual.BlockadeShipVisual blockadeShipVisual;
									if (!shipToBlockadeShipVisualCache.TryGetValue(flagShip, out blockadeShipVisual))
									{
										blockadeShipVisual = NavalDLCViewHelpers.BlockadeVisualHelper.CreateBlockadeShipVisual(NavalDLCViewHelpers.ShipVisualHelper.GetFlagshipEntity(partyBase, strategicEntity.Scene));
										shipToBlockadeShipVisualCache[flagShip] = blockadeShipVisual;
									}
									NavalDLCViewHelpers.BlockadeVisualHelper.InitializeBlockadeVisual(blockadeArc[0][num3], blockadeShipVisual.ShipEntity, centerOfArc);
								}
							}
							else
							{
								if (num2 == num3 && num == 0)
								{
									num2++;
								}
								if (num2 < blockadeArc[num].Count && partyBase == party)
								{
									NavalMobilePartyVisual.BlockadeShipVisual blockadeShipVisual2;
									if (!shipToBlockadeShipVisualCache.TryGetValue(flagShip, out blockadeShipVisual2))
									{
										blockadeShipVisual2 = NavalDLCViewHelpers.BlockadeVisualHelper.CreateBlockadeShipVisual(NavalDLCViewHelpers.ShipVisualHelper.GetFlagshipEntity(partyBase, strategicEntity.Scene));
										shipToBlockadeShipVisualCache[flagShip] = blockadeShipVisual2;
									}
									NavalDLCViewHelpers.BlockadeVisualHelper.InitializeBlockadeVisual(blockadeArc[num][num2], blockadeShipVisual2.ShipEntity, centerOfArc);
								}
								num2++;
							}
							if (num2 >= blockadeArc[num].Count)
							{
								num++;
								num2 = 0;
							}
						}
					}
					if (num < blockadeArc.Count)
					{
						foreach (PartyBase partyBase2 in involvedPartiesForEventType)
						{
							if (num == blockadeArc.Count)
							{
								break;
							}
							if (partyBase2.Ships.Count<Ship>() > 1)
							{
								List<Ship> list;
								if (partyBase2 != party)
								{
									list = partyBase2.Ships;
								}
								else
								{
									list = (from x in partyBase2.Ships
									orderby x.FlagshipScore descending
									select x).ToMBList<Ship>();
								}
								foreach (Ship ship in list)
								{
									if (num == blockadeArc.Count)
									{
										break;
									}
									if (ship != partyBase2.FlagShip)
									{
										if (num2 == num3 && num == 0)
										{
											num2++;
										}
										if (partyBase2 == party)
										{
											NavalMobilePartyVisual.BlockadeShipVisual blockadeShipVisual3;
											if (!shipToBlockadeShipVisualCache.TryGetValue(ship, out blockadeShipVisual3))
											{
												blockadeShipVisual3 = NavalDLCViewHelpers.BlockadeVisualHelper.CreateBlockadeShipVisual(NavalDLCViewHelpers.ShipVisualHelper.GetShipEntityForCampaign(ship, strategicEntity.Scene, ship.GetShipVisualSlotInfos()));
												shipToBlockadeShipVisualCache[ship] = blockadeShipVisual3;
											}
											NavalDLCViewHelpers.BlockadeVisualHelper.InitializeBlockadeVisual(blockadeArc[num][num2], blockadeShipVisual3.ShipEntity, centerOfArc);
										}
										num2++;
										if (num2 >= blockadeArc[num].Count)
										{
											num++;
											num2 = 0;
										}
									}
								}
							}
						}
					}
				}
			}

			// Token: 0x06000201 RID: 513 RVA: 0x0000F494 File Offset: 0x0000D694
			private static NavalMobilePartyVisual.BlockadeShipVisual CreateBlockadeShipVisual(GameEntity shipEntity)
			{
				return new NavalMobilePartyVisual.BlockadeShipVisual
				{
					ShipEntity = shipEntity,
					RockingPhase = MBRandom.RandomFloatRanged(-3.1415927f, 3.1415927f)
				};
			}

			// Token: 0x06000202 RID: 514 RVA: 0x0000F4C8 File Offset: 0x0000D6C8
			private static void InitializeBlockadeVisual(Vec3 position, GameEntity shipEntity, Vec3 centerOfArc)
			{
				Vec2 asVec = position.AsVec2;
				Vec2 vec = asVec - centerOfArc.AsVec2;
				MatrixFrame frame = shipEntity.GetFrame();
				CampaignVec2 campaignVec = new CampaignVec2(asVec, false);
				position.z = campaignVec.AsVec3().Z;
				frame.origin = position;
				float num = vec.AngleBetween(frame.rotation.f.AsVec2);
				frame.Rotate(1.5707964f - num, Vec3.Up);
				shipEntity.SetFrame(ref frame, true);
				shipEntity.SetVisibilityExcludeParents(true);
				ShipVisual firstScriptOfType = shipEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null)
							{
								sailVisual.SailEnabled = false;
								sailVisual.SetFoldSailStepMultiplier(0.3f);
								sailVisual.SetFoldSailDuration(0.4f);
								sailVisual.SetUnfoldSailDuration(0.2f);
								sailVisual.FoldAnimationEnabled = false;
							}
						}
					}
				}
			}

			// Token: 0x040000F5 RID: 245
			private const float AnimationSpeedMultiplier = 0.1f;
		}
	}
}
