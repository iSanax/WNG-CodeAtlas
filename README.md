# WNG CodeAtlas [1.1.0]

Hi, thanks in advance for the help.
The goal of this mod is to finish rewriting a feature that will allow remembering waypoints along with their name, icon, and color—regardless of which mod they come from.
iSanax

Here is what the sample data looks like; as you can see, it doesn't reveal anything private:
```txt
game:leavesbranchy-grown4-birch
game:looseflints-granite-free
game:loosestones-granite-free
game:muddygravel
game:soil-medium-normal
game:tallgrass-medium-free
game:tallgrass-mediumshort-free
game:tallgrass-short-free
game:tallgrass-veryshort-free
```
Thanks to this, I'll be able to test and implement a feature that allows assigning waypoints to specific groups. For example, as you can see below, we have several things that start with "game:tallgrass", and the rest just describes their appearance, which could be called a subcategory:
```txt
game:tallgrass-medium-free
game:tallgrass-mediumshort-free
game:tallgrass-short-free
game:tallgrass-veryshort-free
```
On the other hand, in the case of animals, hen and rooster can be mapped to a single chicken icon, whereas leopardsnow and lion are different animals, so it seems to me it would be better for them to have separate icons.
```txt
game:cat-leopardsnow-adult-female
game:cat-lion-adult-male
game:chicken-hen
game:chicken-rooster
```
The files are located, for example, on Windows at:
```txt
C:\Users\user\AppData\Roaming\VintagestoryData\ModData\WNG CodeAtlas
```
You can easily get there by pressing Win + R and typing:
```txt
"%appdata%\VintagestoryData\ModData\WNG CodeAtlas"
```
I'd appreciate it if someone could send these files to me on this Discord in the #file channel.

Source:
discord: https://discord.gg/MQkc86JA2
mod: https://mods.vintagestory.at/wngcodeatlas