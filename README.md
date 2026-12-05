#SmartGarage:
عملته ب calaude بصرااحة


هيكل المشروع

Vehicle كلاس مجرد (abstract) للبيانات والسلوك المشترك بين المركبات 
Car
Motorcycle
Truck
ParkingSlot مكان ركن واحد وحالته 
Ticket تذكرة تمثل زيارة واحدة (مركبة + مكان + وقت + رسوم) 
IGarage العقد (Interface) الذي يلتزم به أي جراج
GarageSystem يجمع عدة فروع (جراجات) في نظام واحد |
Garage  الجراج: يطبّق القواعد ويدير الأماكن والتذاكر 
Program  أمثلة التشغيل: الحالات الطبيعية والحدية 
فكرة التقسيم

كل كلاس يجيب عن سؤال واحد، ويتحمل مسؤولية واحدة:

| الكلاس | السؤال الذي يجيب عنه |

| Vehicle وأبناؤه | ما بيانات المركبة؟ وكم تكلفتها؟ وفي أي حجم مكان تنفع؟ |
| ParkingSlot | ما حالة هذا المكان؟ وكيف نحميها من التلاعب؟ |
| Ticket | من ركن؟ وأين؟ ومتى دخل وخرج؟ وكم دفع؟ |
| Garage | من يطبّق القواعد؟ (هو الوحيد الذي يرى كل الأماكن وكل التذاكر) |
| IGarage | ما الذي يجب أن يقدمه أي جراج للعالم الخارجي؟ |
| GarageSystem | كيف ندير أكثر من فرع في نظام واحد؟ |

لماذا كلاس Garage؟

`Vehicle` و`ParkingSlot` و`Ticket` كل منها يرى نفسه فقط: المركبة لا تعرف الأماكن، والمكان لا يعرف الأماكن الأخرى، والتذكرة تعرف زيارة واحدة. أسئلة مثل «كم مكانًا خاليًا الآن؟» و«هل هذه المركبة موجودة بالفعل؟» تحتاج كيانًا يرى الصورة كاملة. هذا الكيان هو `Garage`، وبه تُطبَّق كل القواعد في مكان واحد، فلا يمكن لأحد تخطيها.

### لماذا كلاس `Ticket`؟

لأن المركبة بياناتها ثابتة (لوحة وماركة وموديل)، أما الزيارة فتتغير في كل مرة (دخول وخروج ومكان ورسوم). لو خزّنّا وقت الدخول في `Vehicle` لضاع سجل الزيارة القديمة عند دخول المركبة مرة أخرى. بالتذكرة تُحفظ كل زيارة مستقلة، وهذا ما تعتمد عليه التقارير.

### مخطط الفئات (Class Diagram)

```mermaid
classDiagram
    class IGarage {
        <<interface>>
        +string Name
        +Park(Vehicle vehicle) Ticket
        +Exit(string plateNumber) decimal
        +AvailableSlotsCount() int
        +GenerateReport() string
    }

    class Vehicle {
        <<abstract>>
        +string PlateNumber
        +string Brand
        +string Model
        +VehicleType Type
        +CalculateFee(int hours)* decimal
        +CanFitIn(SlotSize size)* bool
    }

    class Car {
        +bool IsAutomatic
        +CalculateFee(int hours) decimal
        +CanFitIn(SlotSize size) bool
    }

    class Motorcycle {
        +bool IsElectric
        +CalculateFee(int hours) decimal
        +CanFitIn(SlotSize size) bool
    }

    class Truck {
        +bool IsRefrigerated
        +CalculateFee(int hours) decimal
        +CanFitIn(SlotSize size) bool
    }

    class ParkingSlot {
        +int Id
        +bool IsAvailable
        +SlotSize Size
        +Reserve() void
        +Release() void
    }

    class Ticket {
        +Vehicle Vehicle
        +ParkingSlot Slot
        +DateTime EntryTime
        +DateTime? ExitTime
        +decimal Fee
        +FinalTicket() decimal
    }

    class Garage {
        +string Name
        -List~ParkingSlot~ Slots
        -List~Ticket~ ParkingCars
        -List~Ticket~ Tickets
        +Park(Vehicle vehicle) Ticket
        +Exit(string plateNumber) decimal
        +AvailableSlotsCount() int
        +GenerateReport() string
        -FindSlot(Vehicle vehicle) ParkingSlot
    }

    class GarageSystem {
        -List~IGarage~ Garages
        +AddGarage(IGarage garage) void
        +GetGarage(string name) IGarage
        +GenerateAllReports() string
    }

    class VehicleType {
        <<enumeration>>
        Motorcycle
        Car
        Truck
    }

    class SlotSize {
        <<enumeration>>
        Small
        Medium
        Large
    }

    Vehicle <|-- Car
    Vehicle <|-- Motorcycle
    Vehicle <|-- Truck
    IGarage <|.. Garage
    Garage "1" o-- "*" ParkingSlot
    Garage "1" o-- "*" Ticket
    Ticket --> Vehicle
    Ticket --> ParkingSlot
    GarageSystem "1" o-- "*" IGarage
    Vehicle --> VehicleType
    ParkingSlot --> SlotSize
```

