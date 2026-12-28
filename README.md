# Music Player H

پخش‌کنندهٔ فایل‌های صوتی و ویدیویی برای ویندوز با C#، WPF و LibVLCSharp. پخش محلی مستقل از TrafficWatch است؛ اتصال به آن برای نمایش وضعیت پخش اختیاری است.

این برنامه عضو [H Suite](https://github.com/hamerstandr/TrafficWatch/blob/master/HSuite/README.md) است. [نصب‌کننده و نتایج آزمون ویندوز](https://github.com/hamerstandr/TrafficWatch/actions/workflows/h-suite.yml) در مخزن مرکزی قرار دارد. برای ساخت مستقل از Windows و SDK نسخهٔ ۱۰ دات‌نت استفاده کنید. کتابخانه‌های مشترک در پوشهٔ `HSuite` همراه پروژه هستند.

تغییر رنگ در H.Center به پنجره‌های متصل به H.UI منتقل می‌شود. کلید **Local companion status** در تنظیمات TrafficWatch هم ارسال آمار محدود و هم پذیرش فرمان‌های محلی از پردازه‌های همین حساب ویندوز را فعال می‌کند. در حالت پیش‌فرض هر دو خاموش‌اند. این کلید به وب‌سرور عمومی نیاز ندارد.

## صدا و پخش روی گوشی

در پنجرهٔ اصلی روی **Equalizer · Mobile** بزنید. ده باند اکولایزر از ۶۰ هرتز تا ۱۶ کیلوهرتز تنظیم می‌شوند. نوار زیر تصویر قلهٔ صدای فایل را برای قالب‌های سازگار با NAudio نشان می‌دهد. طیف فرکانسی در مرورگر گوشی نمایش داده می‌شود.

برای پخش خصوصی، ابتدا [راهنمای HTTPS](https://github.com/hamerstandr/TrafficWatch/blob/master/HSuite/README.md) را بخوانید. یک فایل صوتی محلی را انتخاب کنید و Share را بزنید. این نشست فقط همان فایل را برای یک مرورگر به مدت حداکثر ۳۰ دقیقه در دسترس می‌گذارد. برای تغییر آهنگ اشتراک را متوقف و دوباره شروع کنید. هنگام اجرای نسخهٔ مستقل، ASP.NET Core Runtime 10 نیز لازم است.

## برنامه‌های مرتبط با TrafficWatch

| پروژه | اطلاعات قابل نمایش در نسخهٔ سورس |
| --- | --- |
| [TrafficWatch](https://github.com/hamerstandr/TrafficWatch) | دریافت وضعیت محلی و نمایش آن در تنظیمات و راهنمای شناور پنجرهٔ اصلی |
| [Music Player H](https://github.com/hamerstandr/music-player-H) | درصد پیشرفت پخش |
| [DownloadManagerH](https://github.com/hamerstandr/DownloadManagerH) | تعداد کل موارد فهرست دانلود |
| [ToDoHWork2](https://github.com/hamerstandr/ToDoHWork2) | تعداد دفترهای باز |

در نسخهٔ جدید TrafficWatch از تنظیمات، زبانهٔ **Dashboard Server**، گزینهٔ **Local companion status** را فعال کنید. برنامه‌های موردنظر را با همان حساب ویندوز اجرا کنید. پس از چند ثانیه، وضعیت زیر همان گزینه دیده می‌شود. آخرین نمونه پس از ۱۶ ثانیه بدون دریافت داده کنار گذاشته می‌شود. برای قطع ارتباط، تیک را بردارید.

اشتراک وضعیت پیش‌فرض خاموش است. این مسیر فقط شناسهٔ برنامه و یک عدد را از راه Named Pipe محلی می‌فرستد. عنوان آهنگ، مسیر فایل، لینک دانلود و متن کارها ارسال نمی‌شوند. وب‌سرور و پورت ۹۰۹۰ برای این قابلیت لازم نیستند. فرایندهای دیگر با همان حساب ویندوز می‌توانند وضعیت شبیه‌سازی‌شده ارسال کنند. این فهرست بر اساس پیاده‌سازی سورس است و آزمون یکپارچهٔ ویندوز هنوز انجام نشده است.

## امکانات

- افزودن فایل‌ها و پوشه به فهرست پخش و حرکت بین ترک‌ها.
- پخش، مکث و توقف، تغییر موقعیت پخش و تنظیم صدا.
- نمایش ویدیو در پنجرهٔ برنامه.
- ترجمه‌های رابط برای فارسی، عربی و انگلیسی.
- ارتباط اختیاری با TrafficWatch از طریق Named Pipe محلی؛ فقط درصد پخش ارسال می‌شود. برای پخش یک مورد روی آن دوبار کلیک کنید.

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
