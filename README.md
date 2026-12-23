# PlantCheck

The submission contains source code. The SDK, live database, private settings and local passwords stay on the development Mac. On that Mac, launch Start.command from the original Assignment folder. Open http://localhost:5168 and keep the terminal open. Stop with Control-C.

For another computer, install the .NET 10 SDK and Codex CLI, run `codex login` with ChatGPT and verify with `codex login status`. From PlantCheck run `dotnet run --urls http://localhost:5168`. Use the CodexModel environment variable if your account uses a different image-capable model. CodexPath can specify the executable.

## Accounts for local testing only

On a fresh installation the first run creates **Alex** and **Sam**. Open `demo-accounts.local.json` next to this README to see their randomly generated passwords. Keep the file private. SQLite stores only salted password hashes and preserves the accounts across restarts.

Each sign-in replaces that account’s previous session. Cookies expire after two hours. Sign out after testing. Use localhost only.

## Cloudinary

Copy cloudinary.example.json to cloudinary.local.json beside this README if the local file does not exist. Fill in CloudName, ApiKey and ApiSecret from your own Cloudinary free account. Keep the local file private. The application also accepts Cloudinary__CloudName, Cloudinary__ApiKey and Cloudinary__ApiSecret environment variables. Never submit the local file, SQLite files or .tools.

Use a non-sensitive leaf photo. Codex CLI sends the photo for analysis under your ChatGPT account. Cloudinary receives one original after successful analysis. Its delivery URLs are public to anyone with the link. The app itself checks ownership on both history and result pages.

## Structure

The Blog.Web image repository and Recipe Manager repository examples in Full informed the MVC structure. The Razor views use the supplied PlantCheck layouts. EF Core uses a local SQLite database instead of SQL Server on macOS. PlantCheck/plantcheck.db is created at first run. Stop the app before copying the database and keep any associated WAL files with it.

## Postman

1. Sign in as Alex at http://localhost:5168. In browser developer tools copy the value of PlantCheck.Session from Cookies. In Postman open Cookies, add localhost and save `PlantCheck.Session=VALUE; Path=/; HttpOnly; SameSite=Strict`. Use the same hostname throughout.
2. Open POST http://localhost:5168/api/analyse. Choose Body, form-data, key image, type File. Select SectionB/plant.png or another JPEG or PNG. Allow two minutes for Codex. Postman sets the multipart boundary automatically.
3. Keep the cookie and select SectionB/unsupported.txt. Send again. Remove the cookie from Postman, reselect the PNG and resend. Keep cookie values outside screenshots.
4. After a successful check, open its returned URL in the signed-in browser. Restart PlantCheck and check History. Sign in as Sam and visit Alex's result URL. Expect 404.
5. The collection in SectionB provides the requests and status checks. Select local files again if Postman asks. The included PNG is the supplied plant interface reference. A standalone photo gives a clearer view.

## Submission

Include the PlantCheck source, SectionB, the example configuration and this README. Do not zip the entire working directory. It contains private configuration and local tools.

## Optional verification

With Python 3 and requests installed, run `python3 Tests/test.py` against the running localhost app. This signs Alex in and out, invalidating any earlier Alex cookie. Run it before copying a session into Postman. Run `python3 Tests/verify.py` to check the success path, ownership and restart in a temporary project on port 5179. It calls the real Codex CLI with the supplied screenshot and substitutes a test image repository only in that copy. It does not test the Cloudinary account. On this Mac the app prefers the CLI bundled with ChatGPT because the older standalone CLI could not load the current model catalogue.

## Leaf progress

Take a follow-up photo of the same leaf under similar lighting. In History, select two checks and choose Compare photos. The earlier and later photos, dated observations and care advice appear together. The server checks ownership on both records. Comparing does not trigger a new upload or a new AI request.

## Course material used

- The ASP.NET Core MVC exam notes and Blog.Web in ADS.zip informed the Razor views, controller actions, dependency injection and image repository.
- The class practice ZIP’s CloudinaryImageRepository shows how to upload an IFormFile stream through CloudinaryDotNet. PlantCheck retains the public ID and secure URL and derives two delivery sizes from the same original.
- Recipe Manager worksheet 4 and its completed practice solution informed the repository interface and scoped EF Core implementation. PlantCheck adds owner filters and asynchronous queries.
- The course uses .NET 8 and SQL Server. This Mac version uses .NET 10 and SQLite. The Codex integration, cookie session checks and progress comparison are specific to PlantCheck.
