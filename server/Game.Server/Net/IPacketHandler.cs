using System.Threading.Tasks;
using Game.Shared.Net;
using Game.Shared.Serialization;

namespace Game.Server.Net
{
    /// <summary>Nơi phiên chuyển gói tin đã tách khung tới, và báo khi phiên đóng.</summary>
    public interface IPacketHandler
    {
        Task HandleAsync(ClientSession session, PacketHeader header, ByteBuffer body);

        void OnClosed(ClientSession session);
    }
}
