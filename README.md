
# Pholith's Mods for Oxygen Not Included

## My Steam Page
There are more details on the mods on steam:
[<img src="https://community.akamai.steamstatic.com/public/images/sharedfiles/banner_browse_workshop.jpg"/>](https://steamcommunity.com/profiles/76561198263471888/myworkshopfiles/?appid=457140&sort=score&browsefilter=myfiles&view=imagewall)

# Installation instructions 📃

### With Steam
You can install the mods by Steam just by click on "subscribe".

### Manually (Epic users can only do this)
To download the mods, you need to click on "Clone or download" and "Download ZIP".
You can also download mods on Steam from http://steamworkshop.download/ 📥

If the mod is not on Steam and you want to manually install it, you can try this.
Place the mods in the folder: Documents/Klei/OxygenNotIncluded/mods/local/
If the folder doesn't exist, create it.
* .../Documents/Klei/OxygenNotIncluded/mods/
  * local/
    * SomeMod/
      * SomeMod.dll
    * AnotherMod/
      * AnotherMod.dll

 On MAC, the path looks like: `/Users/****(username)/Library/Application Support/unity.Klei.Oxygen Not Included/mods/?????????`

 On Linux, the path is: `~/config/unity3d/Klei/Oxygen Not Included/mods/Dev/`

### Building the mods (for developers)

The solution targets .NET Standard 2.1 and requires a .NET SDK, NuGet package restore, and the compatible Oxygen Not Included managed assemblies in `src\packages\GameLibs`.     
The `PholithDuplicant` project also needs `DuperyFixed.dll`.
`Void` references `CarePackageMod\CarePackagesMod.dll`. 
Copy the required game DLLs from your installation rather than committing them to this repository.

After building, all DLLs except the mod's own DLL and all `.deps.json` files are deleted from the output and, when deployment is enabled, from the mod's development deployment folder, including its subfolders. Other stale deployment files are not cleaned automatically. Dependencies not merged into the mod DLL must be provided by the game or another available source at runtime.

Mod-specific build options are grouped in `PropertyGroup Label="ModBuild"` in the relevant project files.    
`ModNeedsRepack` enables dependency merging (PLib most of the time).    
`ModCopyAssets` enables copying the mod's resources (Animations, translation...).    
Set the MSBuild property `DeployMods=false` to disable deployment or `DevModsDirectory` to change its destination.

## Want to translate my mods in your languages ?
🌐 🇲🇫 🇮🇹 🇩🇪 🇹🇷 🇸🇯 🇵🇸 🇨🇳 🇰🇷 ...   
Some mods are localizable and you can contribute to add your languages to my mods.
Only mods with a translations folder can contains translations *(or I need to add one, can be done if needed)*
Examples: src/ILoveSlicksters/translations

### Steps
- Launch the game with the mods activated
- Search the mod strings template (.pot file) in:  D:\Documents\Klei\OxygenNotIncluded\mods\strings_templates    
- Open and edit the file with [POedit](https://poedit.net/) or an [alternative](https://alternativeto.net/software/poedit/about/)
- Export it to .po
- Send me the file and tell me for which mod it is 
- Than I upload it on steam and everyone can access it

## Feedbacks, suggestions, contact, bugs and help 💌
If you have some problems or suggestions on my mods. Don't hesitate to open a github issue, you also can ask me on my discord server: https://discord.gg/cmZUWYT    
You can also find me on the [official Oxygen Not Included discord server](https://discord.com/invite/oxygennotincluded) with the Pholith name.

## Where are the log files ?
Official documentation here:     
https://support.klei.com/hc/en-us/articles/360029555392-Logs-and-Useful-Information-for-Bug-Reports

# Support me / Donations 💜
<img src="https://upload.wikimedia.org/wikipedia/commons/8/82/Patreon_logo_with_wordmark.svg" width="110" />

You can support me and encourage me to make new mods with donations.    
My work is free, the source are online for educational and review purpose.
 I create and maintain mods out of passion and like to share my creativity with the community. 

Patreon: https://www.patreon.com/pholithmods 


# Special thanks 💛
To [@pardeike](https://github.com/pardeike), creator of [Harmony](https://github.com/pardeike/Harmony), the library that made oni modding possible.  
To [@PeterHan](https://github.com/peterhaneve), author of [PLib](https://github.com/peterhaneve/ONIMods/tree/master/PLib) and for his enormous help.    
To [@Sgt-Imalas](github.com/Sgt-Imalas) who helped me a lot to develop and maintain my mods throught years.
To [@03GuB](https://github.com/03GuB) who drawed some beautiful animation in the oni style for some mods.

