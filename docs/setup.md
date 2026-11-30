# Set up Elena's Business Ledger

[Open the PDF](setup.pdf)

This guide covers version 1.4.3 on Windows. For the next step, see [Use the Ledger](user-guide.md) or follow the [one-lesson walkthrough](tutorial.md).

## Before you start

- For daily use, have the Windows x64 installer or a [source build](#run-from-source), a Google account that owns the lesson calendar, and a writable folder for invoice PDFs.
- For a trial, set up a separate calendar such as **Ledger Trial** and a separate invoice folder. If this Windows account already has business records in the Ledger, use a separate Windows account for the installer trial. Changing the calendar or invoice folder leaves the current Windows user's ledger database in use. The source build also has an isolated **Ledger User Test** profile.
- Have your company and payment details ready for a live setup. The [one-lesson walkthrough](tutorial.md#1-set-up-the-fictional-studio) has fictional values for practice. For a live account, set VAT and CVR fields to match the details you use for invoicing.

## Install or run the application

### Run the Windows installer

1. If you already use the Ledger, close it and [back up the database and invoice folder](troubleshooting.md#back-up-and-restore-your-records).
2. From your normal Windows account, run `ElenasBusinessLedger-1.4.3-Setup.exe`. It installs per user and includes the .NET runtime. The installer is unsigned and Windows may show a SmartScreen prompt. Check that the file came from the person or source you expected before opening it.
3. Open **Elena's Business Ledger** from the Start menu. Check **Application > About Elena's Business Ledger** for **1.4.3**.
4. On an upgrade, confirm that the student list and a previously issued invoice are available before continuing. The installer replaces the program files and uses the existing app data folder.

### Run from source

Install the .NET 11 SDK. In Visual Studio 18.12 or later, install the .NET desktop development workload, open `ElenasBusinessLedger.sln`, and set `ElenasBusinessLedger.App` as the startup project. Select **Ledger User Test** for practice. The window title then includes **[TEST DATA]**.

Alternatively, open PowerShell in the repository root and run the following command.

```powershell
dotnet run --project .\src\ElenasBusinessLedger.App\ElenasBusinessLedger.App.csproj --launch-profile "Ledger User Test"
```

The **Ledger User Test** profile uses an isolated local database. It reads and writes the Google calendar saved in that profile, so configure a dedicated test calendar. To run a source build against the standard data folder, use `--no-launch-profile` in place of `--launch-profile "Ledger User Test"`.

## Configure company and invoices

Open **Application > Settings**. The screenshot shows a fictional studio and a saved Calendar authorization.

![Ledger Settings with the company details, invoice folder, printer, payment instructions, and Google Calendar connection](images/user-guide/settings.png)

1. Under **Company > Contact**, enter the company name and contact information to appear on invoices. The two **Address** boxes fit the street address and the postal code or city on separate lines.
2. Under **Invoicing**, choose **Browse...** beside **Invoice folder** and select a writable folder. For example, create **Ledger Trial Invoices** in Documents for a trial. Check that you can open the folder in File Explorer.
3. Choose **Payment instructions**. The built-in Danish choices cover payment on receipt, within 8 days, or within 30 days. Use the custom option for your own wording. Enter bank or MobilePay details only if you want them on your invoice.
4. Set **VAT registered**, **VAT registration date**, and **CVR** as applicable. Leave them off or blank for the fictional studio.
5. Choose **Invoice printer**, or select one when prompted during the first **Save & Print Invoice** or **Reprint** action. The Ledger remembers the selection. Windows uses the registered PDF viewer to send the print request, so the viewer needs to support printing to the selected printer.
6. Choose **Save** to keep the changes. You can also complete Calendar setup in this same window before saving.

## Connect Google Calendar

### Create a lesson calendar and copy its ID

1. Open Google Calendar in a browser and sign in to the account that will own and manage the lesson calendar.
2. Beside **Other calendars**, choose **+ > Create new calendar**. Give it a name such as **Ledger Trial** and choose **Create calendar**. [Google's calendar creation instructions](https://support.google.com/calendar/answer/37095?hl=en)
3. Under **My calendars**, open the calendar's menu. Choose **Settings and sharing > Integrate calendar** and copy **Calendar ID**. Paste the actual ID into the Ledger. The display name is the name shown in the calendar list. [Google's instructions for finding the ID](https://support.google.com/calendar/answer/44105?hl=en)

### Authorize in the Ledger

1. In **Application > Settings**, paste the ID into **Google calendar** and enter the owning account in **Google account email**. The value `primary` uses the signed-in account's main calendar. For a trial, check that the dedicated calendar ID is in the field.
2. Look at **Google sign-in app**. If it indicates the client is missing or invalid, follow [Set up a Google OAuth client](#set-up-a-google-oauth-client), restart, and reopen Settings. If you received an installer with a compatible client already configured, you can proceed to sign-in.
3. Choose **Connect Google Calendar**. In the browser, pick the Google account that owns the calendar and review the access request. The Ledger checks the connection by reading calendar events for the current month. Wait for the result in Settings.
4. Choose **Save** after a successful connection. From the main window, choose **Refresh**. To verify the calendar with a lesson, first publish a plan and add a student, then [schedule one lesson](user-guide.md#schedule-and-manage-lessons). An empty calendar has no lesson rows yet.

The Ledger uses the configured calendar ID for lesson reads and writes. Google grants access to events on calendars that the signed-in account owns through the `https://www.googleapis.com/auth/calendar.events.owned` scope. [Google Calendar API scopes](https://developers.google.com/workspace/calendar/api/auth)

## Set up a Google OAuth client

Use this section if your build comes without a working desktop client or your Google account is outside the bundled client's audience. You'll need a Google Cloud project you control.

1. In the Google Cloud console, create or select a project. Under **APIs & Services**, enable **Google Calendar API** for that project. If you used more than one project, confirm that the selected project is the one in which you will create the client. [Enable Google Workspace APIs](https://developers.google.com/workspace/guides/enable-apis)
2. Open **Google Auth Platform** and choose **Get started** if prompted. Enter an app name, support email, and contact address. For a personal Google account, choose **External** under **Audience**. While the app is in **Testing**, add the account that owns the lesson calendar under **Test users**. [Configure OAuth consent](https://developers.google.com/workspace/guides/configure-oauth-consent)
3. In **Data Access > Add or Remove Scopes**, add `https://www.googleapis.com/auth/calendar.events.owned`. [Google Calendar API scopes](https://developers.google.com/workspace/calendar/api/auth)
4. In **Clients**, choose **Create client** and select **Desktop app**. Name the client, create it, then download its JSON from the client details. [Create a desktop OAuth client](https://developers.google.com/workspace/guides/create-credentials#desktop-app)
5. Save the downloaded file as `google-oauth-client.json` in the appropriate location.

   | Setup | File location |
   | --- | --- |
   | Source build | `src\ElenasBusinessLedger.App\Configuration\google-oauth-client.json` relative to the repository root. Create the `Configuration` folder if needed. Rebuild so the file is copied to the application output. |
   | Default per-user installation | `%LOCALAPPDATA%\Programs\MySmallBusinessLedger\Configuration\google-oauth-client.json`. If you chose a custom installation directory, put it in the `Configuration` folder beside the installed application. |

6. Keep the downloaded JSON local. Restart the Ledger and check **Google sign-in app** in Settings. If you replaced the client after signing in, choose **Forget Google sign-in** before reconnecting. Then follow [Authorize in the Ledger](#authorize-in-the-ledger).

For a project in **External / Testing**, Google authorizations for the Calendar scope expire after seven days. Reconnect when needed. [Google OAuth audience and testing](https://support.google.com/cloud/answer/15549945?hl=en)

## Troubleshooting

For first-launch errors, missing appointments, a blocked invoice, or printer problems, see [Troubleshoot the Ledger](troubleshooting.md). Start with the message or symptom you see.

## Where the Ledger stores data

**Application > Settings > Application data** shows **Database location** and **App data folder**. Use those paths when you make a backup, especially if you are running the test profile.

| Data | Default location |
| --- | --- |
| Standard app data | `%APPDATA%\visualtech.dk\MySmallBusinessLedger` |
| Source build with **Ledger User Test** | `%LOCALAPPDATA%\ElenasBusinessLedger\UserTest` |
| Students, plans, lessons, invoices, and settings | `ledger.db` in the app data folder |
| Locally protected Google authorization | `GoogleTokens` in the app data folder |
| Issued invoice PDFs | The **Invoice folder** from Settings when the invoice was saved |

Installer upgrades and uninstall preserve the data folders. The Ledger copies and verifies the SQLite database before applying a schema upgrade. For day-to-day copies, [back up the app data and invoice files together](troubleshooting.md#back-up-and-restore-your-records).
