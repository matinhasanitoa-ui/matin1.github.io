# MATIN Android Starter

A minimal Android app used by MATIN CODE STUDIO's cloud build workflow.

## Cloud build
- Workflow: `.github/workflows/matin-build.yml`
- Target: `android`
- Project path: `projects/android-starter`
- Gradle task: `assembleDebug`

The APK is published as the `matin-android-build` GitHub Actions artifact.

Cloud build runner now uses the checked-in starter path by default.

CI trigger check.
