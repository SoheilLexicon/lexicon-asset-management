# Local test results — 2026-12-17

- Build on .NET 10.0.401: passed, zero warnings and zero errors after package upgrade to 10.0.16.
- New SQL Express database Lexicon_AssetManagement_Final created; two migrations applied; four categories, Identity tables, asset table and foreign key verified.
- Anonymous homepage and registration page: passed.
- Anonymous inventory and API blocked: passed.
- User sign-in and read API: passed.
- User denied access to create/edit/delete: passed.
- Admin sign-in: passed.
- Admin create and read persisted (including decimal 123.45): passed.
- Invalid category and missing antiforgery token rejected: passed.
- Admin update, search and delete: passed.
- Dashboard loads API script: passed; endpoint returned JSON.
- New registration, local confirmation link, login and ordinary access: passed.
- Temporary QA asset and registration test account removed; three fictional sample assets remain.
- First form-post test lacked Razor hidden culture fields; repeated with the actual form fields, then passed.
- Development certificate untrusted; automated local loopback HTTPS tests only bypassed certificate verification in the test client.
- Desktop public homepage screenshot visually reviewed. Authenticated browser screenshots and narrow-screen visual validation remain. Public deployment and actual email delivery are out of scope.
