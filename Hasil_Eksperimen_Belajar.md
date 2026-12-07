# Hasil Eksperimen "Hantu Belajar" - Haunted House: Hantu yang Mempelajari Ketakutanmu

Dibuat otomatis oleh `Tools > Hantu Belajar > Uji > Eksperimen hantu belajar` (2026-12-07).

## Desain
- **2 kondisi pemain bot x 20 replikasi x 6 rumah**, kesulitan tetap d = 0,60 (bobot belajar hantu 0,69). Memori hantu dikosongkan di awal tiap replikasi lalu dibawa dari rumah ke rumah.
  - **Berkebiasaan**: bot memilih **lemari** pada 85% pelarian bila ada lemari dalam jangkauan - kebiasaan yang bisa dipelajari
  - **Acak**: bot memilih tempat sembunyi **acak** di sekitarnya - tanpa kebiasaan (kontrol)
- Evaluasi **kontrafaktual**: setiap keputusan hantu yang memakai memori dibandingkan dengan pilihan **acak** pada lintasan pemain yang sama (perilaku game tidak diubah).
  - *Prediksi tempat sembunyi*: saat pemain masuk tempat sembunyi, peluang model untuk tempat itu (rata-rata posterior Beta dinormalkan atas tempat sembunyi <= 6 langkah) dibanding peluang acak 1/kandidat. Dihitung sebelum kebiasaan saat itu dicatat.
  - *Hadang*: titik hasil heatmap vs node acak; tepat bila pemain lewat <= 1 sel dari titik itu dalam 25 detik.
  - *Jaga*: tempat hasil Thompson sampling vs tempat acak dari kandidat yang sama; tepat bila pemain sedang/akan (20 detik) bersembunyi di sana.

## 1. Prediksi tempat sembunyi

| Kondisi | Kejadian | Peluang model | Peluang acak | Keunggulan (model - acak) | Uji Wilcoxon (vs 0) | Tebakan pertama tepat (model / peluang) |
|---|---|---|---|---|---|---|
| Berkebiasaan | 348 | 0,596 | 0,516 | 0,080 [0,066; 0,094] | p < 0,001, r = 0,63 | 79% / 52% |
| Acak | 316 | 0,530 | 0,509 | 0,020 [0,010; 0,031] | p = 0,001, r = 0,21 | 65% / 51% |

![Kurva belajar](Analisis/belajar_kurva.svg)

| Rumah ke- | Berkebiasaan (keunggulan, n) | Acak (keunggulan, n) |
|---|---|---|
| 1 | 0,038 (42) | 0,028 (50) |
| 2 | 0,077 (76) | 0,015 (55) |
| 3 | 0,068 (58) | 0,049 (61) |
| 4 | 0,042 (49) | 0,011 (73) |
| 5 | 0,054 (34) | -0,024 (34) |
| 6 | 0,142 (89) | 0,028 (43) |

## 2. Keputusan hadang dan jaga vs pilihan acak

| Keputusan | Kondisi | Jumlah | Tepat (model) | Tepat (acak) | Uji McNemar eksak |
|---|---|---|---|---|---|
| Hadang | Berkebiasaan | 118 | 55/118 (47%; 38%-56%) | 33/118 (28%; 21%-37%) | p = 0,005 |
| Hadang | Acak | 119 | 52/119 (44%; 35%-53%) | 35/119 (29%; 22%-38%) | p = 0,040 |
| Hadang | *gabungan* | 237 | 107/237 (45%; 39%-52%) | 68/237 (29%; 23%-35%) | p < 0,001 |
| Jaga | Berkebiasaan | 134 | 82/134 (61%; 53%-69%) | 67/134 (50%; 42%-58%) | p = 0,028 |
| Jaga | Acak | 130 | 78/130 (60%; 51%-68%) | 73/130 (56%; 48%-64%) | p = 0,533 |
| Jaga | *gabungan* | 264 | 160/264 (61%; 55%-66%) | 140/264 (53%; 47%-59%) | p = 0,035 |

![Keputusan hantu](Analisis/belajar_keputusan.svg)

## Kesimpulan
- **Prediksi tempat sembunyi.** Pada pemain **Berkebiasaan**, prediksi hantu **lebih baik dari acak** (keunggulan rata-rata 0,080, p < 0,001).
- Pada pemain **Acak** (kontrol), keunggulannya 0,020 (p = 0,001), 3,9x lebih kecil daripada pemain berkebiasaan (Mann-Whitney p < 0,001, signifikan (α = 0,05)). Keunggulan kecil yang tersisa wajar: pilihan "acak" bot tetap dibatasi pada tempat yang aman dan terjangkau, dan tempat yang sama bisa terpakai lagi, sehingga ada sedikit pola yang bisa dipelajari. Jadi keunggulan hantu terutama datang dari **kebiasaan pemain**.
- **Jaga** (berjaga di tempat sembunyi yang dicurigai, Thompson sampling): pada pemain Berkebiasaan model lebih tepat 11% daripada acak (p = 0,028, signifikan (α = 0,05)); pada pemain Acak selisihnya 4% (p = 0,533). Penjagaan memang hanya menguntungkan hantu bila pemain punya tempat sembunyi kebiasaan.
- **Hadang** (menunggu di jalur favorit, heatmap jalur): selisih model - acak 19% pada pemain Berkebiasaan (p = 0,005) dan 14% pada pemain Acak (p = 0,040); gabungan 16% (p < 0,001, signifikan (α = 0,05)). Hadang belajar dari **jalur**, bukan tempat sembunyi; kedua bot sama-sama mengejar relik lewat jalur terpendek sehingga sama-sama punya kebiasaan jalur - kondisi Acak bukan kontrol untuk hadang.

Catatan: hantu tidak pernah menemukan pemain yang sedang bersembunyi (desain game); "tepat" berarti tebakan hantu menunjuk tempat/jalur yang memang dipakai pemain, yang membuat hadangan dan penjagaan terasa "cerdas".

Data per kejadian: `Hasil_Eksperimen_Belajar.csv`.
