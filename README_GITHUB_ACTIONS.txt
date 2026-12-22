# Drug.AppWin.Insurance_Test - GitHub Actions build

This is a **private-repository build package** for a separate POS test plugin.
It does not contain a prebuilt test DLL. GitHub Actions will attempt the build
and publish either the DLL or diagnostic logs as an Actions artifact.

## Build target
- Assembly: `Drug.AppWin.Insurance_Test.dll`
- Target framework: .NET Framework 4.0
- Platform: x86
- Entry type intended by the project: `Drug.AppWin.Insurance.Trans`
- Test plugin XML: `RomensPlugIn_Test.xml`

## Import into GitHub (private repository only)
1. Create a new GitHub repository and set visibility to **Private**.
2. Upload the contents of this package (the `Drug.AppWin.Insurance_Test_Project`
   folder and `.github` folder) to the repository root.
3. Open the **Actions** tab and enable Actions if GitHub asks.
4. Select **Build Drug.AppWin.Insurance_Test** and click **Run workflow**.
5. Open the run. Download the artifact named
   `Drug-AppWin-Insurance-Test-<run number>`.
6. If the build fails, download the same artifact and provide `build.log`
   and `build.binlog` for diagnosis.

## Security
- Keep this repository private. Source and referenced DLLs are proprietary.
- Do not upload POS credentials, production configuration, patient data,
  signing secrets, certificates, or live API keys.
- Do not place secrets in source files or workflow YAML.
- Do not deploy the result to a production POS folder.
- This workflow only compiles and packages artifacts; it does not deploy anything.

## Important validation caveats
- The project currently references `Spire.PDFViewer` 8.3.0 as a candidate
  package. Compatibility with the original vendor control/API and licensing
  has not been proven. A successful compile does not establish runtime
  compatibility.
- The workflow verifies that an assembly exists and has a plausible size.
  It does not yet prove POS plugin loading, PDF rendering, or live医保 API behavior.
- Keep the original production `Drug.AppWin.Insurance.dll` unchanged.
