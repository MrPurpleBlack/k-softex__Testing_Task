# Loans API

Service for managing customers, loans, and notifications.

Currently implemented only the sms notification strategy.
Sms implemeted with **MessageBird SMS API**.


---

## Suggestions

TODO: Add tests!

Current implementation works as a skeleton for a basic functionality. In the future I suggest to:

- Add cache layer between Service and DB so there is no latency from db query;
- Move all the notification logic to a separate microservice, implement kafka topics to trasport data and add inbox/outbox to ensure data delivery;
- Add for each customer their local timezone, for the international support, and to the loan add currency;
- Add .net Resources to support several languages.

---

## End Points

- Customer CRUD (`/customers`)
- Loan CRUD (`/loans`)
- Template create/update (`PUT /templates`)
- Notification create (`POST /notifications`) 

---

## Requirements

- A MessageBird/Bird account **only if you want to actually send SMS**.
- Link to the loans database.

---

