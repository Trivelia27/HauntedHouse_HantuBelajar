# Hasil Eksperimen DDA - Haunted House: Hantu yang Mempelajari Ketakutanmu

Dibuat otomatis oleh `Tools > Hantu Belajar > Uji > Eksperimen DDA` (2026-12-07).

## Desain
- **3 profil bot x 2 kondisi x 8 replikasi x 8 rumah = 384 rumah.** Kondisi **DDA** (kesulitan d menyesuaikan) dibandingkan dengan **Tetap** (d = 0,40 sepanjang permainan).
- Tiap replikasi mulai dari d = 0,40 dengan memori hantu kosong. Seed rumah sama untuk DDA dan Tetap (rumah pertama identik; rumah berikutnya bisa berbeda karena DDA mengubah parameter PCG).
- Bot memainkan game sungguhan (fisika, AI hantu, PCG) dengan skala waktu x16 tanpa grafis. Batas 420 detik (7 menit) permainan per rumah; lewat batas dihitung gagal.
- Profil bot (`AutoPilot`), dibedakan oleh persepsi, reaksi, dan keputusan (navigasi & penghindar perabot sama untuk semua): **Pro** sadar dikejar dari 18 m / terlihat dari 11 m, langsung bereaksi, berlari saat hantu jauh sambil menyisakan stamina, mengendap bila hantu dekat tetapi membelakangi, memilih tempat sembunyi aman yang jarang dicurigai hantu; **Sedang** sadar dari 13 m / 8 m, bereaksi 0,45 dtk, sesekali ragu atau salah jalan, tempat sembunyi aman terdekat; **Lemah** sadar dari 10 m / 6 m, bereaksi 0,8 dtk, sering ragu dan salah jalan, panik berlari (berisik, stamina cepat habis) saat hantu dekat, kembali ke tempat sembunyi favorit walau berisiko dan keluar terlalu cepat. Kalibrasi tanpa DDA: `TestOutput/kalibrasi_bot.txt`.
- Ukuran: tingkat lolos (selang Wilson 95%), indikator performa DDA **P** (0-1, dihitung tiap 8 detik di kedua kondisi: tempo relik 30%, waktu dikejar 20%, jauh dari bahaya 25%, baterai 10%, waktu sembunyi 15%, penalti nyaris tertangkap, ditambah evaluasi penutup saat rumah berakhir; bila tertangkap P dikurangi 0,5 dan dihitung setara 4 jendela) dirata-rata per rumah dan jaraknya ke target **0,62**, serta kesulitan d.

## 1. Tingkat lolos per profil

| Profil | DDA: lolos (95% CI) | Tetap: lolos (95% CI) | Uji Fisher eksak |
|---|---|---|---|
| Pro | 37/64 (58%; 46%-69%) | 31/64 (48%; 37%-60%) | p = 0,376 |
| Sedang | 30/64 (47%; 35%-59%) | 14/64 (22%; 14%-33%) | p = 0,005 |
| Lemah | 11/64 (17%; 10%-28%) | 0/64 (0%; 0%-6%) | p < 0,001 |

![Tingkat lolos per profil](Analisis/dda_lolos.svg)

**Selisih Pro - Lemah** (makin kecil = kesulitan makin menyesuaikan kemampuan): Tetap **48%**, DDA **41%**; pengecilan selisih 8% (bootstrap 95%: -13% s.d. 28%).

## 2. Kedekatan performa ke target (|P rata-rata - 0,62| per rumah, makin kecil makin baik)

| Profil | DDA | Tetap | Mann-Whitney U |
|---|---|---|---|
| Pro | 0,145 [0,117; 0,173] | 0,134 [0,115; 0,154] | p = 0,737, r = -0,03 |
| Sedang | 0,139 [0,114; 0,164] | 0,133 [0,116; 0,150] | p = 0,701, r = -0,03 |
| Lemah | 0,183 [0,161; 0,205] | 0,193 [0,174; 0,212] | p = 0,793, r = -0,02 |
| **Semua** | 0,156 [0,141; 0,170] | 0,153 [0,142; 0,165] | p = 0,637, r = -0,02 |

![Jarak performa ke target](Analisis/dda_jarak_target.svg)

## 3. Perjalanan kesulitan d pada kondisi DDA

![Perjalanan kesulitan](Analisis/dda_kesulitan.svg)

| Setelah rumah ke- | Pro | Sedang | Lemah |
|---|---|---|---|
| 0 | 0,40 | 0,40 | 0,40 |
| 1 | 0,33 | 0,40 | 0,29 |
| 2 | 0,32 | 0,31 | 0,23 |
| 3 | 0,40 | 0,37 | 0,27 |
| 4 | 0,34 | 0,41 | 0,21 |
| 5 | 0,31 | 0,34 | 0,21 |
| 6 | 0,38 | 0,42 | 0,18 |
| 7 | 0,41 | 0,36 | 0,21 |
| 8 | 0,28 | 0,44 | 0,21 |

