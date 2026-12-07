using System.Collections.Generic;
using UnityEngine;

namespace HantuBelajar
{
    /// <summary>
    /// Dynamic Difficulty Adjustment.
    /// Indikator performa P (0..1), dihitung tiap 8 detik:
    ///   tempo relik 30% + keamanan (waktu dikejar) 20% + jauh dari bahaya 25% + sumber daya (baterai) 10% + ketenangan (waktu sembunyi) 15%
    ///   - 0,08 per nyaris tertangkap.
    /// "Bahaya" = hantu mengejar/melihat pemain, ditimbang jaraknya (makin dekat makin berbahaya).
    /// Saat rumah berakhir ada evaluasi penutup untuk sisa jendela; bila tertangkap, P dikurangi 0,5 (kegagalan = performa terburuk),
    /// dan dalam rata-rata P per rumah dihitung setara 4 jendela evaluasi, sehingga P per rumah ikut mencerminkan penangkapan yang terjadi tiba-tiba.
    /// P dihaluskan (EMA) -> d += (Ps - 0,62) x 0,1, dibatasi per rumah.
    /// Event: tertangkap -0,15, relik +0,03, lolos +0,08.
    /// Output: parameter AI hantu (langsung) + parameter PCG rumah berikutnya (DdaMap) + bantuan pemain (assist).
    /// Bantuan (hanya saat DDA aktif) = makin besar bila d rendah dan pemain tertangkap beruntun:
    ///   hantu tidur lebih lama di awal rumah, stamina pulih lebih cepat, tempat sembunyi terdekat bercahaya saat dikejar.
    /// </summary>
    public class DDAManager : MonoBehaviour
    {
        public const float Target = 0.62f, Rate = 0.1f, Window = 8f, MaxRise = 0.15f, MaxDrop = 0.3f;
        public const float EvCaught = -0.15f, EvRelic = 0.03f, EvWin = 0.08f, CaughtPenalty = 0.5f;
        public const int CaughtWeight = 4;   // evaluasi saat tertangkap dihitung setara 4 jendela (+-32 detik) dalam rata-rata P per rumah
        public bool adaptive = true;
        public float d = 0.4f, P = 0.62f, Ps = 0.62f;
        public DdaMap.GhostParams gp;

        public float pace, safety, resource, calm, danger;
        public float houseTime, timeSinceProgress, houseStartD, expectedRelicTime = 45f, evalT;
        public int caughtTotal, winsTotal, relicsTotal, housesPlayed, evals, nearMisses, chasesHouse, hidesHouse;
        public int caughtStreak;          // tertangkap berturut-turut tanpa lolos
        public float assist;              // 0..1 tingkat bantuan untuk pemain yang kesulitan
        public float chaseTimeHouse, hideTimeHouse;
        public float sumP; public int nP;     // rata-rata indikator performa P per rumah (untuk laporan eksperimen & uji coba)
        float winChase, winHide, winTime, winDanger; int winNear; bool nearFlag;
        public readonly List<string> log = new List<string>();

        void Awake() { Apply(); }

        public void Apply()
        {
            gp = DdaMap.Ghost(d);
            float before = assist;
            assist = adaptive ? Mathf.Clamp01(Mathf.InverseLerp(0.30f, 0.05f, d) + 0.35f * Mathf.Max(0, caughtStreak - 1)) : 0f;
            if (assist > 0.01f && before <= 0.01f) Log("Bantuan aktif (" + assist.ToString("0.00") + "): tidur +" + AssistSleep.ToString("0") + " dtk, stamina x" + AssistStamina.ToString("0.0") + (AssistBeacon ? ", penanda sembunyi" : ""));
        }
        /// <summary>Tambahan detik hantu tertidur di awal rumah.</summary>
        public float AssistSleep { get { return assist * 15f; } }
        /// <summary>Pengali pemulihan stamina.</summary>
        public float AssistStamina { get { return 1f + 0.6f * assist; } }
        /// <summary>Tempat sembunyi terdekat diberi cahaya saat dikejar.</summary>
        public bool AssistBeacon { get { return assist >= 0.3f; } }
        public PcgParams MakePcg(int seed) { return DdaMap.Pcg(d, seed); }

        public void BeginHouse(HouseLayout L)
        {
            houseStartD = d; houseTime = 0f; timeSinceProgress = 0f; evalT = 0f;
            winChase = winHide = winTime = winDanger = 0f; winNear = 0; nearMisses = 0; chasesHouse = 0; hidesHouse = 0; chaseTimeHouse = 0f; hideTimeHouse = 0f;
            sumP = 0f; nP = 0;
            expectedRelicTime = 30f + 0.45f * L.freeCells;
            housesPlayed++;
            Apply();
        }

