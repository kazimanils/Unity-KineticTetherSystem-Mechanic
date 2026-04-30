# Kinetic Tether System Guide

Bu doküman, Kinetic Tether System’in (Enerji Halatı Sistemi) nasıl kurulduğunu, oyun içine nasıl entegre edileceğini ve fizik değerlerinin nasıl özelleştirileceğini açıklar.

## Mimarinin Özeti
- **Single Responsibility:**
  - `TetherGun`: Oyuncunun inputlarını okur, raycast ile hedefleri belirler, iki obje arasında dinamik `SpringJoint` (yay) bağlantısı kurar ve `LineRenderer` ile görsel lazeri çizer.
  - `FPSController`: Oyuncunun temel FPS kamera dönüşlerini ve WASD hareketlerini hesaplar.
- **Dinamik Fizik Etkileşimi:** Sistem tamamen Unity fizik motoru (`Rigidbody`, `AddForce`, `SpringJoint`) tabanlı çalışır. Ağırlık ve mesafe hesaplamaları gerçek zamanlı yapılır.

## Kurulum Adımları
1. **Oyuncu (Player) Kurulumu**
   - Sahnede bir Kapsül oluşturun (`Player`), üzerine `CharacterController` ve `FPSController.cs` ekleyin.
   - `Main Camera`'yı `Player` içine atıp `FPSController` referansına bağlayın.
2. **Tether Gun Kurulumu**
   - Kameranın altına boş bir obje açıp `TetherGun.cs` ve `LineRenderer` ekleyin.
   - Script üzerindeki referansları (Camera, LineRenderer) atayın.
3. **Etkileşimli Objelerin Kurulumu**
   - Çekilecek objelere `Rigidbody` ve `BoxCollider` ekleyin. `Is Kinematic` kapalı olmalıdır.

## Önerilen Başlangıç Ayarları (Stabil Çalışma)
Inspector üzerinden `TetherGun` scripti için test edilmiş en stabil değerler:

- **maxRange**: 100 (Menzil)
- **springForce**: 50 (Çekme Gücü - Stabilite için bu değer önerilir)
- **damper**: 5 (Sallantı sönümleme)

## Kendi Ayarlarını Yapmak
- **Hız ve Stabilite:** `springForce` değerini 50 olarak belirledik; bu değer objelerin birbirinin içinden geçmesini engellerken pürüzsüz bir çekme sağlar.
- **Mesafe Kontrolü:** Kod içerisindeki `maxDistance = 1.5f;` ayarı, objelerin birbirine çarpma anında yay kuvvetinin kesilmesini sağlar, böylece iç içe geçme sorunu yaşanmaz.

## Sık Sorulanlar
- **Objeler birbirinin içine giriyor:** `Rigidbody -> Collision Detection` ayarını `Continuous Dynamic` yapın ve koddaki `minDistance` değerinin objelerinizin boyutuna uygun olduğundan emin olun.
- **Hareket çok yavaş:** Eğer 50 değeri çok yavaş gelirse, objelerin `Mass` (Kütle) değerini düşürebilir veya `springForce` değerini kademeli artırabilirsiniz.

---
**Geliştirici:** Kazım Anıl Sözen
**Dijital Oyun Tasarımı - 3. Sınıf**