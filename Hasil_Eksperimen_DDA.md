# Hasil Eksperimen DDA - Haunted House: Hantu yang Mempelajari Ketakutanmu

Dibuat otomatis oleh `Tools > Hantu Belajar > Uji > Eksperimen DDA` (2026-11-26).

## Desain
- **3 profil bot x 2 kondisi x 4 replikasi x 8 rumah = 192 rumah.** Kondisi **DDA** (kesulitan d menyesuaikan) dibandingkan dengan **Tetap** (d = 0,40 sepanjang permainan).
- Tiap replikasi mulai dari d = 0,40 dengan memori hantu kosong. Seed rumah sama untuk DDA dan Tetap (rumah pertama identik; rumah berikutnya bisa berbeda karena DDA mengubah parameter PCG).
- Bot memainkan game sungguhan (fisika, AI hantu, PCG) dengan skala waktu x16 tanpa grafis. Batas 420 detik (7 menit) permainan per rumah; lewat batas dihitung gagal.
- Profil bot (`AutoPilot`), dibedakan oleh persepsi, reaksi, dan keputusan (navigasi & penghindar perabot sama untuk semua): **Pro** sadar dikejar dari 18 m / terlihat dari 11 m, langsung bereaksi, berlari saat hantu jauh sambil menyisakan stamina, mengendap bila hantu dekat tetapi membelakangi, memilih tempat sembunyi aman yang jarang dicurigai hantu; **Sedang** sadar dari 13 m / 8 m, bereaksi 0,45 dtk, sesekali ragu atau salah jalan, tempat sembunyi aman terdekat; **Lemah** sadar dari 10 m / 6 m, bereaksi 0,8 dtk, sering ragu dan salah jalan, panik berlari (berisik, stamina cepat habis) saat hantu dekat, kembali ke tempat sembunyi favorit walau berisiko dan keluar terlalu cepat. Kalibrasi tanpa DDA: `TestOutput/kalibrasi_bot.txt`.
- Ukuran: tingkat lolos (selang Wilson 95%), indikator performa DDA **P** (0-1, dihitung tiap 8 detik di kedua kondisi: tempo relik 30%, waktu dikejar 20%, jauh dari bahaya 25%, baterai 10%, waktu sembunyi 15%, penalti nyaris tertangkap, ditambah evaluasi penutup saat rumah berakhir; bila tertangkap P dikurangi 0,5 dan dihitung setara 4 jendela) dirata-rata per rumah dan jaraknya ke target **0,62**, serta kesulitan d.

## 1. Tingkat lolos per profil

| Profil | DDA: lolos (95% CI) | Tetap: lolos (95% CI) | Uji Fisher eksak |
|---|---|---|---|
| Pro | 21/32 (66%; 48%-80%) | 14/32 (44%; 28%-61%) | p = 0,131 |
| Sedang | 15/32 (47%; 31%-64%) | 10/32 (31%; 18%-49%) | p = 0,305 |
| Lemah | 7/32 (22%; 11%-39%) | 0/32 (0%; 0%-11%) | p = 0,011 |

![Tingkat lolos per profil](Analisis/dda_lolos.svg)

**Selisih Pro - Lemah** (makin kecil = kesulitan makin menyesuaikan kemampuan): Tetap **44%**, DDA **44%**; pengecilan selisih 0% (bootstrap 95%: -25% s.d. 28%).

## 2. Kedekatan performa ke target (|P rata-rata - 0,62| per rumah, makin kecil makin baik)

| Profil | DDA | Tetap | Mann-Whitney U |
|---|---|---|---|
| Pro | 0,115 [0,085; 0,144] | 0,098 [0,072; 0,124] | p = 0,344, r = 0,12 |
| Sedang | 0,109 [0,078; 0,139] | 0,112 [0,090; 0,133] | p = 0,546, r = -0,08 |
| Lemah | 0,184 [0,148; 0,220] | 0,169 [0,139; 0,200] | p = 0,473, r = 0,09 |
| **Semua** | 0,136 [0,117; 0,155] | 0,126 [0,110; 0,142] | p = 0,675, r = 0,03 |

![Jarak performa ke target](Analisis/dda_jarak_target.svg)

## 3. Perjalanan kesulitan d pada kondisi DDA

![Perjalanan kesulitan](Analisis/dda_kesulitan.svg)

| Setelah rumah ke- | Pro | Sedang | Lemah |
|---|---|---|---|
| 0 | 0,40 | 0,40 | 0,40 |
| 1 | 0,35 | 0,29 | 0,23 |
| 2 | 0,29 | 0,39 | 0,18 |
| 3 | 0,25 | 0,33 | 0,16 |
| 4 | 0,29 | 0,31 | 0,24 |
| 5 | 0,30 | 0,29 | 0,16 |
| 6 | 0,36 | 0,22 | 0,09 |
| 7 | 0,47 | 0,24 | 0,13 |
| 8 | 0,39 | 0,23 | 0,21 |

## 4. Performa P per rumah dibanding target 0,62

