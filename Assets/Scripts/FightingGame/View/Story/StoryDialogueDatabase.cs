using System.Collections.Generic;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public enum DialogueBackdropKind
    {
        CurrentArena = 0,
        IntroSchoolGate = 1,
        BossConfrontation = 2,
        PrincipalOffice = 3,
        EndingVictory = 4
    }

    public enum SpeakerSide
    {
        None = 0,
        Left = 1,
        Right = 2
    }

    public struct DialogueChoice
    {
        public string Label;
        public string Tag;           // e.g. "BERANI (+25% ULT)" or "BIJAK (+MORAL)"
        public string HeroFollowUp;  // Line spoken immediately by hero after picking
        public string EnemyReaction; // Line spoken immediately by opponent after hero's follow-up
        public int MoraleDelta;
        public int SuperMeterBonus;  // Bonus super meter (0..300) granted at start of battle
        public bool IsBoldChoice;
    }

    public class DialogueLine
    {
        public string SpeakerName;
        public string SpeakerRole;
        public int SpeakerCharId;    // -1 for narrator
        public SpeakerSide Side;
        public string Text;
        public DialogueBackdropKind Backdrop;
        public bool ScreenShake;
        public DialogueChoice[] Choices; // Optional interactive choices at the end of this line!
    }

    /// <summary>
    /// Complete Indonesian Story Mode script database:
    /// - Unique prologues for Patriot, Nerd Guy, and Aisyah
    /// - Dynamic pre-fight & post-fight banter for all 5 randomized opponent stages
    /// - Interactive dialogue choices with branching responses & pre-fight morale/ULT bonuses
    /// - Epic Final Boss showdown against Kepala Sekolah & Hero-specific Victory Epilogues
    /// </summary>
    public static class StoryDialogueDatabase
    {
        public static List<DialogueLine> BuildPrologue(int heroId)
        {
            var lines = new List<DialogueLine>();
            ref readonly var hero = ref FighterRoster.Get(heroId);

            lines.Add(new DialogueLine
            {
                SpeakerName = "NARATOR",
                SpeakerRole = "PROLOG — DEKRIT TATA TERTIB BESI",
                SpeakerCharId = -1,
                Side = SpeakerSide.None,
                Backdrop = DialogueBackdropKind.IntroSchoolGate,
                Text = "Senja memerah di atas gedung sekolah. Pagi ini, Kepala Sekolah menerbitkan 'Dekrit Tata Tertib Besi': seluruh kegiatan ekskul dibekukan, gerbang dikunci, dan setiap murid dilarang melangkah ke Ruang Kepala Sekolah!"
            });

            if (heroId == StoryRunState.PATRIOT_ID)
            {
                lines.Add(new DialogueLine
                {
                    SpeakerName = hero.Name,
                    SpeakerRole = "SMA PATRIOT · SOLAR STRIKER",
                    SpeakerCharId = heroId,
                    Side = SpeakerSide.Left,
                    Backdrop = DialogueBackdropKind.IntroSchoolGate,
                    Text = "Membubarkan semua ekskul tanpa mendengar suara murid?! Ini sudah keterlaluan! Ikat kepala merah ini tidak kubiarkan diam saja!"
                });
                lines.Add(new DialogueLine
                {
                    SpeakerName = "KEPALA SEKOLAH",
                    SpeakerRole = "PENGERAS SUARA SEKOLAH",
                    SpeakerCharId = StoryRunState.KEPALA_SEKOLAH_ID,
                    Side = SpeakerSide.Right,
                    Backdrop = DialogueBackdropKind.BossConfrontation,
                    ScreenShake = true,
                    Text = "PERHATIAN SELURUH SISWA! Mulai hari ini, hanya BUKU TATA TERTIB yang berkuasa! Siapa pun yang berani menuju ruanganku harus melewati 5 penjaga terbaik sekolah!"
                });
                lines.Add(new DialogueLine
                {
                    SpeakerName = hero.Name,
                    SpeakerRole = "SMA PATRIOT · SOLAR STRIKER",
                    SpeakerCharId = heroId,
                    Side = SpeakerSide.Left,
                    Backdrop = DialogueBackdropKind.IntroSchoolGate,
                    Text = "Lima penjaga? Bagus! Akan kubuktikan dengan tinju surya kalau semangat murid tidak bisa dibungkam! Bagaimana rencanamu memulai perjalanan ini?",
                    Choices = new[]
                    {
                        new DialogueChoice
                        {
                            Label = "\"TEROBOS LANGSUNG! Tunjukkan kekuatan ONE PUNCH!\"",
                            Tag = "BERANI · +25% ULT STAGE 1",
                            HeroFollowUp = "Tidak perlu berputar-putar! Aku akan menghantam semua penghalang dan langsung mengetuk pintu Ruang Kepala Sekolah!",
                            EnemyReaction = "Dari kejauhan terdengar sorakan murid-murid SMA Patriot yang membakar semangat tempurmu!",
                            MoraleDelta = 15,
                            SuperMeterBonus = 250,
                            IsBoldChoice = true
                        },
                        new DialogueChoice
                        {
                            Label = "\"Kalahkan mereka dengan hormat demi keadilan semua siswa.\"",
                            Tag = "BIJAK · +20 MORAL",
                            HeroFollowUp = "Aku tidak datang untuk merusak sekolah. Aku akan menghadapi setiap penjaga secara ksatria sampai Kepala Sekolah mau mendengar!",
                            EnemyReaction = "Tekadmu yang tenang membuat aura surya di kepalan tanganmu bersinar mantap.",
                            MoraleDelta = 20,
                            SuperMeterBonus = 150,
                            IsBoldChoice = false
                        }
                    }
                });
            }
            else if (heroId == StoryRunState.NERD_GUY_ID)
            {
                lines.Add(new DialogueLine
                {
                    SpeakerName = hero.Name,
                    SpeakerRole = "SMA PATRIOT · STATIONERY STORM",
                    SpeakerCharId = heroId,
                    Side = SpeakerSide.Left,
                    Backdrop = DialogueBackdropKind.IntroSchoolGate,
                    Text = "T-tidak mungkin! Lab sains, klub robotik, bahkan penggaris segitiga emas edisi terbatas milikku disita oleh Dekrit Tata Tertib Besi?!"
                });
                lines.Add(new DialogueLine
                {
                    SpeakerName = "KEPALA SEKOLAH",
                    SpeakerRole = "PENGERAS SUARA SEKOLAH",
                    SpeakerCharId = StoryRunState.KEPALA_SEKOLAH_ID,
                    Side = SpeakerSide.Right,
                    Backdrop = DialogueBackdropKind.BossConfrontation,
                    ScreenShake = true,
                    Text = "DISIPLIN MUTLAK! Tidak ada protes! Lima petarung terpilih telah berjaga dari gerbang hingga lorong guru. Kembalilah ke kelas sebelum poin pelanggaran kalian penuh!"
                });
                lines.Add(new DialogueLine
                {
                    SpeakerName = hero.Name,
                    SpeakerRole = "SMA PATRIOT · STATIONERY STORM",
                    SpeakerCharId = heroId,
                    Side = SpeakerSide.Left,
                    Backdrop = DialogueBackdropKind.IntroSchoolGate,
                    Text = "Menurut kalkulasiku, peluang lolos secara diam-diam hanya 2,3%... Jadi satu-satunya variabel yang tersisa adalah bertarung melewati 5 stage ini! Strategi apa yang kamu pilih?",
                    Choices = new[]
                    {
                        new DialogueChoice
                        {
                            Label = "\"Aktifkan Mode Badai Alat Tulis! Kejutkan semua penjaga!\"",
                            Tag = "BERANI · +25% ULT STAGE 1",
                            HeroFollowUp = "Tas ransel penuh buku ensiklopedia, jangka besi, dan penggaris segitiga sudah siap! Saatnya menguji hukum fisika di lapangan!",
                            EnemyReaction = "Kacamatamu berkilat tajam — energi kinetik tas ranselmu langsung memuncak!",
                            MoraleDelta = 15,
                            SuperMeterBonus = 250,
                            IsBoldChoice = true
                        },
                        new DialogueChoice
                        {
                            Label = "\"Analisis pola tiap lawan dengan tenang dan presisi.\"",
                            Tag = "BIJAK · +20 MORAL",
                            HeroFollowUp = "Setiap petarung punya celah frame dan ritme sendiri. Jika aku tetap fokus, bahkan Kepala Sekolah pun bisa dikalkulasi!",
                            EnemyReaction = "Pikiranmu jernih seratus persen — kamu siap membaca setiap gerakan lawan.",
                            MoraleDelta = 20,
                            SuperMeterBonus = 150,
                            IsBoldChoice = false
                        }
                    }
                });
            }
            else // AISYAH
            {
                lines.Add(new DialogueLine
                {
                    SpeakerName = hero.Name,
                    SpeakerRole = "SMA PATRIOT · TASBIH GUARDIAN",
                    SpeakerCharId = heroId,
                    Side = SpeakerSide.Left,
                    Backdrop = DialogueBackdropKind.IntroSchoolGate,
                    Text = "Aturan seharusnya melindungi dan membimbing, bukan menindas hak belajar dan berkarya para siswa. Aku harus menemui Kepala Sekolah secara langsung."
                });
                lines.Add(new DialogueLine
                {
                    SpeakerName = "KEPALA SEKOLAH",
                    SpeakerRole = "PENGERAS SUARA SEKOLAH",
                    SpeakerCharId = StoryRunState.KEPALA_SEKOLAH_ID,
                    Side = SpeakerSide.Right,
                    Backdrop = DialogueBackdropKind.BossConfrontation,
                    ScreenShake = true,
                    Text = "SIAPA PUN YANG MENENTANG TATA TERTIB AKAN DIHADANG! Lewati 5 penjaga sekolah jika kalian memang merasa sanggup berhadapan denganku!"
                });
                lines.Add(new DialogueLine
                {
                    SpeakerName = hero.Name,
                    SpeakerRole = "SMA PATRIOT · TASBIH GUARDIAN",
                    SpeakerCharId = heroId,
                    Side = SpeakerSide.Left,
                    Backdrop = DialogueBackdropKind.IntroSchoolGate,
                    Text = "Bismillah... Tasbih zamrud ini akan menjaga langkahku. Bagaimana sikapmu saat menghadapi para penjaga di depan?",
                    Choices = new[]
                    {
                        new DialogueChoice
                        {
                            Label = "\"Tegas tanpa ragu! Kebenaran tidak boleh mundur selangkah pun!\"",
                            Tag = "BERANI · +25% ULT STAGE 1",
                            HeroFollowUp = "Jika hanya kekuatan yang mereka dengar hari ini, maka aku akan menunjukkan keteguhan hati yang tak tergoyahkan!",
                            EnemyReaction = "Cahaya zamrud memancar terang dari tasbih Aisyah, menandakan tekad baja!",
                            MoraleDelta = 15,
                            SuperMeterBonus = 250,
                            IsBoldChoice = true
                        },
                        new DialogueChoice
                        {
                            Label = "\"Sabar dan penuh wibawa — sadarkan mereka lewat duel terhormat.\"",
                            Tag = "BIJAK · +20 MORAL",
                            HeroFollowUp = "Aku akan bertahan dengan perisai buku dan membalas secukupnya agar mereka paham bahwa kita bukan musuh sekolah.",
                            EnemyReaction = "Ketenanganmu memancarkan aura damai sekaligus tak terkalahkan.",
                            MoraleDelta = 20,
                            SuperMeterBonus = 150,
                            IsBoldChoice = false
                        }
                    }
                });
            }

            return lines;
        }

        public static List<DialogueLine> BuildPreFightDialogue(int heroId, in StoryStageNode stage)
        {
            if (stage.IsFinalBoss)
            {
                return BuildBossPreFightDialogue(heroId, in stage);
            }

            var lines = new List<DialogueLine>();
            ref readonly var hero = ref FighterRoster.Get(heroId);
            ref readonly var opp = ref FighterRoster.Get(stage.OpponentId);

            lines.Add(new DialogueLine
            {
                SpeakerName = "NARATOR",
                SpeakerRole = $"STAGE {stage.StageNumber} / 5 · {stage.LocationName}",
                SpeakerCharId = -1,
                Side = SpeakerSide.None,
                Backdrop = DialogueBackdropKind.CurrentArena,
                Text = $"Memasuki {stage.LocationName}. Sosok {opp.Name} ({opp.Archetype}) berdiri menghadang jalur menuju Ruang Kepala Sekolah!"
            });

            string oppIntro = GetOpponentPreFightLine(stage.OpponentId, stage.StageNumber);
            lines.Add(new DialogueLine
            {
                SpeakerName = opp.Name,
                SpeakerRole = $"PENJAGA STAGE {stage.StageNumber} · {opp.Archetype.ToUpperInvariant()}",
                SpeakerCharId = stage.OpponentId,
                Side = SpeakerSide.Right,
                Backdrop = DialogueBackdropKind.CurrentArena,
                ScreenShake = true,
                Text = oppIntro
            });

            string heroPrompt = GetHeroStageResponsePrompt(heroId, opp.Name, stage.StageNumber);
            lines.Add(new DialogueLine
            {
                SpeakerName = hero.Name,
                SpeakerRole = hero.Archetype.ToUpperInvariant(),
                SpeakerCharId = heroId,
                Side = SpeakerSide.Left,
                Backdrop = DialogueBackdropKind.CurrentArena,
                Text = heroPrompt,
                Choices = BuildStagePreFightChoices(heroId, stage.OpponentId, stage.StageNumber)
            });

            return lines;
        }

        public static List<DialogueLine> BuildPostFightDialogue(int heroId, in StoryStageNode stage)
        {
            if (stage.IsFinalBoss)
            {
                return BuildBossPostFightDialogue(heroId);
            }

            var lines = new List<DialogueLine>();
            ref readonly var hero = ref FighterRoster.Get(heroId);
            ref readonly var opp = ref FighterRoster.Get(stage.OpponentId);

            lines.Add(new DialogueLine
            {
                SpeakerName = opp.Name,
                SpeakerRole = "DIKALAHKAN",
                SpeakerCharId = stage.OpponentId,
                Side = SpeakerSide.Right,
                Backdrop = DialogueBackdropKind.CurrentArena,
                Text = GetOpponentDefeatLine(stage.OpponentId, stage.StageNumber)
            });

            string nextHint = stage.StageNumber < StoryRunState.REGULAR_STAGE_COUNT
                ? $"Bagus! Stage {stage.StageNumber} berhasil ditembus. Masih ada {StoryRunState.REGULAR_STAGE_COUNT - stage.StageNumber} rintangan lagi sebelum mencapai Ruang Kepala Sekolah!"
                : "Kelima penjaga telah ditaklukkan! Pintu besar Ruang Kepala Sekolah sudah tepat di depan mata... Ini saatnya pertarungan terakhir!";

            lines.Add(new DialogueLine
            {
                SpeakerName = hero.Name,
                SpeakerRole = hero.Archetype.ToUpperInvariant(),
                SpeakerCharId = heroId,
                Side = SpeakerSide.Left,
                Backdrop = DialogueBackdropKind.CurrentArena,
                Text = nextHint
            });

            return lines;
        }

        private static List<DialogueLine> BuildBossPreFightDialogue(int heroId, in StoryStageNode stage)
        {
            var lines = new List<DialogueLine>();
            ref readonly var hero = ref FighterRoster.Get(heroId);
            ref readonly var boss = ref FighterRoster.Get(StoryRunState.KEPALA_SEKOLAH_ID);

            lines.Add(new DialogueLine
            {
                SpeakerName = "NARATOR",
                SpeakerRole = "FINAL STAGE · RUANG KEPALA SEKOLAH",
                SpeakerCharId = -1,
                Side = SpeakerSide.None,
                Backdrop = DialogueBackdropKind.PrincipalOffice,
                Text = "Pintu kayu jati Ruang Kepala Sekolah terbuka lebar. Cahaya senja merah darah menyinari lemari piala dan meja megah di ujung ruangan..."
            });

            lines.Add(new DialogueLine
            {
                SpeakerName = boss.Name,
                SpeakerRole = "FINAL BOSS · CRIMSON PRINCIPAL",
                SpeakerCharId = StoryRunState.KEPALA_SEKOLAH_ID,
                Side = SpeakerSide.Right,
                Backdrop = DialogueBackdropKind.BossConfrontation,
                ScreenShake = true,
                Text = $"BRAK!! Berani sekali kau menginjakkan kaki di ruanganku, {hero.Name}! Kelima penjaga sekolah ternyata gagal menghentikanmu!"
            });

            string heroBossLine = heroId == StoryRunState.PATRIOT_ID
                ? "Pak Kepala Sekolah! Dekrit Tata Tertib Besi Bapak membunuh kreativitas semua murid! Cabut aturan itu sekarang, atau hadapi tinju keadilan SMA Patriot!"
                : heroId == StoryRunState.NERD_GUY_ID
                ? "Pak! Menurut data dan riset akademik, melarang ekskul justru menurunkan prestasi siswa sebesar 64%! Kembalikan klub sains dan hak belajar kami!"
                : "Pak Kepala Sekolah, kami menghormati Bapak sebagai pendidik. Namun aturan tanpa keadilan hanya menumbuhkan ketakutan. Dengarkanlah suara para siswa!";

            lines.Add(new DialogueLine
            {
                SpeakerName = hero.Name,
                SpeakerRole = hero.Archetype.ToUpperInvariant(),
                SpeakerCharId = heroId,
                Side = SpeakerSide.Left,
                Backdrop = DialogueBackdropKind.PrincipalOffice,
                Text = heroBossLine
            });

            lines.Add(new DialogueLine
            {
                SpeakerName = boss.Name,
                SpeakerRole = "FINAL BOSS · CRIMSON PRINCIPAL",
                SpeakerCharId = StoryRunState.KEPALA_SEKOLAH_ID,
                Side = SpeakerSide.Right,
                Backdrop = DialogueBackdropKind.BossConfrontation,
                ScreenShake = true,
                Text = "OMONG KOSONG! Tanpa disiplin keras, sekolah ini akan hancur! Jika kau ingin mengubah aturan, BUKTIKAN kekuatan tekadmu melawan BUKU TATA TERTIB-KU!",
                Choices = new[]
                {
                    new DialogueChoice
                    {
                        Label = "\"BAIK! Akan kuhancurkan Dekrit Besi itu dengan kekuatan penuh!\"",
                        Tag = "KLIMAKS BERANI · +30% ULT BOSS",
                        HeroFollowUp = "Tunjukkan semua jurusmu, Pak Kepala Sekolah! Hari ini sejarah sekolah kita akan berubah!",
                        EnemyReaction = "HAHAHA! Semangat seperti itulah yang sudah lama hilang! TERIMALAH TATA TERTIB SEJATI!!",
                        MoraleDelta = 25,
                        SuperMeterBonus = 300,
                        IsBoldChoice = true
                    },
                    new DialogueChoice
                    {
                        Label = "\"Aku bertarung bukan untuk membenci, tapi demi masa depan sekolah ini!\"",
                        Tag = "KLIMAKS BIJAK · +25 MORAL & +20% ULT",
                        HeroFollowUp = "Jika Bapak menang, aku terima sanksinya. Tapi jika aku menang, kembalikan kebebasan ekskul para siswa!",
                        EnemyReaction = "Hmm... Ucapan yang berwibawa! Baik, mari kita lihat apakah tekadmu sekuat prinsipku! MAJU!!",
                        MoraleDelta = 25,
                        SuperMeterBonus = 200,
                        IsBoldChoice = false
                    }
                }
            });

            return lines;
        }

        private static List<DialogueLine> BuildBossPostFightDialogue(int heroId)
        {
            var lines = new List<DialogueLine>();
            ref readonly var hero = ref FighterRoster.Get(heroId);
            ref readonly var boss = ref FighterRoster.Get(StoryRunState.KEPALA_SEKOLAH_ID);

            lines.Add(new DialogueLine
            {
                SpeakerName = boss.Name,
                SpeakerRole = "KEPALA SEKOLAH · TERSADAR",
                SpeakerCharId = StoryRunState.KEPALA_SEKOLAH_ID,
                Side = SpeakerSide.Right,
                Backdrop = DialogueBackdropKind.PrincipalOffice,
                ScreenShake = true,
                Text = $"Ugh...! Buku Tata Tertib-ku... terlempar jatuh. {hero.Name}... kau benar-benar tidak gentar sedikit pun demi teman-temanmu."
            });

            lines.Add(new DialogueLine
            {
                SpeakerName = hero.Name,
                SpeakerRole = hero.Archetype.ToUpperInvariant(),
                SpeakerCharId = heroId,
                Side = SpeakerSide.Left,
                Backdrop = DialogueBackdropKind.PrincipalOffice,
                Text = heroId == StoryRunState.PATRIOT_ID
                    ? "Disiplin itu penting, Pak — tapi semangat dan persahabatan siswa adalah jantung sekolah ini!"
                    : heroId == StoryRunState.NERD_GUY_ID
                    ? "Buktinya valid 100%, Pak! Disiplin dan kreativitas bisa berjalan seimbang tanpa harus saling mematikan!"
                    : "Terima kasih telah menguji ketulusan kami, Pak. Mari kita bangun sekolah yang tertib sekaligus penuh kasih dan kebebasan berkarya."
            });

            lines.Add(new DialogueLine
            {
                SpeakerName = boss.Name,
                SpeakerRole = "KEPALA SEKOLAH",
                SpeakerCharId = StoryRunState.KEPALA_SEKOLAH_ID,
                Side = SpeakerSide.Right,
                Backdrop = DialogueBackdropKind.EndingVictory,
                Text = "Heh... Rupanya aku terlalu keras menutup mata. Baiklah! Dekrit Tata Tertib Besi RESMI DICABUT! Semua ekskul dibuka kembali besok pagi!"
            });

            lines.Add(new DialogueLine
            {
                SpeakerName = "NARATOR",
                SpeakerRole = "EPILOG — FAJAR BARU DI SEKOLAH",
                SpeakerCharId = -1,
                Side = SpeakerSide.None,
                Backdrop = DialogueBackdropKind.EndingVictory,
                Text = $"Sorak sorai siswa menggema di seluruh halaman sekolah! Berkat perjuangan {hero.Name} menembus 5 penjaga hingga menaklukkan Kepala Sekolah, kebebasan dan semangat persaudaraan kembali bersinar!"
            });

            return lines;
        }

        private static string GetOpponentPreFightLine(int oppId, int stageNum)
        {
            switch (oppId)
            {
                case 0: // Patriot
                    return "Hei! Kalau kau mau menemui Kepala Sekolah, buktikan dulu kau cukup tangguh menahan Tinju Surya milikku!";
                case 2: // Pancasila Teacher
                    return "Berhenti! Sebelum melangkah lebih jauh, pahami dulu nilai persatuan dan ketangguhan lewat ujian Garuda-ku!";
                case 3: // Aisyah
                    return "Maaf, aku tidak bisa membiarkanmu menerobos dengan amarah. Mari kita uji ketenangan hatimu di arena ini!";
                case 4: // Math Teacher
                    return "Ho-ho! Peluangmu melewati Stage ini kurang dari 0,01%! Mari kita hitung sudut jatuhmu dengan kapur dan teorema Pythagoras!";
                case 5: // Nerd Guy
                    return "T-tunggu dulu! Aku ditugaskan menjaga sektor ini! Jangan remehkan daya rusak ensiklopedia 1.200 halaman dan jangka besiku!";
                case 6: // Guitarist Bro
                    return "Yo! Suasana koridor ini terlalu sepi... Sebelum ketemu Kepsek, nikmati dulu solo gitar megawatt-ku!";
                case 7: // First Aid
                    return "Tenang, kalau kau babak belur di sini aku langsung obati kok! Tapi syaratnya... kau harus lolos dari PMR dulu!";
                case 8: // Dance Machine
                    return "Woy, santai bro! Jangan tegang amat mau ketemu Kepsek! Ayo duel ritme dulu — kalau bisa ikuti gerakanku, silakan lewat!";
                default:
                    return $"Berhenti di Stage {stageNum}! Kau tidak akan bisa melewati sektor ini dengan mudah!";
            }
        }

        private static string GetOpponentDefeatLine(int oppId, int stageNum)
        {
            switch (oppId)
            {
                case 0: return "Haha, mantap! Semangatmu membara! Pergilah dan sadarkan Kepala Sekolah!";
                case 2: return "Luar biasa... Tekadmu tulus demi seluruh sekolah. Jalan menuju ruang Kepala Sekolah terbuka untukmu.";
                case 3: return "Hatimu sungguh teguh. Semoga langkahmu membawa kebaikan bagi kita semua.";
                case 4: return "Mustahil... Variabel kekuatanmu di luar grafik! Baiklah, nilai A+ untuk kegigihanmu — silakan lanjut!";
                case 5: return "Aduh, penggaris segitigaku patah! Kalkulasiku meleset... Kau benar-benar layak menantang Kepala Sekolah!";
                case 6: return "Gokil, ritmemu bikin amplifier-ku meledak! Lanjut sana, bikin Kepala Sekolah dengar suara kita!";
                case 7: return "Oke, aku menyerah! Ini plester cadangan — hati-hati, Kepala Sekolah jauh lebih ganas dari kami semua!";
                case 8: return "Keren abis! Langkahmu nggak ketebak! Gas terus sampai Ruang Kepala Sekolah, bro!";
                default: return $"Kau menang di Stage {stageNum}... Lanjutkan perjalananmu!";
            }
        }

        private static string GetHeroStageResponsePrompt(int heroId, string oppName, int stageNum)
        {
            if (heroId == StoryRunState.PATRIOT_ID)
                return $"{oppName} menghalangi Stage {stageNum}! Aku tidak punya waktu untuk mundur — bagaimana reaksimu?";
            if (heroId == StoryRunState.NERD_GUY_ID)
                return $"{oppName} terdeteksi di Stage {stageNum}. Aku harus memilih pendekatan terbaik sebelum bertarung!";
            return $"{oppName} menjaga jalur Stage {stageNum}. Bagaimana caramu menanggapi tantangannya?";
        }

        private static DialogueChoice[] BuildStagePreFightChoices(int heroId, int oppId, int stageNum)
        {
            ref readonly var opp = ref FighterRoster.Get(oppId);
            return new[]
            {
                new DialogueChoice
                {
                    Label = $"\"Minggir, {opp.Name}! Aku akan menembus Stage {stageNum} sekarang juga!\"",
                    Tag = "TANTANG · +20% ULT",
                    HeroFollowUp = "Jangan buang waktu lagi! Tunjukkan jurus terkuatmu sekarang!",
                    EnemyReaction = "Oh, berani sekali! Kalau begitu jangan salahkan aku kalau kau terpental!",
                    MoraleDelta = 10,
                    SuperMeterBonus = 200,
                    IsBoldChoice = true
                },
                new DialogueChoice
                {
                    Label = "\"Aku tidak ingin menyakitimu, tapi aku harus menemui Kepala Sekolah.\"",
                    Tag = "HORMAT · +15 MORAL & +10% ULT",
                    HeroFollowUp = "Ini demi kebaikan seluruh siswa. Mari bertarung secara sportif!",
                    EnemyReaction = "Heh, aku hargai sikapmu... Tapi aturan tetap aturan. Bersiaplah!",
                    MoraleDelta = 15,
                    SuperMeterBonus = 100,
                    IsBoldChoice = false
                }
            };
        }
    }
}
