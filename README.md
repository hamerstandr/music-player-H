# Music Player H | پخش‌کنندهٔ موسیقی و فیلم

## تغییرات نسخهٔ یکپارچه (۱۰ دی ۱۴۰۵)

رابط شیشه‌ای روشن و تیره، پنجرهٔ کامل/فشرده با Ctrl+M، هماهنگی با مدیر دانلود، پخش فایل محلی و اشتراک مجاز رسانهٔ گوشی از مسیر H Studio در شاخهٔ مرکزی توسعه یافته‌اند. آزمون دستگاه واقعی هنوز جداگانه انجام می‌شود؛ تگ مستقل تاریخی تغییری ندارد. [وضعیت نسخه‌ها و مستندات](https://github.com/hamerstandr/H-Suite/blob/c3bc78c12994cac5cf9748f0b9b67c75283a4a06/docs/PRODUCT-STATUS.fa.md).


پخش‌کنندهٔ محلی ویندوز با C#، WPF، .NET 10 و یک موتور LibVLCSharp. عضو مجموعهٔ [H Suite](https://github.com/hamerstandr/H-Suite) است و برای پخش محلی به سرویس شبکه نیاز ندارد.

> **نسخهٔ یکپارچه و به‌روزرسانی‌ها:** توسعهٔ جاری این برنامه در [شاخهٔ اصلی H Suite](https://github.com/hamerstandr/H-Suite/tree/main/apps/music-player-H/MusicPlayerH) ادامه دارد. برای آخرین نسخهٔ مجموعه، [انتشارهای مرکزی H Suite](https://github.com/hamerstandr/H-Suite/releases) را دنبال کنید. [انتشار مستقل v2.0.0-source-preview.1](https://github.com/hamerstandr/music-player-H/releases/tag/v2.0.0-source-preview.1) و [بستهٔ توسعه‌دهندهٔ 2.0.0-preview.1](https://github.com/hamerstandr/music-player-H/pkgs/nuget/HSuite.MusicPlayerH.Protocol.V1) با محتوای قبلی حفظ می‌شوند و جایگزین نصب‌کنندهٔ معتبر ویندوز نیستند.

## انتخاب نسخه

| نسخه | منبع و وضعیت |
| --- | --- |
| نسخهٔ مستقل ۲.۰.۰ | همین مخزن؛ سورس تاریخی مستقل با معماری TrafficWatch قدیمی و کتابخانه‌های مشترک در `HSuite/`. |
| نسل جدید ۲.۲.۰ | [سورس یکپارچهٔ H Suite در کامیت 8ff8218](https://github.com/hamerstandr/H-Suite/tree/8ff8218/apps/music-player-H/MusicPlayerH). تغییرات جدید در آنجا منتشر و آزموده شده‌اند؛ هنوز نباید آن‌ها را قابلیت سورس مستقل حاضر دانست. |

برای ادامهٔ توسعه و نصب نسخهٔ تازه، مسیر اصلی [H Suite](https://github.com/hamerstandr/H-Suite) است. [Releases این مخزن](https://github.com/hamerstandr/music-player-H/releases) برای نسخه‌های مشخص سورس مستقل و [Actions](https://github.com/hamerstandr/music-player-H/actions) برای نتایج ساخت و آزمون توسعه‌دهندگان است؛ خروجی CI به معنی نصب‌کنندهٔ امضاشدهٔ عمومی نیست. بستهٔ NuGet توسعه‌دهنده نیز صرفاً پروتکل قدیمی محلی را ارائه می‌کند، نه خود پخش‌کننده.

## تصاویر محیط نسخهٔ یکپارچهٔ ۲.۲.۰

این تصاویر از کنترل‌های واقعی WPF در [نسخهٔ یکپارچهٔ H Suite در کامیت 4e8706fc](https://github.com/hamerstandr/H-Suite/commit/4e8706fc4a4173dac96b1ba68827c1c5a626b4d8)، با صف موسیقی مصنوعی در [آزمون تصویری ویندوز](https://github.com/hamerstandr/H-Suite/actions/runs/52500021182) گرفته شده‌اند؛ نه از سورس مستقل ۲.۰.۰ و نه از حساب کاربر یا پخش زنده. فقط وارونگی افقی خروجی RTL اصلاح شده است.

![نمای بزرگ پخش‌کنندهٔ موسیقی](https://raw.githubusercontent.com/hamerstandr/H-Suite/42b7bc0ce5b3c37e6703ba1ebd8966858289d3f7/docs/screenshots/music-wide.png)

![نمای فشردهٔ پخش‌کنندهٔ موسیقی](https://raw.githubusercontent.com/hamerstandr/H-Suite/42b7bc0ce5b3c37e6703ba1ebd8966858289d3f7/docs/screenshots/music-compact.png)

## امکانات سورس مستقل ۲.۰.۰

- افزودن فایل و پوشه، فهرست پخش، پخش/مکث/توقف، تغییر موقعیت و صدا، بعدی/قبلی، حذف ترک.
- نمایش فیلم در پنجره و رابط فارسی، عربی و انگلیسی.
- انتخاب فایل‌های رایج صوتی MP3، WAV، FLAC، AAC، OGG، WMA و تصویری MP4، AVI، MKV، MOV، WMV، FLV، WebM. فهرست پسوندها تضمین پشتیبانی از همهٔ کدک‌ها یا DRM نیست.
- استودیو با اکولایزر ۱۰ باند و اشتراک خصوصی یک فایل صوتی انتخاب‌شده برای حداکثر ۳۰ دقیقه. پخش محلی مستقل از TrafficWatch است.

## امکانات جدید فقط در H Suite ۲.۲.۰

- طراحی شیشه‌ای، رابط واکنش‌گرا، آیکن چنداندازه‌ای و کنترل پخش/مکث، توقف، قبلی/بعدی در پیش‌نمایش تسک‌بار.
- تکرار فهرست یا یک ترک، جست‌وجوی زمان در مکث، صف بدون تکرار، واگذاری امن فایل تکمیل‌شدهٔ دانلود با تأیید کاربر و بدون پخش خودکار.
- انتخاب زیرنویس فارسی UTF-8 SRT و خاموش/روشن‌کردن ترک زیرنویس؛ بدون جست‌وجو یا دانلود خارجی.
- آزمون واقعی نسل جدید روی ۱۰ فایل سکوت (MP3، WAV، FLAC، AAC، AIFF، M4A، MP2، OGG Vorbis، Opus، WMA) و ۵ فیلم مصنوعی (H.264/MP4، HEVC/MKV، VP8/WebM، VP9/WebM، AV1/MKV) و مشاهدهٔ زیرنویس فارسی در فریم VLC. این نتیجه مربوط به سورس یکپارچه است نه بیلد مستقل ۲.۰.۰. همهٔ پروفایل‌ها، DRM، کلیک فیزیکی تسک‌بار و پخش Android تأیید نشده‌اند.

## انتشار سورس و بستهٔ توسعه‌دهنده

- [نسخهٔ مستقل سورس ۲.۰.۰ — پیش‌انتشار](https://github.com/hamerstandr/music-player-H/releases/tag/v2.0.0-source-preview.1): شامل ZIP/TAR سورسِ ۳۳ فایل تطبیق‌داده‌شده با کامیت `7befa91`، بدون خروجی اجرایی و بدون فایل‌های تولیدی قدیمی IDE و بیلد.
- بستهٔ کتابخانهٔ توسعه‌دهنده `HSuite.MusicPlayerH.Protocol.V1` نسخهٔ `2.0.0-preview.1` در GitHub Packages منتشر شد؛ [Packages حساب](https://github.com/hamerstandr?tab=packages). این کتابخانهٔ پروتکل قدیمی است، نه پخش‌کنندهٔ قابل نصب. سطح دسترسی بسته تابع تنظیمات GitHub Packages است.
- SHA-256 بسته: `3767FE0188CCA73A3343FB59DF4FC4693B7FDE7C23469C12AA6A200C3919BB0C`. [اجرای CI تأییدشده](https://github.com/hamerstandr/music-player-H/actions/runs/52459339180): ساخت نسخهٔ مستقل، آزمون پروتکل و AudioEndpoint، صحت آرشیو، انتشار بسته و بازیابی آن از رجیستری به همراه اجرای مصرف‌کنندهٔ آزمایشی موفق بود.

## ساخت و اجرا روی Windows

SDK .NET 10 و Windows را آماده کنید. برای اجرای مستقل framework-dependent، Windows Desktop Runtime و ASP.NET Core Runtime 10 نیز لازم‌اند؛ SDK آن‌ها را فراهم می‌کند.

```powershell
dotnet restore .\MusicPlayerH\MusicPlayerH.csproj
dotnet build .\MusicPlayerH\MusicPlayerH.csproj -c Release
dotnet run --project .\MusicPlayerH\MusicPlayerH.csproj
.\HSuite\Test.ps1
```

یا [MusicPlayerH.sln](MusicPlayerH.sln) را در Visual Studio باز کنید. اجرای آزمون از مسیر `HSuite/Test.ps1` منطق فرمان‌ها، ظاهر مشترک و جفت‌سازی/بازهٔ فایل/محدودیت ارتباط محلی را بررسی می‌کند؛ آزمون پخش واقعی نسخهٔ مستقل در این اقدام انجام نشده است. نتایج CI را از [Actions](https://github.com/hamerstandr/music-player-H/actions/workflows/h-suite.yml) بررسی کنید.

## هماهنگی و حریم خصوصی

در نسخهٔ مستقل، فعال‌سازی اختیاری **Local companion status** در TrafficWatch برای اعلان وضعیت، فقط شناسهٔ برنامه و درصد پخش را از Named Pipe همان حساب ویندوز می‌فرستد؛ عنوان، مسیر و محتوای رسانه ارسال نمی‌شوند. این مسیر پیش‌فرض خاموش است و وب‌سرور عمومی لازم ندارد. برنامه‌های دیگر در همان حساب ممکن است پیام شبیه‌سازی‌شده ارسال کنند. پروتکل فرمان قدیمی `HSuite.Media.v1` تنها فرمان‌های مشخص دارد و با پروتکل H Suite جدید یکسان نیست.

در استودیو، اشتراک فقط برای فایل انتخاب‌شده و یک نشست محدود است. قبل از استفادهٔ شبکه، تنظیم HTTPS و جفت‌سازی را در [راهنمای مرکزی](https://github.com/hamerstandr/H-Suite/blob/main/HSuite/README.md) بررسی کنید. برای پخش آهنگ دیگری اشتراک را متوقف و دوباره آغاز کنید.

## مستندات و پروژه‌های مرتبط

- [راهنمای فارسی](MusicPlayerH/README.fa.md)
- [معماری و پروتکل قدیمی](MusicPlayerH/README.md)
- [منطق پخش](MusicPlayerH/src/MainViewModel.cs)
- [TrafficWatch](https://github.com/hamerstandr/TrafficWatch) · [DownloadManagerH](https://github.com/hamerstandr/DownloadManagerH) · [ToDoHWork2](https://github.com/hamerstandr/ToDoHWork2)

توسعه: تیم Music Player H.
