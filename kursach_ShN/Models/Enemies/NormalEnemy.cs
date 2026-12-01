
namespace kursach_ShN.Models.Enemies
{
    public class NormalEnemy : Enemy
    {
        private const double NORMAL_SPEED = 60;

        private const int NORMAL_REWARD = 10;

        public override int ScoreReward => NORMAL_REWARD;

        public NormalEnemy(string word, double startX)
            : base(word, startX, NORMAL_SPEED)
        {
        }
    }
}
