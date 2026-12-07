# Hasil Eksperimen "Hantu Belajar" - Haunted House: Hantu yang Mempelajari Ketakutanmu

Dibuat otomatis oleh `Tools > Hantu Belajar > Uji > Eksperimen hantu belajar` (2026-12-07).

## Desain
- **2 kondisi pemain bot x 10 replikasi x 6 rumah**, kesulitan tetap d = 0,60 (bobot belajar hantu 0,69). Memori hantu dikosongkan di awal tiap replikasi lalu dibawa dari rumah ke rumah.
  - **Berkebiasaan**: bot memilih **lemari** pada 85% pelarian bila ada lemari dalam jangkauan - kebiasaan yang bisa dipelajari
  - **Acak**: bot memilih tempat sembunyi **acak** di sekitarnya - tanpa kebiasaan (kontrol)
- Evaluasi **kontrafaktual**: setiap keputusan hantu yang memakai memori dibandingkan dengan pilihan **acak** pada lintasan pemain yang sama (perilaku game tidak diubah).
  - *Prediksi tempat sembunyi*: saat pemain masuk tempat sembunyi, peluang model untuk tempat itu (rata-rata posterior Beta dinormalkan atas tempat sembunyi <= 6 langkah) dibanding peluang acak 1/kandidat. Dihitung sebelum kebiasaan saat itu dicatat.
  - *Hadang*: titik hasil heatmap vs node acak; tepat bila pemain lewat <= 1 sel dari titik itu dalam 25 detik.
  - *Jaga*: tempat hasil Thompson sampling vs tempat acak dari kandidat yang sama; tepat bila pemain sedang/akan (20 detik) bersembunyi di sana.

## 1. Prediksi tempat sembunyi

| Kondisi | Kejadian | Peluang model | Peluang acak | Keunggulan (model - acak) | Uji Wilcoxon (vs 0) | Tebakan pertama tepat (model / peluang) |
|---|---|---|---|---|---|---|
| Berkebiasaan | 192 | 0,635 | 0,550 | 0,085 [0,065; 0,104] | p < 0,001, r = 0,65 | 79% / 55% |
| Acak | 169 | 0,564 | 0,547 | 0,017 [0,003; 0,031] | p = 0,012, r = 0,23 | 68% / 55% |

![Kurva belajar](Analisis/belajar_kurva.svg)

| Rumah ke- | Berkebiasaan (keunggulan, n) | Acak (keunggulan, n) |
|---|---|---|
| 1 | 0,041 (16) | -0,004 (17) |
| 2 | 0,081 (36) | 0,022 (27) |
| 3 | 0,058 (28) | 0,005 (38) |
| 4 | -0,001 (31) | 0,039 (38) |
| 5 | 0,070 (19) | -0,027 (22) |
| 6 | 0,157 (62) | 0,044 (27) |

## 2. Keputusan hadang dan jaga vs pilihan acak

| Keputusan | Kondisi | Jumlah | Tepat (model) | Tepat (acak) | Uji McNemar eksak |
|---|---|---|---|---|---|
| Hadang | Berkebiasaan | 62 | 29/62 (47%; 35%-59%) | 13/62 (21%; 13%-33%) | p = 0,005 |
| Hadang | Acak | 67 | 33/67 (49%; 38%-61%) | 16/67 (24%; 15%-35%) | p = 0,012 |
| Hadang | *gabungan* | 129 | 62/129 (48%; 40%-57%) | 29/129 (22%; 16%-30%) | p < 0,001 |
| Jaga | Berkebiasaan | 79 | 54/79 (68%; 57%-78%) | 48/79 (61%; 50%-71%) | p = 0,263 |
| Jaga | Acak | 73 | 43/73 (59%; 47%-69%) | 42/73 (58%; 46%-68%) | p = 1,000 |
| Jaga | *gabungan* | 152 | 97/152 (64%; 56%-71%) | 90/152 (59%; 51%-67%) | p = 0,349 |

![Keputusan hantu](Analisis/belajar_keputusan.svg)

## Kesimpulan
- **Prediksi tempat sembunyi.** Pada pemain **Berkebiasaan**, prediksi hantu **lebih baik dari acak** (keunggulan rata-rata 0,085, p < 0,001).
- Pada pemain **Acak** (kontrol), keunggulannya 0,017 (p = 0,012), 5,1x lebih kecil daripada pemain berkebiasaan (Mann-Whitney p < 0,001, signifikan (α = 0,05)). Keunggulan kecil yang tersisa wajar: pilihan "acak" bot tetap dibatasi pada tempat yang aman dan terjangkau, dan tempat yang sama bisa terpakai lagi, sehingga ada sedikit pola yang bisa dipelajari. Jadi keunggulan hantu terutama datang dari **kebiasaan pemain**.
- **Jaga** (berjaga di tempat sembunyi yang dicurigai, Thompson sampling): pada pemain Berkebiasaan model lebih tepat 8% daripada acak (p = 0,263, tidak signifikan); pada pemain Acak selisihnya 1% (p = 1,000). Penjagaan memang hanya menguntungkan hantu bila pemain punya tempat sembunyi kebiasaan.
- **Hadang** (menunggu di jalur favorit, heatmap jalur): selisih model - acak 26% pada pemain Berkebiasaan (p = 0,005) dan 25% pada pemain Acak (p = 0,012); gabungan 26% (p < 0,001, signifikan (α = 0,05)). Hadang belajar dari **jalur**, bukan tempat sembunyi; kedua bot sama-sama mengejar relik lewat jalur terpendek sehingga sama-sama punya kebiasaan jalur - kondisi Acak bukan kontrol untuk hadang.

Catatan: hantu tidak pernah menemukan pemain yang sedang bersembunyi (desain game); "tepat" berarti tebakan hantu menunjuk tempat/jalur yang memang dipakai pemain, yang membuat hadangan dan penjagaan terasa "cerdas".

Data per kejadian: `Hasil_Eksperimen_Belajar.csv`.
