public sealed class SFX
{
    public static readonly ID nullSFX = 255;

    private static readonly ID UI = 1;
    public static class UIFX
    {
        public static readonly ID ButtonClick = UI[0];
        public static readonly ID ShopPurchased = UI[1];
        public static readonly ID ShopSpin = UI[2];
        public static readonly ID XpFilled = UI[3];
        public static readonly ID ShopPurchaseFail = UI[4];
    }
    private static readonly ID Weapon = 2;
    public static class WeaponFX
    {
        public static readonly ID SwordSlashAttack = Weapon[0];
        public static readonly ID RangedAttack_AK = Weapon[1];
        public static readonly ID RangedAttack_Pistol = Weapon[2];
        public static readonly ID RangedAttack_Shotgun = Weapon[3];
        public static readonly ID RangedAttack_CircularSaw = Weapon[4];
        public static readonly ID RangedAttack_Flame = Weapon[5];
    }
    private static readonly ID Env = 3;
    public static class EnvFX
    {
        public static readonly ID Trap = Env[0];
        public static readonly ID Collectable = Env[1];
        public static readonly ID Explosion = Env[2];
        public static readonly ID ExplosionCountdown = Env[3];
        public static readonly ID SpikeTrap = Env[4];
        public static readonly ID MeteorImpact = Env[5];
        public static readonly ID CoinCollect = Env[6];
    }
    private static readonly ID Player = 4;
    public static class PlayerFX
    {
        public static readonly ID PlayerHit = Player[0];
        public static readonly ID PlayerHeal = Player[1];
    }
    private static readonly ID Enemy = 5;
    public static class EnemyFX
    {
        public static readonly ID EnemyDeath = Enemy[0];
        public static readonly ID NinjaSwordHit = Enemy[1];
        public static readonly ID BatImpact = Enemy[2];
    }
    private static readonly ID Boss = 6;
    public static class BossFX
    {
        public static readonly ID BossVial = Boss[0];
        public static readonly ID BossVialThrow = Boss[1];
        public static readonly ID BossExplosion = Boss[2];
        public static readonly ID BatWingFlap = Boss[3];
        public static readonly ID BatBite = Boss[4];
    }
    private static readonly ID Levels = 7;
    public static class LevelsFX
    {
        public static readonly ID LevelClearFanfare = Levels[0];
        public static readonly ID GameOverSting  = Levels[1];
    }
}
public sealed class BGM
{
    private static readonly ID Normal = 1;
    public static class NormalBGM
    {
        public static readonly ID Menu = Normal[0];
        public static readonly ID Jungle = Normal[1];
        public static readonly ID Beach = Normal[2];
        public static readonly ID Desert = Normal[3];
    }

    private static readonly ID Boss = 2;
    public static class BossBGM
    {
        public static readonly ID Boss_0 = Boss[0];
    }
}