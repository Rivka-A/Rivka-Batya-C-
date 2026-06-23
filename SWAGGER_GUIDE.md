# מדריך שימוש ב-Swagger – GatherUp

## הפעלת הפרויקט
```
cd GatherUp.API
$env:ASPNETCORE_ENVIRONMENT="Development"; dotnet run
```
כתובת Swagger: http://localhost:5000/swagger

---

## משתמשי המערכת לבדיקה
| שם | אימייל | סיסמה (= שם) | תפקיד |
|---|---|---|---|
| Yossi Cohen | yossi@example.com | Yossi Cohen | מנהל באירוע 501, משתתף באירוע 502 |
| Shira Katz | shira@example.com | Shira Katz | מנהל באירוע 502 |
| Avi Levi | avi@example.com | Avi Levi | מארח באירוע 501 |
| Dana Israeli | dana@example.com | Dana Israeli | משתתף באירועים |
| Ronit Shalom | ronit@example.com | Ronit Shalom | משתתף באירועים |

> **הסבר:** הסיסמה היא השם המלא של המשתמש (כך מוגדר ב-UserService.Login)

---

## תרחיש 1 – כניסה כמנהל ועבודה עם אירוע שבניהולו

### שלב 1 – לוגין כ-Yossi (מנהל)
**POST** `/api/auth/login`
```json
{
  "email": "yossi@example.com",
  "password": "Yossi Cohen"
}
```
העתיקי את ה-`token` מהתשובה, לחצי על "Authorize" בראש הדף והכניסי:
```
Bearer <הטוקן שקיבלת>
```

### שלב 2 – צפייה באירוע שבניהולו
**GET** `/api/events/by-manager/1`

### שלב 3 – צפייה בפרטי אירוע ספציפי
**GET** `/api/events/501`

### שלב 4 – צפייה במשתתפי האירוע
**GET** `/api/participants/by-event/501`

### שלב 5 – יצירת סקר חדש לאירוע
**POST** `/api/polls/create/501`
```json
{
  "title": "סקר תפריט ארוחת ערב",
  "description": "בחירת תפריט לאירוע",
  "questions": [
    {
      "id": 10,
      "questionText": "איזה מנה ראשונה מועדפת?",
      "options": ["מרק עוף", "סלט קיסר"],
      "participantResponses": []
    }
  ]
}
```

### שלב 6 – הוספת משתתף חדש לאירוע
**POST** `/api/participants/add-to-event/501`
```json
{
  "id": 103,
  "name": "Tal Mizrahi",
  "email": "tal@example.com",
  "isAttending": null,
  "hasPaid": false,
  "amountContributed": 0,
  "mailingPreferences": []
}
```

### שלב 7 – שליחת הזמנות למשתתפים שלא ענו
**POST** `/api/participants/by-event/501/send-invitations`
```json
"https://gatherup.app/invite/501"
```

### שלב 8 – עדכון פרטי האירוע
**PUT** `/api/events/501`
```json
{
  "updatedEvent": {
    "id": 501,
    "title": "כנס טכנולוגיה 2026 – מעודכן",
    "description": "כנס שנתי לאנשי טכנולוגיה",
    "date": "2026-07-25T00:00:00",
    "location": "אולם אירועים מרכזי, תל אביב",
    "managerId": 1,
    "hostId": 10,
    "participantIds": [101, 102],
    "vendorIds": [201],
    "pollIds": [301]
  },
  "changeDescription": "תאריך האירוע הוקדם ב-3 ימים"
}
```

### שלב 9 – שליחת הודעה לכל המשתתפים
**POST** `/api/events/501/notify-all`
```json
{
  "subject": "עדכון חשוב לגבי האירוע",
  "message": "שימו לב, תאריך האירוע השתנה ל-25/07/2026"
}
```

### שלב 10 – צפייה בתוצאות סקר
**GET** `/api/polls/301/results`

---

## תרחיש 2 – Yossi כמשתתף באירוע אחר

### שלב 1 – לוגין כ-Yossi (כנ"ל)
**POST** `/api/auth/login` (כנ"ל)

### שלב 2 – צפייה באירועים שבהם הוא משתתף
**GET** `/api/events/by-participant/100`

### שלב 3 – אישור השתתפות
**PUT** `/api/participants/100/confirm`
```json
true
```

### שלב 4 – הצבעה בסקר
**POST** `/api/polls/302/vote`
```json
{
  "questionId": 3,
  "participantId": 100,
  "answer": "בופה"
}
```

### שלב 5 – עדכון העדפות התראות
**PUT** `/api/participants/100/preferences`
```json
["EventUpdated", "PollCreated"]
```

### שלב 6 – צפייה בתוצאות הסקר
**GET** `/api/polls/302/results`

---

## תרחיש 3 – כניסה כמשתתף רגיל

### שלב 1 – לוגין כ-Dana
**POST** `/api/auth/login`
```json
{
  "email": "dana@example.com",
  "password": "Dana Israeli"
}
```

### שלב 2 – אישור השתתפות
**PUT** `/api/participants/101/confirm`
```json
true
```

### שלב 3 – הצבעה בסקר
**POST** `/api/polls/301/vote`
```json
{
  "questionId": 1,
  "participantId": 101,
  "answer": "22/07/2026"
}
```

---

## סיכום הניתובים
| פעולה | Method | URL |
|---|---|---|
| לוגין | POST | `/api/auth/login` |
| צפייה באירוע | GET | `/api/events/{id}` |
| אירועים לפי מנהל | GET | `/api/events/by-manager/{id}` |
| אירועים לפי משתתף | GET | `/api/events/by-participant/{id}` |
| יצירת אירוע | POST | `/api/events` |
| עדכון אירוע | PUT | `/api/events/{id}` |
| משתתפי אירוע | GET | `/api/participants/by-event/{id}` |
| הוספת משתתף | POST | `/api/participants/add-to-event/{id}` |
| אישור השתתפות | PUT | `/api/participants/{id}/confirm` |
| עדכון העדפות | PUT | `/api/participants/{id}/preferences` |
| יצירת סקר | POST | `/api/polls/create/{eventId}` |
| הצבעה בסקר | POST | `/api/polls/{id}/vote` |
| תוצאות סקר | GET | `/api/polls/{id}/results` |
| שליחת הזמנות | POST | `/api/participants/by-event/{id}/send-invitations` |
| הודעה לכל המשתתפים | POST | `/api/events/{id}/notify-all` |
