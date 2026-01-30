using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Geometry;

public class KeyboardCmdVelPublisher : MonoBehaviour
{
    public string topic = "/bluerov1/cmd_vel";
    public float forwardSpeed = 0.5f;      // X-axis (forward/backward)
    public float strafeSpeed = 0.5f;       // Y-axis (left/right strafe)
    public float verticalSpeed = 0.5f;     // Z-axis (up/down)
    public float rollSpeed = 0.5f;         // Roll (rotation around X-axis)
    public float pitchSpeed = 0.5f;        // Pitch (rotation around Y-axis)
    public float yawSpeed = 0.5f;          // Yaw (rotation around Z-axis)

    private ROSConnection ros;

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.RegisterPublisher<TwistMsg>(topic);
    }

    void Update()
    {
        var twist = new TwistMsg();

        // ===== TRANSLATIONS =====
        
        // Forward/Backward (ROS X-axis) - W/S keys
        if (Input.GetKey(KeyCode.W))
        {
            twist.linear.x = forwardSpeed;      // Forward
        }
        else if (Input.GetKey(KeyCode.S))
        {
            twist.linear.x = -forwardSpeed;     // Backward
        }

        // Strafe Left/Right (ROS Y-axis) - A/D keys
        if (Input.GetKey(KeyCode.A))
        {
            twist.linear.y = strafeSpeed;       // Strafe left
        }
        else if (Input.GetKey(KeyCode.D))
        {
            twist.linear.y = -strafeSpeed;      // Strafe right
        }

        // Up/Down (ROS Z-axis) - Q/E keys
        if (Input.GetKey(KeyCode.Q))
        {
            twist.linear.z = verticalSpeed;     // Up (positive Z)
        }
        else if (Input.GetKey(KeyCode.E))
        {
            twist.linear.z = -verticalSpeed;    // Down (negative Z)
        }

        // ===== ROTATIONS =====
        
        // Roll (Rotation around X-axis) - R/F keys
        if (Input.GetKey(KeyCode.R))
        {
            twist.angular.x = rollSpeed;        // Roll counterclockwise
        }
        else if (Input.GetKey(KeyCode.F))
        {
            twist.angular.x = -rollSpeed;       // Roll clockwise
        }

        // Pitch (Rotation around Y-axis) - T/G keys
        if (Input.GetKey(KeyCode.T))
        {
            twist.angular.y = pitchSpeed;       // Pitch up (nose up)
        }
        else if (Input.GetKey(KeyCode.G))
        {
            twist.angular.y = -pitchSpeed;      // Pitch down (nose down)
        }

        // Yaw (Rotation around Z-axis) - Z/C keys
        if (Input.GetKey(KeyCode.Z))
        {
            twist.angular.z = yawSpeed;         // Turn left
        }
        else if (Input.GetKey(KeyCode.C))
        {
            twist.angular.z = -yawSpeed;        // Turn right
        }

        // Always publish
        ros.Publish(topic, twist);
    }
}