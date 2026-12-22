# LifeHub

[English](../README.md) · [Çözüm dosyası](../LifeHub.sln) · [Kaynak kodu](../src/LifeHub/)

LifeHub, alışkanlıklarınızı takip edebileceğiniz, ruh hâlinizi not alabileceğiniz ve görevlerinizi planlayabileceğiniz bir Windows masaüstü uygulamasıdır. C# ve XAML ile .NET MAUI üzerinde geliştirilmiştir.

> **Veriler yalnızca açık oturumda tutulur.** Uygulamayı kapattığınızda alışkanlıklar, günlük kayıtları ve görevler silinir.

## Özellikler

| Ekran | Neler yapabilirsiniz? |
| --- | --- |
| **Dashboard** | Tamamlanan alışkanlık sayısını, son ruh hâli kaydını ve son tarihi en yakın bekleyen görevi görebilirsiniz. |
| **Habit Tracker** | Alışkanlık ekleyebilir, tekrar sıklığını yazabilir ve tamamladıklarınızı işaretleyebilirsiniz. |
| **Mood Journal** | Ruh hâlinizi isteğe bağlı bir notla kaydedebilir, önceki kayıtları düzenleyebilir veya silebilirsiniz. |
| **Planner** | Görevlere son tarih verebilir, tamamladıklarınızı ayrı bir listede görebilir ve tekrar bekleyenlere taşıyabilirsiniz. |

## Windows'ta çalıştırma

Projenin [hedef platformu](../src/LifeHub/LifeHub.csproj) `net9.0-windows10.0.19041.0` olarak ayarlanmıştır. Mevcut yapılandırma yalnızca Windows'u hedefler.

1. Windows'ta .NET 9 SDK'yı ve Visual Studio 2022'nin **.NET Multi-platform App UI development** iş yükünü kurun.
2. [LifeHub.sln](../LifeHub.sln) dosyasını Visual Studio'da açın.
3. NuGet paketleri geri yüklendikten sonra çalıştırma hedefi olarak **Windows Machine** seçin.
4. **F5** tuşuna basın. Uygulama **Dashboard** ekranıyla açılır.

Windows için .NET MAUI iş yükü kuruluysa projenin kök dizininde `dotnet build LifeHub.sln` komutuyla da derleme yapabilirsiniz.

### İlk görevinizi ekleyin

1. Yan menüden **Planner** bölümünü açın ve **Upcoming** sekmesinde **Add Task** düğmesine basın.
2. Görev başlığına “Sunumu hazırla” yazın, yarının tarihini seçin ve **Save** düğmesine basın.
3. **Dashboard** ekranına dönün. İlk görevinizi tarihiyle birlikte **Next Task** kartında görebilirsiniz.
4. **Planner** bölümünde görevin kutusunu işaretleyin. Görev **Completed** sekmesine taşınır. İşareti kaldırarak görevi **Upcoming** listesine geri alabilirsiniz.

## Kod yapısı

LifeHub, MVVM (Model–View–ViewModel) mimarisini kullanır. [AppShell.xaml](../src/LifeHub/AppShell.xaml) menüyü ve sekmeleri tanımlar. [MauiProgram.cs](../src/LifeHub/MauiProgram.cs) sayfaları, görünüm modellerini ve veri servislerini kaydeder.

| Klasör | İçerik |
| --- | --- |
| [Models](../src/LifeHub/Models/) | Alışkanlık, ruh hâli kaydı ve görev modelleri |
| [Views](../src/LifeHub/Views/) | XAML ekranları ve arayüz olayları |
| [ViewModels](../src/LifeHub/ViewModels/) | Ekranlara bağlı veriler ve kullanıcı komutları |
| [Services/Data](../src/LifeHub/Services/Data/) | Ekranlar arasında paylaşılan, bellekte tutulan kayıtlar |
| [Resources](../src/LifeHub/Resources/) | Uygulama simgesi, yazı tipleri, renkler ve stiller |

**Alışkanlık sayaçları** henüz tarih bazında hesaplanmıyor. [DashboardViewModel](../src/LifeHub/ViewModels/Dashboard/DashboardViewModel.cs) günlük ve haftalık kartlarda aynı toplamı gösteriyor. Her iki kart da o anda tamamlandı olarak işaretlenmiş alışkanlıkları sayıyor.

## Yerel dosyalar

Raporları ve özel belgeleri `local-only/` altında, eski dosyaları `local-only/previous/` altında saklayın. Git bu klasörleri yok sayar.

Depoyu klonladıktan sonra commit öncesi kontrolü etkinleştirmek için bir kez `git config --local core.hooksPath .githooks` komutunu çalıştırın. Bu kontrol, commit için hazırlanan dosyalarda Git'in yok saydığı dosyaları ve metinlerde öğrenci numarası olabilecek 10 veya daha fazla ardışık rakamı arar.

## Proje ekibi

- Kerem Durmush
- Tarkan Mecit Yıldız
- Ulaş Arslan
- Deniz Kabakçılı
