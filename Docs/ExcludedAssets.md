# Assets excluded from the repository

Some files in this project are too large for GitHub (hard limit: **100 MB per file**), so they are
**not stored in this repository**. They are listed in `.gitignore` and stay only on the machine of
whoever has them. This page says what they are and how to get them back.

## Excluded files

All three are Photoshop source archives for the **Asuna player character** textures
(`Assets/_Assets/CharacterModels/Player Model/`, originally the `FreeTestCharacterAsuna` pack).

| File (inside `Assets/_Assets/CharacterModels/Player Model/Textures/`) | Size |
|---|---|
| `AsunaHead/AsunaHeadPSDSourcefile.zip` | about 278 MB |
| `AsunaBody/AsunaBodyPSDSourcefile.zip` | about 137 MB |
| `CharacterStandardEquipment/CharacterStandardEquipmentPSDSourcefile.zip` | about 111 MB |

Each file has a matching `.zip.meta` file, which is also excluded.

## Do I need them?

**No, not to open, run or build the game.**

- They are only the editable `.psd` sources. The textures the game uses (`*Albedo.png`, `*Normal.png`,
  `*AO.png`, `*PBRMetalness.tga` and so on) are exported from them and **are** in the repository.
- Nothing in the project references these zips (no scene, prefab, material or script points to them).

You only need them if you want to edit the character textures in Photoshop.

## How to get them back

1. Get the character pack from where it came from. The pack's readme is in the project at
   `Assets/_Assets/CharacterModels/Player Model/ExampleScene+Readme/ReadmeFreeTest.pdf`.
   If it came from the Unity Asset Store, open **Window > Package Manager > My Assets**, find the
   Asuna character pack, then **Download** and **Import**.
2. Copy the three `*PSDSourcefile.zip` files from the downloaded pack into the folders listed in the table above.
3. Do not commit them. `.gitignore` already ignores them, so git will not pick them up.

> **TODO:** the exact Asset Store listing name and link were not recorded in the project.
> Whoever has the original purchase, please add the link here.

## Adding other large files

If you add anything over 100 MB, add it to `.gitignore` and list it on this page (what it is, where it
comes from, how to restore it). Files between 50 MB and 100 MB still push, but GitHub warns about them.
