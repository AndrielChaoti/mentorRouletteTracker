namespace MentorTracker.DutyData;

public static class DutyAssignments
{
    private static Dictionary<string, DutyType> _dutyList = [];

    public static string[] Guildhests =>
        [.. _dutyList.Where(x => x.Value == DutyType.Guildhests).Select(x => x.Key)];

    public static string[] Leveling =>
        [.. _dutyList.Where(x => x.Value == DutyType.Leveling).Select(x => x.Key)];

    public static string[] MainScenario =>
        [.. _dutyList.Where(x => x.Value == DutyType.MainScenario).Select(x => x.Key)];

    public static string[] Trials =>
        [.. _dutyList.Where(x => x.Value == DutyType.Trials).Select(x => x.Key)];

    public static string[] HighLevel =>
        [.. _dutyList.Where(x => x.Value == DutyType.HighLevel).Select(x => x.Key)];

    public static string[] ExtremeTrials =>
        [.. _dutyList.Where(x => x.Value == DutyType.TrialsExtreme).Select(x => x.Key)];

    public static string[] AllianceRaids =>
        [.. _dutyList.Where(x => x.Value == DutyType.AllianceRaids).Select(x => x.Key)];

    public static string[] NormalRaids =>
        [.. _dutyList.Where(x => x.Value == DutyType.NormalRaids).Select(x => x.Key)];


