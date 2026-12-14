# توثيق المشروع النهائي: نظام تحويل العملات (Currency Converter Application)

## 1. فكرة المشروع
تطبيق مكتبي يعمل بلغة C# (Windows Forms - .NET Framework) لإدارة أسعار صرف العملات اليومية المخزنة في ملفات JSON، وعرضها، وتحويل المبالغ بين العملات، وحفظ الأزواج المفضلة مؤقتاً، وتحليل تغير الأسعار تاريخياً مقابل الدولار الأمريكي.

## 2. الأصناف (Classes) وتطبيق مبادئ OOP
* **DailyRates (`Models/DailyRates.cs`):** يمثل بيانات ملف JSON اليومي (التاريخ، العملة المرجعية، قاموس الأسعار) ويطبق التغليف (Encapsulation).
* **ICurrencyOperations (`Services/ICurrencyOperations.cs`):** واجهة برمجية (Interface) تحدد عمليات التحويل وحساب سعر الوحدة (Abstraction).
* **BaseDataService (`Services/BaseDataService.cs`):** صنف مجرد (Abstract Class) يحتوي على دالة التحقق من صحة البيانات `ValidateData` قابلة لإعادة التعريف (Inheritance & Polymorphism).
* **CurrencyManager (`Services/CurrencyManager.cs`):** يرث من `BaseDataService` ويطبق `ICurrencyOperations`، ويدير قراءة الملفات، والأرشيف، والتحويل، والمفضلة.
* **شاشات النظام (`Forms/`):** `LoginForm`، `MainForm`، `HomeForm`، `RatesForm`، `ConverterForm`، `FavoritesForm`، `HistoryForm`.

## 3. تراكيب البيانات (Data Structures)
* `Dictionary<string, decimal>`: لتخزين أسعار العملات داخل كل يوم لسرعة الوصول عبر رمز العملة.
* `SortedList<DateTime, DailyRates>`: لتخزين الأرشيف اليومي مرتباً تلقائياً حسب التاريخ من الأقدم للأحدث.
* `List<Tuple<string, string>>`: لتخزين أزواج العملات المفضلة مؤقتاً في الذاكرة.
* `decimal`: استخدم لجميع المبالغ والأسعار لضمان الدقة المالية.

## 4. حالات الاختبار (Test Cases)
1. **تسجيل الدخول:** تجربة `Admin / 123` (يفتح النظام)، وتجربة كلمة مرور خاطئة (تظهر رسالة خطأ وتُمسح كلمة المرور).
2. **أسعار العملات:** التبديل بين `01-12-2026` و `05-12-2026` وملاحظة تغير سعر `ILS` من `3.2482` إلى `3.2839`.
3. **التحويل:** تحويل `100 USD` إلى `ILS` في أحدث يوم يعطي `328.3900`.
4. **المفضلة:** إضافة `USD -> ILS` مرتين يضيف صفاً واحداً فقط، والنقر المزدوج يفتح شاشة التحويل بالزوج الصحيح.
5. **التحليل التاريخي:** اختيار `ILS` من `01-12-2026` إلى `05-12-2026` يعرض 5 نقاط وأعلى سعر `3.2904`.

## 5. المصادر التعليمية
* Microsoft Learn: Windows Forms (.NET Framework) Documentation.
* Microsoft Learn: System.Web.Script.Serialization (JavaScriptSerializer) & DataVisualization.Charting.
