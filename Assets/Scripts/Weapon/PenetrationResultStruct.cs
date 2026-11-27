public struct PenetrationResult
    {
        public int remainingDamage;
        public int remainingArmorPen;
        public bool isBulletStopped;

        public PenetrationResult(int remainingDamage, int remainingArmorPen, bool isBulletStopped)
        {
            this.remainingDamage = remainingDamage;
            this.remainingArmorPen = remainingArmorPen;
            this.isBulletStopped = isBulletStopped;
        }
    }
