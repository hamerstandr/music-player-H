# Music Player H — راهنمای نسخهٔ مستقل ۲.۰.۰

این صفحه دربارهٔ **سورس مستقل ۲.۰.۰** است. نسخهٔ جدید ۲.۲.۰ و فهرست آزمون‌های واقعی فیلم، زیرنویس فارسی و کدک‌ها در [مخزن مرکزی H Suite](https://github.com/hamerstandr/H-Suite/tree/8ff8218/apps/music-player-H/MusicPlayerH) قرار دارد. برای مقایسهٔ دقیق نسخه‌ها به [README ریشه](../README.md) مراجعه کنید.

## راه‌اندازی ویندوز

SDK دات‌نت ۱۰، Windows و (برای اجرای framework-dependent) Windows Desktop Runtime و ASP.NET Core Runtime 10. از ریشهٔ مخزن:

```powershell
dotnet build MusicPlayerH/MusicPlayerH.csproj -c Release
dotnet run --project MusicPlayerH/MusicPlayerH.csproj
.\HSuite\Test.ps1
```

- فایل‌ها یا یک پوشه را انتخاب کنید. فهرست پخش و کنترل پخش/مکث/توقف، قبلی/بعدی، زمان و صدا در پنجره قرار دارند.
- در استودیو اکولایزر ۱۰ باند قابل تنظیم است. اشتراک فایل انتخاب‌شده نیازمند جفت‌سازی است و نشست ۳۰ دقیقه‌ای دارد. تنها پسوندهای صوتی با نوع محتوای پشتیبانی‌شده در آن مسیر پذیرفته می‌شوند؛ مبدل عمومی کدک نیست.
- برای تغییر زبان از منوی زبان استفاده کنید. در نسخهٔ مستقل جهت و ترجمهٔ همهٔ اجزای رابط هنوز آزمون کامل نشده است.

## اجزای برنامه

| فایل | نقش |
| --- | --- |
| [MainWindow.xaml](MainWindow.xaml) | پنجرهٔ اصلی WPF |
| [src/MainViewModel.cs](src/MainViewModel.cs) | صف و پخش با LibVLCSharp |
| [Studio.cs](Studio.cs) | اکولایزر و اشتراک خصوصی |
| [AudioEndpoint.cs](AudioEndpoint.cs) | مسیر محدود فایل و جفت‌سازی |
| [src/TrafficWatchPluginClient.cs](src/TrafficWatchPluginClient.cs) | گزارش وضعیت اختیاری |
| [HSuite/H.Core/Bus.cs](../HSuite/H.Core/Bus.cs) | پروتکل فرمان قدیمی محلی v1 |
| [HSuite/Test.ps1](../HSuite/Test.ps1) | آزمون فرمان‌ها، ظاهر مشترک، رد درخواست نامعتبر، جفت‌سازی، بازهٔ فایل |

## اتصال به TrafficWatch

ارتباط اختیاری به‌صورت پیش‌فرض خاموش است. وضعیت قدیمی `CompanionStatus` با شناسهٔ `music-player` و یک مقدار عددی درصد پخش ارسال می‌شود. در Named Pipe وضعیت محتوای رسانه، عنوان و مسیر فایل ارسال نمی‌شوند. کانال فرمان قدیمی v1 از پیام‌های یک‌بایتی محدودهٔ ۱ تا ۴ (پخش/مکث، بعدی، قبلی، توقف) برای رسانه و ۵ تا ۶ برای صف دانلود استفاده می‌کند. قرارداد این نسخه را با پروتکل جدید H Suite یکسان فرض نکنید.

نمونهٔ توسعه‌دهنده برای کتابخانهٔ `H.Core` در نسخهٔ مستقل (بدون فعال‌کردن سرویس یا ارسال داده):

```csharp
using H.Core;
bool supported = Bus.Valid(music: true, (byte)ActionCode.Toggle);
```

بستهٔ توسعه‌دهندهٔ `HSuite.MusicPlayerH.Protocol.V1` مربوط به همین قرارداد قدیمی است، نه نصب‌کنندهٔ WPF و نه API نسل جدید ۲.۲.۰. در صورت وجود نسخهٔ منتشرشده، از بخش [Packages حساب](https://github.com/hamerstandr?tab=packages) استفاده کنید؛ دسترسی تابع تنظیمات Package است.

## عیب‌یابی

- اجرا نشدن: نسخهٔ SDK/Runtime و خروجی Actions را بررسی کنید.
- مشکل تصویر: `VideoView` و وابستگی‌های LibVLCSharp را بررسی کنید. پسوند فایل به تنهایی تضمین پخش نیست.
- ارتباط قطع: برای پخش محلی نیازی به TrafficWatch نیست. اجازهٔ همراه محلی فقط با تصمیم کاربر فعال شود.
- برای نسل جدید زیرنویس فارسی و کنترل‌های توسعه‌یافتهٔ پخش، به سورس ۲.۲.۰ در H Suite مراجعه کنید.

## 📝 مجوز
این پروژه برای اهداف آموزشی و تجاری قابل استفاده است.

## 🤝 مشارکت
از ایده‌ها و پیشنهادات شما استقبال می‌کنیم!

**توسعه یافته با ❤️ توسط تیم Music Player H**
