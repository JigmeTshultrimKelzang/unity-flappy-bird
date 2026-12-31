Pocket Panels: Oak & Cream
Free pixel-art UI kit: 9-slice panels, buttons, bars, checkboxes, sliders
PNG - 16-colour palette - no anti-aliasing - CC0
by Sheetwise Studio

FILES
parts/1x/<name>.png    every part at its native pixel size
parts/2x/<name>.png    the same part scaled x2 (nearest neighbour, pixel copy)
parts/4x/<name>.png    the same part scaled x4 (nearest neighbour, pixel copy)
pocket-panels-oak-cream-sheet.png   all 28 parts on one 1x sheet (160x148, 2 px gaps)
pocket-panels-oak-cream-sheet.json  name, x, y, w, h and 9-slice margins of every part
palette.hex            the 16 colours (one hex code per line)
LICENSE.txt            CC0 1.0

PARTS (1x size, 9-slice margins as left, top, right, bottom in pixels)
Part                        Size    9-slice      Use
panel_window                32x32   8,8,8,8      framed window, menus
panel_dialog                24x24   6,6,6,6      dialogue / text box (light cream)
panel_tooltip               12x12   3,3,3,3      dark tooltip, HUD backing
panel_inset                 12x12   3,3,3,3      sunken text field
slot_inventory              20x20   3,3,3,3      inventory slot (16x16 inside)
slot_inventory_selected     20x20   3,3,3,3      selected slot (gold)
icon_frame                  24x24   5,5,5,5      icon / hotbar frame (16x16 inside)
icon_frame_selected         24x24   5,5,5,5      selected icon frame (gold)
button_small_<state>        20x14   4,3,4,4      states: normal, pressed, disabled
button_medium_<state>       40x18   4,3,4,4      states: normal, pressed, disabled
button_large_<state>        64x22   4,3,4,4      states: normal, pressed, disabled
bar_frame                   48x10   3,3,3,3      frame for health / progress bars
bar_fill_health             44x6    1,3,1,2      red fill (place at x+2, y+2 in the frame)
bar_fill_progress           44x6    1,3,1,2      green fill
bar_fill_xp                 44x6    1,3,1,2      gold fill
checkbox_off / checkbox_on  10x10   -            tick box
radio_off / radio_on        10x10   -            round option button
slider_track                32x6    3,2,3,2      empty slider groove
slider_fill                 32x6    3,2,3,2      filled part of the groove (green)
slider_knob                 8x12    -            slider handle

For 2x and 4x files multiply the margins by 2 or 4 (a 1x window margin of 8 is
16 at 2x and 32 at 4x). Inside the margins every part is one flat colour and
the edges are constant along the stretch direction, so "stretch" and "tile"
give the same clean result. The pressed buttons are drawn one pixel lower
(top row empty), so they line up with the normal state when swapped.

HOW TO USE (one line per engine; turn off texture filtering for crisp pixels)
- Godot 4: add a NinePatchRect, set Texture to the PNG and Patch Margin Left/Top/Right/Bottom to the values above; set Project Settings > Rendering > Textures > Canvas Textures > Default Texture Filter to Nearest.
- Unity: import with Texture Type "Sprite (2D and UI)", Filter Mode Point, Compression None; in the Sprite Editor set Border L, T, R, B to the values above, then use an Image component with Image Type "Sliced".
- GameMaker: open the sprite, tick Nine Slice and set Left, Top, Right, Bottom to the values above; untick "Interpolate colours between pixels" in Game Options > Graphics.

Bars: draw bar_frame, then draw the fill 2 px right and 2 px down (x2 / x4 for
bigger files) and change its width to the current value.
Sliders: draw slider_track, draw slider_fill over the left part, then the knob.

LICENSE
CC0 1.0 (public domain dedication). Use anywhere, including commercial
projects, no credit required. See LICENSE.txt.
If you want to credit: "UI: Pocket Panels by Sheetwise Studio (CC0)".
