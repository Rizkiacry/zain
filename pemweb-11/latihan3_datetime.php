<?php
// Mengatur zona waktu Indonesia (WIB)
date_default_timezone_set('Asia/Jakarta');

echo "<h3>Format Tanggal:</h3>";
echo date('l, d-m-Y') . "<br/>";
echo date('d / M / y') . "<br/>";
echo date('D - M / Y') . "<br/>";

echo "<h3>Format Waktu & Kombinasi:</h3>";
echo "Jam sekarang: " . date('H:i:s a') . "<br/>";
echo "Tanggal dan Jam lengkap: " . date('l, d-m-Y h:i:s a');
?>
