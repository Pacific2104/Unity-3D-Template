public sealed class ParticleEnums
{
    public static readonly ID nullParticle = 255;

    private static readonly ID Common = 1;
    public static class CommonVFX
    {
        public static readonly ID Explosion = Common[0];
        public static readonly ID Teleport = Common[1];
        public static readonly ID PoisonEffect = Common[2];
        public static readonly ID PoisonedText = Common[3];
        public static readonly ID SnowFall = Common[4];
        public static readonly ID SlowedText = Common[5];
        public static readonly ID ChestOpenPoof = Common[6];
    }

    private static readonly ID Collectibles = 2;
    public static class CollectiblesVFX
    {
        public static readonly ID BananaBurst = Collectibles[0];
        public static readonly ID BluePrintBurst = Collectibles[1];
        public static readonly ID CoinsBurst = Collectibles[2];
    }

    private static readonly ID Weapon = 3;
    public static class WeaponVFX
    {
        public static readonly ID Melee = Weapon[0];
        public static readonly ID MuzzleFlash = Weapon[1];
        public static readonly ID GranadeExplosion = Weapon[2];
    }

    private static readonly ID Player = 4;
    public static class PlayerVFX
    {
        public static readonly ID FootSteps = Player[0];
    }

    private static readonly ID Enemy = 5;
    public static class EnemyVFX
    {
        public static readonly ID DeathParticle = Enemy[0];
        public static readonly ID ExplosionTelegraphParticle = Enemy[1];
        public static readonly ID BruteAura = Enemy[2];
        public static readonly ID RedSportsMeleeImpact = Enemy[3];
        public static readonly ID BlueSportsMeleeImpact = Enemy[4];
    }

    private static readonly ID Boss = 6;
    public static class BossVFX
    {
        public static readonly ID DeathParticle = Boss[0];
        public static readonly ID TeleportParticle = Boss[1];
    }

    private static readonly ID Powerups = 7;
    public static class PowerupsVFX
    {
        public static readonly ID  FireRing = Powerups[0];
        public static readonly ID  Thunder = Powerups[1];
        public static readonly ID  Orbital = Powerups[2];
        public static readonly ID  FlameCircle = Powerups[3];
        public static readonly ID PoisonShotExplosion = Powerups[4];
        public static readonly ID PoisonNuke = Powerups[5];
    }
}