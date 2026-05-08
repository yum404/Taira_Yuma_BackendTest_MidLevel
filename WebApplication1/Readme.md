\# YourName\_BackendTest\_MidLevel



\## 📌 專案說明

本專案為學校後端工程師考核任務，實作 RESTful API 與 SQL Server 資料庫整合。



\## 🛠️ 技術環境

&#x20;技術  版本 

\------------

&#x20;.NET Core  8.0 

&#x20;SQL Server  2019+ (SQLEXPRESS) 

&#x20;Entity Framework Core  8.0 

&#x20;Visual Studio  2022 



\## 📁 資料庫設定

\- 資料庫名稱：`Myoffice\_ACPD`

\- 連線字串：`Server=localhostSQLEXPRESS;Database=Myoffice\_ACPD;Trusted\_Connection=True;TrustServerCertificate=True`



\### 資料庫還原步驟

1\. 開啟 SQL Server Management Studio (SSMS)

2\. 右鍵點擊「資料庫」→「還原資料庫」

3\. 選擇「裝置」→ 瀏覽 `Myoffice\_ACPD.bak`

4\. 點擊「確定」完成還原



\## 🚀 執行步驟

```bash

\# 1. 複製專案

git clone \[您的 GitHub URL]



\# 2. 進入專案目錄

cd YourName\_BackendTest\_MidLevel



\# 3. 還原 NuGet 套件

dotnet restore



\# 4. 更新連線字串（如需要）

\# 編輯 appsettings.json



\# 5. 執行專案

dotnet run

\# 或直接在 Visual Studio 按 F5



\# 6. 新增資料 (POST)



{

&#x20; "acpd\_SID": "A001",

&#x20; "acpd\_Cname": "張三",

&#x20; "acpd\_Ename": "Zhang San",

&#x20; "acpd\_Sname": "ZS",

&#x20; "acpd\_Email": "zhang@test.com",

&#x20; "acpd\_Status": 1,

&#x20; "acpd\_Stop": false,

&#x20; "acpd\_StopMemo": "",

&#x20; "acpd\_LoginID": "zhang.san",

&#x20; "acpd\_LoginPWD": "password123",

&#x20; "acpd\_Memo": "測試資料"

}

