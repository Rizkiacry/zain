<?php
// Menangkap data menggunakan superglobal $_GET
if (isset($_GET['nama']) && isset($_GET['usia'])) {
    $nama = htmlspecialchars($_GET['nama']);
    $usia = htmlspecialchars($_GET['usia']);

    echo "Nama anda adalah " . $nama . "<br/>";
    echo "Usia anda adalah " . $usia . " tahun";
} else {
    echo "Silakan isi form terlebih dahulu.";
}
?>
