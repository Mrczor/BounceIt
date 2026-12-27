using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private GameUIManager _gameUIManager;
    private LevelManager _levelManager;


    public InputData inputData;
    public float moveSpeed = 7f;
    Vector3 m_clickedPos;
    Vector3 m_releasedPos;
    public Vector3 m_dir;

    public AudioSource bounceSound;

    public Rigidbody2D m_rigid2D;

    Camera m_cam;
    PlayerVFX m_playerVFX;

    bool loseOrNot = false;
    bool clicked;
    int clickCount;

    public int bounceCount = 0;

    public ParticleSystem BounceParticleSystem;
    public ParticleSystem DemoParticleSystem;

    private Animator animator;

    public Transform teleportTarget;
    

    void Start()
    {
        GetComponent();
        _gameUIManager = GameObject.FindWithTag("GameManager").GetComponent<GameUIManager>();
        _levelManager = GameObject.FindWithTag("GameManager").GetComponent<LevelManager>();

        _gameUIManager.UpdateLevelText(bounceCount, int.Parse(_gameUIManager.txtBouncePer.text));
        bounceSound = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    void GetComponent()
    {
        m_rigid2D = GetComponent<Rigidbody2D>();
        m_playerVFX = GetComponent<PlayerVFX>();
        m_cam = FindObjectOfType<Camera>();
    }

    void Update()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        if (clickCount == 1) { 
            if (inputData.isPressed == true && clicked == true)
            {
                m_clickedPos = m_cam.ScreenToWorldPoint(Input.mousePosition);
                m_clickedPos = new Vector3(m_clickedPos.x, m_clickedPos.y, 0f);

                m_playerVFX.ChangeDotActive(true);

                Debug.Log(m_clickedPos);
            }

            if(inputData.isHeld == true && clicked == true)
            {
                m_playerVFX.SetDotPos(transform.position,m_cam.ScreenToWorldPoint(Input.mousePosition));
            }

            if(inputData.isReleased == true && clicked == true)
            {
                m_releasedPos = m_cam.ScreenToWorldPoint(Input.mousePosition);
                m_releasedPos = new Vector3(m_releasedPos.x, m_releasedPos.y, 0f);


                m_playerVFX.ChangeDotActive(false);

                CalculatedDirection();
                MovePlayerInDirection();

                clicked = false;
            }
        }
    }
    void CalculatedDirection()
    {
        m_dir = (m_clickedPos - m_releasedPos).normalized;
    }
    void MovePlayerInDirection()
    {
        m_rigid2D.linearVelocity = m_dir * moveSpeed;
    }
    void OnMouseDown()
    {
        clickCount += 1;
        clicked = true;
    }
    public void CreateParticle()
    {
        Instantiate(BounceParticleSystem, transform.position, Quaternion.identity);
        BounceParticleSystem.Play();

    }
    public void CreateDemo()
    {
        Instantiate(DemoParticleSystem, transform.position, Quaternion.identity);
        DemoParticleSystem.Play();
        gameObject.SetActive(false);

    }
    public void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Win") && bounceCount >= int.Parse(_gameUIManager.txtBouncePer.text) && loseOrNot == false)
        {
            m_rigid2D.linearVelocity = Vector3.zero;
            _gameUIManager.LostLevel();
            loseOrNot = true;
            if (PlayerPrefs.GetInt("Sounds") == 1)
            {
                bounceSound.Play();
            }
            CreateParticle();
            animator.SetBool("Bounce", true);
        }
        else if (other.gameObject.CompareTag("Block") || (other.gameObject.CompareTag("Door")))
        {
            Vector2 _wallNormal = other.contacts[0].normal;
            m_dir = Vector2.Reflect(m_rigid2D.linearVelocity, _wallNormal).normalized;
            bounceCount++;
            _gameUIManager.UpdateLevelText(bounceCount, int.Parse(_gameUIManager.txtBouncePer.text));

            animator.SetBool("Bounce", true);

            if (PlayerPrefs.GetInt("Sounds") == 1)
            {
                bounceSound.Play();
            }
            CreateParticle();
            animator.SetBool("Bounce", true);

            m_rigid2D.linearVelocity = m_dir * moveSpeed;
        }
        else if (other.gameObject.CompareTag("Button"))
        {
            GameObject[] tagObjects = GameObject.FindGameObjectsWithTag("Door");
            foreach (GameObject obj in tagObjects)
            {
                obj.SetActive(false); // objeyi g�r�nmez yap
            }
            Vector2 _wallNormal = other.contacts[0].normal;
            m_dir = Vector2.Reflect(m_rigid2D.linearVelocity, _wallNormal).normalized;
            bounceCount++;
            _gameUIManager.UpdateLevelText(bounceCount, int.Parse(_gameUIManager.txtBouncePer.text));
            if (PlayerPrefs.GetInt("Sounds") == 1)
            {
                bounceSound.Play();
            }
            CreateParticle();
            animator.SetBool("Bounce", true);

            m_rigid2D.linearVelocity = m_dir * moveSpeed;
        }
        else if (other.gameObject.CompareTag("Win") && loseOrNot == false)
        {
            m_rigid2D.linearVelocity = Vector3.zero;
            _levelManager.currentLevel++;
            _levelManager.LoadNextLevel();
            animator.SetBool("Bounce", true);
        }
        else if (other.gameObject.CompareTag("Spike"))
        {
            m_rigid2D.linearVelocity = Vector3.zero;
            _gameUIManager.LostLevel();
            loseOrNot = true;
            if (PlayerPrefs.GetInt("Sounds") == 1)
            {
                bounceSound.Play();
            }
            CreateDemo();
            animator.SetBool("Bounce", true);
        }
        else if (other.gameObject.CompareTag("Teleport")) // �arp��an nesnenin etiketini kontrol edin.
        {
            Vector2 direction = teleportTarget.position - transform.position; // Hedef konumu ile topun mevcut konumu aras�ndaki y�nu hesaplay�n.
            m_rigid2D.linearVelocity = direction.normalized * m_rigid2D.linearVelocity.magnitude; // Topun mevcut h�z�n�, do�ru y�ne do�ru koruyarak ayarlay�n.
            transform.position = teleportTarget.position; // Topun konumunu teleport hedefine ta��y�n.
        }

    }
}
