# WBT — Wheel Ball

![WBT gameplay](Screenshots/Summer_1080p_15.03.2025_02-30-47.jpg)

Unity ile geliştirilmiş, mobil odaklı bir top fırlatma oyunudur. Oyuncular çark üzerindeki hedefleri vurarak topu parçalama, çarkı kontrol etme ve seviye ilerleme mekanikleriyle puan toplar; hesap sistemi, karakter ve silah seçimleri ile sunucu üzerinden ilerleme verilerini senkronize edebilir.

## Oynanış

- Çark üzerindeki top hedeflere joystick ile nişan alın ve topu fırlatın.
- Farklı top türleriyle hedefleri parçalayın:
  - Normal top
  - Yarım top
  - Yavaş top
  - Hızlı top
  - Sürekli/indefinite top
  - Tüm topları değiştiren veya etkileyen özel top türleri
- Sezon temalı bölümlerde oynayın:
  - Yaz
  - Sonbahar
  - Kış
- Çarkın hızını, hareketini, gizlenmesini ve özel durumlarını değiştiren zorluk mekanikleriyle mücadele edin.
- Puan, altın, jeton, seviye ilerleme ve kullanılabilir top sayılarını takip edin.

## Temel Özellikler

- Mobil joystick kontrolleri ve yayın çizgisiyle nişan sistemi
- Birden fazla silah, karakter ve top tipi
- Seviye haritası ve sezon bazlı sahneler
- Kazanma/kaybetme, duraklatma ve ödül akışları
- Çark durumları: normal, saklı, hızlı, yavaş, yukarı-aşağı hareket ve kaşık hareketi
- Kullanıcı girişi, kayıt, şifre sıfırlama ve oturum hatırlama
- Kullanıcı puanı, top miktarı ve hesap verilerinin API üzerinden senkronizasyonu
- Wallet, blockchain ve skor servisleri
- Ses, animasyon, efekt, kamera ve FPS yardımcıları

## Teknik Bilgiler

- Oyun motoru: Unity `2021.3.45f1`
- Render pipeline: Universal Render Pipeline 12.1.15
- Hedef platform: Android ve Standalone
- Unity sürüm ayarı: `ProjectSettings/ProjectVersion.txt`
- Ürün adı: WBT
- Paket yöneticisi: Unity Package Manager
- Kullanılan önemli paketler:
  - Universal Render Pipeline
  - TextMesh Pro
  - Unity UI
  - Post Processing
  - Unity Recorder
  - Newtonsoft.Json
  - Google Mobile Ads
  - Visual Scripting

## Sahne Yapısı

Oyun, Unity Build Settings içindeki sıralamayı kullanır:

| Sıra | Sahne | Açıklama |
| ---: | --- | --- |
| 0 | `Assets/Scenes/MainScene.unity` | Giriş ve ana menü akışı |
| 1 | `Assets/Scenes/LevelMap.unity` | Seviye haritası |
| 2 | `Assets/Scenes/Season/0---Summer/Summer.unity` | Yaz bölümü |
| 3 | `Assets/Scenes/Season/1---Fall/Fall.unity` | Sonbahar bölümü |
| 4 | `Assets/Scenes/Season/2---Winter/Winter.unity` | Kış bölümü |

## Klasör Yapısı

```text
Assets/
├── Scenes/              # Ana sahneler ve sezon bölümleri
├── Scripts/
│   ├── Aim/             # Fırlatma ve yörünge tahmini
│   ├── API/             # API veri yapıları
│   ├── Ball/            # Top durumları
│   ├── BezierMove/      # Eğrisel hareket
│   ├── Config/          # API yapılandırması
│   ├── GameData/        # Hesap, kayıt, seviye ve veri akışı
│   ├── Gameplay/        # Oyun, oyuncu, silah, çark ve karakter
│   ├── UI/              # Menü, seçim, duraklatma ve eğitim
│   └── WhellBall/       # Çark topu özel durumları
├── Prefabs/             # Oyuncu, top, çark ve UI nesneleri
├── Models/              # 3B modeller
├── Materials/           # Oyun ve çark materyalleri
├── UI/                  # UI kaynakları
├── Audio/               # Sesler
└── GoogleMobileAds/     # Mobil reklam entegrasyonu
```

