**ภาพรวมโปรเจค**

โปรเจคนี้เป็นเว็บแอปตัวอย่างที่สร้างด้วย .NET (ASP.NET Core Razor Pages) สำหรับอัปโหลดและแสดงรูปภาพเป็น gallery โดยมี API ที่เก็บ/ให้บริการภาพแยกต่างหาก (ค่า endpoint อยู่ใน `Options.cs`/configuration) — โค้ดฝั่ง UI อยู่ในไฟล์ `Pages` ซึ่งมี `Index.cshtml` และ `Index.cshtml.cs` เป็นหน้าหลักสำหรับอัปโหลดและแสดงรูปภาพ


**เทคโนโลยีหลัก**
- .NET 8 (TargetFramework: `net8.0`)
- ASP.NET Core Razor Pages (`.cshtml`)
- HttpClient สำหรับเรียก API ภายนอก
- xUnit สำหรับ unit tests


**โครงสร้างไฟล์สำคัญ (ย่อ)**
- `Web.csproj` : project file ของเว็บแอป
- `Program.cs`, `Options.cs` : การตั้งค่าและการเริ่มแอป
- `Pages/Index.cshtml` : Razor view สำหรับหน้าแสดงและฟอร์มอัปโหลด
- `Pages/Index.cshtml.cs` : PageModel (C#) สำหรับจัดการการอัปโหลด, ตรวจสอบไฟล์ (ชนิด, นามสกุล, signature) และส่งขึ้น API
- `Pages/Calculator.cs` : คลาสตัวอย่าง `Calculator` (มีเมธอด Add, Subtract, Multiply, Divide)
- `Tests/CalculatorTests/` : project และไฟล์ทดสอบ xUnit สำหรับ `Calculator`
- `bin/` , `obj/` : โฟลเดอร์ build outputs (ถูก ignore ใน `.gitignore`)


**จุดที่เพิ่ม/แก้ไขสำคัญ**
- ใน `Pages/Index.cshtml.cs` มีการตรวจสอบขนาดไฟล์ (file size) ก่อนอัปโหลด: จำกัดที่ 10 MB หากเกินจะเพิ่ม ModelState error ข้อความภาษาไทย: "ไม่ได้นะ ต้อง Upload file ขนาดน้อยกว่า 10mb" ซึ่งจะแสดงบนหน้า `Index.cshtml` (มีการแสดง validation summary/field)
- เพิ่ม test project `Tests/CalculatorTests` ที่ใช้ xUnit ทดสอบ 4 เมธอดของ `Calculator` (รวมกรณี divide-by-zero)
- เพิ่ม `.gitignore` สำหรับไฟล์และโฟลเดอร์ที่ไม่ควร commit


**คำสั่งพื้นฐานในการพัฒนา / รัน / ทดสอบ**
หมายเหตุ: ให้แน่ใจว่าติดตั้ง .NET SDK ที่รองรับ `net8.0` (เช่น .NET 8 SDK)

- Build โปรเจค (จาก root ของ repository):
```
dotnet build
```

- รันเว็บแอป (จาก root):
```
dotnet run --project Web.csproj
```
หรือเข้าไปที่โฟลเดอร์ `Web` (ถ้ามี) แล้ว `dotnet run` ก็ได้

- รันทดสอบทั้งหมด (ทุก test project ที่เจอ):
```
dotnet test
```

- รันทดสอบเฉพาะ test project ของ Calculator:
```
dotnet test Tests/CalculatorTests/CalculatorTests.csproj
```

- รันทดสอบ (ที่ผมใช้ใน dev container นี้) แบบเรียกเฉพาะโฟลเดอร์:
```
dotnet test Tests/CalculatorTests --nologo --verbosity minimal
```


**คำแนะนำการแก้ไขและขยายระบบ**
- การตรวจสอบไฟล์ปัจจุบัน: โค้ดตรวจสอบ `ContentType`, นามสกุล (`.jpg`, `.png` ฯลฯ) และ signature (magic bytes) ใน `Index.cshtml.cs` หากต้องการความปลอดภัยมากขึ้น ควรเพิ่มการตรวจสอบเพิ่มเติม (เช่น การสแกนไวรัส หรือการจำกัดขนาดภาพด้านกว้าง/สูง)
- การอัปโหลดขนาดใหญ่: ปัจจุบันมีการจำกัด 10 MB ที่ฝั่งเซิร์ฟเวอร์ (PageModel) ถ้าต้องการป้องกันก่อนส่งข้อมูลขึ้นเครือข่าย ควรเพิ่ม client-side validation (JavaScript) เพื่อแจ้งผู้ใช้ก่อน upload
- การ deploy: สำหรับ production ควรกำหนดค่า endpoint ของ API ใน `appsettings.json`/environment variables และตั้ง CORS / authentication ตามที่ต้องการ


**คำถามที่พบบ่อย (FAQ)**
- Q: ต้องใช้ .NET SDK เวอร์ชันไหน?
  A: โปรเจค target เป็น `net8.0` — ติดตั้ง .NET 8 SDK
- Q: ไฟล์ขนาดเกิน 10 MB จะแสดงข้อความอย่างไร?
  A: จะไม่อนุญาต upload และแสดงข้อความ: "ไม่ได้นะ ต้อง Upload file ขนาดน้อยกว่า 10mb" บนหน้า `Index.cshtml`
- Q: จะเพิ่ม test project ลงใน solution ได้อย่างไร?
  A: ใช้คำสั่ง `dotnet sln add Tests/CalculatorTests/CalculatorTests.csproj` (ถ้ามีไฟล์ `.sln` อยู่)


ถ้าต้องการ ผมสามารถ:
- เพิ่มคำสั่ง `dotnet sln add` เพื่อใส่ test project ลงใน solution
- เพิ่ม client-side validation เพื่อป้องกันการ select/submit ไฟล์ขนาดเกิน 10 MB
- ขยายชุดทดสอบ (theory, edge cases, negative tests)

ไฟล์นี้ถูกเพิ่มโดยอัตโนมัติเป็นเอกสารสรุปภายใน repository
