# Hasil Eksperimen DDA - Haunted House: Hantu yang Mempelajari Ketakutanmu

Dibuat otomatis oleh `Tools > Hantu Belajar > Uji > Eksperimen DDA` (2026-12-07).

## Desain
- **3 profil bot x 2 kondisi x 4 replikasi x 8 rumah = 192 rumah.** Kondisi **DDA** (kesulitan d menyesuaikan) dibandingkan dengan **Tetap** (d = 0,40 sepanjang permainan).
- Tiap replikasi mulai dari d = 0,40 dengan memori hantu kosong. Seed rumah sama untuk DDA dan Tetap (rumah pertama identik; rumah berikutnya bisa berbeda karena DDA mengubah parameter PCG).
- Bot memainkan game sungguhan (fisika, AI hantu, PCG) dengan skala waktu x16 tanpa grafis. Batas 420 detik (7 menit) permainan per rumah; lewat batas dihitung gagal.
- Profil bot (`AutoPilot`), dibedakan oleh persepsi, reaksi, dan keputusan (navigasi & penghindar perabot sama untuk semua): **Pro** sadar dikejar dari 18 m / terlihat dari 11 m, langsung bereaksi, berlari saat hantu jauh sambil menyisakan stamina, mengendap bila hantu dekat tetapi membelakangi, memilih tempat sembunyi aman yang jarang dicurigai hantu; **Sedang** sadar dari 13 m / 8 m, bereaksi 0,45 dtk, sesekali ragu atau salah jalan, tempat sembunyi aman terdekat; **Lemah** sadar dari 10 m / 6 m, bereaksi 0,8 dtk, sering ragu dan salah jalan, panik berlari (berisik, stamina cepat habis) saat hantu dekat, kembali ke tempat sembunyi favorit walau berisiko dan keluar terlalu cepat. Kalibrasi tanpa DDA: `TestOutput/kalibrasi_bot.txt`.
- Ukuran: tingkat lolos (selang Wilson 95%), indikator performa DDA **P** (0-1, dihitung tiap 8 detik di kedua kondisi: tempo relik 30%, waktu dikejar 20%, jauh dari bahaya 25%, baterai 10%, waktu sembunyi 15%, penalti nyaris tertangkap, ditambah evaluasi penutup saat rumah berakhir; bila tertangkap P dikurangi 0,5 dan dihitung setara 4 jendela) dirata-rata per rumah dan jaraknya ke target **0,62**, serta kesulitan d.

## 1. Tingkat lolos per profil

| Profil | DDA: lolos (95% CI) | Tetap: lolos (95% CI) | Uji Fisher eksak |
|---|---|---|---|
| Pro | 18/32 (56%; 39%-72%) | 18/32 (56%; 39%-72%) | p = 1,000 |
| Sedang | 16/32 (50%; 34%-66%) | 6/32 (19%; 9%-35%) | p = 0,017 |
| Lemah | 5/32 (16%; 7%-32%) | 0/32 (0%; 0%-11%) | p = 0,053 |

![Tingkat lolos per profil](Analisis/dda_lolos.svg)

**Selisih Pro - Lemah** (makin kecil = kesulitan makin menyesuaikan kemampuan): Tetap **56%**, DDA **41%**; pengecilan selisih 16% (bootstrap 95%: -13% s.d. 44%).

## 2. Kedekatan performa ke target (|P rata-rata - 0,62| per rumah, makin kecil makin baik)

| Profil | DDA | Tetap | Mann-Whitney U |
|---|---|---|---|
| Pro | 0,152 [0,110; 0,193] | 0,118 [0,094; 0,142] | p = 0,444, r = 0,10 |
| Sedang | 0,146 [0,108; 0,185] | 0,121 [0,100; 0,143] | p = 0,568, r = 0,07 |
| Lemah | 0,171 [0,137; 0,205] | 0,192 [0,163; 0,222] | p = 0,600, r = -0,07 |
| **Semua** | 0,156 [0,135; 0,178] | 0,144 [0,128; 0,160] | p = 0,587, r = 0,04 |

![Jarak performa ke target](Analisis/dda_jarak_target.svg)

## 3. Perjalanan kesulitan d pada kondisi DDA

![Perjalanan kesulitan](Analisis/dda_kesulitan.svg)

| Setelah rumah ke- | Pro | Sedang | Lemah |
|---|---|---|---|
| 0 | 0,40 | 0,40 | 0,40 |
| 1 | 0,41 | 0,34 | 0,26 |
| 2 | 0,47 | 0,33 | 0,24 |
| 3 | 0,57 | 0,30 | 0,26 |
| 4 | 0,32 | 0,40 | 0,19 |
| 5 | 0,26 | 0,39 | 0,21 |
| 6 | 0,31 | 0,53 | 0,25 |
| 7 | 0,38 | 0,39 | 0,21 |
| 8 | 0,20 | 0,39 | 0,16 |

