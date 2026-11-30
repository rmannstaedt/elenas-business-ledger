# Use Elena's Business Ledger

[Open the PDF](user-guide.pdf)

These instructions cover version 1.4.3. The screenshots show the Ledger running with fictional example records. The Economy screenshot uses a separate example of a reporting year. Use the dates and students in your own ledger for daily work.

New to the app? Start with [setup](setup.md) and follow the [one-lesson walkthrough](tutorial.md). If something goes wrong, use [troubleshooting](troubleshooting.md).

- [Find your way around](#find-your-way-around)
- [Create a lesson plan](#create-a-lesson-plan)
- [Add a student and schedule](#add-a-student-and-schedule)
- [Schedule and manage lessons](#schedule-and-manage-lessons)
- [Write and issue an invoice](#write-and-issue-an-invoice)
- [Record payments and find past invoices](#record-payments-and-find-past-invoices)
- [Review and export totals](#review-and-export-totals)

## Find your way around

![Main window with Mira selected, four lesson rows and her student invoices](images/user-guide/dashboard.png)

1. Open the dropdown beside the student's name to choose a different active student. The arrows beside their name move through lesson occurrences, so a student can appear more than once. The arrows beside the month move back or forward a month.
2. Use the lesson grid on the left to see each lesson's date, time, plan, and state. **Invoiced** and **Paid** show the billing status of that lesson.
3. Look in **Student Invoices** on the right for the selected student's history. This list can show invoices from several months. Use the **Period** column to find the relevant invoice.
4. Choose **Refresh** after making changes in Google Calendar. **Open Calendar** opens Google Calendar in your browser. **Student Details** opens the selected student's plan and schedule.

## Create a lesson plan

Create an active plan before adding a student or generating lessons.

![Manage Plans with a saved Piano 60 min draft selected and Publish draft available](images/user-guide/manage-plans.png)

1. Choose **Plan > Manage Plans > Add Plan**.
2. Enter a clear **Name**, **Price without VAT**, **Lessons per week**, **Duration minutes**, and **Number of students**. For a trial, use **Piano 60 min**, **320**, **One lesson per week**, **60**, and **1**.
3. Select **Flexibility** and **Payment terms**. Choose an **Effective date** on or before the first lesson you intend to schedule. Leave **Retire on** empty for a plan you intend to keep offering.
4. Choose **Save Draft** to keep the draft. Select it and choose **Publish draft** when the details are ready. Check that it appears under **Active**. Active plans can be assigned in Student Details.
5. Choose **Close**. If prompted about edits, choose **Save**, **Discard**, or **Cancel** according to whether you want to keep them, discard them, or continue editing.

To offer a new price or different terms, create a new plan. Existing student plan periods preserve their agreed terms. Use **Retire** or **Retire on** when a plan should stop being available for new assignments. Previously issued invoice PDFs keep the details saved at issue time.

## Add a student and schedule

![Student Details showing Mira’s contact details, active plan, Starts on, Wednesday schedule, and Save](images/user-guide/student-details.png)

1. Choose **Student > Manage Students > Add student**. In **Student Details**, enter a unique **Short name**, **Full name**, and the address to appear on invoices. Use a short name you can recognize in Google Calendar, such as `Mira`. **Email** and **Phone** store contact information. Leave **Active** selected for a student you are currently teaching.
2. Select the student's **Active plan**. Set **Starts on** on or before the first lesson you want covered. Leave **Ends on** empty for an ongoing arrangement, or set the last day it applies.
3. Under **Schedule**, select a weekday and time for each regular lesson slot. For example, choose **Wednesday** at **16:00**.
4. Choose **Save**. Student Details saves the changes and closes. Close **Manage Students**, then select the student in the main window if needed.
5. To make changes later, select the student and open **Student Details**. **Cancel** closes the dialog and discards edits. Clearing **Active** and saving hides the student from active navigation while keeping their records available through **Manage Students**.

## Schedule and manage lessons

### Add one lesson

1. Select the student and month you intend to work in. Confirm you are connected to the correct calendar.
2. Choose **Add Lesson**. For the current month, the row initially uses today's date. For another month, it uses the first day. Its initial time comes from the student's saved schedule when available.
3. Check **Date**, **Time**, and **Plan**. The Ledger saves when it has the information it needs. A new row may already be in Google Calendar by the time you edit it. If a row is waiting for a plan, choose an active one in **Plan**. A blank time can be used for an all-day appointment.
4. Confirm the new or updated row in the lesson grid. Use **Open Calendar** to check the appointment if anything looks unexpected.

### Fill a month from the saved schedule

1. In **Student Details**, confirm the student has a saved weekly schedule and an assigned plan that covers the dates you want.
2. Return to the main window, select the month, and click **Populate Calendar**. This writes appointments to Google Calendar for the displayed month, including past dates when they have a plan in effect.
3. Check the resulting dates, times, and plans in the lesson grid. Exact matches for that student and invoice-locked slots are skipped. Check for other scheduling overlaps in Google Calendar.

If nothing is added, check **Starts on**, **Ends on**, the saved weekdays, and existing appointments. For example, a plan starting 1 October can't populate the student's September lessons. See [calendar and lesson troubleshooting](troubleshooting.md#calendar-and-lessons).

### Bring in an appointment from Google Calendar

Create the event on the calendar configured in Ledger Settings. Put the student marker in the first line of its title, for example `$ Mira`. Choose **Refresh** in the Ledger and display the lesson month. The marker must match an active student's short name. A recognized appointment without an applicable plan appears with **Plan needed**. Select an active plan on its row.

### Change, complete, or remove a lesson

- For a **Planned** lesson that is still available to edit, use the date, time, or plan control in its row. Changes are saved as you make them.
- Use the **State** cell to mark a lesson **Completed**. A past appointment stays **Planned** until you mark it complete. To edit an unbilled completed lesson again, mark it **Planned** and confirm first.
- To remove an editable lesson, use the **×** at the right of the row and confirm the deletion. The Ledger updates Google Calendar and its local record. When a write is uncertain, a **Review needed** row stays out of billing until you review it.
- An issued invoice locks its exact lesson records. Use the invoice history and saved PDF to check what was billed. If you change or remove a calendar event directly in Google, check the Ledger before billing. Local billing records may remain after a calendar event disappears from a refresh.

## Write and issue an invoice

![Invoice Preview with lesson checkboxes, a price adjustment field, Danish totals, and Save & Print Invoice](images/user-guide/invoice-preview.png)

1. Select the student and the billing month, then choose **Write Invoice**. The preview opens for the selected student. It uses eligible local lessons from the displayed month. Planned lessons can appear when you bill in advance. When the current selection identifies an issued invoice, the button can open that invoice in the viewer.
2. Check the sender, recipient, invoice date, included lesson dates, plan names, and prices. Clear **Include** for any lesson you want to leave for a later invoice.
3. If you need a discount or surcharge, enter it in **Price adjustment (excl. VAT)** with a reason. Use a negative amount for a reduction and a positive amount for an addition. Review the updated total and VAT before proceeding.
4. Choose **Save & Print Invoice**. Select a printer if prompted. The Ledger saves the PDF to the invoice folder, issues the invoice, and then requests printing through Windows.
5. On the main window, check the new entry under **Student Invoices** and the **Invoiced** values on the lessons you included. Open the saved PDF and check its contents before sharing it. **Printed** records the successful print request, so check the physical output if you need a paper copy.

Choose **Cancel** to leave a preview before you start issuing it. If a **Pending** reservation exists, **Write Invoice** is disabled for the ledger. Open **Pending** in Student Invoices or **Invoice > Resume Invoice**. See [the recovery steps](troubleshooting.md#pending-invoice-or-disabled-write-invoice).

## Record payments and find past invoices

1. Choose the student. In **Student Invoices**, find the invoice by number or period.
2. When you've received payment, click **Outstanding** in the **Status** column. It becomes **Paid** and the linked lessons show the updated status.
3. If you marked the wrong invoice, click **Paid** and confirm that it should go back to **Outstanding**.
4. Double-click an issued invoice in the main window to open its PDF. To use **Reprint**, open **Student Details**, double-click the invoice in that window, and choose **Reprint** in the invoice viewer.

The Ledger records the status you select. Check your bank or payment service for receipt of the money.

## Review and export totals

![Economy Overview with Export CSV and the invoice, month, quarter, and year totals](images/user-guide/economy.png)

1. Open **Economy > Overview** and use the arrows beside the year to choose the reporting year.
2. Review the invoice list and the **Months**, **Quarters**, and **Years** summaries. Totals come from issued invoices grouped by the start of the invoice period. These are billed totals, including invoices that are still outstanding.
3. Double-click an issued invoice row to open its saved PDF. Choose **Export CSV** and select a location to save the overview for a spreadsheet.

### Record totals from before you used the Ledger

Use this only for historical monthly totals that were kept outside the Ledger.

1. Open **Application > Settings**. Under **Economy**, turn on **Admin Mode**, set **First application month** to the first month covered by Ledger invoices, and choose **Save**.
2. Open **Economy > Overview**. Enter **Net** and **VAT** amounts for eligible months before that cut-over. Months with issued Ledger invoices are read-only.
3. Choose **Save manual totals** to keep the amounts. Use **Cancel edits** to discard them. To remove a manual entry, clear both values or set both to zero, then save.
4. Review the updated totals. The CSV distinguishes these entries from issued invoice amounts. The Ledger switches off **Admin Mode** at the next launch.

For help recovering an invoice or locating a missing PDF, see [troubleshooting](troubleshooting.md).
