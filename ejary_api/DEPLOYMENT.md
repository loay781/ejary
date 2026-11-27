# نشر Ejary API على MonsterASP.NET

هذا المشروع يستهدف .NET 8 وSQL Server، وهو مناسب للاستضافة المجانية التي تدعم ASP.NET Core وMSSQL.

## 1. إنشاء الموقع وقاعدة البيانات

أنشئ حسابًا في MonsterASP.NET، ثم أنشئ Website يعمل على .NET 8 وأنشئ قاعدة MSSQL واحدة. انسخ connection string من لوحة التحكم.

## 2. إعداد متغيرات البيئة

في إعدادات الموقع، أضف المتغيرات التالية، أو عدّل `appsettings.json` مؤقتًا للتجربة المحلية فقط:

```text
ConnectionStrings__DefaultConnection=YOUR_MSSQL_CONNECTION_STRING
Jwt__Key=ضع_مفتاحًا_سريًا_طويلًا_مختلفًا_عن_المثال
Jwt__Issuer=EjaryApi
Jwt__Audience=EjaryApiClients
Jwt__ExpiresMinutes=120
```

لا ترفع كلمة مرور قاعدة البيانات أو مفتاح JWT الحقيقي إلى GitHub.

## 3. النشر

يمكن النشر من GitHub عبر لوحة الاستضافة، أو نشر مجلد المشروع باستخدام Visual Studio Publish / Web Deploy. إذا استخدمت GitHub، ارفع محتويات هذا المجلد إلى مستودع مستقل ثم اربطه بالموقع في لوحة MonsterASP.NET.

## 4. اختبار الرابط

بعد نجاح النشر افتح:

```text
https://YOUR-SITE.runasp.net/swagger
```

إذا كان HTTPS المجاني غير مفعّل في الخطة، اطلب تفعيله من دعم الاستضافة أو استخدم رابط HTTPS الذي توفره لوحة الموقع.

## 5. اختبار Swagger

1. نفّذ `POST /api/Auth/register` أو استخدم الحساب المزروع: `demo@ejary.api` وكلمة المرور `Demo123!`.
2. انسخ قيمة `token` من الاستجابة.
3. اضغط زر `Authorize` أعلى Swagger.
4. أدخل: `Bearer YOUR_TOKEN` ثم اضغط Authorize.
5. جرّب `GET /api/Properties` وعمليات POST/PUT/DELETE.

كل عمليات العقارات محمية بـ `[Authorize]`. عمليات التعديل والحذف تسمح فقط بمالك العقار.
