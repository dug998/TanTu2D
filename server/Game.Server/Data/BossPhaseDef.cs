
namespace Game.Server.Data
{
    public sealed record BossPhaseDef(byte Phase, int ThresholdBp, string[] Skills, string[] Effects);
}