P = indikator performa DDA (0 = sangat tertekan, 1 = sangat unggul), rata-rata per rumah. Pada kondisi DDA, P pemain kuat seharusnya turun dan P pemain lemah naik mendekati 0,62; pada kondisi Tetap tidak ada yang menariknya.

![Performa P dengan DDA](Analisis/dda_P_DDA.svg)

![Performa P kesulitan tetap](Analisis/dda_P_Tetap.svg)

| Rumah ke- | Pro DDA | Sedang DDA | Lemah DDA | Pro Tetap | Sedang Tetap | Lemah Tetap |
|---|---|---|---|---|---|---|
| 1 | 0,61 | 0,58 | 0,48 | 0,59 | 0,54 | 0,41 |
| 2 | 0,62 | 0,73 | 0,54 | 0,56 | 0,59 | 0,47 |
| 3 | 0,62 | 0,59 | 0,45 | 0,62 | 0,73 | 0,41 |
| 4 | 0,71 | 0,52 | 0,68 | 0,69 | 0,52 | 0,45 |
| 5 | 0,68 | 0,59 | 0,48 | 0,51 | 0,55 | 0,56 |
| 6 | 0,62 | 0,56 | 0,54 | 0,60 | 0,50 | 0,45 |
| 7 | 0,68 | 0,64 | 0,54 | 0,69 | 0,54 | 0,41 |
| 8 | 0,55 | 0,53 | 0,65 | 0,54 | 0,52 | 0,46 |

## Kesimpulan
- **Keterampilan bot (tanpa DDA).** Tingkat lolos Pro / Sedang / Lemah = 44% / 31% / 0%; relik terkumpul 84% / 79% / 53%; lama bertahan sebelum tertangkap 126 / 115 / 53 dtk. Urutan keterampilan sesuai harapan. Lemah jelas paling lemah (Sedang vs Lemah p < 0,001).
- **Kesulitan menyesuaikan pemain.** Dari awal 0,40, kesulitan akhir dengan DDA: Pro 0,39 (hampir tetap), Sedang 0,23 (turun), Lemah 0,21 (turun) - urutannya mengikuti keterampilan: makin lemah pemain, makin besar penurunan kesulitan.
- **Tingkat lolos.** DDA menaikkan tingkat lolos Pro 44% -> 66% (p = 0,131), Sedang 31% -> 47% (p = 0,305), Lemah 0% -> 22% (p = 0,011). Sebagai pembanding kasar, tingkat lolos 3 dari 3 profil lebih dekat ke 62% dengan DDA.
- **Kesenjangan Pro - Lemah** praktis tidak berubah dengan DDA (44% -> 44%; bootstrap 95% untuk pengecilan: -25% s.d. 28%). Kesulitan tetap d = 0,40 ternyata terlalu sulit untuk semua profil (semua di bawah 62%), sehingga DDA menurunkan kesulitan untuk semua dan semua profil naik tingkat lolosnya, bukan hanya yang lemah. Lemah tetap sering tertangkap walau kesulitan sudah rendah - penurunan per rumah dibatasi 0,30 dan kelemahannya (reaksi lambat, panik berlari) tidak bergantung pada kecepatan hantu.
- **Indikator performa P.** Jarak P ke target 0,62: DDA 0,136 vs Tetap 0,126 (p = 0,675, tidak signifikan). **Validitas P:** rata-rata P rumah yang berakhir tertangkap 0,50 vs lolos 0,71 (Mann-Whitney p < 0,001, signifikan (α = 0,05)) - P kini membedakan kegagalan dari keberhasilan, berkat komponen *bahaya* (hantu mengejar/melihat pemain, ditimbang jaraknya) dan evaluasi penutup saat tertangkap. (Versi P sebelumnya tidak membedakannya: 0,71 vs 0,68, p = 0,083 - lihat riwayat laporan.)
- **Rata-rata P per profil** (Tetap -> DDA): Pro 0,60 -> 0,64, Sedang 0,56 -> 0,59, Lemah 0,45 -> 0,54; 3 dari 3 profil lebih dekat ke 0,62 dengan DDA. Jarak per rumah (bagian 2) mengukur hal yang lebih ketat: setiap rumah harus dekat ke target. Dengan DDA rata-ratanya bisa bergeser ke target sementara sebaran antar-rumah tetap lebar (rumah yang cepat lolos memberi P tinggi, rumah yang berakhir tertangkap memberi P rendah), sehingga jarak per rumah belum tentu mengecil. DDA menyesuaikan antar-rumah dan dibatasi per rumah (+0,15 / -0,30), jadi tidak meratakan naik-turun di dalam satu rumah.

Keterbatasan: bot bukan manusia (tidak merasa takut, tidak belajar dari pengalaman), jadi eksperimen ini menguji **mekanisme** DDA. Klaim tentang pengalaman pemain memerlukan uji coba pemain (`Tools > Hantu Belajar > Analisis Data Uji Coba`, lihat `PROTOKOL_UJI_COBA.md`).

Data per rumah: `Hasil_Eksperimen_DDA.csv`.
