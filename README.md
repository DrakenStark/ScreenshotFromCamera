As a favor to some folks, I've polished up a tool I've been using to make my own renders within the Unity Editor. I know Blender can do way better, but this isn't meant to compete with it. This is a tool for folks to be able to easily take screenshots for any reason with ease.

No AI wrote any portion of the code within this script. I did leave behind some commented out code, but it's there to show some iteration I was doing beforehand. Maybe it could save someone some time if anyone wants a bit more freedom with RenderTexture settings or skipping the save prompt.

How to use:
- Make a new Camera GameObject if there isn't an existing one pointed and setup how you want it.
- Drop the script on any desired GameObject with a Camera component.
- Take your screenshots by pressing the "Render to PNG" button.

Recommendation for Stickers of Avatars:
Most platforms will accept 512 x 512 for stickers. You can also enable the Ignore Skybox option to take screenshots with a transparent background with most avatar projects. Heavily recommend making a new hierarchy copy of your avatar for each pose you want to make, that way you can easily make any tweaks later on.
