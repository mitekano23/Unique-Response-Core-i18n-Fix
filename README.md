# Unique Response Core - i18n Fix

An unofficial Stardew Valley patch by mitekano23. Version 1.0.0.

[Download on Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/57494) · [UCRC Wiki](https://github.com/MissCoriel/UniqueCourtshipResponseCore/wiki)

## How the fix works

The patch uses reflection to refresh the original mod's DefaultDialog and CoreDialogue dictionaries at runtime. It checks the active locale and language first, then bundled Japanese translations for Japanese players, then the default translation. If none is available, it retains the previous value.

It also repairs dialogue references and response keys, including birthdayNeutralB and rejection responses, and invalidates the affected game content caches. It leaves the original mod files untouched.

## Build

Install a recent .NET SDK and SMAPI 4.5.2 or later. In PowerShell, set SDV_GAME_PATH to your Stardew Valley installation directory and run ./compile.ps1 from this folder. The DLL is written to UniqueResponseCoreI18nFix. The original mod (misscoriel.UCRFix 2.1.7 or later) is required at runtime.

## License

The original source code of this patch is licensed under
the [MIT License](LICENSE).

This license applies only to the original code authored by
mitekano23 in the following files:

- `ModEntry.cs`
- `compile.ps1`

The bundled Japanese translation (`UniqueResponseCoreI18nFix/assets/ja.json`),
all other files, and any content derived from the original
Unique Response Core are excluded from the MIT License.

All rights to the original Unique Response Core and its
original content remain with their respective owners.

The original author of Unique Response Core is welcome to
incorporate the fixes from this patch into future updates
of the original mod.

## Credits

Original mod by MissCoriel. Thank you for allowing this unofficial patch to be shared.
