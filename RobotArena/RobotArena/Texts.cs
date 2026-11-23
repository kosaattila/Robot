namespace RobotArena
{
    // Kész szövegek a játékhoz. Szabadon használhatod, bővítheted és átírhatod őket.
    // Véletlen elem egy tömbből: Texts.X[random.Next(Texts.X.Length)]
    internal static class Texts
    {
        public const string Title = @"
 ____       _           _        _
|  _ \ ___ | |__   ___ | |_     / \   _ __ ___ _ __   __ _
| |_) / _ \| '_ \ / _ \| __|   / _ \ | '__/ _ \ '_ \ / _` |
|  _ < (_) | |_) | (_) | |_   / ___ \| | |  __/ | | | (_| |
|_| \_\___/|_.__/ \___/ \__| /_/   \_\_|  \___|_| |_|\__,_|
";

        public const string Intro =
            "Évekig építetted a robotodat a garázsban, ma végre beneveztél az arénába.\n" +
            "A robotod programkártyákkal harcol: minden körben lapokat húzol, és az\n" +
            "energiádból kijátszod őket. Az ellenfelek előre jelzik, mit fognak lépni,\n" +
            "ezt érdemes figyelni. Győzd le az összes robotot, és tiéd a bajnoki cím!";

        // ---- Lapok kijátszása (K4) ----
        public static readonly string[] AttackTexts =
        {
            "Telitalálat!",
            "Szikrák repültek.",
            "Fémes csattanás.",
            "Füstölni kezdett az ellenfél páncélja.",
        };

        public static readonly string[] BlockTexts =
        {
            "Felizzott az energiapajzs.",
            "Maga elé emelte a páncéllemezt.",
            "Bekapcsolt a védőmező.",
        };

        public static readonly string[] RepairTexts =
        {
            "Hegesztőpisztollyal foltoztad a páncélt.",
            "Kicserélted a sérült kábeleket.",
            "Meghúztad a meglazult csavarokat.",
        };

        public const string NoEnergy = "Nincs elég energiád ehhez a laphoz.";

        // ---- Ellenfelek (K5) ----
        public static readonly string[] EnemyAttackTexts =
        {
            "lecsapott a robotkarjával.",
            "megpörgette a fűrészét.",
            "rakétát lőtt ki.",
            "nekirontott a robotodnak.",
        };

        public static readonly string[] EnemyBlockTexts =
        {
            "bekapcsolta a védőmezőt.",
            "páncéllemezeket húzott maga elé.",
            "behúzódott a pajzsa mögé.",
        };

        public const string FileError = "Nem sikerült betölteni a robots.txt fájlt, vagy nincs benne érvényes sor.";

        // ---- A játék vége (K6) ----
        public static readonly string[] MatchWonTexts =
        {
            "Az ellenfél szikrázva összeesett.",
            "Az ellenfél füstölögve leállt.",
            "Az ellenfél kerekei utoljára fordultak egyet, aztán csend lett.",
        };

        public const string Champion = "Legyőzted az összes robotot. Te vagy az aréna bajnoka!";
        public const string GameOver = "A robotod szikrázva leállt. Game Over.";
        public const string QuitText = "Kiléptél az arénából.";

        // ---- Új lapok (A1) ----
        public const string NewCardsIntro = "Az aréna raktárában három lapot találtál. Melyiket viszed magaddal?";

        // ---- Szerviz (A2) ----
        public const string ServiceIntro = "A szervizben egy dologra van időd:";

        // ---- Alkatrészek (A3) ----
        public const string PartFound = "A legyőzött robotból kiszereltél egy alkatrészt:";

        // ---- Lapfajták (N1) ----
        public const string JammerText = "Zavaró jelet küldtél: az ellenfél következő támadása feleződik.";
        public const string ReloadText = "Újratöltöttél, húzol még két lapot.";

        // ---- Állapotok (N2) ----
        public const string RustApplied = "rozsdás folyadékot fröcskölt a robotodra!";
        public const string OverheatApplied = "túlhevítette a robotod hűtőjét!";
        public const string MagnetApplied = "bekapcsolta a mágneses mezőjét!";
        public const string RustTick = "A rozsda marja a páncélt:";
        public const string OverheatTick = "A robotod túlhevült, kevesebb az energiád:";
        public const string MagnetTick = "A mágneses mező pajzsot ad:";

        // ---- Robotváz (N3) ----
        public const string TankText = "Tank: vastag páncél (+20 max HP), de csak 4 lapot húz.";
        public const string AgileText = "Fürge: könnyű váz (-10 max HP), de 4 energiája van.";
        public const string EngineerText = "Mérnök: a meccs első körében 2 lappal többet húz.";

        // ---- Bajnok (N4) ----
        public const string BossPhaseTwo = "Leszakadt a Bajnok páncélja, és most dühösebb, mint valaha!";
        public const string MissileWarning = "Rakétazápor készül!";
    }
}
