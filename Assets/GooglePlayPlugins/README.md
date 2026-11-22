Google Play Plugins for Unity (In-App Review), from https://dl.google.com/games/registry/unity
(com.google.play.review 1.8.2, com.google.play.core 1.8.4, com.google.play.common 1.9.1; Apache 2.0, see LICENSE.md).
Placed as plain folders instead of UPM packages: the External Dependency Manager is already in Assets
(via Google Mobile Ads) and reads the Editor/Dependencies.xml files for the Android libraries.
Used by Assets/Scripts/ReviewPrompt.cs (Android only).
(The Play Instant loading screen of Common, not used here, is left out: it used an API that is obsolete in Unity 6.)