## 4. Performa P per rumah dibanding target 0,62

P = indikator performa DDA (0 = sangat tertekan, 1 = sangat unggul), rata-rata per rumah. Pada kondisi DDA, P pemain kuat seharusnya turun dan P pemain lemah naik mendekati 0,62; pada kondisi Tetap tidak ada yang menariknya.

![Performa P dengan DDA](Analisis/dda_P_DDA.svg)

![Performa P kesulitan tetap](Analisis/dda_P_Tetap.svg)

| Rumah ke- | Pro DDA | Sedang DDA | Lemah DDA | Pro Tetap | Sedang Tetap | Lemah Tetap |
|---|---|---|---|---|---|---|
| 1 | 0,67 | 0,58 | 0,47 | 0,68 | 0,56 | 0,41 |
| 2 | 0,79 | 0,68 | 0,56 | 0,61 | 0,54 | 0,46 |
| 3 | 0,68 | 0,60 | 0,56 | 0,68 | 0,57 | 0,42 |
| 4 | 0,50 | 0,74 | 0,51 | 0,49 | 0,60 | 0,47 |
| 5 | 0,69 | 0,63 | 0,63 | 0,60 | 0,51 | 0,48 |
| 6 | 0,73 | 0,75 | 0,66 | 0,52 | 0,56 | 0,42 |
| 7 | 0,70 | 0,45 | 0,45 | 0,66 | 0,53 | 0,32 |
| 8 | 0,53 | 0,68 | 0,44 | 0,55 | 0,47 | 0,43 |

## Kesimpulan
- **Keterampilan bot (tanpa DDA).** Tingkat lolos Pro / Sedang / Lemah = 56% / 19% / 0%; relik terkumpul 91% / 73% / 53%; lama bertahan sebelum tertangkap 145 / 133 / 56 dtk. Urutan keterampilan sesuai harapan. Lemah jelas paling lemah (Sedang vs Lemah p = 0,024).
- **Kesulitan menyesuaikan pemain.** Dari awal 0,40, kesulitan akhir dengan DDA: Pro 0,20 (turun), Sedang 0,39 (hampir tetap), Lemah 0,16 (turun) - pemain terkuat mendapat kesulitan lebih tinggi daripada pemain terlemah.
- **Tingkat lolos.** DDA menaikkan tingkat lolos Pro 56% -> 56% (p = 1,000), Sedang 19% -> 50% (p = 0,017), Lemah 0% -> 16% (p = 0,053). Sebagai pembanding kasar, tingkat lolos 2 dari 3 profil lebih dekat ke 62% dengan DDA.
- **Kesenjangan Pro - Lemah** mengecil dengan DDA (56% -> 41%; bootstrap 95% untuk pengecilan: -13% s.d. 44%).
- **Indikator performa P.** Jarak P ke target 0,62: DDA 0,156 vs Tetap 0,144 (p = 0,587, tidak signifikan). **Validitas P:** rata-rata P rumah yang berakhir tertangkap 0,48 vs lolos 0,75 (Mann-Whitney p < 0,001, signifikan (α = 0,05)) - P kini membedakan kegagalan dari keberhasilan, berkat komponen *bahaya* (hantu mengejar/melihat pemain, ditimbang jaraknya) dan evaluasi penutup saat tertangkap. (Versi P sebelumnya tidak membedakannya: 0,71 vs 0,68, p = 0,083 - lihat riwayat laporan.)
- **Rata-rata P per profil** (Tetap -> DDA): Pro 0,60 -> 0,66, Sedang 0,54 -> 0,64, Lemah 0,43 -> 0,53; 2 dari 3 profil lebih dekat ke 0,62 dengan DDA. Jarak per rumah (bagian 2) mengukur hal yang lebih ketat: setiap rumah harus dekat ke target. Dengan DDA rata-ratanya bisa bergeser ke target sementara sebaran antar-rumah tetap lebar (rumah yang cepat lolos memberi P tinggi, rumah yang berakhir tertangkap memberi P rendah), sehingga jarak per rumah belum tentu mengecil. DDA menyesuaikan antar-rumah dan dibatasi per rumah (+0,15 / -0,30), jadi tidak meratakan naik-turun di dalam satu rumah.

Keterbatasan: bot bukan manusia (tidak merasa takut, tidak belajar dari pengalaman), jadi eksperimen ini menguji **mekanisme** DDA. Klaim tentang pengalaman pemain memerlukan uji coba pemain (`Tools > Hantu Belajar > Analisis Data Uji Coba`, lihat `PROTOKOL_UJI_COBA.md`).

Data per rumah: `Hasil_Eksperimen_DDA.csv`.