## Gereksinimler

- Unity Hub
- Unity `2021.3.45f1`
- Android SDK/NDK ve JDK (Android build için)
- İnternet bağlantısı (hesap ve sunucu entegrasyonları için)

## Kurulum

1. Unity Hub'dan **Open** veya **Add Project** seçeneğini kullanın.
2. Proje klasörünü seçin: `FugapMobile2`
3. Unity'nin `2021.3.45f1` sürümünü seçin.
4. Proje açıldıktan sonra Package Manager üzerinden paketlerin yüklendiğini bekleyin.
5. `Assets/Scenes/MainScene.unity` sahnesini açın.
6. Unity Editor'dan oyunu çalıştırmak için Play düğmesine basın.

> Proje paketleri büyük olabileceğinden ilk açılışta Unity Asset Database taraması ve derleme işlemi biraz zaman alabilir.

## Android Build

1. Unity'de `File > Build Settings` menüsünü açın.
2. Platform olarak `Android` seçin ve `Switch Platform` işlemini tamamlayın.
3. Gerekli sahnelerin Build Settings listesinde etkin olduğundan emin olun.
4. `Player Settings` bölümünden uygulama adı, paket adı ve minimum SDK ayarlarını kontrol edin.
5. İmzalama için Android keystore yapılandırın.
6. `Build` veya `Build And Run` seçeneğini kullanın.

Mevcut proje ayarlarında:

- Paket adı: `com.DefaultCompany.WBT`
- Bundle sürümü: `3.1`
- Android minimum SDK: `22`
- Android hedef SDK: `30`

Projenizi yayınlamadan önce şirket adı, paket adı, uygulama simgesi, splash ekranı ve imza anahtarını kendi markanıza göre güncellemeniz önerilir.

## API Yapılandırması

Hesap, kullanıcı verisi, top sayıları, skor ve wallet işlemleri için UnityWebRequest ve API servisleri kullanılır. Yapılandırma kaynakları:

- `Assets/Scripts/Config/ApiConfig.cs`
- `Assets/Scripts/API/ApiUrlData.cs`

Yeni bir backend kullanıyorsanız:

1. `ApiConfig` üzerinden temel API adresini güncelleyin.
2. Giriş, kullanıcı, skor ve top uç noktalarının sunucunuzla uyumlu olduğunu kontrol edin.
3. Token doğrulama ve `Authorization: Token <token>` başlığının backend düzeniyle eşleştiğini doğrulayın.
4. Oyunu derlemeden önce Unity'de her sahne akışını test edin.

Güvenlik için API anahtarlarını, gizli anahtarları, canlı URL'leri veya hesap bilgilerini kaynak koda ve README'ye eklemeyin. Üretim sürümünde `.env` benzeri harici yapılandırma veya Unity Remote Config kullanmanız önerilir.

## Kontroller

### Mobil

- Hareket ve nişan: Joystick
- Fırlatma/top değiştirme: Ekrandaki oyun düğmeleri
- Menü ve özelleştirme işlemleri: Dokunmatik UI

### Editor

- Oyun akışı: Unity Play Modu
- Sahne geçişleri: Build Settings'te tanımlı sahneler
- Duraklatma ve ses ayarları: UI üzerindeki ilgili düğmeler

## Geliştirme

- Yeni Unity sahnesi eklediğinizde `File > Build Settings` bölümünü güncelleyin.
- Serialized alanlar için uygun `SerializeField` ve Inspector düzenlerini koruyun.
- API değişikliklerinde hem veri modellerini hem Unity servis sınıflarını birlikte güncelleyin.
- Değişiklikten sonra giriş, seviye haritası ve sezonsal sahnelerin tamamını Play Modu'nda test edin.

## Lisans

Bu depo için bir lisans dosyası bulunmamaktadır. Lisans belirlenmeden kullanım, dağıtım veya ticari yayınlama için proje sahibinden izin alınmalıdır.