**قراءة المخطط:**

- السهم المفرغ بخط متصل (`<|--`) يعني **وراثة**.
- السهم المفرغ بخط متقطع (`<|..`) يعني **تنفيذ Interface**.
- المعين المفرغ (`o--`) يعني **تجميع**: `Garage` يحتوي على أماكن وتذاكر.
- `*` تعني «كثير».

### مفاهيم OOP وأين طُبِّقت

| المفهوم | أين طُبِّق |
|---|---|
| **Objects & Classes** | كل كيانات النظام ممثَّلة بكلاسات واضحة |
| **Encapsulation** | الخصائص `private set`، والقوائم داخل `Garage` `private`، ولا يُعدَّل شيء إلا عبر ميثودات تتحقق من القواعد (`Reserve` و`Release` و`Park` و`Exit`) |
| **Inheritance** | `Car` و`Motorcycle` و`Truck` يرثون من `Vehicle` |
| **Polymorphism** | كل نوع يطبّق `CalculateFee` و`CanFitIn` بطريقته، و`Ticket` تستدعي `Vehicle.CalculateFee` دون أن تعرف النوع |
| **Abstraction** | `Vehicle` كلاس `abstract` لأن «مركبة» عامة لا تُركن |
| **Interfaces** | `IGarage` عقد يفصل ما يقدمه الجراج عن تفاصيل تنفيذه |
| **Collections** | `List` للأماكن والتذاكر والفروع |
| **Exception Handling** | رفض كل حالة غير صحيحة بـ `throw` مع رسالة واضحة، والتعامل معها بـ `try/catch` في أمثلة التشغيل |
| **Enums** | `VehicleType` و`SlotSize` |

### أنواع المركبات

| النوع | الخاصية المميزة | السعر/ساعة | الأماكن المناسبة |
|---|---|---|---|
| `Motorcycle` | `IsElectric` | 10 جنيه | أي حجم (صغير/متوسط/كبير) |
| `Car` | `IsAutomatic` | 20 جنيه | متوسط أو كبير |
| `Truck` | `IsRefrigerated` | 40 جنيه | كبير فقط |

---

## 💰 قواعد التسعير

- تُحسب المدة من وقت الدخول إلى وقت الخروج.
- **أي جزء من الساعة يُحتسب ساعة كاملة** (باستخدام `Math.Ceiling`).
- التكلفة = عدد الساعات × سعر الساعة حسب نوع المركبة.

| المدة | الساعات المحتسبة | تكلفة سيارة (20) |
|---|---|---|
| 15 دقيقة | 1 | 20 |
| ساعة بالضبط | 1 | 20 |
| ساعة و5 دقائق | 2 | 40 |
| ساعتان وربع | 3 | 60 |

### ترتيب الخروج

عند الخروج يُنفِّذ `Exit` الخطوات بالترتيب الذي طلبته الوثيقة:

1. تسجيل وقت الخروج الفعلي.
2. حساب مدة الركن.
3. حساب التكلفة (مع الغرامة إن وُجدت).
4. تحرير مكان الركن.

ثم تُزال التذكرة من قائمة «المركبات الموجودة الآن»، وتبقى في السجل.

---

## 🧩 قرارات التصميم للحالات الحدية

### الأسئلة الثمانية في الوثيقة

