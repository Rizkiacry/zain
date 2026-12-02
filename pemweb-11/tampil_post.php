<?php
// Menangkap data menggunakan superglobal $_POST
if (isset($_POST['nama']) && isset($_POST['usia'])) {
    $nama = htmlspecialchars($_POST['nama']);
    $usia = htmlspecialchars($_POST['usia']);

    echo "Nama anda adalah " . $nama . "<br/>";
    echo "Usia anda adalah " . $usia . " tahun";
} else {
    echo "Silakan isi form terlebih dahulu.";
}
?>
