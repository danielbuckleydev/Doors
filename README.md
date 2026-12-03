# Doors
The scripts and assets used for the doors can be found in the Doors.zip file.

The final door script we created in the video is **DoorPhysicsSmooth.cs**, but all the others are functional too if you only want/need those features.

# How to Create the Door
1. In Unity, attach the **DoorPhysicsSmooth** script to the hinge of your door (empty GameObject parent, or mesh object which pivots at the hinge).
2. To this object, attach a Rigidbody and HingeJoint component.
3. Adjust the HingeJoint parameters as explained in the video, or to your liking.
4. If the door's motion is jittery, you can enable rigidbody interpolation (this will interpolate the rotation between physics frames).
