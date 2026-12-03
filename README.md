# Shadow & Light

A 2D light-and-shadow puzzle for Android (landscape). You move a lantern, the shadows of floating blocks change, and a small hero walks across the shadows to the door.

Course project: Game Development Fundamentals, Narxoz University (RK2).

## Status

- Assignment 8-9: Main Menu, HUD and Pause screens.
- Assignment 10: lantern on a rail, shadow bridges, auto-walking hero with lives and checkpoints, three enemy types (Patroller, Shooter, Charger) that react to the lantern light, one level with all three.
- Art pass (11 Nov): hand-painted wall, ground, door, lantern slider and flame HUD, smoke-textured shadow bridges, a glowing companion orb that follows the hero, animated enemies from my own sprite sheets.
- Assignment 11: data in ScriptableObjects (stats, levels), three levels built from data, JSON save with safe loading, level select, reset progress.
- Assignment 12 (sound pass): AudioMixer (Master, Music with a child Tracks, SFX), 11 sound events with random pitch and clip variation, menu and level music with a 1 s crossfade, volume sliders in dB that are saved and applied at launch, the music softens on pause (snapshots Normal and Paused). A spawn door and a short fade-in at the start of a level, new wall variants and props for levels 2 and 3.

- Assignment 13 (juice pass): post-processing, six particle bursts, a hero flash and dissolve Shader Graph, camera shake and hit stop.
- Assignment 14-15 (release sprint): signed Android build (`com.dissolvedgames.shadowlight`), pooled projectiles, Google AdMob test ads (banner, interstitial, rewarded), English, Russian and Kazakh UI, store page draft.

Third-party: Google Mobile Ads Unity plugin (OpenUPM, Apache License 2.0), used with Google's test ad units only. Cyrillic and Kazakh letters use Liberation Sans (SIL OFL, included with TextMesh Pro) as a fallback font.

## Requirements

- Unity 6000.3.23f1, Universal 2D template (URP)
- Input System package
- Target platform: Android, landscape

## How to open

1. Clone the repository.
2. Add the project folder in Unity Hub and open it with Unity 6000.3.23f1.
3. Open `Assets/_Project/Scenes/MainMenu.unity` and press Play.
4. To check the layout on different phones, switch the Game view to Simulator.

## UI screens

- **Main Menu:** title, Play, Quit.
- **HUD:** three flames (instead of hearts), level number, pause button (top right), light slider (bottom, lantern handle, the whole bar is draggable).
- **Pause:** Resume, Restart, Menu. Time stops via `Time.timeScale`.

All screens use Canvas Scaler (Scale With Screen Size, 1920x1080, Match 1), anchors and a SafeArea panel. Tested in Device Simulator on 16:9, a notch phone (19.5:9) and a 4:3 tablet.

## Project structure

```
Assets/_Project/
  Scenes/     MainMenu, Game
  Scripts/    game scripts (one class per file)
  Data/       stats and level assets (ScriptableObjects)
  Audio/      MainMixer, SoundBank, Music/, Sfx/
  Prefabs/    Patroller, Shooter, Charger, Projectile, AudioManager, Levels/ (layouts), Backgrounds/
  Sprites/    hero frames, StoneSlab, Concept/, UI/ (slider, flames), Scene/ (wall tiles, ground, doors, props), Backgrounds/, Enemies/ (frames per enemy)
  Animations/ Hero.controller, HeroIdle, HeroWalk, HeroFall
  Materials/  Shadow, Laser, SpriteUnlit, SpriteLit
```

## Art sources

