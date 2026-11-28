Situation	            X velocity	Y velocity
Standing still	            0	        0
Moving right	            1	        0
Moving left	                -1	        0
Jumping	                    0	        5
Jumping + moving right	    1	        5
Falling + moving right	    1	        -5

 public Rigidbody2D rb; //A Unity component that handles 2D physics.Move using physics.Experience gravity.
    //Collide with other objects.Have mass and velocity.
    // Update is called once per frame
    private void Awake()
    {
        Debug.Log("Awake is called");
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("Start is called");
    }
    void Update() //Update() is a Unity lifecycle method.Unity automatically calls this method once every frame.
    {
        rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal"), rb.linearVelocityY); //This reads horizontal        keyboard input.
        //By default, Unity's Horizontal input axis responds to: A or Left Arrow → -1, No input → 0, D or Right Arrow → +1 . Vector2 represents a two-dimensional vector.
        //This reads the Rigidbody2D's current vertical velocity.
        Debug.Log("Update is called");
        
    }
      private void FixedUpdate() //called evry few in time interval
    {
      }
       //private void Awake()
    //{
      //  rb = GetComponent<Rigidbody2D>(); //initialize the player as rigidBody2D 
    //}
https://itch.io
    center	      Centre of the bounding box
    min	          Minimum coordinates (left, bottom, back)
    max	          Maximum coordinates (right, top, front)
    size	        Width, height and depth