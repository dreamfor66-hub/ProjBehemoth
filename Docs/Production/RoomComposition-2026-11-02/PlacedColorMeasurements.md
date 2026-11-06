# Actual composed color comparison

Source: final `verify/Screens/Door-B{act}-{theme}-Data_RoomObject_보스입구-0.png`, all1920×1080 actual Unity frames. These are measurements of installed material patches in complete rooms, not isolated PNG averages or a universal art pass threshold. Actual DD04/03 and approvedB1 were also opened for visual comparison; different games' compressed screenshots are not numerically color-matched.

Each value is mean RGB of a5×5pixel patch; Y is linear-sRGB relative luminance calculated from that mean. Positions derive from each actual leaf rectangle in Manifest.csv (Unity bottom-origin converted to image top-origin): dark leaf panel(u=.18,v=.32), lion gold(.44,.74), red panel(.25,.78), neighboring masonry(1.23,.44). Actual sample centers B1:903/527,950/391,916/378,1092/488; B2:903/540,949/401,915/387,1092/500; B3:903/538,950/393,915/379,1093/497. None is under the navigation plaque or player.

|Context|Dark panel RGB /Y|Gold RGB /Y|Red RGB /Y|Masonry RGB /Y|
|---|---|---|---|---|
|B1 Base|19.0/18.9/19.2 .0065|85.8/66.3/37.8 .0603|42.7/7.8/6.8 .0069|31.9/34.3/34.6 .0159|
|B1 oldguard|17.8/17.8/18.2 .0060|82.4/63.7/36.6 .0557|40.6/7.6/6.2 .0064|30.8/32.0/32.5 .0143|
|B1 oath|20.1/20.0/20.4 .0070|89.3/68.6/39.5 .0649|44.5/8.1/7.2 .0074|31.9/34.3/34.6 .0158|
|B2 Base|26.8/26.6/27.5 .0108|114.9/90.1/53.4 .1123|56.7/12.2/10.2 .0115|26.5/31.5/33.6 .0134|
|B2 oldguard|26.7/26.5/27.3 .0107|114.4/89.7/53.2 .1113|56.5/12.2/10.0 .0114|26.5/31.5/33.6 .0134|
|B2 oath|19.0/18.9/19.6 .0065|91.1/70.9/40.5 .0688|43.2/7.9/7.0 .0070|19.0/22.9/24.8 .0082|
|B3 Base|18.2/18.2/18.6 .0061|84.4/65.3/37.0 .0585|41.6/7.8/6.5 .0067|30.2/31.0/31.0 .0136|
|B3 oldguard|17.1/17.0/17.4 .0056|80.9/62.4/35.7 .0536|39.3/7.2/6.0 .0061|28.6/29.3/29.6 .0124|
|B3 oath|19.2/19.0/19.5 .0065|87.2/67.1/38.5 .0621|43.2/7.9/7.0 .0070|31.2/31.9/32.0 .0142|

Observed interpretation: the black panel stays near-neutral, gold stays warm, and the red panel stays red even where neighboring B2 masonry is blue-green. Brightness varies with the displayed room and local support region; B2 base gold is brighter than B1/B3, which preserves the focal emblem rather than making every material equally dark. Original masonry, not a separate khaki replacement jamb, determines the frame color and ink geometry. The actual full-room review still determines whether those relationships are appropriate; these samples do not establish perspective, ink quality, or all other material patches by themselves.

## Changed wall object, final actual frames
Source: final `artfinish/Screens/ReplacedMechanism-B{act}-{theme}-Data_RoomObject_벽장치-0.png`. Same5×5mean/Y method. Iron patch(.48,.67) and wrapped leather(.5,.12) within the actual object rectangle, resulting centers823/398 and826/509. The fixture mounts on an intact wall, not a door opening.

|Context|Iron RGB /Y|Leather RGB /Y|
|---|---|---|
|B1 Base|30.0/29.4/30.6 .0127|41.0/28.1/18.7 .0135|
|B1 oldguard|28.0/28.2/29.3 .0118|39.7/27.1/17.9 .0128|
|B1 oath|30.4/30.8/31.8 .0136|42.6/29.5/19.7 .0146|
|B2 Base|37.1/37.4/38.8 .0189|52.1/35.9/25.2 .0206|
|B2 oldguard|36.0/36.2/37.4 .0178|50.6/34.8/24.2 .0195|
|B2 oath|30.4/30.8/31.8 .0136|42.6/29.5/19.7 .0146|
|B3 Base|28.1/28.4/29.7 .0119|40.0/27.3/18.2 .0129|
|B3 oldguard|27.4/27.9/29.1 .0115|39.2/26.9/17.8 .0126|
|B3 oath|28.6/29.1/30.3 .0124|40.6/28.0/18.5 .0134|

The metal remains near-neutral charcoal while the grip stays warm brown. Neither takes neighboring red trim/blue torch hue as a material recolor. Both remain low-value under all contexts, with the narrow edge light carrying the round symbol; no independent ochre stone slab remains. This is actual rendered material evidence rather than a statement about neutral tint parameters alone.
