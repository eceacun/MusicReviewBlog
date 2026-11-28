# 🎵 Kişisel Müzik İnceleme Blogu (C# Windows Forms)

**Müzik Günlüğüm**, C# ve .NET Framework (Windows Forms) kullanılarak geliştirilmiş masaüstü bir müzik ve albüm inceleme uygulamasıdır. Kullanıcıların albüm kapakları üzerinden seçtikleri parçaların detaylı inceleme yazılarına ulaşmalarını ve tek tıkla YouTube üzerinden ilgili şarkıyı dinlemelerini sağlar.

---

## 📸 Uygulama Ekran Görüntüleri

### 1. Ana Sayfa & Albüm Vitrini
Kullanıcıyı karşılayan ana ekranda öne çıkan albümler (*Muse - Sunburn*, *The Marías - Paranoia*, *HIM - Join Me In Death*), şeffaf oynatma butonları ve üst gezinme menüsü yer alır.
![Ana Sayfa](images/img1.png)

### 2. Detaylı Albüm İnceleme Ekranı
**"İncelemeye Git"** butonuna tıklandığında ilgili şarkının müzikal atmosferini ve prodüksiyon detaylarını içeren özel inceleme formu açılır.
![İnceleme Formu](images/img2.png)

### 3. Doğrudan YouTube Entegrasyonu
Albüm kapaklarının üzerindeki oynatma (`Play`) ikonlarına tıklandığında varsayılan tarayıcı üzerinden ilgili şarkının resmi YouTube bağlantısı otomatik olarak başlatılır.
![YouTube Entegrasyonu](images/img3.png)

---

## ✨ Öne Çıkan Özellikler

* **Çoklu Form Mimarisi (Multi-Form Navigation):** Ana sayfa (`AnaSayfaForm`) ile her bir albüme özel hazırlanan inceleme formları (`IncelemeForm`, `IncelemeForm2`, `IncelemeForm3`) arasında kesintisiz geçiş.
* **Özelleştirilmiş Arayüz Bileşenleri:** `PictureBox` şeffaflık ayarları, gri tonlamalı arka plan tasarımı ve kullanıcı etkileşimini artıran özel imleç/hover efektleri.
* **Harici Medya Yönlendirmesi:** `System.Diagnostics.Process.Start` altyapısı ile uygulama içinden harici tarayıcıda şarkı oynatma.

---

## 🛠️ Kullanılan Teknolojiler

* **Dil:** C#
* **Framework:** .NET Framework 4.7.2 (Windows Forms)
* **Geliştirme Ortamı:** Visual Studio

---

## 🚀 Kurulum ve Çalıştırma

1. Repoyu bilgisayarınıza klonlayın:
   `git clone https://github.com/eceacun/Music-Review-Blog.git`
2. Ana dizindeki **`MusicReview.sln`** dosyasını **Visual Studio** ile açın.
3. Üst menüden **Start (F5)** butonuna basarak uygulamayı derleyip çalıştırın.

---

## 👩‍💻 Geliştirici

**Ece Acun**
* GitHub: [@eceacun](https://github.com/eceacun)
* E-posta: eceacun05@gmail.com
