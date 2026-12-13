using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Net;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    /// <summary>
    /// Một map (một khu). Đơn vị xử lý độc lập (file 21 §9b): không dùng biến toàn cục giữa các map.
    /// M0: tầm nhìn = cả map; va chạm chỉ giới hạn biên map (lưới va chạm thêm ở M4).
    /// </summary>
    public sealed class MapInstance
    {
        private readonly List<PlayerEntity> _players = new List<PlayerEntity>();

        public MapInstance(MapDef def, byte channel)
        {
            Def = def;
            Channel = channel;
        }

        public MapDef Def { get; }
        public byte Channel { get; }
        public IReadOnlyList<PlayerEntity> Players => _players;

        public void Add(PlayerEntity player)
        {
            player.Map = this;
            player.X = ClampX(player.X);
            player.Y = ClampY(player.Y);

            byte[] spawnOfNew = PacketCodec.Encode(Op.EntitySpawn, 0, ClientSession.NowMs(), new EntitySpawn { Entity = player.ToView() });
            foreach (PlayerEntity other in _players)
            {
                other.Session.Send(spawnOfNew);
                player.Session.Send(Op.EntitySpawn, 0, new EntitySpawn { Entity = other.ToView() });
            }

            _players.Add(player);
        }

        public void Remove(PlayerEntity player, DespawnReason reason)
        {
            if (!_players.Remove(player))
            {
                return;
            }

            player.Map = null;
            Broadcast(PacketCodec.Encode(Op.EntityDespawn, 0, ClientSession.NowMs(), new EntityDespawn { EntityId = player.Id, Reason = reason }));
        }

        /// <summary>Đặt hướng chạy; trả false nếu hướng không hợp lệ.</summary>
        public static bool SetInput(PlayerEntity player, byte dir)
        {
            if (!MoveDir.IsValid(dir))
            {
                return false;
            }

            if (player.Dir != dir)
            {
                player.Dir = dir;
                if (dir != MoveDir.Stop)
                {
                    player.FacingDir = dir;
                }

                player.MoveDirty = true;
            }

            return true;
        }

        /// <summary>Dịch chuyển tức thời (GM /tp, cổng): kéo vị trí về và báo mọi người.</summary>
        public void Teleport(PlayerEntity player, float x, float y)
        {
            player.X = ClampX(x);
            player.Y = ClampY(y);
            player.MoveDirty = true;
            player.SaveDirty = true;
        }

        public void Tick(float dt)
        {
            foreach (PlayerEntity player in _players)
            {
                if (player.Dir == MoveDir.Stop)
                {
                    continue;
                }

                Vec2 step = MoveDir.ToVector(player.Dir) * (player.Speed * dt);
                float x = ClampX(player.X + step.X);
                float y = ClampY(player.Y + step.Y);
                if (Math.Abs(x - player.X) > float.Epsilon || Math.Abs(y - player.Y) > float.Epsilon)
                {
                    player.X = x;
                    player.Y = y;
                    player.MoveDirty = true;
                    player.SaveDirty = true;
                }
            }
        }

        /// <summary>Phát ENTITY_MOVE cho người có thay đổi (gồm chính họ để client tự chỉnh).</summary>
        public void BroadcastMoves(long nowMs)
        {
            foreach (PlayerEntity player in _players)
            {
                if (!player.MoveDirty)
                {
                    continue;
                }

                player.MoveDirty = false;
                Broadcast(PacketCodec.Encode(Op.EntityMove, 0, nowMs, player.ToMove(nowMs)));
            }
        }

        public void Broadcast(byte[] frame)
        {
            foreach (PlayerEntity player in _players)
            {
                player.Session.Send(frame);
            }
        }

        private float ClampX(float x) => Math.Clamp(x, 0f, Def.Width);

        private float ClampY(float y) => Math.Clamp(y, 0f, Def.Height);
    }
}
