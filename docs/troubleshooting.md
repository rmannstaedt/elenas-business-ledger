# Troubleshoot Elena's Business Ledger

[Open the PDF](troubleshooting.pdf)

Use the section that matches the message or symptom. For the normal sequence, see [Set up the Ledger](setup.md) and [Use the Ledger](user-guide.md).

- [Installation and startup](#installation-and-startup)
- [Google sign-in](#google-sign-in)
- [Calendar and lessons](#calendar-and-lessons)
- [Pending invoice or disabled Write Invoice](#pending-invoice-or-disabled-write-invoice)
- [PDF and printing](#pdf-and-printing)
- [Economy and CSV export](#economy-and-csv-export)
- [Back up and restore your records](#back-up-and-restore-your-records)

## Installation and startup

| What you see | What to do |
| --- | --- |
| Windows shows a warning when opening the installer | Check the file's version and where you got it. The installer is unsigned. If the source is unclear, request a trusted copy before opening it. |
| The Ledger opens with no students after an upgrade | Confirm you are using the same Windows account. Look for **[TEST DATA]** in the title bar, then compare **Database location** in **Application > Settings** with your expected path. An empty ledger may mean you've opened a different profile. |
| Startup reports that it could not back up or upgrade the database | Close other copies of the Ledger. Check that the disk has space and that the current Windows account can write to the app data folder. Keep the original `ledger.db` and any existing `Backups`. Record the exact startup message before seeking help. |

## Google sign-in

| What you see | What to do |
| --- | --- |
| **Google sign-in app** is missing or invalid | Check the filename `google-oauth-client.json` and its folder. Use the JSON for a **Desktop app** client. Rebuild if running from source and restart the app. See [the client file locations](setup.md#set-up-a-google-oauth-client). |
| Google refuses sign-in or says access is blocked | Check the OAuth project's audience and the account selected in the browser. For an external project in **Testing**, add the intended calendar owner under **Test users**. Work or school accounts may also be subject to the organization's app access rules. [Google's audience and testing guidance](https://support.google.com/cloud/answer/15549945?hl=en) |
| A previously working connection asks you to reconnect | Open **Application > Settings** and choose **Connect Google Calendar**. If the app continues using an old authorization, choose **Forget Google sign-in**, then connect and save again. External test authorizations for Calendar expire after seven days. [Google OAuth testing guidance](https://support.google.com/cloud/answer/15549945?hl=en) |
| Sign-in completes and the connection test fails | Confirm that the Calendar API is enabled in the same Google Cloud project as the desktop client, and that the **Google calendar** ID refers to a calendar owned by the selected account. **Google authorization: Saved locally** indicates saved credentials. Use the connection test to verify access. |

## Calendar and lessons

| What you see | What to do |
| --- | --- |
| An appointment from Google Calendar is missing | Check the displayed month and the calendar ID saved in **Settings**. In the configured calendar, check the first line of the appointment title, for example `$ Mira`. Verify that the student is active and the short name matches, then choose **Refresh** in the Ledger. |
| **Populate Calendar** adds no lessons | In **Student Details**, check the saved weekday and time, the assigned plan, and **Starts on** and **Ends on**. The plan must cover the appointments you're trying to generate. Check whether the matching slots are already on the calendar or locked by issued invoices. |
| **Plan needed** appears on a row | Publish an active plan if necessary, then choose an applicable plan in that lesson's **Plan** field. The appointment needs a local plan before it can be included in billing. |
| **Review needed** appears on a row | Open the review action. Check the same appointment in the configured Google calendar before confirming that a missing event was removed. After the Ledger reconciles the row, check the resulting time, plan, or removal before billing. |
| A write failed after some appointments were added | Check the calendar first. Then **Refresh** the month before retrying. **Populate Calendar** keeps successfully created appointments and skips exact matches on the next run. |
| A calendar event was deleted outside the Ledger | Review the local lesson before issuing an invoice. Keeping a local billing record after an appointment disappears helps preserve billing history. When available, use the Ledger's explicit delete or review action for an unbilled lesson. |
| A date, time, or plan control is unavailable | Check whether the lesson is completed, invoiced, reserved for an invoice, or held for calendar review. For an unbilled completed lesson, change its state back to **Planned** first. For a pending invoice or review, resolve that hold. Issued lessons stay locked. |

## Pending invoice or disabled Write Invoice

A **Pending** invoice holds an invoice number and its selected lessons. The Ledger waits for that reservation to be resolved before allowing **Write Invoice**, even if you switch students or months.

![Invoice recovery showing the saved student, lesson lines, total, and the available recovery actions](images/user-guide/resume-invoice.png)

1. Click **Pending** in the student's invoice list. If you are viewing another student, use **Invoice > Resume Invoice**. The **Invoice** menu is shown while a reservation needs attention.
2. Check the student, invoice number, saved lesson lines, and total. **Resume saved invoice** continues with those saved details. Check the PDF and invoice status afterward.
3. If you need to change the lesson selection and **Discard reservation** is available, you can discard the unfinished reservation and create a new preview from the available lessons. The option is available for a safely unpublished reservation. If an older reservation asks you to verify the original PDF, finish that review before confirming a discard.
4. Choose **Cancel** to leave the pending record in place while you investigate. If PDF publication already started, use the saved recovery path. When the message mentions a missing or conflicting file, follow [PDF and printing](#pdf-and-printing).

**Write Invoice** also needs a selected student. If the button is enabled but the preview has no eligible lessons, check the displayed month, the student's assigned plan and lesson rows, and whether those dates were billed already. Once **Pending** is resolved, lessons left out of the saved invoice can be used in another invoice if eligible.

## PDF and printing

| What you see | What to do |
| --- | --- |
| You are asked to select a printer | Choose a Windows printer. In **Application > Settings**, check **Invoice printer** or use **Clear** to choose a different one next time. |
| The Ledger reports that the PDF was saved but printing failed | Find the issued invoice in **Student Invoices** and open its PDF. Check the printer, print queue, and Windows PDF association. To send another request from the Ledger, open **Student Details**, double-click the issued invoice, and choose **Reprint**. |
| The entry says **Printed**, but nothing came out | Check the print queue and the selected device. **Printed** confirms the Windows print request was made successfully. Open the saved PDF and verify the actual output before repeating the request. |
| An issued invoice's PDF won't open | Check whether the PDF is still at the saved path shown in the invoice viewer. If it was moved, recover the original PDF from your invoice backup and put it at that path. Changing the default invoice folder affects future invoices. |
| Recovery says it cannot publish or verify the saved PDF | Check that the originally selected invoice folder is available and writable. Save the exact error for troubleshooting. The recovery record may refer to a staged PDF or a final PDF at the original path. Keep those files available while you investigate. If the message identifies a different file at the destination, review and preserve that file before retrying. |
| The preview looks wrong | Before saving, check the selected student, month, included lessons, and any adjustment. Cancel the preview if the lesson list or totals need investigation. If an older invoice was already issued, confirm its saved details in the viewer before taking further action. |

## Economy and CSV export

- **An issued invoice appears in a different month than expected.** Check its **Period**. Economy groups invoices by the start of their billing period. An invoice can be dated after the lessons it bills.
- **A historical month is read-only.** Confirm **Admin Mode** is enabled for this session, the month precedes **First application month**, and the month has no issued Ledger invoice. See [recording historical totals](user-guide.md#record-totals-from-before-you-used-the-ledger).
- **Export CSV is unavailable.** Read the warning in **Economy > Overview**. If issued invoices conflict with manual legacy totals, use the correction controls in Admin Mode to resolve the conflicting amounts, then load the overview and export again.

## Back up and restore your records

### Make a backup

1. In **Application > Settings**, note the **App data folder** and **Invoice folder**. If older invoices were saved in other folders, record those locations too. Double-clicking one in Student Details opens the viewer with its saved PDF path.
2. Close all copies of the Ledger before copying any files.
3. Copy the **entire App data folder** to a dated backup location. Keep `ledger.db` with any SQLite companion files still present, such as `ledger.db-wal`, `ledger.db-shm`, or `ledger.db-journal`.
4. Copy every **invoice folder** into the same dated backup. If an invoice is pending, include any staged invoice files.
5. Check that the backup contains `ledger.db`. If you have issued invoices, open at least one invoice PDF from the backup.

Keep the backup private because it contains business and student records. The automatic **Backups** folder contains database copies made before schema upgrades. Google Calendar events remain in Google Calendar.

### Restore from a backup

1. Close the Ledger and make a separate copy of the current app data and invoice folders before replacing files. A restore returns the ledger to the backup date, so keep later records available for review.
2. Restore the matching app data and invoice files from the same backup. Put PDFs back at the paths recorded by the invoice viewer wherever possible, especially when recovering a pending invoice. For a move to a different Windows account or computer, be prepared to reconnect Google Calendar in Settings. The locally saved authorization is protected by Windows.
3. Open the Ledger. Confirm the students, recent invoice numbers, and billing periods, then open a restored invoice PDF from the app. Compare the configured calendar ID against your intended calendar before syncing. If there is a pending invoice, inspect its saved information and files before choosing a recovery action.

If you need help, record the Ledger version from **Application > About**, the exact message, and the action that led to it. A screenshot with fictional or redacted details is usually enough to start. Keep your database, invoice PDFs, credentials, and Google authorization files private.