        void Update()
        {
            GameManager gm = GameManager.I;
            if (gm == null || !gm.Playing || gm.ghost == null || gm.ghost.frozen) return;
            float dt = Time.deltaTime;
            houseTime += dt; timeSinceProgress += dt; evalT += dt; winTime += dt;
            bool chased = gm.ghost.state == GhostState.Kejar;
            if (chased) { winChase += dt; chaseTimeHouse += dt; }
            if (gm.player.hidden) { winHide += dt; hideTimeHouse += dt; }
            float gd = gm.ghost.DistanceTo(gm.player.transform.position);
            // bahaya: hantu sedang mengejar atau melihat pemain (yang tidak bersembunyi); 1 saat menempel, 0 pada jarak >= 11 m
            if ((chased || gm.ghost.canSee) && !gm.player.hidden) winDanger += dt * (1f - Mathf.Clamp01((gd - 1.2f) / 10f));
            if (chased && gd < 2.6f && !nearFlag) { nearFlag = true; winNear++; nearMisses++; }
            if (gd > 6f) nearFlag = false;
            if (evalT >= Window) Evaluate();
        }

        /// <summary>Evaluasi penutup saat rumah berakhir (sisa jendela yang belum dievaluasi). Tertangkap = kegagalan, P dikurangi <see cref="CaughtPenalty"/>.</summary>
        void FinalEvaluate(bool caught)
        {
            GameManager gm = GameManager.I;
            if (gm == null || gm.player == null || gm.ghost == null) return;
            if (!caught && winTime < 2f) return;      // jendela terlalu pendek untuk dinilai (tertangkap selalu dinilai)
            Evaluate(caught);
        }

        void Evaluate(bool caught = false)
        {
            GameManager gm = GameManager.I;
            float Te = expectedRelicTime;
            // tempo: relik yang sudah didapat dibanding jadwal (houseTime / Te), dikurangi bila lama tanpa kemajuan
            float ahead = gm.relicsFound + (gm.player.hasKey ? 0.3f : 0f) - houseTime / Te;
            pace = Mathf.Clamp01(0.5f + 0.35f * ahead - Mathf.Max(0f, timeSinceProgress - 1.5f * Te) / (3f * Te));
            safety = 1f - Mathf.Clamp01(winChase / Mathf.Max(1f, winTime) * 2.5f);
            resource = Mathf.Clamp01(gm.player.battery / 80f);
            calm = 1f - Mathf.Clamp01(winHide / Mathf.Max(1f, winTime) * 1.6f);
            danger = Mathf.Clamp01(winDanger / Mathf.Max(1f, winTime) * 2.5f);
            P = Mathf.Clamp01(0.30f * pace + 0.20f * safety + 0.25f * (1f - danger) + 0.10f * resource + 0.15f * calm - 0.08f * winNear - (caught ? CaughtPenalty : 0f));
            Ps = Mathf.Lerp(Ps, P, 0.5f);
            int w = caught ? CaughtWeight : 1;
            evals++; sumP += P * w; nP += w;
            float old = d;
            if (adaptive)
            {
                d = Mathf.Clamp(d + (Ps - Target) * Rate, Mathf.Max(0.05f, houseStartD - MaxDrop), Mathf.Min(0.95f, houseStartD + MaxRise));
                Apply();
            }
            Telemetry.Event("dda", "P " + P.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) + " Ps " + Ps.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) + " d " + d.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture));
            Log((caught ? "Tertangkap: " : "") + "P=" + P.ToString("0.00") + " (halus " + Ps.ToString("0.00") + ") -> d " + old.ToString("0.00") + " => " + d.ToString("0.00") + (Ps > Target + 0.03f ? "  pemain unggul" : Ps < Target - 0.03f ? "  pemain tertekan" : "  seimbang"));
            evalT = 0f; winChase = winHide = winTime = winDanger = 0f; winNear = 0;
        }

        public void OnRelic() { relicsTotal++; timeSinceProgress = 0f; Shift(EvRelic, "relik diambil"); }
        public void OnProgress() { timeSinceProgress = Mathf.Min(timeSinceProgress, expectedRelicTime * 0.5f); }
        public void OnCaught() { caughtTotal++; caughtStreak++; FinalEvaluate(true); Shift(EvCaught, "pemain tertangkap"); Ps = Mathf.Min(Ps, Target - 0.1f); Apply(); }
        public void OnWin() { winsTotal++; caughtStreak = 0; FinalEvaluate(false); Shift(EvWin, "pemain lolos"); Apply(); }
        public void OnChaseStart() { chasesHouse++; Telemetry.Event("dikejar", ""); }
        public void OnHide() { hidesHouse++; Telemetry.Event("sembunyi", ""); }
        public void OnNearMiss() { nearMisses++; winNear++; }
        public void OnNoise(float level) { }
        public void Force(float delta) { Shift(delta, "manual (F2/F3)", true); }

        void Shift(float delta, string why, bool force = false)
        {
            if (!adaptive && !force) return;
            float old = d;
            d = Mathf.Clamp(d + delta, 0.05f, 0.95f);
            Apply();
            Log("Event " + why + ": d " + old.ToString("0.00") + " => " + d.ToString("0.00"));
        }

        void Log(string s)
        {
            log.Add("[" + houseTime.ToString("0") + "s] " + s);
            if (log.Count > 6) log.RemoveAt(0);
        }

        public string Label { get { return d < 0.25f ? "MUDAH" : d < 0.5f ? "SEDANG" : d < 0.75f ? "SULIT" : "MIMPI BURUK"; } }
    }
}
