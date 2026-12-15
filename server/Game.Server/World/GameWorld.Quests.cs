using Game.Server.Net;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    public sealed partial class GameWorld
    {
        public void QuestRequest(ClientSession session, int seq, string op, string id)
        {
            if (!_players.TryGetValue(session.PlayerId, out var p) || p.Session != session || id == null
                || p.IsDead || p.Kiep != null)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            NpcTalkOk talk = null;
            string error = op switch
            {
                Op.NpcTalk => QuestFlow.Talk(p, id, out talk),
                Op.QuestAccept => QuestFlow.Accept(p, id),
                Op.QuestSubmit => QuestFlow.Submit(p, id),
                Op.MountRide => MountFlow.Ride(p, id, ClientSession.NowMs()),
                _ => ErrorCode.KhongHopLe
            };
            if (error != null)
            {
                session.SendError(seq, error);
                return;
            }
            session.SendOk(op, seq, talk);
        }
    }
}
