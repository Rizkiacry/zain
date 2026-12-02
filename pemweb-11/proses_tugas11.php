<?php
// Mengatur zona waktu Indonesia Barat (WIB)
date_default_timezone_set('Asia/Jakarta');

// Memastikan halaman diakses melalui pengiriman form POST
if ($_SERVER['REQUEST_METHOD'] === 'POST' && isset($_POST['nama'], $_POST['nim'], $_POST['prodi'])) {

    // 1. Menangkap data dari form dengan method POST
    $nama  = htmlspecialchars($_POST['nama']);
    $nim   = htmlspecialchars($_POST['nim']);
    $prodi = htmlspecialchars($_POST['prodi']);

    // 2. Membuat Array berisi 6 daftar organisasi/UKM pilihan di IT-PLN
    $daftar_organisasi = array(
        "BEM (Badan Eksekutif Mahasiswa)",              // Indeks 0
        "HIMAKA (Himpunan Mahasiswa Informatika)",       // Indeks 1
        "HIMASI (Himpunan Mahasiswa Sistem Informasi)",  // Indeks 2
        "UKM Robotika & Otomasi IT-PLN",                 // Indeks 3
        "UKM Olahraga & Seni (ORSI)",                    // Indeks 4
        "UKM Penalaran & Riset Ilmiah"                   // Indeks 5
    );

    // 3. Menggunakan fungsi array_slice() untuk mengambil 3 pilihan mulai dari indeks ke-2
    $rekomendasi_organisasi = array_slice($daftar_organisasi, 2, 3);

    // 4. Mengambil Tanggal dan Waktu pendaftaran otomatis menggunakan fungsi date()
    $waktu_daftar = date('l, d-m-Y H:i:s') . " WIB";
} else {
    header("Location: tugas11.php");
    exit;
}
?>
<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <title>Bukti Pendaftaran Organisasi - IT-PLN</title>
    <style>
        body { font-family: Arial, sans-serif; background-color: #f4f7f9; margin: 40px; }
        .card { max-width: 550px; margin: auto; background: #fff; padding: 25px; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.1); border-top: 5px solid #28a745; }
        h2 { color: #28a745; margin-top: 0; }
        table { width: 100%; border-collapse: collapse; margin-top: 15px; }
        td { padding: 8px 4px; border-bottom: 1px solid #eee; }
        td.label { font-weight: bold; width: 40%; color: #444; }
        ul { background: #f8fafc; padding: 15px 35px; border-radius: 6px; border-left: 4px solid #005A9C; }
        .btn-back { display: inline-block; margin-top: 20px; text-decoration: none; background: #005A9C; color: #fff; padding: 10px 16px; border-radius: 4px; font-size: 14px; }
    </style>
</head>
<body>

<div class="card">
    <h2>Pendaftaran Anggota Organisasi Berhasil!</h2>
    <p>Berikut adalah ringkasan data pendaftaran mahasiswa baru organisasi IT-PLN:</p>

    <table>
        <tr>
            <td class="label">Nama Lengkap</td>
            <td>: <?= $nama; ?></td>
        </tr>
        <tr>
            <td class="label">NIM</td>
            <td>: <?= $nim; ?></td>
        </tr>
        <tr>
            <td class="label">Program Studi</td>
            <td>: <?= $prodi; ?></td>
        </tr>
        <tr>
            <td class="label">Waktu Pendaftaran</td>
            <td>: <?= $waktu_daftar; ?></td>
        </tr>
    </table>

    <h4>3 Rekomendasi Organisasi / UKM Terpilih (Hasil <code>array_slice</code> Indeks ke-2):</h4>
    <ul>
        <?php foreach ($rekomendasi_organisasi as $org) : ?>
            <li><?= $org; ?></li>
        <?php endforeach; ?>
    </ul>

    <a href="tugas11.php" class="btn-back">&larr; Kembali ke Form Pendaftaran</a>
</div>

</body>
</html>
