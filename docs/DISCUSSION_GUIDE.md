# دليل المناقشة – المرحلة الثالثة (CS312)

## الفكرة في جملة
AeroBook صار له **سيرفر**. كل نسخة من البرنامج تتصل فيه بـ TCP. لما أحد يحجز مقعد، السيرفر يتأكد إن المقعد فاضي (داخل `lock`)، وبعدها يبلّغ **كل** العملاء، فيصير المقعد أحمر عندهم فوراً.
وكل الشغل الثقيل (الاتصال، انتظار رد السيرفر، التصدير، اختبار الضغط) يشتغل في الخلفية، فالواجهة ما تتجمد أبداً.

## الملفات المهمة
| الملف | وش فيه |
|---|---|
| `Shared/Protocol.cs` | شكل الرسائل: سطر واحد لكل رسالة، والأجزاء مفصولة بـ `\|`، مثل `BOOK\|7\|MS120\|2\|2\|Aziz` |
| `AeroBook.Server/Core/AeroServer.cs` | السيرفر: `TcpListener`، و Task لكل عميل، و `lock` على المقاعد |
| `AeroBook.Server/Core/StressTest.cs` | عملاء وهميين (Bots) يحجزون في نفس اللحظة |
| `AeroBook.Server/ServerForm.cs` | واجهة السيرفر، وفيها `InvokeRequired` / `BeginInvoke` |
| `WinFormsApp2/Net/AeroClient.cs` | العميل: Thread للاستقبال، Heartbeat، إعادة اتصال، Request/Response |
| `WinFormsApp2/Form1.Network.cs` | ربط الشبكة بالبرنامج: المقاعد المباشرة، وتأكيد الحجز من السيرفر |
| `WinFormsApp2/LiveServerForm.cs` | نافذة Live server: اتصال وشات ومين متصل |
| `WinFormsApp2/Net/BoardingPassExporter.cs` | التصدير في الخلفية: `Task.Run` + `Parallel.ForEach` + Progress + Cancel |

## أسئلة متوقعة وإجاباتها

**1. وش الفرق بين Thread و Task؟**
الـ `Thread` خيط حقيقي نسويه بأنفسنا. استخدمناه في `AeroClient.ReceiveLoop` لأنه يقعد طول الوقت يقرأ من الشبكة.
الـ `Task` شغلة تشتغل على الـ Thread Pool. استخدمناها لكل عميل في السيرفر، وللتصدير، ولاختبار الضغط.

**2. ليش الواجهة ما تتجمد؟**
لأننا نستخدم `await` مع العمليات الطويلة. الـ UI Thread يرجع يرسم الشاشة ويستقبل الضغطات، ولما العملية تخلص يكمّل الكود اللي بعد `await`.
مثال: `ConfirmBookingAsync` تنتظر رد السيرفر بـ `await net.BookAsync(...)`.

**3. كيف تحدّثون الواجهة من Thread ثاني؟**
- **في السيرفر:** `RunOnUi` تشيك `InvokeRequired`، وإذا كانت true تستخدم `BeginInvoke` عشان التعديل يصير على الـ UI Thread.
- **في العميل:** `AeroClient` يحفظ الـ `SynchronizationContext` حق الـ UI لما ينسوى، وكل الأحداث تنرسل عن طريق `Post`.
- **الـ `Progress<T>`:** ينسوى على الـ UI Thread، فالـ lambda حقته تشتغل عليه تلقائياً.

**4. وش يصير لو عميلين حجزوا نفس المقعد في نفس اللحظة؟**
في `AeroServer.HandleBook` الفحص والحجز يصيرون داخل `lock (seatsLock)`، فما يدخل إلا Thread واحد في كل مرة. الأول يفوز، والثاني يوصله `RESULT|FAIL`.
اختبار الضغط يثبت هذا: النتيجة دايماً `0 double bookings`.

**5. ليش في `SemaphoreSlim` وليش مو `lock`؟**
لأن الكتابة على الشبكة `await WriteLineAsync`، والـ `lock` ما ينفع يكون حوله `await`. الـ `SemaphoreSlim(1,1)` يسمح لكاتب واحد بس، ويشتغل مع `await`.

**6. كيف يعرف البرنامج إن الاتصال انقطع؟**
- **لو السيرفر قفل:** `ReadLine` يرجع `null` أو يرمي `IOException`.
- **لو الشبكة ماتت بدون ما تقفل:** العميل يرسل `PING` كل 5 ثواني. إذا مر 15 ثانية بدون أي رسالة من السيرفر، يقفل الـ socket بنفسه ويبدأ `ReconnectLoopAsync`، ويعيد المحاولة بعد 2 ثم 4 ثم 8 ثم 10 ثواني.
- **السيرفر بعد:** عنده `WatchdogLoopAsync` يقفل أي عميل سكت أكثر من 15 ثانية.

**7. كيف يتعامل السيرفر مع أكثر من عميل؟**
`AcceptLoopAsync` تستقبل العملاء، ولكل عميل تشغّل `Task.Run(() => session.RunAsync(token))`. كل عميل يُقرأ في Task لحاله، فما أحد ينتظر أحد.

**8. كيف يوصل رد السيرفر للطلب الصح؟**
كل طلب له رقم (`reqId`). العميل يحفظ `TaskCompletionSource` في `ConcurrentDictionary`، ولما يوصل `RESULT|reqId|...` يكمّل الـ Task حق هذا الرقم بالذات. وفيه Timeout خمس ثواني.

**9. وش يصير في الـ Cancel؟**
`CancellationTokenSource.Cancel()` يخلي الـ token يتغير، و `Parallel.ForEach` أو `Task.Delay` يرمون `OperationCanceledException`، ونمسكها ونعرض "Cancelled. 8 of 24 saved".

**10. وش يصير لو السيرفر مو شغال؟**
`ConnectAsync` ترمي `SocketException (ConnectionRefused)`، ونعرض رسالة واضحة: "the server is not running". والبرنامج يكمل يشتغل Offline عادي.

## تعديلات بسيطة ممكن يطلبونها منكم
| الطلب | وين تعدل |
|---|---|
| غيّر البورت الافتراضي | `Protocol.DefaultPort`، و `txtPort` في `LiveServerForm`، و `numPort` في `ServerForm` |
| خلّ الـ Heartbeat كل 3 ثواني | `Protocol.HeartbeatSeconds = 3` |
| السيرفر يرد على أمر جديد مثل `TIME` | أضف `else if (cmd == "TIME") s.Send("TIME\|" + DateTime.Now)` في `AeroServer.Handle`، وأضف `case` في `AeroClient.Dispatch` |
| خلّ التصدير أبطأ أو أسرع | `Thread.Sleep(150)` في `BoardingPassExporter` |
| غيّر عدد الـ Bots الافتراضي | `numBots` في الـ Designer حق `ServerForm` |
| امنع الشات الفاضي أو الطويل | `SendChatAsync` في `LiveServerForm`، أو `Handle` في السيرفر |

## سيناريو العرض
شوف قسم **Demo** في `README.md`. جربوه قبل المناقشة على جهازين لو تقدرون، واتصلوا من الجهاز الثاني بعنوان الـ LAN اللي يظهر في نافذة السيرفر.