## 4. Performa P per rumah dibanding target 0,62

P = indikator performa DDA (0 = sangat tertekan, 1 = sangat unggul), rata-rata per rumah. Pada kondisi DDA, P pemain kuat seharusnya turun dan P pemain lemah naik mendekati 0,62; pada kondisi Tetap tidak ada yang menariknya.

![Performa P dengan DDA](Analisis/dda_P_DDA.svg)

![Performa P kesulitan tetap](Analisis/dda_P_Tetap.svg)

| Rumah ke- | Pro DDA | Sedang DDA | Lemah DDA | Pro Tetap | Sedang Tetap | Lemah Tetap |
|---|---|---|---|---|---|---|
| 1 | 0,61 | 0,61 | 0,43 | 0,59 | 0,53 | 0,42 |
| 2 | 0,76 | 0,63 | 0,51 | 0,59 | 0,49 | 0,43 |
| 3 | 0,67 | 0,67 | 0,60 | 0,66 | 0,65 | 0,46 |
| 4 | 0,60 | 0,65 | 0,47 | 0,55 | 0,59 | 0,45 |
| 5 | 0,68 | 0,58 | 0,61 | 0,61 | 0,50 | 0,45 |
| 6 | 0,70 | 0,73 | 0,58 | 0,60 | 0,57 | 0,43 |
| 7 | 0,68 | 0,55 | 0,56 | 0,57 | 0,54 | 0,35 |
| 8 | 0,54 | 0,70 | 0,50 | 0,56 | 0,48 | 0,42 |

## Kesimpulan
- **Keterampilan bot (tanpa DDA).** Tingkat lolos Pro / Sedang / Lemah = 48% / 22% / 0%; relik terkumpul 84% / 71% / 49%; lama bertahan sebelum tertangkap 140 / 119 / 63 dtk. Urutan keterampilan sesuai harapan. Lemah jelas paling lemah (Sedang vs Lemah p < 0,001).
- **Kesulitan menyesuaikan pemain.** Dari awal 0,40, kesulitan akhir dengan DDA: Pro 0,28 (turun), Sedang 0,44 (naik), Lemah 0,21 (turun) - pemain terkuat mendapat kesulitan lebih tinggi daripada pemain terlemah.
- **Tingkat lolos.** DDA menaikkan tingkat lolos Pro 48% -> 58% (p = 0,376), Sedang 22% -> 47% (p = 0,005), Lemah 0% -> 17% (p < 0,001). Sebagai pembanding kasar, tingkat lolos 3 dari 3 profil lebih dekat ke 62% dengan DDA.
- **Kesenjangan Pro - Lemah** mengecil dengan DDA (48% -> 41%; bootstrap 95% untuk pengecilan: -13% s.d. 28%).
- **Indikator performa P.** Jarak P ke target 0,62: DDA 0,156 vs Tetap 0,153 (p = 0,637, tidak signifikan). **Validitas P:** rata-rata P rumah yang berakhir tertangkap 0,47 vs lolos 0,76 (Mann-Whitney p < 0,001, signifikan (α = 0,05)) - P kini membedakan kegagalan dari keberhasilan, berkat komponen *bahaya* (hantu mengejar/melihat pemain, ditimbang jaraknya) dan evaluasi penutup saat tertangkap. (Versi P sebelumnya tidak membedakannya: 0,71 vs 0,68, p = 0,083 - lihat riwayat laporan.)
- **Rata-rata P per profil** (Tetap -> DDA): Pro 0,59 -> 0,66, Sedang 0,54 -> 0,64, Lemah 0,43 -> 0,53; 2 dari 3 profil lebih dekat ke 0,62 dengan DDA. Jarak per rumah (bagian 2) mengukur hal yang lebih ketat: setiap rumah harus dekat ke target. Dengan DDA rata-ratanya bisa bergeser ke target sementara sebaran antar-rumah tetap lebar (rumah yang cepat lolos memberi P tinggi, rumah yang berakhir tertangkap memberi P rendah), sehingga jarak per rumah belum tentu mengecil. DDA menyesuaikan antar-rumah dan dibatasi per rumah (+0,15 / -0,30), jadi tidak meratakan naik-turun di dalam satu rumah.

Keterbatasan: bot bukan manusia (tidak merasa takut, tidak belajar dari pengalaman), jadi eksperimen ini menguji **mekanisme** DDA. Klaim tentang pengalaman pemain memerlukan uji coba pemain (`Tools > Hantu Belajar > Analisis Data Uji Coba`, lihat `PROTOKOL_UJI_COBA.md`).

Data per rumah: `Hasil_Eksperimen_DDA.csv`.
