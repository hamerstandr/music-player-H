# Music Player H

پخش‌کنندهٔ فایل‌های صوتی و ویدیویی برای ویندوز با C#، WPF و LibVLCSharp. پخش محلی مستقل از TrafficWatch است؛ اتصال به آن برای نمایش وضعیت پخش اختیاری است.

## امکانات

- افزودن فایل‌ها و پوشه به فهرست پخش و حرکت بین ترک‌ها.
- پخش، مکث و توقف، تغییر موقعیت پخش و تنظیم صدا.
- نمایش ویدیو در پنجرهٔ برنامه.
- ترجمه‌های رابط برای فارسی، عربی و انگلیسی.
- ارتباط اختیاری با TrafficWatch از طریق Named Pipe محلی؛ وضعیت ترک می‌تواند در زمان اتصال برای TrafficWatch ارسال شود.

## ساخت و اجرا

روی **Windows**، نسخهٔ **.NET 10 SDK** را نصب کنید. از ریشهٔ مخزن:

```powershell
dotnet restore .\MusicPlayerH\MusicPlayerH.csproj
dotnet build .\MusicPlayerH\MusicPlayerH.csproj
dotnet run --project .\MusicPlayerH\MusicPlayerH.csproj
```

در Visual Studio می‌توانید [MusicPlayerH.sln](MusicPlayerH.sln) را باز کنید و پروژهٔ WPF را اجرا کنید. وابستگی‌های پخش بومی VLC برای ویندوز در [فایل پروژه](MusicPlayerH/MusicPlayerH.csproj) به‌صورت بستهٔ NuGet تعریف شده‌اند.

## مستندات

- [راهنمای فارسی و عیب‌یابی](MusicPlayerH/README.fa.md)
- [پروتکل و اجزای پروژه](MusicPlayerH/README.md)
- [منطق فهرست و پخش](MusicPlayerH/src/MainViewModel.cs)

توسعه: تیم Music Player H.

## آزمون پخش محلی

ابتدا بدون اجرای TrafficWatch یک فایل صوتی و یک ویدیوی محلی به فهرست بیفزایید. مکث و ادامه، جابه‌جایی روی نوار زمان و رفتن به فایل بعدی را امتحان کنید. اگر ویدیو صدا دارد ولی تصویر ندارد، اتصال `VideoView` را در [پنجرهٔ اصلی](MusicPlayerH/MainWindow.xaml.cs) بررسی کنید. برای مشکل ارسال وضعیت پخش، از [کلاینت TrafficWatch](MusicPlayerH/src/TrafficWatchPluginClient.cs) شروع کنید.
