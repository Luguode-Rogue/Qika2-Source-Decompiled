using System;
using System.Collections.Generic;
using SandBox.BoardGames.AI;
using SandBox.BoardGames.MissionLogics;
using SandBox.BoardGames.Pawns;
using SandBox.BoardGames.Tiles;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.BoardGames
{
	// Token: 0x020000EF RID: 239
	public abstract class BoardGameBase
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000B8D RID: 2957
		public abstract int TileCount { get; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000B8E RID: 2958
		protected abstract bool RotateBoard { get; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000B8F RID: 2959
		protected abstract bool PreMovementStagePresent { get; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000B90 RID: 2960
		protected abstract bool DiceRollRequired { get; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x00055B4B File Offset: 0x00053D4B
		protected virtual int UnitsToPlacePerTurnInPreMovementStage
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00055B4E File Offset: 0x00053D4E
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x00055B56 File Offset: 0x00053D56
		protected virtual PawnBase SelectedUnit
		{
			get
			{
				return this._selectedUnit;
			}
			set
			{
				this.OnBeforeSelectedUnitChanged(this._selectedUnit, value);
				this._selectedUnit = value;
				this.OnAfterSelectedUnitChanged();
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x00055B72 File Offset: 0x00053D72
		public TextObject Name { get; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x00055B7A File Offset: 0x00053D7A
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x00055B82 File Offset: 0x00053D82
		public bool InPreMovementStage { get; protected set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00055B8B File Offset: 0x00053D8B
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x00055B93 File Offset: 0x00053D93
		public TileBase[] Tiles { get; protected set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00055B9C File Offset: 0x00053D9C
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x00055BA4 File Offset: 0x00053DA4
		public List<PawnBase> PlayerOneUnits { get; protected set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x00055BAD File Offset: 0x00053DAD
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x00055BB5 File Offset: 0x00053DB5
		public List<PawnBase> PlayerTwoUnits { get; protected set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00055BBE File Offset: 0x00053DBE
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x00055BC6 File Offset: 0x00053DC6
		public int LastDice { get; protected set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x00055BCF File Offset: 0x00053DCF
		public bool IsReady
		{
			get
			{
				return this.ReadyToPlay && !this.SettingUpBoard;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00055BE4 File Offset: 0x00053DE4
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x00055BEC File Offset: 0x00053DEC
		public PlayerTurn PlayerWhoStarted { get; private set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x00055BF5 File Offset: 0x00053DF5
		// (set) Token: 0x06000BA3 RID: 2979 RVA: 0x00055BFD File Offset: 0x00053DFD
		public GameOverEnum GameOverInfo { get; private set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00055C06 File Offset: 0x00053E06
		// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x00055C0E File Offset: 0x00053E0E
		public PlayerTurn PlayerTurn { get; protected set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00055C17 File Offset: 0x00053E17
		protected IInputContext InputManager
		{
			get
			{
				return this.MissionHandler.Mission.InputManager;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00055C29 File Offset: 0x00053E29
		protected List<PawnBase> PawnSelectFilter { get; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00055C31 File Offset: 0x00053E31
		protected BoardGameAIBase AIOpponent
		{
			get
			{
				return this.MissionHandler.AIOpponent;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00055C3E File Offset: 0x00053E3E
		private bool DiceRolled
		{
			get
			{
				return this.LastDice != -1;
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00055C4C File Offset: 0x00053E4C
		protected BoardGameBase(MissionBoardGameLogic mission, TextObject name, PlayerTurn startingPlayer)
		{
			this.Name = name;
			this.MissionHandler = mission;
			this.SetStartingPlayer(startingPlayer);
			this.PlayerOnePool = new CapturedPawnsPool();
			this.PlayerTwoPool = new CapturedPawnsPool();
			this.PlayerOneUnits = new List<PawnBase>();
			this.PlayerTwoUnits = new List<PawnBase>();
			this.PawnSelectFilter = new List<PawnBase>();
		}

		// Token: 0x06000BAB RID: 2987
		public abstract void InitializeUnits();

		// Token: 0x06000BAC RID: 2988
		public abstract void InitializeTiles();

		// Token: 0x06000BAD RID: 2989
		public abstract void InitializeSound();

		// Token: 0x06000BAE RID: 2990
		public abstract List<Move> CalculateValidMoves(PawnBase pawn);

		// Token: 0x06000BAF RID: 2991
		protected abstract PawnBase SelectPawn(PawnBase pawn);

		// Token: 0x06000BB0 RID: 2992
		protected abstract bool CheckGameEnded();

		// Token: 0x06000BB1 RID: 2993
		protected abstract void OnAfterBoardSetUp();

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00055CCB File Offset: 0x00053ECB
		protected virtual void OnAfterBoardRotated()
		{
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00055CCD File Offset: 0x00053ECD
		protected virtual void OnBeforeEndTurn()
		{
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00055CCF File Offset: 0x00053ECF
		public virtual void RollDice()
		{
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00055CD1 File Offset: 0x00053ED1
		protected virtual void UpdateAllTilesPositions()
		{
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00055CD3 File Offset: 0x00053ED3
		public virtual void InitializeDiceBoard()
		{
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00055CD8 File Offset: 0x00053ED8
		public virtual void Reset()
		{
			this.PlayerOnePool.PawnCount = 0;
			this.PlayerTwoPool.PawnCount = 0;
			this.ClearValidMoves();
			this.SelectedUnit = null;
			this.PawnSelectFilter.Clear();
			this.GameOverInfo = GameOverEnum.GameStillInProgress;
			this._draggingSelectedUnit = false;
			this.JustStoppedDraggingUnit = false;
			this._draggingTimer = 0f;
			BoardGameAIBase aiopponent = this.MissionHandler.AIOpponent;
			if (aiopponent != null)
			{
				aiopponent.ResetThinking();
			}
			this.ReadyToPlay = false;
			this._firstTickAfterReady = true;
			this._rotationCompleted = !this.RotateBoard;
			this.SettingUpBoard = true;
			this.UnfocusAllPawns();
			for (int i = 0; i < this.TileCount; i++)
			{
				this.Tiles[i].Reset();
			}
			this.MovesLeftToEndTurn = (this.PreMovementStagePresent ? this.UnitsToPlacePerTurnInPreMovementStage : 1);
			this.LastDice = -1;
			this._waitingAIForfeitResponse = false;
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00055DB8 File Offset: 0x00053FB8
		protected virtual void OnPawnArrivesGoalPosition(PawnBase pawn, Vec3 prevPos, Vec3 currentPos)
		{
			if (this.IsReady && pawn.IsPlaced && !pawn.Captured && pawn.MovingToDifferentTile)
			{
				this.MovesLeftToEndTurn--;
			}
			pawn.MovingToDifferentTile = false;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00055DEF File Offset: 0x00053FEF
		protected virtual void HandlePreMovementStage(float dt)
		{
			Debug.FailedAssert("HandlePreMovementStage is not implemented for " + this.MissionHandler.CurrentBoardGame, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\BoardGames\\BoardGameBase.cs", "HandlePreMovementStage", 293);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00055E20 File Offset: 0x00054020
		public virtual void InitializeCapturedUnitsZones()
		{
			this.PlayerOnePool.Entity = Mission.Current.Scene.FindEntityWithTag((this.PlayerWhoStarted == PlayerTurn.PlayerOne) ? "captured_pawns_pool_1" : "captured_pawns_pool_2");
			this.PlayerOnePool.PawnCount = 0;
			this.PlayerTwoPool.Entity = Mission.Current.Scene.FindEntityWithTag((this.PlayerWhoStarted == PlayerTurn.PlayerOne) ? "captured_pawns_pool_2" : "captured_pawns_pool_1");
			this.PlayerTwoPool.PawnCount = 0;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00055EA1 File Offset: 0x000540A1
		protected virtual void HandlePreMovementStageAI(Move move)
		{
			Debug.FailedAssert("HandlePreMovementStageAI is not implemented for " + this.MissionHandler.CurrentBoardGame, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\BoardGames\\BoardGameBase.cs", "HandlePreMovementStageAI", 311);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00055ED1 File Offset: 0x000540D1
		public virtual void SetPawnCaptured(PawnBase pawn, bool fake = false)
		{
			pawn.Captured = true;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00055EDC File Offset: 0x000540DC
		public virtual List<List<Move>> CalculateAllValidMoves(BoardGameSide side)
		{
			List<List<Move>> list = new List<List<Move>>(100);
			foreach (PawnBase pawn in ((side == BoardGameSide.AI) ? this.PlayerTwoUnits : this.PlayerOneUnits))
			{
				list.Add(this.CalculateValidMoves(pawn));
			}
			return list;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00055F4C File Offset: 0x0005414C
		protected virtual void SwitchPlayerTurn()
		{
			this.MissionHandler.Handler.SwitchTurns();
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00055F5E File Offset: 0x0005415E
		protected virtual void MovePawnToTile(PawnBase pawn, TileBase tile, bool instantMove = false, bool displayMessage = true)
		{
			this.MovePawnToTileDelayed(pawn, tile, instantMove, displayMessage, 0f);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00055F70 File Offset: 0x00054170
		protected virtual void MovePawnToTileDelayed(PawnBase pawn, TileBase tile, bool instantMove, bool displayMessage, float delay)
		{
			this.ClearValidMoves();
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00055F78 File Offset: 0x00054178
		protected virtual void OnAfterDiceRollAnimation()
		{
			if (this.LastDice != -1)
			{
				this.MissionHandler.Handler.DiceRoll(this.LastDice);
			}
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00055F99 File Offset: 0x00054199
		public void SetUserRay(Vec3 rayBegin, Vec3 rayEnd)
		{
			this._userRayBegin = rayBegin;
			this._userRayEnd = rayEnd;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00055FAC File Offset: 0x000541AC
		public void SetStartingPlayer(PlayerTurn player)
		{
			this.HasToMovePawnsAcross = (this.PlayerWhoStarted != player);
			if (player == PlayerTurn.PlayerOne)
			{
				this._rotationTarget = 0f;
			}
			else if (player == PlayerTurn.PlayerTwo)
			{
				this._rotationTarget = 3.1415927f;
			}
			else
			{
				Debug.FailedAssert("Unexpected starting player caught: " + player, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\BoardGames\\BoardGameBase.cs", "SetStartingPlayer", 382);
			}
			this.PlayerWhoStarted = player;
			this.PlayerTurn = player;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00056020 File Offset: 0x00054220
		public void SetGameOverInfo(GameOverEnum info)
		{
			this.GameOverInfo = info;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0005602C File Offset: 0x0005422C
		public bool HasMovesAvailable(ref List<List<Move>> moves)
		{
			foreach (List<Move> list in moves)
			{
				if (list != null && list.Count > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00056088 File Offset: 0x00054288
		public int GetTotalMovesAvailable(ref List<List<Move>> moves)
		{
			int num = 0;
			foreach (List<Move> list in moves)
			{
				if (list != null)
				{
					num += list.Count;
				}
			}
			return num;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x000560E0 File Offset: 0x000542E0
		public void PlayDiceRollSound()
		{
			Vec3 globalPosition = this.DiceBoard.GlobalPosition;
			this.MissionHandler.Mission.MakeSound(this.DiceRollSoundCodeID, globalPosition, true, false, -1, -1);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00056114 File Offset: 0x00054314
		public int GetPlayerOneUnitsAlive()
		{
			int num = 0;
			using (List<PawnBase>.Enumerator enumerator = this.PlayerOneUnits.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Captured)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00056170 File Offset: 0x00054370
		public int GetPlayerTwoUnitsAlive()
		{
			int num = 0;
			using (List<PawnBase>.Enumerator enumerator = this.PlayerTwoUnits.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Captured)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x000561CC File Offset: 0x000543CC
		public int GetPlayerOneUnitsDead()
		{
			int num = 0;
			using (List<PawnBase>.Enumerator enumerator = this.PlayerOneUnits.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Captured)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00056228 File Offset: 0x00054428
		public int GetPlayerTwoUnitsDead()
		{
			int num = 0;
			using (List<PawnBase>.Enumerator enumerator = this.PlayerTwoUnits.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Captured)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00056284 File Offset: 0x00054484
		public void Initialize()
		{
			this.BoardEntity = Mission.Current.Scene.FindEntityWithTag("boardgame");
			this.InitializeUnits();
			this.InitializeTiles();
			this.InitializeCapturedUnitsZones();
			this.InitializeDiceBoard();
			this.InitializeSound();
			this.Reset();
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x000562C4 File Offset: 0x000544C4
		protected void RemovePawnFromBoard(PawnBase pawn, float speed, bool instantMove = false)
		{
			CapturedPawnsPool capturedPawnsPool = pawn.PlayerOne ? this.PlayerOnePool : this.PlayerTwoPool;
			IEnumerable<GameEntity> children = capturedPawnsPool.Entity.GetChildren();
			GameEntity gameEntity = null;
			foreach (GameEntity gameEntity2 in children)
			{
				if (gameEntity2.HasTag("pawn_" + capturedPawnsPool.PawnCount))
				{
					gameEntity = gameEntity2;
					break;
				}
			}
			capturedPawnsPool.PawnCount++;
			Vec3 origin = gameEntity.GetGlobalFrame().origin;
			float num = pawn.Entity.GlobalPosition.z - origin.z;
			float num2 = 0.001f;
			if (num > num2)
			{
				Vec3 goal = origin;
				goal.z = pawn.Entity.GlobalPosition.z;
				pawn.AddGoalPosition(goal);
			}
			else if (num < -num2)
			{
				Vec3 globalPosition = pawn.Entity.GlobalPosition;
				globalPosition.z = origin.z;
				pawn.AddGoalPosition(globalPosition);
			}
			pawn.AddGoalPosition(origin);
			pawn.MovePawnToGoalPositions(instantMove, speed, false);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x000563EC File Offset: 0x000545EC
		public bool Tick(float dt)
		{
			foreach (PawnBase pawnBase in this.PlayerOneUnits)
			{
				pawnBase.Tick(dt);
			}
			foreach (PawnBase pawnBase2 in this.PlayerTwoUnits)
			{
				pawnBase2.Tick(dt);
			}
			for (int i = 0; i < this.TileCount; i++)
			{
				this.Tiles[i].Tick(dt);
			}
			if (this.MovingPawnPresent() || !this.DoneSettingUpBoard() || !this.ReadyToPlay)
			{
				return false;
			}
			if (this._firstTickAfterReady)
			{
				this._firstTickAfterReady = false;
				this.MissionHandler.Handler.Activate();
			}
			if (this.IsReady)
			{
				if (this._draggingSelectedUnit)
				{
					Vec3 userRayBegin = this._userRayBegin;
					Vec3 userRayEnd = this._userRayEnd;
					Vec3 globalPosition = this.SelectedUnit.Entity.GlobalPosition;
					float length = (userRayEnd - userRayBegin).Length;
					float num = (globalPosition - userRayBegin).Length / length;
					Vec3 vecTo = new Vec3(userRayBegin.x + (userRayEnd.x - userRayBegin.x) * num, userRayBegin.y + (userRayEnd.y - userRayBegin.y) * num, this.SelectedUnit.PosBeforeMoving.z + 0.05f, -1f);
					Vec3 pawnAtPosition = MBMath.Lerp(globalPosition, vecTo, 1f, 0.005f);
					this.SelectedUnit.SetPawnAtPosition(pawnAtPosition);
				}
				if (this.DiceRollAnimationRunning)
				{
					if (this.DiceRollAnimationTimer < 1f)
					{
						this.DiceRollAnimationTimer += dt;
					}
					else
					{
						this.DiceRollAnimationRunning = false;
						this.OnAfterDiceRollAnimation();
					}
				}
				if (this.MovesLeftToEndTurn == 0)
				{
					this.EndTurn();
				}
				else
				{
					this.UpdateTurn(dt);
				}
				this.CheckSwitchPlayerTurn();
				return true;
			}
			return false;
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00056600 File Offset: 0x00054800
		public void ForceDice(int value)
		{
			this.LastDice = value;
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00056609 File Offset: 0x00054809
		protected PawnBase InitializeUnit(PawnBase pawnToInit)
		{
			pawnToInit.OnArrivedIntermediateGoalPosition = new Action<PawnBase, Vec3, Vec3>(this.OnPawnArrivesGoalPosition);
			pawnToInit.OnArrivedFinalGoalPosition = new Action<PawnBase, Vec3, Vec3>(this.OnPawnArrivesGoalPosition);
			return pawnToInit;
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00056634 File Offset: 0x00054834
		protected Move HandlePlayerInput(float dt)
		{
			Move result = new Move(null, null);
			if (this.InputManager.IsHotKeyPressed("BoardGamePawnSelect") && !this._draggingSelectedUnit)
			{
				this.JustStoppedDraggingUnit = false;
				PawnBase hoveredPawnIfAny = this.GetHoveredPawnIfAny();
				TileBase hoveredTileIfAny = this.GetHoveredTileIfAny();
				if (hoveredPawnIfAny != null)
				{
					if (this.PawnSelectFilter.Count == 0 || this.PawnSelectFilter.Contains(hoveredPawnIfAny))
					{
						PawnBase selectedUnit = this.SelectedUnit;
						PawnBase pawnBase = this.SelectPawn(hoveredPawnIfAny);
						if (pawnBase.PlayerOne == (this.PlayerTurn == PlayerTurn.PlayerOne) || !pawnBase.PlayerOne == (this.PlayerTurn == PlayerTurn.PlayerTwo))
						{
							if (this.SelectedUnit != null && this.SelectedUnit == selectedUnit)
							{
								this._deselectUnit = true;
							}
						}
						else if (hoveredTileIfAny == null)
						{
							this.SelectedUnit = null;
						}
					}
				}
				else if (hoveredTileIfAny == null)
				{
					this.SelectedUnit = null;
				}
			}
			else if (this.SelectedUnit != null && this.InputManager.IsHotKeyReleased("BoardGamePawnDeselect"))
			{
				if (this._draggingSelectedUnit)
				{
					this._draggingSelectedUnit = false;
					this.JustStoppedDraggingUnit = true;
				}
				else if (this._deselectUnit)
				{
					PawnBase hoveredPawnIfAny2 = this.GetHoveredPawnIfAny();
					if (hoveredPawnIfAny2 != null && hoveredPawnIfAny2 == this.SelectedUnit)
					{
						this.SelectedUnit = null;
						this._deselectUnit = false;
					}
				}
				if (this._validMoves != null)
				{
					this.SelectedUnit.DisableCollisionBody();
					TileBase hoveredTileIfAny2 = this.GetHoveredTileIfAny();
					if (hoveredTileIfAny2 != null && (hoveredTileIfAny2.PawnOnTile == null || hoveredTileIfAny2.PawnOnTile != this.SelectedUnit))
					{
						foreach (Move move in this._validMoves)
						{
							if (hoveredTileIfAny2.Entity == move.GoalTile.Entity)
							{
								result = move;
							}
						}
					}
					this.SelectedUnit.EnableCollisionBody();
				}
				if (!result.IsValid && this.SelectedUnit != null && this.JustStoppedDraggingUnit)
				{
					this.SelectedUnit.ClearGoalPositions();
					this.SelectedUnit.AddGoalPosition(this.SelectedUnit.PosBeforeMoving);
					this.SelectedUnit.MovePawnToGoalPositions(false, 0.8f, false);
				}
				this._draggingTimer = 0f;
			}
			if (this.SelectedUnit != null && this.InputManager.IsHotKeyDown("BoardGameDragPreview"))
			{
				this._draggingTimer += dt;
				if (this._draggingTimer >= 0.2f)
				{
					this._draggingSelectedUnit = true;
					this._deselectUnit = false;
				}
			}
			return result;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x000568C4 File Offset: 0x00054AC4
		protected PawnBase GetHoveredPawnIfAny()
		{
			PawnBase pawnBase = null;
			float num;
			WeakGameEntity weakGameEntity;
			Mission.Current.Scene.RayCastForClosestEntityOrTerrain(this._userRayBegin, this._userRayEnd, out num, out weakGameEntity, 0.01f, BodyFlags.CommonFocusRayCastExcludeFlags);
			if (weakGameEntity.IsValid)
			{
				foreach (PawnBase pawnBase2 in this.PlayerOneUnits)
				{
					if (pawnBase2.Entity.Name.Equals(weakGameEntity.Name))
					{
						pawnBase = pawnBase2;
						break;
					}
				}
				if (pawnBase == null)
				{
					foreach (PawnBase pawnBase3 in this.PlayerTwoUnits)
					{
						if (pawnBase3.Entity.Name.Equals(weakGameEntity.Name))
						{
							pawnBase = pawnBase3;
							break;
						}
					}
				}
			}
			return pawnBase;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x000569C8 File Offset: 0x00054BC8
		protected TileBase GetHoveredTileIfAny()
		{
			TileBase result = null;
			float num;
			WeakGameEntity weakGameEntity;
			Mission.Current.Scene.RayCastForClosestEntityOrTerrain(this._userRayBegin, this._userRayEnd, out num, out weakGameEntity, 0.01f, BodyFlags.CommonFocusRayCastExcludeFlags);
			if (weakGameEntity.IsValid)
			{
				for (int i = 0; i < this.TileCount; i++)
				{
					TileBase tileBase = this.Tiles[i];
					if (tileBase.Entity.Name.Equals(weakGameEntity.Name))
					{
						result = tileBase;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00056A48 File Offset: 0x00054C48
		protected void CheckSwitchPlayerTurn()
		{
			if (this.PlayerTurn == PlayerTurn.PlayerOneWaiting || this.PlayerTurn == PlayerTurn.PlayerTwoWaiting)
			{
				bool flag = false;
				using (List<PawnBase>.Enumerator enumerator = this.PlayerOneUnits.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Moving)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					using (List<PawnBase>.Enumerator enumerator = this.PlayerTwoUnits.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.Moving)
							{
								flag = true;
								break;
							}
						}
					}
				}
				if (!flag)
				{
					this.SwitchPlayerTurn();
				}
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00056B08 File Offset: 0x00054D08
		protected void OnVictory(string message = "str_boardgame_victory_message")
		{
			this.MissionHandler.PlayerOneWon(message);
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00056B16 File Offset: 0x00054D16
		protected void OnAfterEndTurn()
		{
			this.ClearValidMoves();
			this.CheckGameEnded();
			this.MovesLeftToEndTurn = (this.InPreMovementStage ? this.UnitsToPlacePerTurnInPreMovementStage : 1);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00056B3C File Offset: 0x00054D3C
		protected void OnDefeat(string message = "str_boardgame_defeat_message")
		{
			this.MissionHandler.PlayerTwoWon(message);
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00056B4A File Offset: 0x00054D4A
		protected void OnDraw(string message = "str_boardgame_draw_message")
		{
			this.MissionHandler.GameWasDraw(message);
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00056B58 File Offset: 0x00054D58
		private void OnBeforeSelectedUnitChanged(PawnBase oldSelectedUnit, PawnBase newSelectedUnit)
		{
			if (oldSelectedUnit != null)
			{
				oldSelectedUnit.Entity.GetMetaMesh(0).SetFactor1Linear(this.PawnUnselectedFactor);
			}
			if (newSelectedUnit != null)
			{
				newSelectedUnit.Entity.GetMetaMesh(0).SetFactor1Linear(this.PawnSelectedFactor);
			}
			this.ClearValidMoves();
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00056B94 File Offset: 0x00054D94
		protected void EndTurn()
		{
			this.OnBeforeEndTurn();
			this.SwitchToWaiting();
			this.OnAfterEndTurn();
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00056BA8 File Offset: 0x00054DA8
		protected void ClearValidMoves()
		{
			this.HideAllValidTiles();
			if (this._validMoves != null)
			{
				this._validMoves.Clear();
				this._validMoves = null;
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00056BCC File Offset: 0x00054DCC
		private void OnAfterSelectedUnitChanged()
		{
			if (this.SelectedUnit != null)
			{
				List<Move> list = this.CalculateValidMoves(this.SelectedUnit);
				if (list != null && list.Count > 0)
				{
					this._validMoves = list;
				}
				if (this.SelectedUnit.PlayerOne || this.MissionHandler.AIOpponent == null)
				{
					this.SelectedUnit.PlayPawnSelectSound();
					this.ShowAllValidTiles();
				}
			}
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00056C2C File Offset: 0x00054E2C
		private void UpdateTurn(float dt)
		{
			if (this.PlayerTurn == PlayerTurn.PlayerOne || (this.PlayerTurn == PlayerTurn.PlayerTwo && this.AIOpponent == null))
			{
				if (this.InPreMovementStage)
				{
					this.HandlePreMovementStage(dt);
					return;
				}
				if (!this.DiceRollRequired || this.DiceRolled)
				{
					Move move = this.HandlePlayerInput(dt);
					if (move.IsValid)
					{
						this.MovePawnToTile(move.Unit, move.GoalTile, false, true);
						return;
					}
				}
			}
			else if (this.PlayerTurn == PlayerTurn.PlayerTwo && this.AIOpponent != null && !this._waitingAIForfeitResponse)
			{
				if (this.AIOpponent.WantsToForfeit())
				{
					this.OnAIWantsForfeit();
				}
				if (this.DiceRollRequired && !this.DiceRolled)
				{
					this.RollDice();
				}
				this.AIOpponent.UpdateThinkingAboutMove(dt);
				if (this.AIOpponent.CanMakeMove())
				{
					this.SelectedUnit = this.AIOpponent.RecentMoveCalculated.Unit;
					if (this.SelectedUnit != null)
					{
						if (this.InPreMovementStage)
						{
							this.HandlePreMovementStageAI(this.AIOpponent.RecentMoveCalculated);
						}
						else
						{
							TileBase goalTile = this.AIOpponent.RecentMoveCalculated.GoalTile;
							this.MovePawnToTile(this.SelectedUnit, goalTile, false, true);
						}
					}
					else
					{
						MBInformationManager.AddQuickInformation(GameTexts.FindText("str_boardgame_no_available_moves_opponent", null), 0, null, null, "");
						this.EndTurn();
					}
					this.AIOpponent.ResetThinking();
				}
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00056D8C File Offset: 0x00054F8C
		private bool DoneSettingUpBoard()
		{
			bool result = !this.SettingUpBoard;
			if (this.SettingUpBoard)
			{
				if (this._rotationApplied != this._rotationTarget && this.RotateBoard)
				{
					float value = this._rotationTarget - this._rotationApplied;
					float num = 0.05f;
					float num2 = MathF.Clamp(value, -num, num);
					MatrixFrame globalFrame = this.BoardEntity.GetGlobalFrame();
					globalFrame.rotation.RotateAboutUp(num2);
					this.BoardEntity.SetGlobalFrame(globalFrame, true);
					this._rotationApplied += num2;
					if (MathF.Abs(this._rotationTarget - this._rotationApplied) <= 1E-05f)
					{
						this._rotationApplied = this._rotationTarget;
						this.UpdateAllPawnsPositions();
						this.UpdateAllTilesPositions();
						return result;
					}
				}
				else
				{
					if (!this._rotationCompleted)
					{
						this._rotationCompleted = true;
						this.OnAfterBoardRotated();
						return result;
					}
					this.SettingUpBoard = false;
					this.OnAfterBoardSetUp();
				}
			}
			return result;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00056E70 File Offset: 0x00055070
		protected void HideAllValidTiles()
		{
			if (this._validMoves != null && this._validMoves.Count > 0)
			{
				foreach (Move move in this._validMoves)
				{
					move.GoalTile.SetVisibility(false);
				}
			}
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00056EDC File Offset: 0x000550DC
		protected void ShowAllValidTiles()
		{
			if (this._validMoves != null && this._validMoves.Count > 0)
			{
				foreach (Move move in this._validMoves)
				{
					move.GoalTile.SetVisibility(true);
				}
			}
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00056F48 File Offset: 0x00055148
		private void UnfocusAllPawns()
		{
			if (this.PlayerOneUnits != null)
			{
				foreach (PawnBase pawnBase in this.PlayerOneUnits)
				{
					pawnBase.Entity.GetMetaMesh(0).SetFactor1Linear(this.PawnUnselectedFactor);
				}
			}
			if (this.PlayerTwoUnits != null)
			{
				foreach (PawnBase pawnBase2 in this.PlayerTwoUnits)
				{
					pawnBase2.Entity.GetMetaMesh(0).SetFactor1Linear(this.PawnUnselectedFactor);
				}
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0005700C File Offset: 0x0005520C
		private bool MovingPawnPresent()
		{
			bool flag = false;
			foreach (PawnBase pawnBase in this.PlayerOneUnits)
			{
				if (pawnBase.Moving || pawnBase.HasAnyGoalPosition)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				foreach (PawnBase pawnBase2 in this.PlayerTwoUnits)
				{
					if (pawnBase2.Moving || pawnBase2.HasAnyGoalPosition)
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x000570C4 File Offset: 0x000552C4
		private void SwitchToWaiting()
		{
			if (this.PlayerTurn == PlayerTurn.PlayerOne)
			{
				this.PlayerTurn = PlayerTurn.PlayerOneWaiting;
			}
			else if (this.PlayerTurn == PlayerTurn.PlayerTwo)
			{
				this.PlayerTurn = PlayerTurn.PlayerTwoWaiting;
			}
			this.JustStoppedDraggingUnit = false;
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x000570F0 File Offset: 0x000552F0
		protected void OnAIWantsForfeit()
		{
			if (!this._waitingAIForfeitResponse)
			{
				this._waitingAIForfeitResponse = true;
				InformationManager.ShowInquiry(new InquiryData(GameTexts.FindText("str_boardgame", null).ToString(), GameTexts.FindText("str_boardgame_forfeit_question", null).ToString(), true, true, GameTexts.FindText("str_accept", null).ToString(), GameTexts.FindText("str_reject", null).ToString(), new Action(this.OnAIForfeitAccepted), new Action(this.OnAIForfeitRejected), "", 0f, null, null, null), false, false);
			}
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00057180 File Offset: 0x00055380
		private void UpdateAllPawnsPositions()
		{
			foreach (PawnBase pawnBase in this.PlayerOneUnits)
			{
				pawnBase.UpdatePawnPosition();
			}
			foreach (PawnBase pawnBase2 in this.PlayerTwoUnits)
			{
				pawnBase2.UpdatePawnPosition();
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00057210 File Offset: 0x00055410
		private void OnAIForfeitAccepted()
		{
			this.MissionHandler.AIForfeitGame();
			this._waitingAIForfeitResponse = false;
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00057224 File Offset: 0x00055424
		private void OnAIForfeitRejected()
		{
			this._waitingAIForfeitResponse = false;
		}

		// Token: 0x040004FE RID: 1278
		public const string StringBoardGame = "str_boardgame";

		// Token: 0x040004FF RID: 1279
		public const string StringForfeitQuestion = "str_boardgame_forfeit_question";

		// Token: 0x04000500 RID: 1280
		public const string StringMovePiecePlayer = "str_boardgame_move_piece_player";

		// Token: 0x04000501 RID: 1281
		public const string StringMovePieceOpponent = "str_boardgame_move_piece_opponent";

		// Token: 0x04000502 RID: 1282
		public const string StringCapturePiecePlayer = "str_boardgame_capture_piece_player";

		// Token: 0x04000503 RID: 1283
		public const string StringCapturePieceOpponent = "str_boardgame_capture_piece_opponent";

		// Token: 0x04000504 RID: 1284
		public const string StringVictoryMessage = "str_boardgame_victory_message";

		// Token: 0x04000505 RID: 1285
		public const string StringDefeatMessage = "str_boardgame_defeat_message";

		// Token: 0x04000506 RID: 1286
		public const string StringDrawMessage = "str_boardgame_draw_message";

		// Token: 0x04000507 RID: 1287
		public const string StringNoAvailableMovesPlayer = "str_boardgame_no_available_moves_player";

		// Token: 0x04000508 RID: 1288
		public const string StringNoAvailableMovesOpponent = "str_boardgame_no_available_moves_opponent";

		// Token: 0x04000509 RID: 1289
		public const string StringSeegaBarrierByP1DrawMessage = "str_boardgame_seega_barrier_by_player_one_draw_message";

		// Token: 0x0400050A RID: 1290
		public const string StringSeegaBarrierByP2DrawMessage = "str_boardgame_seega_barrier_by_player_two_draw_message";

		// Token: 0x0400050B RID: 1291
		public const string StringSeegaBarrierByP1VictoryMessage = "str_boardgame_seega_barrier_by_player_one_victory_message";

		// Token: 0x0400050C RID: 1292
		public const string StringSeegaBarrierByP2VictoryMessage = "str_boardgame_seega_barrier_by_player_two_victory_message";

		// Token: 0x0400050D RID: 1293
		public const string StringSeegaBarrierByP1DefeatMessage = "str_boardgame_seega_barrier_by_player_one_defeat_message";

		// Token: 0x0400050E RID: 1294
		public const string StringSeegaBarrierByP2DefeatMessage = "str_boardgame_seega_barrier_by_player_two_defeat_message";

		// Token: 0x0400050F RID: 1295
		public const string StringRollDicePlayer = "str_boardgame_roll_dice_player";

		// Token: 0x04000510 RID: 1296
		public const string StringRollDiceOpponent = "str_boardgame_roll_dice_opponent";

		// Token: 0x04000511 RID: 1297
		protected const int InvalidDice = -1;

		// Token: 0x04000512 RID: 1298
		protected const float DelayBeforeMovingAnyPawn = 0.25f;

		// Token: 0x04000513 RID: 1299
		protected const float DelayBetweenPawnMovementsBegin = 0.15f;

		// Token: 0x04000514 RID: 1300
		private const float DiceRollAnimationDuration = 1f;

		// Token: 0x04000515 RID: 1301
		private const float DraggingDuration = 0.2f;

		// Token: 0x04000516 RID: 1302
		private const int UnitsToPlacePerTurnInMovementStage = 1;

		// Token: 0x04000517 RID: 1303
		protected uint PawnSelectedFactor = uint.MaxValue;

		// Token: 0x04000518 RID: 1304
		protected uint PawnUnselectedFactor = 4282203453U;

		// Token: 0x04000519 RID: 1305
		protected MissionBoardGameLogic MissionHandler;

		// Token: 0x0400051A RID: 1306
		protected GameEntity BoardEntity;

		// Token: 0x0400051B RID: 1307
		protected GameEntity DiceBoard;

		// Token: 0x0400051C RID: 1308
		protected bool JustStoppedDraggingUnit;

		// Token: 0x0400051D RID: 1309
		protected CapturedPawnsPool PlayerOnePool;

		// Token: 0x0400051E RID: 1310
		protected bool ReadyToPlay;

		// Token: 0x0400051F RID: 1311
		protected CapturedPawnsPool PlayerTwoPool;

		// Token: 0x04000520 RID: 1312
		protected bool SettingUpBoard = true;

		// Token: 0x04000521 RID: 1313
		protected bool HasToMovePawnsAcross;

		// Token: 0x04000522 RID: 1314
		protected float DiceRollAnimationTimer;

		// Token: 0x04000523 RID: 1315
		protected int MovesLeftToEndTurn;

		// Token: 0x04000524 RID: 1316
		protected bool DiceRollAnimationRunning;

		// Token: 0x04000525 RID: 1317
		protected int DiceRollSoundCodeID;

		// Token: 0x04000526 RID: 1318
		private List<Move> _validMoves;

		// Token: 0x04000527 RID: 1319
		private PawnBase _selectedUnit;

		// Token: 0x04000528 RID: 1320
		private Vec3 _userRayBegin;

		// Token: 0x04000529 RID: 1321
		private Vec3 _userRayEnd;

		// Token: 0x0400052A RID: 1322
		private float _draggingTimer;

		// Token: 0x0400052B RID: 1323
		private bool _draggingSelectedUnit;

		// Token: 0x0400052C RID: 1324
		private float _rotationApplied;

		// Token: 0x0400052D RID: 1325
		private float _rotationTarget;

		// Token: 0x0400052E RID: 1326
		private bool _rotationCompleted;

		// Token: 0x0400052F RID: 1327
		private bool _deselectUnit;

		// Token: 0x04000530 RID: 1328
		private bool _firstTickAfterReady = true;

		// Token: 0x04000531 RID: 1329
		private bool _waitingAIForfeitResponse;
	}
}
