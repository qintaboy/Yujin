using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class Yujin : Bot
{
    bool hasTarget = false;

    int lostTargetTicks = 0;
    int fireCooldown = 0;

    bool dodgeDirection = true;
    int dodgeTicks = 0;

    // =========================
    // MAIN
    // =========================

    static void Main(string[] args)
    {
        new Yujin().Start();
    }

    Yujin() : base(
        BotInfo.FromFile("Yujin.json"))
    { }

    // =========================
    // RUN
    // =========================

    public override void Run()
    {
        // COLORS
        BodyColor = Color.DarkRed;
        TurretColor = Color.Black;
        RadarColor = Color.Red;
        BulletColor = Color.Orange;
        ScanColor = Color.Yellow;
        TracksColor = Color.DarkGray;
        GunColor = Color.Black;

        // gun & radar independen
        AdjustGunForBodyTurn = true;
        AdjustRadarForGunTurn = true;
        AdjustRadarForBodyTurn = true;

        while (IsRunning)
        {
            // cooldown tembak
            if (fireCooldown > 0)
                fireCooldown--;

            // timer dodge
            if (dodgeTicks > 0)
                dodgeTicks--;

            // target ilang
            if (hasTarget)
            {
                lostTargetTicks++;

                if (lostTargetTicks > 25)
                {
                    hasTarget = false;
                }
            }

            // =========================
            // SEARCH MODE
            // =========================

            if (!hasTarget)
            {
                // radar muter terus
                SetTurnRadarRight(360);

                // jalan random dikit
                SetForward(80);
                SetTurnRight(25);
            }

            Go();
        }
    }

    // =========================
    // LOCK TARGET
    // =========================

    public override void OnScannedBot(
        ScannedBotEvent e)
    {
        hasTarget = true;
        lostTargetTicks = 0;

        double distance =
            DistanceTo(e.X, e.Y);

        // =========================
        // GUN LOCK
        // =========================

        double gunBearing =
            GunBearingTo(e.X, e.Y);

        SetTurnGunLeft(gunBearing);

        // radar stay lock
        double radarBearing =
            RadarBearingTo(e.X, e.Y);

        SetTurnRadarLeft(radarBearing);

        // =========================
        // BODY STRAFE / JIGGLE
        // =========================

        double bearing =
            BearingTo(e.X, e.Y);

        // body nyamping
        SetTurnLeft(
            (bearing - 90) * 0.5
        );

        // ganti arah tiap beberapa tick
        if (dodgeTicks == 0)
        {
            dodgeDirection =
                !dodgeDirection;

            dodgeTicks = 18;
        }

        // STRAFE BESAR
        if (dodgeDirection)
        {
            SetForward(220);
        }
        else
        {
            SetBack(220);
        }

        // =========================
        // FIRE
        // =========================

        if (
            GunHeat == 0 &&
            fireCooldown == 0 &&
            Math.Abs(gunBearing) < 5
        )
        {
            if (distance < 80)
            {
                Fire(3);
            }
            else if (distance < 200)
            {
                Fire(2);
            }
            else
            {
                Fire(1);
            }

            fireCooldown = 10;
        }

        Go();
    }

    // =========================
    // HIT WALL
    // =========================

    public override void OnHitWall(
        HitWallEvent e)
    {
        // balik arah
        dodgeDirection =
            !dodgeDirection;

        SetBack(150);
        SetTurnRight(120);

        Go();
    }

    // =========================
    // HIT BY BULLET
    // =========================

    public override void OnHitByBullet(
        HitByBulletEvent e)
    {
        // dodge agresif
        dodgeDirection =
            !dodgeDirection;

        dodgeTicks = 12;

        SetTurnRight(70);

        if (dodgeDirection)
        {
            SetForward(180);
        }
        else
        {
            SetBack(180);
        }

        Go();
    }

    // =========================
    // TARGET DEAD
    // =========================

    public override void OnBotDeath(
        BotDeathEvent e)
    {
        hasTarget = false;
    }
}