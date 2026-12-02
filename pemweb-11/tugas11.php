<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <title>Pendaftaran Organisasi Mahasiswa - IT-PLN</title>
    <style>
        body { font-family: Arial, sans-serif; background-color: #f4f7f9; margin: 40px; }
        .container { max-width: 500px; margin: auto; background: #fff; padding: 25px; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.1); border-top: 5px solid #005A9C; }
        h2 { color: #005A9C; margin-top: 0; text-align: center; }
        label { display: block; margin-top: 15px; font-weight: bold; color: #333; }
        input[type="text"], select { width: 100%; padding: 10px; margin-top: 5px; border: 1px solid #ccc; border-radius: 4px; box-sizing: border-box; }
        input[type="submit"] { margin-top: 20px; width: 100%; background-color: #005A9C; color: white; border: none; padding: 12px; font-size: 16px; font-weight: bold; border-radius: 4px; cursor: pointer; }
        input[type="submit"]:hover { background-color: #004275; }
    </style>
</head>
<body>

<div class="container">
    <h2>Form Pendaftaran Organisasi<br>Institut Teknologi PLN</h2>
    <form method="post" action="proses_tugas11.php">
        <label for="nama">Nama Lengkap</label>
        <input type="text" id="nama" name="nama" placeholder="Masukkan nama lengkap Anda" required>

        <label for="nim">NIM (Nomor Induk Mahasiswa)</label>
        <input type="text" id="nim" name="nim" placeholder="Contoh: 202431001" required>

        <label for="prodi">Program Studi</label>
        <select id="prodi" name="prodi" required>
            <option value="">-- Pilih Program Studi --</option>
            <option value="S1 Teknik Informatika">S1 Teknik Informatika</option>
            <option value="S1 Sistem Informasi">S1 Sistem Informasi</option>
            <option value="S1 Teknik Elektro">S1 Teknik Elektro</option>
            <option value="S1 Teknik Mesin">S1 Teknik Mesin</option>
            <option value="S1 Teknik Sipil">S1 Teknik Sipil</option>
            <option value="D3 Teknologi Listrik">D3 Teknologi Listrik</option>
        </select>

        <input type="submit" value="Daftar Sekarang">
    </form>
</div>

</body>
</html>
