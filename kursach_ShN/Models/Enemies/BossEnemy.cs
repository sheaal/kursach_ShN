
namespace kursach_ShN.Models.Enemies
{
    public class BossEnemy : Enemy
    {
        private const double BOSS_SPEED = 120;

        private const int BOSS_REWARD = 30;

        public override int ScoreReward => BOSS_REWARD;

        public BossEnemy(string word, double startX)
            : base(word, startX, BOSS_SPEED)
        {
        }
    }
}
