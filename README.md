# FinanceTrackerApi

Kişisel gelir ve giderleri takip etmek için geliştirilen **ASP.NET Core Web API** projesi. 1 haftalık yoğun C# Backend geliştirme sprinti kapsamında sıfırdan, adım adım inşa edilmektedir.

## Kullanılan Teknolojiler

* **Dil & Framework:** C#, ASP.NET Core Web API (.NET)
* **Dokümantasyon & Test:** Swagger / OpenAPI
* **Validasyon:** System.ComponentModel.DataAnnotations
* **Planlanan:** Entity Framework Core, SQLite / SQL Server, Dependency Injection, JWT Authentication

## Mevcut API Endpoint'leri

| HTTP Metodu | Endpoint | Açıklama | Durum Kodları |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/transactions` | Tüm gelir/gider kayıtlarını listeler | `200 OK` |
| `GET` | `/api/transactions/{id}` | Belirtilen ID'ye sahip kaydı getirir | `200 OK`, `404 Not Found` |
| `POST` | `/api/transactions` | Yeni gelir/gider kaydı oluşturur | `201 Created`, `400 Bad Request` |
| `PUT` | `/api/transactions/{id}` | Mevcut kaydı günceller | `204 No Content`, `400`, `404` |
| `DELETE` | `/api/transactions/{id}` | Kaydı siler | `200 OK` / `204 No Content`, `404` |

## 1 Haftalık Gelişim Günlüğü (28 Kasım – 4 Aralık)

* [x] **1. Gün (28 Kasım):** Proje kurulumu, bellek içi (`List<T>`) veri yapısı ile temel CRUD endpoint'leri ve Swagger testleri.
* [x] **2. Gün (29 Kasım):** `CreateTransactionDto` ve `UpdateTransactionDto` sınıflarına geçiş, Data Annotations ile API kapısında validasyon ve standart HTTP durum kodları.
* [ ] **3. Gün (30 Kasım):** Entity Framework Core entegrasyonu, `AppDbContext` kurulumu ve ilk Migration ile kalıcı veri tabanına geçiş.
* [ ] **4. Gün (1 Aralık):** `Category` tablosu ile 1-N ilişki kurulumu, LINQ ile tarih/kategori filtreleme ve `AsNoTracking()` optimizasyonu.
* [ ] **5. Gün (2 Aralık):** İş mantığının `TransactionService` katmanına taşınması ve `ITransactionService` ile Dependency Injection (`AddScoped`).
* [ ] **6. Gün (3 Aralık):** Global Exception Handling Middleware eklenmesi ve JWT tabanlı kimlik doğrulama (`[Authorize]`).
* [ ] **7. Gün (4 Aralık):** Aylık toplam gelir, gider ve kalan bakiye hesaplayan `/api/summary` endpoint'i ve final düzenlemeler.

## Kurulum ve Çalıştırma

Projeyi yerel ortamında çalıştırmak için:

```bash
git clone [https://github.com/efdalgzbyk/FinanceTrackerApi.git](https://github.com/efdalgzbyk/FinanceTrackerApi.git)
cd FinanceTrackerApi
dotnet restore
dotnet run
