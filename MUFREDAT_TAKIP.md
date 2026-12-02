# Kurumsal .NET Backend & MS SQL Kariyer Kampı (16 Hafta)

> **Ortam:** Visual Studio Community 2026 | SSMS 22 | .NET 11 SDK (`11.0.100`) | GitHub
> **Günlük Ritim:** 3–4 Saat (Blok 1: Mantık 45–60 dk | Blok 2: Klavye & Pratik 90–120 dk | Blok 3: Git + Mülakat Notu 30 dk)
> **Kural:** Bir madde **kodlanıp + mülakat sorusu cevaplanmadan** `[x]` yapılmaz.

---

## Aktif Hedef: Hafta 1 — Gün 1

- **Odak:** `.NET` çalışma mantığı (Compile, IL, CLR), **Stack vs Heap**, **Value Type vs Reference Type**, ortam doğrulama (SSMS + VS 2026 + GitHub).
- **Yapılacaklar:**
  1. SSMS 22 bağlantısını test et (sunucuya bağlanıyor mu?).
  2. Visual Studio 2026'da ilk `Console App` projesini oluştur ve GitHub reposuna ilk commit'i at.
  3. Value Type (`int`) vs Reference Type (`class`) kopyalama farkını kendi yazdığın kodda ve Visual Studio Debugger (F9 / F10) ile gözlemle.
  4. Gün sonu mülakat sorusunu kendi cümlelerinle cevapla.

---

## Modül 1: C# & .NET Çekirdeği (Hafta 1–2)

### Hafta 1: Bellek, Tipler, Koleksiyonlar & OOP Giriş
- [ ] **Gün 1:** .NET çalışma mantığı (Compile, IL, CLR), **Stack vs Heap**, **Value Type vs Reference Type**, Boxing / Unboxing, Git/GitHub ilk repo
- [ ] **Gün 2:** Metotlar, `ref` / `out` / `in`, `string` immutability & **`StringBuilder`**
- [ ] **Gün 3:** Koleksiyonlar & performans farkları (`Array`, `List<T>`, `Dictionary<K,V>`, `HashSet<T>`, Big-O mantığı)
- [ ] **Gün 4:** OOP Bölüm 1 — `Class`, `Object`, `Constructor`, `Encapsulation` (`private` field vs `Property`, access modifiers)
- [ ] **Gün 5:** OOP Bölüm 2 — `Inheritance`, `Polymorphism` (`virtual`/`override`), **`abstract class` vs `interface`**
- [ ] **Gün 6:** Hafta 1 Tekrarı + 5 Soruluk Mini Mülakat Denemesi