| الحالة | القرار | أين طُبِّق |
|---|---|---|
| **جراج ممتلئ** | ترفض `Park` الدخول وترمي `InvalidOperationException` | `Garage.Park` عندما لا يوجد مكان مناسب |
| **خروج مركبة غير موجودة** | ترفض `Exit` وترمي `InvalidOperationException` | `Garage.Exit` |
| **شاحنة في مكان صغير** | لا يُسمح. كل مركبة تقرر بنفسها ملاءمة المكان عبر `CanFitIn`، والشاحنة لا تنفع إلا في `Large` | `Truck.CanFitIn` و`Garage.FindSlot` |
| **مركبة مسجلة بالفعل** | ترفض `Park` وترمي `InvalidOperationException` | `Garage.Park` |
| **تحرير مكان فارغ** | يرفض `Release` وترمي `InvalidOperationException` | `ParkingSlot.Release` |
| **مدة أقل من ساعة** | تُحسب ساعة كاملة (الحد الأدنى للرسوم ساعة واحدة) | `Ticket.FinalTicket` بـ `Math.Ceiling` |
| **مركبتان بنفس اللوحة** | **غير مسموح في نفس الوقت**. اللوحة هي هوية المركبة. أما إذا خرجت مركبة ثم دخلت مركبة بنفس اللوحة فهذا مسموح | `Garage.Park` يفحص التذاكر الموجودة حاليًا |
| **جراج بصفر أماكن** | **غير منطقي**، فيُرفض عند الإنشاء بـ `ArgumentException` | `Garage` (الـ constructor) |

### قرارات إضافية

- **توحيد شكل اللوحة:** تُخزَّن اللوحة بحروف كبيرة وبدون مسافات زائدة (`Trim().ToUpper()`). فـ `"abc 123"` و`" ABC 123 "` هما المركبة نفسها. وتُوحَّد اللوحة كذلك في `Exit` قبل البحث.
- **منع التكرار عند الدخول لا عند الإنشاء:** يمكن إنشاء كائنين لمركبتين بنفس اللوحة، لكن `Garage.Park` يمنع وجودهما معًا. لأن المنطقي أن المركبة نفسها قد تدخل وتخرج وتدخل مرة أخرى.
- **التحقق من المدخلات:** رفض اللوحة والماركة والموديل الفارغة، ورفض المركبة `null`، ورفض اسم الجراج الفارغ، ورفض إغلاق تذكرة مغلقة مسبقًا.
- **اختيار المكان:** تُخصَّص **أول مكان متاح يناسب المركبة** بحسب ترتيب الأماكن في القائمة. اخترنا هذا الأسلوب البسيط الواضح بدل البحث عن «أصغر مكان مناسب».
- **الفحص قبل التنفيذ:** في `Park` تُنفَّذ كل الفحوصات أولًا ثم يُحجز المكان، حتى لا يبقى مكان محجوز بلا مركبة إذا فشل أحد الفحوصات.
- **تخزين المركبات:** المركبات محفوظة داخل التذاكر ولا توجد قائمة منفصلة لها، لأن التذكرة هي التي تربط المركبة بزيارتها.
- **قائمتان للتذاكر:** `ParkingCars` للمركبات الموجودة الآن، و`Tickets` للسجل الكامل. عند الخروج تُحذف التذكرة من الأولى وتبقى في الثانية.
- **الاستثناءات:** نستخدم الاستثناءات الجاهزة (`ArgumentException` للمدخلات الخاطئة، و`InvalidOperationException` لمخالفة قواعد العمل) دون كلاسات استثناءات مخصصة.

---

## 🎁 الميزات الإضافية (Bonus)

### 1) التقارير (Reports)

- كل جراج يملك `GenerateReport()` تعيد نصًا فيه **عدد المركبات التي استخدمت الجراج** و**إجمالي الإيرادات**.
- تعتمد على السجل الكامل `Tickets`، ولذلك تحتفظ كل تذكرة بخاصية `Fee` تُملأ عند الخروج.
- **قرارات:**
  - يُعَدّ كل دخول مرة، فلو دخلت المركبة نفسها مرتين تُعَدّ مرتين.
  - المركبات التي ما زالت داخل الجراج تُحسب في العدد، ورسومها صفر لأنها لم تخرج بعد.

### 2) الحد الأقصى لمدة الركن (Maximum Duration)

- الحد: **24 ساعة**.
- **غرامة:** عن كل ساعة زائدة بعد الحد تُضاف **10 جنيه** فوق التكلفة العادية.

```
الغرامة = (عدد الساعات − 24) × 10
```

مثال: سيارة بقيت 27 ساعة:

| الخطوة | القيمة |
|---|---|
| التكلفة العادية (27 × 20) | 540 |
| الساعات الزائدة (27 − 24) | 3 |
| الغرامة (3 × 10) | 30 |
| **الإجمالي** | **570** |

- القرار: الغرامة ثابتة لكل أنواع المركبات، والقيمتان (24 و10) من اختيارنا لأن الوثيقة لم تحدد أرقامًا.

### 3) دعم تعدد الجراجات (Multi-Garage)

