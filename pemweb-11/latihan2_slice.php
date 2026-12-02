<?php
$warna = array("merah", "hijau", "biru", "kuning", "coklat");

echo "<h3>1. Mulai slice dari indeks ke-2 hingga akhir:</h3>";
echo "<pre>";
print_r(array_slice($warna, 2));
echo "</pre>";

echo "<h3>2. Mulai dari indeks ke-1, ambil 2 elemen:</h3>";
echo "<pre>";
print_r(array_slice($warna, 1, 2));
echo "</pre>";

echo "<h3>3. Menggunakan parameter start negatif (-2, 1):</h3>";
echo "<pre>";
print_r(array_slice($warna, -2, 1));
echo "</pre>";

echo "<h3>4. Perbandingan Parameter Preserve (true vs false):</h3>";
echo "<b>Preserve = true (kunci asli dipertahankan):</b><pre>";
print_r(array_slice($warna, 1, 2, true));
echo "</pre>";

echo "<b>Preserve = false (kunci di-reset mulai dari 0):</b><pre>";
print_r(array_slice($warna, 1, 2, false));
echo "</pre>";

echo "<h3>5. Array dengan kunci String (otomatis dipertahankan):</h3>";
$warna_key = array("a" => "merah", "b" => "hijau", "c" => "biru", "d" => "kuning", "e" => "coklat");
echo "<pre>";
print_r(array_slice($warna_key, 1, 2));
echo "</pre>";
?>