    static DutyAssignments()
    {
        // --- GUILDHESTS ---
        _dutyList.Add("Basic Training: Enemy Parties", DutyType.Guildhests);
        _dutyList.Add("Under the Armor", DutyType.Guildhests);
        _dutyList.Add("Basic Training: Enemy Strongholds", DutyType.Guildhests);
        _dutyList.Add("Hero on the Half Shell", DutyType.Guildhests);
        _dutyList.Add("Pulling Poison Posies", DutyType.Guildhests);
        _dutyList.Add("Stinging Back", DutyType.Guildhests);
        _dutyList.Add("All's Well that Ends in the Well", DutyType.Guildhests);
        _dutyList.Add("Flicking Sticks and Taking Names", DutyType.Guildhests);
        _dutyList.Add("More than a Feeler", DutyType.Guildhests);
        _dutyList.Add("Annoy the Void", DutyType.Guildhests);
        _dutyList.Add("Shadow and Claw", DutyType.Guildhests);
        _dutyList.Add("Long Live the Queen", DutyType.Guildhests);
        _dutyList.Add("Ward Up", DutyType.Guildhests);
        _dutyList.Add("Solemn Trinity", DutyType.Guildhests);

        // -- MAIN SCENARIO --
        _dutyList.Add("Castrum Meridianum", DutyType.MainScenario);
        _dutyList.Add("The Praetorium", DutyType.MainScenario);
        _dutyList.Add("The Porta Decumana", DutyType.MainScenario);

        // --- LEVELING DUTY ---
        _dutyList.Add("Sastasha", DutyType.Leveling);
        _dutyList.Add("The Tam-Tara Deepcroft", DutyType.Leveling);
        _dutyList.Add("Copperbell Mines", DutyType.Leveling);
        _dutyList.Add("Halatali", DutyType.Leveling);
        _dutyList.Add("The Thousand Maws of Toto-Rak", DutyType.Leveling);
        _dutyList.Add("Haukke Manor", DutyType.Leveling);
        _dutyList.Add("Brayflox's Longstop", DutyType.Leveling);
        _dutyList.Add("The Sunken Temple of Qarn", DutyType.Leveling);
        _dutyList.Add("Cutter's Cry", DutyType.Leveling);
        _dutyList.Add("The Stone Vigil", DutyType.Leveling);
        _dutyList.Add("Dzemael Darkhold", DutyType.Leveling);
        _dutyList.Add("The Aurum Vale", DutyType.Leveling);
        _dutyList.Add("The Dusk Vigil", DutyType.Leveling);
        _dutyList.Add("Sohm Al", DutyType.Leveling);
        _dutyList.Add("The Aery", DutyType.Leveling);
        _dutyList.Add("The Vault", DutyType.Leveling);
        _dutyList.Add("The Great Gubal Library", DutyType.Leveling);
        _dutyList.Add("The Sirensong Sea", DutyType.Leveling);
        _dutyList.Add("Shisui of the Violet Tides", DutyType.Leveling);
        _dutyList.Add("Bardam's Mettle", DutyType.Leveling);
        _dutyList.Add("Doma Castle", DutyType.Leveling);
        _dutyList.Add("Castrum Abania", DutyType.Leveling);
        _dutyList.Add("Holminster Switch", DutyType.Leveling);
        _dutyList.Add("Dohn Mheg", DutyType.Leveling);
        _dutyList.Add("The Qitana Ravel", DutyType.Leveling);
        _dutyList.Add("Malikah's Well", DutyType.Leveling);
        _dutyList.Add("Mt. Gulg", DutyType.Leveling);
        _dutyList.Add("The Tower of Zot", DutyType.Leveling);
        _dutyList.Add("The Tower of Babil", DutyType.Leveling);
        _dutyList.Add("Vanaspati", DutyType.Leveling);
        _dutyList.Add("Ktisis Hyperboreia", DutyType.Leveling);
        _dutyList.Add("The Aitiascope", DutyType.Leveling);
        _dutyList.Add("Ihuykatumu", DutyType.Leveling);
        _dutyList.Add("Worqor Zormor", DutyType.Leveling);
        _dutyList.Add("The Skydeep Cenote", DutyType.Leveling);
        _dutyList.Add("Vanguard", DutyType.Leveling);
        _dutyList.Add("The Bowl of Embers", DutyType.Leveling);
        _dutyList.Add("The Navel", DutyType.Leveling);
        _dutyList.Add("The Howling Eye", DutyType.Leveling);

        // --- HIGH-LEVEL DUNGEONS -- 
        // (This includes Level Cap and Expert for simplicity)
        _dutyList.Add("The Wanderer's Palace", DutyType.HighLevel);
        _dutyList.Add("Amdapor Keep", DutyType.HighLevel);
        _dutyList.Add("Pharos Sirius", DutyType.HighLevel);
        _dutyList.Add("Copperbell Mines (Hard)", DutyType.HighLevel);
        _dutyList.Add("Haukke Manor (Hard)", DutyType.HighLevel);
        _dutyList.Add("The Lost City of Amdapor", DutyType.HighLevel);
        _dutyList.Add("Halatali (Hard)", DutyType.HighLevel);
        _dutyList.Add("Brayflox's Longstop (Hard)", DutyType.HighLevel);
        _dutyList.Add("Hullbreaker Isle", DutyType.HighLevel);
        _dutyList.Add("The Tam-Tara Deepcroft (Hard)", DutyType.HighLevel);
        _dutyList.Add("The Stone Vigil (Hard)", DutyType.HighLevel);
        _dutyList.Add("Snowcloak", DutyType.HighLevel);
        _dutyList.Add("Sastasha (Hard)", DutyType.HighLevel);
        _dutyList.Add("The Sunken Temple of Qarn (Hard)", DutyType.HighLevel);
        _dutyList.Add("The Keeper of the Lake", DutyType.HighLevel);
        _dutyList.Add("The Wanderer's Palace (Hard)", DutyType.HighLevel);
        _dutyList.Add("Amdapor Keep (Hard)", DutyType.HighLevel);
        _dutyList.Add("The Aetherochemical Research Facility", DutyType.HighLevel);
        _dutyList.Add("Neverreap", DutyType.HighLevel);
        _dutyList.Add("The Fractal Continuum", DutyType.HighLevel);
        _dutyList.Add("Saint Mocianne's Arboretum", DutyType.HighLevel);
        _dutyList.Add("Pharos Sirius (Hard)", DutyType.HighLevel);
        _dutyList.Add("The Antitower", DutyType.HighLevel);
        _dutyList.Add("The Lost City of Amdapor (Hard)", DutyType.HighLevel);
        _dutyList.Add("Sohr Khai", DutyType.HighLevel);
        _dutyList.Add("Hullbreaker Isle (Hard)", DutyType.HighLevel);
        _dutyList.Add("Xelphatol", DutyType.HighLevel);
        _dutyList.Add("The Great Gubal Library (Hard)", DutyType.HighLevel);
        _dutyList.Add("Baelsar's Wall", DutyType.HighLevel);
        _dutyList.Add("Sohm Al (Hard)", DutyType.HighLevel);
        _dutyList.Add("Ala Mhigo", DutyType.HighLevel);
        _dutyList.Add("Kugane Castle", DutyType.HighLevel);
        _dutyList.Add("The Temple of the Fist", DutyType.HighLevel);
        _dutyList.Add("The Drowned City of Skalla", DutyType.HighLevel);
        _dutyList.Add("Hells' Lid", DutyType.HighLevel);
        _dutyList.Add("The Fractal Continuum (Hard)", DutyType.HighLevel);
        _dutyList.Add("The Swallow's Compass", DutyType.HighLevel);
        _dutyList.Add("The Burn", DutyType.HighLevel);
        _dutyList.Add("Saint Mocianne's Arboretum (Hard)", DutyType.HighLevel);
        _dutyList.Add("The Ghimlyt Dark", DutyType.HighLevel);
        _dutyList.Add("Amaurot", DutyType.HighLevel);
        _dutyList.Add("The Twinning", DutyType.HighLevel);
        _dutyList.Add("Akadaemia Anyder", DutyType.HighLevel);
        _dutyList.Add("The Grand Cosmos", DutyType.HighLevel);
        _dutyList.Add("Anamnesis Anyder", DutyType.HighLevel);
        _dutyList.Add("The Heroes' Gauntlet", DutyType.HighLevel);
        _dutyList.Add("Matoya's Relict", DutyType.HighLevel);
        _dutyList.Add("Paglth'an", DutyType.HighLevel);
        _dutyList.Add("The Dead Ends", DutyType.HighLevel);
        _dutyList.Add("Smileton", DutyType.HighLevel);
        _dutyList.Add("The Stigma Dreamscape", DutyType.HighLevel);
        _dutyList.Add("Alzadaal's Legacy", DutyType.HighLevel);
        _dutyList.Add("The Fell Court of Troia", DutyType.HighLevel);
        _dutyList.Add("Lapis Manalis", DutyType.HighLevel);
        _dutyList.Add("The Aetherfont", DutyType.HighLevel);
        _dutyList.Add("The Lunar Subterrane", DutyType.HighLevel);
        _dutyList.Add("Origenics", DutyType.HighLevel);
        _dutyList.Add("Alexandria", DutyType.HighLevel);
        _dutyList.Add("Tender Valley", DutyType.HighLevel);
        _dutyList.Add("The Strayborough Deadwalk", DutyType.HighLevel);
        _dutyList.Add("Yuweyawata Field Station", DutyType.HighLevel);
        _dutyList.Add("The Underkeep", DutyType.HighLevel);
        _dutyList.Add("The Meso Terminal", DutyType.HighLevel);
        _dutyList.Add("Mistwake", DutyType.HighLevel);
        _dutyList.Add("The Clyteum", DutyType.HighLevel);

        // -- TRIALS --
        _dutyList.Add("The Bowl of Embers (Hard)", DutyType.Trials);
        _dutyList.Add("The Howling Eye (Hard)", DutyType.Trials);
        _dutyList.Add("The Navel (Hard)", DutyType.Trials);
        _dutyList.Add("Thornmarch (Hard)", DutyType.Trials);
        _dutyList.Add("A Relic Reborn: The Chimera", DutyType.Trials);
        _dutyList.Add("A Relic Reborn: The Hydra", DutyType.Trials);
        _dutyList.Add("The Whorleater (Hard)", DutyType.Trials);
        _dutyList.Add("Battle on the Big Bridge", DutyType.Trials);
        _dutyList.Add("The Striking Tree (Hard)", DutyType.Trials);
        _dutyList.Add("The Akh Afah Amphitheatre (Hard)", DutyType.Trials);
        _dutyList.Add("The Dragon's Neck", DutyType.Trials);
        _dutyList.Add("The Chrysalis", DutyType.Trials);
        _dutyList.Add("Battle in the Big Keep", DutyType.Trials);
        _dutyList.Add("Urth's Fount", DutyType.Trials);
        _dutyList.Add("Thok ast Thok (Hard)", DutyType.Trials);
        _dutyList.Add("The Limitless Blue (Hard)", DutyType.Trials);
        _dutyList.Add("The Singularity Reactor", DutyType.Trials);
        _dutyList.Add("Containment Bay S1T7", DutyType.Trials);
        _dutyList.Add("The Final Steps of Faith", DutyType.Trials);
        _dutyList.Add("Containment Bay P1T6", DutyType.Trials);
        _dutyList.Add("Containment Bay Z1T9", DutyType.Trials);
        _dutyList.Add("The Pool of Tribute", DutyType.Trials);
        _dutyList.Add("Emanation", DutyType.Trials);
        _dutyList.Add("The Royal Menagerie", DutyType.Trials);
        _dutyList.Add("The Jade Stoa", DutyType.Trials);
        _dutyList.Add("Castrum Fluminis", DutyType.Trials);
        _dutyList.Add("The Great Hunt", DutyType.Trials);
        _dutyList.Add("Hells' Kier", DutyType.Trials);
        _dutyList.Add("The Wreath of Snakes", DutyType.Trials);
        _dutyList.Add("Kugane Ohashi", DutyType.Trials);
        _dutyList.Add("The Dancing Plague", DutyType.Trials);
        _dutyList.Add("The Crown of the Immaculate", DutyType.Trials);
        _dutyList.Add("The Dying Gasp", DutyType.Trials);
        _dutyList.Add("Cinder Drift", DutyType.Trials);
        _dutyList.Add("The Seat of Sacrifice", DutyType.Trials);
        _dutyList.Add("The Dark Inside", DutyType.Trials);
        _dutyList.Add("The Mothercrystal", DutyType.Trials);
        _dutyList.Add("The Final Day", DutyType.Trials);
        _dutyList.Add("Storm's Crown", DutyType.Trials);
        _dutyList.Add("Mount Ordeals", DutyType.Trials);
        _dutyList.Add("The Voidcast Dais", DutyType.Trials);
        _dutyList.Add("The Abyssal Fracture", DutyType.Trials);
        _dutyList.Add("The Gilded Araya", DutyType.Trials);
        _dutyList.Add("Worqor Lar Dor", DutyType.Trials);
        _dutyList.Add("Everkeep 	99", DutyType.Trials);
        _dutyList.Add("The Interphos", DutyType.Trials);
        _dutyList.Add("Recollection", DutyType.Trials);
        _dutyList.Add("The Ageless Necropolis", DutyType.Trials);
        _dutyList.Add("The Windward Wilds", DutyType.Trials);
        _dutyList.Add("Hell on Rails", DutyType.Trials);
        _dutyList.Add("The Unmaking", DutyType.Trials);

        // --- TRIALS (EXTREME) ---
        _dutyList.Add("The Minstrel's Ballad: Ultima's Bane", DutyType.TrialsExtreme);
        _dutyList.Add("The Howling Eye (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Navel (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Bowl of Embers (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Thornmarch (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Whorleater (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Striking Tree (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Akh Afah Amphitheatre (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Limitless Blue (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Thok ast Thok (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Thordan's Reign", DutyType.TrialsExtreme);
        _dutyList.Add("Containment Bay S1T7 (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Nidhogg's Rage", DutyType.TrialsExtreme);
        _dutyList.Add("Containment Bay P1T6 (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Containment Bay Z1T9 (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Pool of Tribute (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Emanation (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Shinryu's Domain", DutyType.TrialsExtreme);
        _dutyList.Add("The Jade Stoa (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Tsukuyomi's Pain", DutyType.TrialsExtreme);
        _dutyList.Add("The Great Hunt (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Hells' Kier (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Wreath of Snakes (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Dancing Plague (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Crown of the Immaculate (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Hades's Elegy", DutyType.TrialsExtreme);
        _dutyList.Add("Cinder Drift (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Memoria Misera (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Seat of Sacrifice (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Castrum Marinum (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Cloud Deck (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Zodiark's Fall", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Hydaelyn's Call", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Endsinger's Aria", DutyType.TrialsExtreme);
        _dutyList.Add("Storm's Crown (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Mount Ordeals (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Voidcast Dais (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Abyssal Fracture (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Worqor Lar Dor (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Everkeep (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Sphene's Burden", DutyType.TrialsExtreme);
        _dutyList.Add("Recollection (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Minstrel's Ballad: Necron's Embrace", DutyType.TrialsExtreme);
        _dutyList.Add("The Windward Wilds (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("Hell on Rails (Extreme)", DutyType.TrialsExtreme);
        _dutyList.Add("The Unmaking (Extreme)", DutyType.TrialsExtreme);

        // --- ALLIANCE RAID ---
        _dutyList.Add("The Labyrinth of the Ancients", DutyType.AllianceRaids);
        _dutyList.Add("Syrcus Tower", DutyType.AllianceRaids);
        _dutyList.Add("The World of Darkness", DutyType.AllianceRaids);
        _dutyList.Add("The Void Ark", DutyType.AllianceRaids);
        _dutyList.Add("The Weeping City of Mhach", DutyType.AllianceRaids);
        _dutyList.Add("Dun Scaith", DutyType.AllianceRaids);
        _dutyList.Add("The Royal City of Rabanastre", DutyType.AllianceRaids);
        _dutyList.Add("The Ridorana Lighthouse", DutyType.AllianceRaids);
        _dutyList.Add("The Orbonne Monastery", DutyType.AllianceRaids);
        _dutyList.Add("The Copied Factory", DutyType.AllianceRaids);
        _dutyList.Add("The Puppets' Bunker", DutyType.AllianceRaids);
        _dutyList.Add("The Tower at Paradigm's Breach", DutyType.AllianceRaids);
        _dutyList.Add("Aglaia", DutyType.AllianceRaids);
        _dutyList.Add("Euphrosyne", DutyType.AllianceRaids);
        _dutyList.Add("Thaleia", DutyType.AllianceRaids);
        _dutyList.Add("Jeuno: The First Walk", DutyType.AllianceRaids);
        _dutyList.Add("San d'Oria: The Second Walk", DutyType.AllianceRaids);
        _dutyList.Add("Windurst: The Third Walk", DutyType.AllianceRaids);

        // -- NORMAL RAID
        _dutyList.Add("Alexander - The Fist of the Father", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Cuff of the Father", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Arm of the Father", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Burden of the Father", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Fist of the Son", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Cuff of the Son", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Arm of the Son", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Burden of the Son", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Eyes of the Creator", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Breath of the Creator", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Heart of the Creator", DutyType.NormalRaids);
        _dutyList.Add("Alexander - The Soul of the Creator", DutyType.NormalRaids);
        _dutyList.Add("Deltascape V1.0", DutyType.NormalRaids);
        _dutyList.Add("Deltascape V2.0", DutyType.NormalRaids);
        _dutyList.Add("Deltascape V3.0", DutyType.NormalRaids);
        _dutyList.Add("Deltascape V4.0", DutyType.NormalRaids);
        _dutyList.Add("Sigmascape V1.0", DutyType.NormalRaids);
        _dutyList.Add("Sigmascape V2.0", DutyType.NormalRaids);
        _dutyList.Add("Sigmascape V3.0", DutyType.NormalRaids);
        _dutyList.Add("Sigmascape V4.0", DutyType.NormalRaids);
        _dutyList.Add("Alphascape V1.0", DutyType.NormalRaids);
        _dutyList.Add("Alphascape V2.0", DutyType.NormalRaids);
        _dutyList.Add("Alphascape V3.0", DutyType.NormalRaids);
        _dutyList.Add("Alphascape V4.0", DutyType.NormalRaids);
        _dutyList.Add("Eden's Gate: Resurrection", DutyType.NormalRaids);
        _dutyList.Add("Eden's Gate: Descent", DutyType.NormalRaids);
        _dutyList.Add("Eden's Gate: Inundation", DutyType.NormalRaids);
        _dutyList.Add("Eden's Gate: Sepulture ", DutyType.NormalRaids);
        _dutyList.Add("Eden's Verse: Fulmination", DutyType.NormalRaids);
        _dutyList.Add("Eden's Verse: Furor", DutyType.NormalRaids);
        _dutyList.Add("Eden's Verse: Iconoclasm", DutyType.NormalRaids);
        _dutyList.Add("Eden's Verse: Refulgence", DutyType.NormalRaids);
        _dutyList.Add("Eden's Promise: Umbra", DutyType.NormalRaids);
        _dutyList.Add("Eden's Promise: Litany", DutyType.NormalRaids);
        _dutyList.Add("Eden's Promise: Anamorphosis", DutyType.NormalRaids);
        _dutyList.Add("Eden's Promise: Eternity", DutyType.NormalRaids);
        _dutyList.Add("Asphodelos: The First Circle", DutyType.NormalRaids);
        _dutyList.Add("Asphodelos: The Second Circle", DutyType.NormalRaids);
        _dutyList.Add("Asphodelos: The Third Circle", DutyType.NormalRaids);
        _dutyList.Add("Asphodelos: The Fourth Circle", DutyType.NormalRaids);
        _dutyList.Add("Abyssos: The Fifth Circle", DutyType.NormalRaids);
        _dutyList.Add("Abyssos: The Sixth Circle", DutyType.NormalRaids);
        _dutyList.Add("Abyssos: The Seventh Circle", DutyType.NormalRaids);
        _dutyList.Add("Abyssos: The Eighth Circle", DutyType.NormalRaids);
        _dutyList.Add("Anabaseios: The Ninth Circle", DutyType.NormalRaids);
        _dutyList.Add("Anabaseios: The Tenth Circle", DutyType.NormalRaids);
        _dutyList.Add("Anabaseios: The Eleventh Circle", DutyType.NormalRaids);
        _dutyList.Add("Anabaseios: The Twelfth Circle", DutyType.NormalRaids);
        _dutyList.Add("AAC Light-heavyweight M1", DutyType.NormalRaids);
        _dutyList.Add("AAC Light-heavyweight M2", DutyType.NormalRaids);
        _dutyList.Add("AAC Light-heavyweight M3", DutyType.NormalRaids);
        _dutyList.Add("AAC Light-heavyweight M4", DutyType.NormalRaids);
        _dutyList.Add("AAC Cruiserweight M1", DutyType.NormalRaids);
        _dutyList.Add("AAC Cruiserweight M2", DutyType.NormalRaids);
        _dutyList.Add("AAC Cruiserweight M3", DutyType.NormalRaids);
        _dutyList.Add("AAC Cruiserweight M4", DutyType.NormalRaids);
        _dutyList.Add("AAC Heavyweight M1", DutyType.NormalRaids);
        _dutyList.Add("AAC Heavyweight M2", DutyType.NormalRaids);
        _dutyList.Add("AAC Heavyweight M3", DutyType.NormalRaids);
        _dutyList.Add("AAC Heavyweight M4", DutyType.NormalRaids);
    }
}