### Hafta 2: SOLID, LINQ, Bellek Yönetimi & Asenkron Giriş
- [ ] **Gün 7:** **SOLID Prensipleri** (SRP, OCP, LSP — gerçek kod bozma ve düzeltme örnekleriyle)
- [ ] **Gün 8:** **SOLID Prensipleri** (ISP, DIP — Dependency Inversion'ın Katmanlı Mimariyle bağı)
- [ ] **Gün 9:** Generics (`<T>`), Delegates (`Func`, `Action`, `Predicate`) ve **LINQ** temelleri
- [ ] **Gün 10:** Exception Handling (`try-catch-finally`, custom exception), Garbage Collector (Gen 0–1–2), **`IDisposable` & `using`**
- [ ] **Gün 11:** Git Branching, Merge, Conflict çözme & Hafta 1–2 mini konsol uygulaması (OOP + SOLID pekiştirme)
- [ ] **Gün 12:** Hafta 2 Tekrarı + 5 Soruluk Mini Mülakat Denemesi

---

## Modül 2: MS SQL Server & T-SQL Derinliği (Hafta 3–4)

### Hafta 3: Veri Modelleme & T-SQL Sorgulama
- [ ] **Gün 13:** RDBMS mantığı, **Normalizasyon (1NF, 2NF, 3NF)**, Primary Key, Foreign Key, Unique/Check Constraints
- [ ] **Gün 14:** `INNER`, `LEFT`, `RIGHT`, `FULL`, `CROSS JOIN` ve çoklu tablo birleştirme pratikleri
- [ ] **Gün 15:** `GROUP BY`, `HAVING` vs `WHERE`, `UNION` vs `UNION ALL`
- [ ] **Gün 16:** Subquery vs **CTE (`WITH`)** ve **Window Functions** (`ROW_NUMBER`, `RANK`, `DENSE_RANK`, `OVER(PARTITION BY)`)
- [ ] **Gün 17:** Ana projemizin veritabanı şemasını MS SQL'de sıfırdan tasarlama ve test verisi basma
- [ ] **Gün 18:** Hafta 3 Tekrarı + 10 Senaryo Bazlı SQL Mülakat Sorusu

### Hafta 4: Performans, Index, Transaction & Veritabanı Nesneleri
- [ ] **Gün 19:** View, **Stored Procedure**, User-Defined Function farkları (hangisi nerede, neden?)
- [ ] **Gün 20:** **Clustered vs Non-Clustered Index** (B-Tree mantığı, ne zaman hızlandırır, ne zaman yavaşlatır?)
- [ ] **Gün 21:** **Execution Plan okuma** (Table Scan vs Index Seek, Key Lookup) ve yavaş sorgu iyileştirme pratiği
- [ ] **Gün 22:** **Transaction, ACID, Isolation Levels** ve **Deadlock** (canlı SSMS simülasyonu ve önleme)
- [ ] **Gün 23:** SQL Injection nedir? Parametreli sorgular nasıl korur?
- [ ] **Gün 24:** Hafta 4 Tekrarı + Modül 2 Genel Mülakat Provası

---

## Modül 3: ASP.NET Core, Veri Erişimi & Katmanlı Mimari (Hafta 5–8)

### Hafta 5: Web Temelleri, Pipeline & Dependency Injection
- [ ] **Gün 25:** HTTP protokolü, REST standartları, Status Code'lar, Idempotency
- [ ] **Gün 26:** ASP.NET Core Request Pipeline & **Custom Middleware** (Global Exception Handling)
- [ ] **Gün 27:** **Dependency Injection (IoC)** ve Servis Ömürleri (**`Transient` vs `Scoped` vs `Singleton`**)
- [ ] **Gün 28:** Konfigürasyon yönetimi (`appsettings.json`, Environment'lar, Options Pattern)
- [ ] **Gün 29:** Bilerek Tek Katmanlı (Spagetti) Küçük API yazma & neden büyüyünce patladığını gözlemleme
- [ ] **Gün 30:** Hafta 5 Tekrarı + Mülakat Soruları

### Hafta 6: EF Core & Dapper Derinliği
- [ ] **Gün 31:** Entity Framework Core (Code-First, Migration, Fluent API, `DbContext` yaşam döngüsü)
- [ ] **Gün 32:** Change Tracker, **`AsNoTracking()`**, **`IQueryable` vs `IEnumerable`** (SQL Profiler ile gözlem!)
- [ ] **Gün 33:** Eager / Lazy / Explicit Loading ve **N+1 Sorgu Problemi** çözümü
- [ ] **Gün 34:** Transaction yönetimi (EF Core) ve yüksek performanslı okuma sorguları için **Dapper**
- [ ] **Gün 35:** Ana projede veritabanı erişim katmanını EF Core + Dapper ile ayağa kaldırma
- [ ] **Gün 36:** Hafta 6 Tekrarı + EF Core Mülakat Provası

### Hafta 7: N-Tier Katmanlı Mimari & Güvenlik
- [ ] **Gün 37:** **N-Tier Katmanlı Mimari — Bölüm 1:** `Entities` ve `DataAccess (DAL)` katmanlarını ayırma, **Repository & Unit of Work Pattern**
- [ ] **Gün 38:** **N-Tier Katmanlı Mimari — Bölüm 2:** `Business (BLL)` katmanı, iş kuralları, DTO & Mapping
- [ ] **Gün 39:** `WebAPI` katmanı, `FluentValidation` ve standart API Response modeli
- [ ] **Gün 40:** **Clean Architecture & CQRS (MediatR)** mantığına geçiş (N-Tier ile farkı nedir, ne zaman tercih edilir?)
- [ ] **Gün 41:** **Authentication & Authorization:** Şifre hashleme, **JWT**, Refresh Token, Role/Claim bazlı yetkilendirme
- [ ] **Gün 42:** Hafta 7 Tekrarı + Mimari & Güvenlik Mülakat Provası

### Hafta 8: Asenkron Programlama & Unit Testing
- [ ] **Gün 43:** **`async/await`**, `Task`, Thread Pool, `CancellationToken` ve Deadlock tuzağı
- [ ] **Gün 44:** `Task.WhenAll` vs `Task.WhenAny`, paralel ve asenkron akış pratikleri
- [ ] **Gün 45:** **Unit Test (xUnit + Moq):** AAA pattern, Business katmanını mock'layarak test etme
- [ ] **Gün 46:** Ana projenin kritik iş kurallarına eksiksiz Unit Test yazımı
- [ ] **Gün 47:** Integration Test mantığı (`WebApplicationFactory` giriş)
- [ ] **Gün 48:** Hafta 8 Tekrarı + Modül 3 Genel Mülakat Provası

---

## Modül 4: Üretim Kalitesi, Kurumsal Araçlar & AI Çağı (Hafta 9–12)

### Hafta 9: Loglama & Docker
- [ ] **Gün 49:** Yapılandırılmış Loglama (**Serilog** — Console/File/Seq veya DB sink)
- [ ] **Gün 50:** Docker temelleri (Image, Container, Volume, Network)
- [ ] **Gün 51:** API için Multi-Stage `Dockerfile` yazma
- [ ] **Gün 52:** **`docker-compose.yml`** ile API + MS SQL Server'ı tek komutla ayağa kaldırma
- [ ] **Gün 53:** Health Checks & ortam değişkenleri yönetimi
- [ ] **Gün 54:** Hafta 9 Tekrarı

### Hafta 10: Caching (Redis) & Asenkron Kuyruk (RabbitMQ)
- [ ] **Gün 55:** In-Memory Cache vs **Redis** (Docker üzerinde Redis kurulumu)
- [ ] **Gün 56:** Cache-Aside pattern, TTL ve Cache Invalidation (bayat veri sorunu)
- [ ] **Gün 57:** `BackgroundService` / `IHostedService` ile arka plan işleri
- [ ] **Gün 58:** **RabbitMQ** (Exchange, Queue, Publisher/Consumer) ile asenkron mesajlaşma
- [ ] **Gün 59:** Outbox Pattern kavramı & mesaj kaybını önleme mantığı
- [ ] **Gün 60:** Hafta 10 Tekrarı + Sistem Tasarımı Soruları

### Hafta 11: Tasarım Desenleri & CI/CD
- [ ] **Gün 61:** Strategy & Factory Pattern (gerçek iş kuralı üzerinde `if-else` yığınından kurtulma)
- [ ] **Gün 62:** Decorator / Adapter / Result Pattern (kurumsal kod kalitesi)
- [ ] **Gün 63:** **GitHub Actions** ile otomatik `dotnet build` ve `dotnet test` CI pipeline kurma
- [ ] **Gün 64:** Kod kalitesi & static analysis (Compiler warnings, Nullable reference types)
- [ ] **Gün 65:** Ana projeye tüm modülleri temizce bağlama
- [ ] **Gün 66:** Hafta 11 Tekrarı

### Hafta 12: Kurumsal AI Entegrasyonu & AI Kod Denetimi
- [ ] **Gün 67:** .NET içinden LLM API bağlantısı & Structured JSON Output alma
- [ ] **Gün 68:** **RAG (Retrieval-Augmented Generation)** mantığı (Embedding & vektör benzerliği)
- [ ] **Gün 69:** Ana projeye akıllı asistan/arama modülü ekleme (ör. doküman veya sipariş özetleme)
- [ ] **Gün 70:** **AI Kod Denetimi Pratiği:** AI'nın ürettiği sorunlu C#/SQL kodlarında N+1, SQL Injection, Memory Leak ve Scoped/Singleton hatalarını bulma
- [ ] **Gün 71:** AI çıktıları için test & doğrulama (guardrails)
- [ ] **Gün 72:** Hafta 12 Tekrarı + Modül 4 Genel Mülakat Provası

---

## Modül 5: Bilgisayar Mühendisliği, Vitrin Proje & Mülakat (Hafta 13–16)

### Hafta 13: Vitrin Projenin Cilalanması
- [ ] **Gün 73–75:** Ana projenin son eksiklerinin tamamlanması, Swagger/OpenAPI dokümantasyonu
- [ ] **Gün 76–77:** Mimari diyagram (katmanlar + DB + Redis + RabbitMQ), profesyonel `README.md`
- [ ] **Gün 78:** Projeyi baştan sona sıfır ortamda `docker-compose up` ile test etme

### Hafta 14: Bilgisayar Mühendisliği Temel Tekrarı & System Design
- [ ] **Gün 79:** İşletim Sistemleri (Process vs Thread, Context Switch, Mutex/Semaphore)
- [ ] **Gün 80:** Ağ Temelleri (TCP vs UDP, HTTP/HTTPS, TLS Handshake, DNS)
- [ ] **Gün 81:** System Design Giriş (Load Balancer, Rate Limiting, Vertical vs Horizontal Scaling)
- [ ] **Gün 82:** Veritabanı Ölçekleme (Read Replica, Sharding, Partitioning kavramları)
- [ ] **Gün 83–84:** Tam Kapsamlı Sözlü Mock Mülakat 1 & Eksik Kapatma

### Hafta 15: Live Coding, CV & LinkedIn
- [ ] **Gün 85–86:** Live Coding Pratiği (Temiz kod + C# + SQL senaryo çözümü)
- [ ] **Gün 87–88:** ATS uyumlu CV hazırlama & GitHub profil vitrini
- [ ] **Gün 89–90:** LinkedIn profil optimizasyonu & hedef şirket listesi çıkarma

### Hafta 16: Aktif Başvuru & Mülakat Döngüsü
- [ ] **Gün 91–96:** LinkedIn, Kariyer.net, Techcareer, Coderspace ve banka/holding yetenek programlarına planlı başvurular + her mülakat sonrası geri bildirim analizi

---

## Günlük İlerleme Notlarım
*(Her günün sonunda öğrendiğin 1-2 kritik noktayı ve takıldığın yeri buraya ekleyeceğiz.)*