| Asset | Source |
|---|---|
| HeroSide 1.png, HeroWalk.png, HeroIdle.png, HeroFall.png | Hooded hero, generated with Unity AI (Gemini 3.1 Flash) from a text description of the author's design; background removed with Unity AI (Photoroom Background Removal) |
| Concept/HeroConceptA.png, HeroConceptB.png | Author's character concepts (style reference only) |
| HeroSheet.png | First hero concept (made with Gemini), no longer used in the game |
| StoneSlab.png | Generated with Unity AI (Gemini 3.1 Flash), background removed with Unity AI (Photoroom Background Removal) |
| UI/SliderLantern, SliderTrack, SliderFill, FlameLit, FlameSpent | Generated with Unity AI (Gemini 3.1 Flash), background removed with Unity AI (Photoroom Background Removal), cropped with an editor script |
| Scene/WallTile.png, ShadowSmoke.png | Generated with Unity AI (Gemini 3.1 Flash, texture mode), tileable |
| Scene/GroundBlock, DoorArch, HangingRock, Brazier | Generated with Unity AI (Gemini 3.1 Flash), background removed with Unity AI (Photoroom Background Removal) |
| Scene/SpawnDoor.png | Generated with Unity AI (Nano Banana 2.1, DoorArch used as a style reference, prompt: a darker closed entrance door), background removed with Unity AI (Photoroom Background Removal), trimmed with an editor script |
| Scene/WallTile_Damp.png | Damp mossy variant of WallTile for level 2, generated with Unity AI (Gemini 3.1 Flash texture mode) with WallTile as a style reference |
| Scene/WallTile_Warm.png | Dry warm variant of WallTile for level 3, generated with Unity AI (Gemini 3.1 Flash texture mode) with WallTile as a style reference; saturation lowered with ffmpeg |
| Scene/WallBanner.png | Generated with Unity AI (Nano Banana 2.1, Brazier used as a style reference), background removed with Unity AI (Photoroom Background Removal), trimmed with an editor script |
| Scene/WallRingChain.png, WallTorchBracket.png | Generated with Unity AI (Nano Banana 2.1, Brazier used as a style reference), background removed with Unity AI (Photoroom Background Removal), trimmed with an editor script |
| Scene/RingRipple.png, MistPuff.png | Generated by code (soft ring and soft dot for the footstep ripple and motes on shadow bridges), no AI |
| UI/ButtonFramePressed.png, ButtonFrameLocked.png | Made from ButtonFrame.png with an editor script (pressed: brighter and warmer, locked: darker and desaturated), same 9-slice border, no AI |
| Scene/Ground_Damp.png, Ground_Warm.png, Ground_Frost.png, Ground_Ash.png, Ground_Overgrown.png | Ground variants for levels 2 and 3 (Damp, Warm, used now) and for future levels 4-6 (Frost, Ash, Overgrown, not used yet). Each one is GroundBlock.png edited with Unity AI (Nano Banana 2.1, edit with prompt: replace the moss and recolor the stones), background removed with Unity AI (Photoroom Background Removal), cropped and fitted to the size of GroundBlock (895 x 891) with an editor script so the 9-slice border is the same |
| Scene/WallTile_Frost.png, WallTile_Ash.png, WallTile_Overgrown.png | Wall tiles for future levels 4-6 (not used in a level yet, only in the prepared prefabs Bg_04 to Bg_06). Generated with Unity AI (Scenario Texture, tileable, WallTile as a style reference) |
| UI/Padlock.png | Lock icon for locked level buttons. Generated with Unity AI (Nano Banana 2.1, ButtonFrame and WorldLantern as style references), background removed with Unity AI (Photoroom Background Removal), cropped with an editor script |
| UI/TitlePlaque.png | Main menu title sign with two lanterns on chains. Generated with Unity AI (Nano Banana 2.1, WorldLantern and PanelFrame as style references), background removed with Unity AI (Photoroom Background Removal), cropped with an editor script. The lantern glow is a separate code-made sprite (UI/SoftGlow.png, radial gradient, no AI) |
| Effects/Spark.png, Ember.png, Wisp.png | Particle textures on a black background for additive particles (week 13). Generated with Unity AI (Nano Banana 2.1, text prompts only); an editor script lowered the black level and faded the edges, imported at max size 256 |
| UI/LanternHanging.png, RailRod.png | Lantern hanging from a roller on a rail (24 Nov replacement of the lantern in the world and in the slider) and the iron rod of the rail. SliderLantern.png was edited with Unity AI (Nano Banana 2.1, edit with prompt: add a small trolley wheel above the ring), background removed with Unity AI (Photoroom Background Removal); the rod strip was cut from the same picture and the rod was erased from the lantern, cropped with an editor script. The sprite pivot is set on the lantern body so the light and the shadow projection stay at the same point |
| Scene/DoorArch_Damp, DoorArch_Warm (levels 2 and 3, used), DoorArch_Frost, DoorArch_Ash, DoorArch_Overgrown (future levels 4-6, not used yet); SpawnDoor_Damp, SpawnDoor_Warm (used), SpawnDoor_Frost, SpawnDoor_Ash, SpawnDoor_Overgrown (not used yet) | Themed doors. Each is DoorArch.png or SpawnDoor.png edited with Unity AI (Nano Banana 2.1, edit with prompt: recolor the stones and replace the moss for the theme), background removed with Unity AI (Photoroom Background Removal), cropped and fitted to the size of the original (same pivot and pixels per unit) with an editor script |
| Store/AppIcon.png, AppIcon_Store512.png, AppIcon_Foreground.png, AppIcon_Background.png | App icon (lantern with a warm halo). AppIcon.png was generated with Unity AI (Nano Banana 2.1, LanternHanging as a style reference). The 512 px store icon was resized by an editor script; the adaptive Android layers were made by a script (the foreground keeps the lantern and its glow, the background is a violet gradient) and set in Player Settings |
| Store/FeatureBanner.png, FeatureGraphic_1024x500.png | Google Play feature graphic. The scene (lantern on a rail, slab and a shadow bridge with the hero) was generated with Unity AI (Nano Banana 2.1, LanternHanging and SlabA as style references); the final 1024 x 500 picture was composed by a script in Unity (the picture with a soft edge on the right, title in the Cinzel font on the left) |
| UI/RailStopper.png, Scene/RailMount.png | Rail buffer stop (clamp with a bronze bumper) and wall mount for the rail rod. Generated with Unity AI (Nano Banana 2.1, LanternHanging and RailRod as style references), background removed with Unity AI (Photoroom Background Removal), the thick rod pieces erased and the pictures cropped with an editor script |
| Scene/Rail.png, WorldLantern.png | Copies of the slider track and lantern art with other pixels-per-unit (no longer used since the hanging lantern, kept for now) |
| Scene/Orb.png | Generated by code (radial gradient), no AI |
| Scene/SlabA.png, SlabB.png, SlabShelter.png | Generated with Unity AI (Gemini 3.1 Flash, SlabA used as a style reference for the other two), background removed with Unity AI (Photoroom Background Removal), cropped with an editor script |
| Scene/BrazierCold.png | Edited from Brazier.png with Unity AI (Gemini 3.1 Flash, edit with prompt: fire removed), background removed with Unity AI (Photoroom Background Removal), fitted to the Brazier canvas with an editor script |
| Backgrounds/HangingRoots.png, CeilingCrack.png, ArchWindow.png | Generated with Unity AI (Gemini 3.1 Flash), background removed with Unity AI (Photoroom Background Removal), trimmed and edge-feathered with an editor script |
| Backgrounds/LightShaft.png | Generated by an editor script (gradient beam), no AI |
| Fonts/Cinzel.ttf, Cinzel-OFL.txt, Cinzel SDF.asset | Cinzel font by The Cinzel Project Authors (github.com/NDISCOVER/Cinzel), downloaded from Google Fonts, licensed under SIL Open Font License 1.1 (license text next to the font); Cinzel SDF.asset is the TextMeshPro font asset made from it |
| UI/ButtonFrame.png, PanelFrame.png, RoundButton.png | Generated with Unity AI (Game UI Elements Flux), background removed with Unity AI (Photoroom Background Removal), trimmed with an editor script, 9-slice borders set by hand |
| UI/EmberFull.png, EmberEmpty.png | Generated by an editor script (radial gradients), no AI |
| Scene/SlabAShadow.png, SlabBShadow.png, SlabShelterShadow.png, StoneSlabShadow.png | Generated by an editor script (blurred silhouette of the slab), no AI |
| Enemies/* (Charger, Patroller, Shooter, Projectile) | The author's own enemy sprite sheets, background keyed out and cut into frames with an editor script; on 20 Nov the light fringe around the edges was removed with an editor script (edge colors replaced by inner colors, alpha shrunk by one pixel) |
| Pause button, panels, menu | Unity built-in UI sprites (to be replaced) |

Licenses of AI-generated assets must be checked against the Unity AI terms before the Google Play release.

## Sound sources

| File (Assets/_Project/Audio) | Source and license |
|---|---|
| Music/MenuMusic_GeminiLoop.ogg | "Where the Light Pools", generated with Gemini (Google) from the author's text prompt; converted to OGG and made loopable with ffmpeg (end crossfaded into the start) |
| Music/LevelMusic_GeminiLoop.ogg | "Beneath the Ancient Hall", generated with Gemini (Google) from the author's text prompt; converted to OGG and made loopable with ffmpeg |
| Music/MenuMusic.wav, LevelMusic.wav | Generated with Unity AI (Google Lyria 3 Clip); tried and not used |
| Sfx/Win.wav | Cut (9-12.4 s, fade-out 1.6 s, -7 dB) from "Light in the Stone Hall", generated with Gemini (Google) |
| Sfx/Lose.wav | Cut (32-37 s, fade-out 3.2 s, -3 dB) from "Winter in the Temple", generated with Gemini (Google) |
| Sfx/BrazierFire.wav | "Zazhiganie ognya i prodolzhitelnyj zvuk goreniya" from ZvukBox.ru (free file, ZvukBox license agreement allows use in games and commercial projects, attribution not required); converted and shortened with ffmpeg |
| Sfx/Footstep1-3.wav | "Footsteps on stone" by freesound_community on Pixabay (Pixabay Content License); three single steps cut with ffmpeg |
| Sfx/HeroHit.wav | "Dark impact hit" by Universfield on Pixabay (Pixabay Content License); shortened with ffmpeg |
| Sfx/HeroDeath.wav | "Fire torch whoosh 2" by Floraphonic on Pixabay (Pixabay Content License) |
| Sfx/ShooterShot.wav | "Fireball whoosh 1" by Floraphonic on Pixabay (Pixabay Content License); shortened with ffmpeg |
| Sfx/ShooterAim.wav | "Charged laser" by freesound_community on Pixabay (Pixabay Content License); rising part (4.4-5.3 s) cut and made quieter with ffmpeg |
| Sfx/ChargerWindUp.wav | "Stone block drag wood grind" by freesound_community on Pixabay (Pixabay Content License); shortened with ffmpeg |
| Sfx/PatrollerGhost.wav | "Ghost horror sound" by Dragon-Studio on Pixabay (Pixabay Content License); rising part (0.5-1.1 s) cut with ffmpeg |
| Sfx/LanternSlide.wav | "Rocks sliding" by freesound_community on Pixabay (Pixabay Content License); 6 s cut, end crossfaded into the start for a seamless loop, made louder with ffmpeg |
| Sfx/UiClickB.wav | Generated by an ffmpeg command (two decaying sine tones), no AI |
| Sfx/BrazierIgnite*.wav, UiClick*.wav, PatrollerWindUp.wav, Step*, Hit*, Shot* | Generated with Unity AI (Meta MusicGen) or by ffmpeg; tried and not used |

Pixabay Content License: free use in games, attribution not required, files must not be resold on their own.

## AI usage

- Assignment 8-9: an AI chat was used for learning and explanations, see `AI_LOG.txt`. No AI agents wrote code.
- From Assignment 10 (agents allowed by the course): Claude Code was used as a coding agent under my lead. Decisions and corrections are logged in `DECISIONS.md`.