- `IGarage` هو العقد الذي يلتزم به أي جراج: `Name` و`Park` و`Exit` و`AvailableSlotsCount` و`GenerateReport`.
- `Garage` ينفّذ `IGarage`، وكل فرع هو كائن من `Garage` باسمه وأماكنه.
- `GarageSystem` يحتفظ بقائمة `List<IGarage>` ويوفر:
  - `AddGarage`: إضافة فرع (ويرفض الاسم المكرر).
  - `GetGarage`: البحث عن فرع بالاسم (ولا يهتم بحالة الأحرف).
  - `GenerateAllReports`: تقرير مجمَّع لكل الفروع.
- **لماذا القائمة من النوع `IGarage` وليس `Garage`؟** لأنها تقبل أي كلاس ينفّذ العقد، فلو أضفنا لاحقًا نوعًا جديدًا من الجراجات بقواعد مختلفة فلن نغيّر `GarageSystem`.

---

## 🧪 أمثلة التشغيل

يحتوي `Program.cs` على السيناريوهات التالية:

**الحالات الطبيعية:**

- ركن سيارة وشاحنة ودراجة نارية في أماكن مناسبة.
- عرض عدد الأماكن المتاحة بعد الركن.
- خروج مركبة وحساب الرسوم.
- طباعة تقرير الفرع.

**الحالات الحدية:**

1. محاولة تسجيل مركبة موجودة (حتى لو كُتبت لوحتها بحروف صغيرة ومسافات).
2. محاولة الدخول والجراج ممتلئ.
3. تمرير مركبة `null`.
4. خروج دراجة نارية بعد ثوانٍ، فتُحسب ساعة كاملة.
5. محاولة ركن شاحنة وليس متاحًا إلا مكان صغير.
6. خروج مركبة غير موجودة.
7. خروج سيارة ثم دخول مركبة بنفس اللوحة (مسموح لأنها خرجت).
8. إغلاق تذكرة مغلقة مسبقًا.
9. تحرير مكان فارغ.
10. حجز مكان محجوز.
11. إنشاء جراج بصفر أماكن.
12. إنشاء مركبة بلوحة فارغة.

**تعدد الجراجات:**

- إضافة فرعين، ومحاولة إضافة فرع بنفس الاسم، والبحث عن فرع غير موجود، وركن مركبة في فرع بالاسم، وطباعة تقرير كل الفروع.

**مثال على الإخراج المتوقع (تقريبًا):**

```
=== Normal cases ===
Car parked in slot 2
Truck parked in slot 3
Motorcycle parked in slot 1
Available slots: 0

=== Edge cases ===
1) Duplicate vehicle: This vehicle is already parked!
2) Garage full: There's No suitable slot
3) Null vehicle: There's no Vehicle!
4) Motorcycle exited after a few seconds, fee = 10 EGP (less than 1 hour = 1 hour)
5) Truck with only a small slot free: There's No suitable slot
6) Vehicle not in garage: This vehicle is not in the garage!
7) Car exited, fee = 20 EGP
   Same plate parked again in slot 2
8) Closing a closed ticket: This ticket is already done!
9) Releasing an empty slot: This slot is empty!
10) Reserving a reserved slot: This slot is already reserved!
11) Garage with zero slots: Garage must have at least one parking slot!
12) Empty plate number: Plate number is required!
```

**اختبار الغرامة:** لا يمكن انتظار 24 ساعة، لذلك للتجربة غيّر الرقم `24` إلى `0` مؤقتًا داخل `Ticket.FinalTicket` ثم شغّل المشروع وسترى الغرامة تُضاف، وبعدها أعِد القيمة إلى `24`.

---

## ⚠️ القيود والملاحظات

- النظام يعمل **في الذاكرة فقط**: لا توجد قاعدة بيانات، وتضيع البيانات عند إغلاق البرنامج.
- الوقت يؤخذ من `DateTime.Now`، ولذلك لا يمكن محاكاة مدد طويلة دون تعديل مؤقت للكود.
- الغرامة والحد الأقصى أرقام اخترناها لأن الوثيقة لم تحدد قيمًا لها.
- النظام مصمم للتشغيل من خيط (thread) واحد، ولم نتناول التزامن.

---

## 🚫 ما لم يُنفَّذ

من الميزات الإضافية في الوثيقة، لم نُنفِّذ:

- **الاشتراكات الشهرية (Monthly Subscription).**
- **نظام الخصومات (Discount System).**

يمكن إضافتهما لاحقًا بسهولة: الخصم كمعامل اختياري في `Exit` يُطرح من الرسوم، والاشتراك كنوع جديد من التذاكر أو خاصية في المركبة.
