using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public  class movePlayer: MonoBehaviour
{
    private float speed =10f;
    private float hSpeed=20f;
    public Rigidbody _rb;
    public Transform _playerTransform;
    public GameObject[] _objs;
    public string nextLevel="MainMenu";
    private GameObject _platform;
    private GameObject _camera;
    private GameObject _score;
    private GameObject _gameOver;
    private int playerScore=0;

    private int maxSpeed = 200;
    private int speedIncreaseStep = 1;
    private int step = 0;
    private int h = 1;
    private int zPosition = 0;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _playerTransform = GetComponent<Transform>();
        _platform = _objs[0];
        _camera = _objs[1];
        _gameOver = _objs[_objs.Length-1];
        _score = _objs[_objs.Length-2];
    }


    private void FixedUpdate()
    {

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        _playerTransform.Translate(new Vector3(0, 0, 1) * Time.fixedDeltaTime * speed);
        _playerTransform.Translate(new Vector3(h, 0, 0) * Time.fixedDeltaTime * hSpeed);
        //_playerTransform.position=new Vector3(_playerTransform.position.x,1,_playerTransform.position.z);

        Debug.Log("Speed: "+speed);
        _camera.GetComponent<Transform>().position = new Vector3(0, 5, _playerTransform.position.z - 10);
        playerScore++;
        _score.GetComponent<Text>().text=playerScore.ToString();
        
    

        if ((_playerTransform.position.z - zPosition) > -50)
        {
            zPosition += 100;
            Instantiate(_platform, new Vector3(0, 0, zPosition), Quaternion.Euler(0, 0, 0));
            if(speed>50){
                Instantiate(_objs[randomNumber(2,_objs.Length-2)], new Vector3(randomNumber(-10,10), 1, zPosition-40), Quaternion.Euler(0, 0, 0));
                Instantiate(_objs[randomNumber(2,_objs.Length-2)], new Vector3(randomNumber(-10,10), 1, zPosition), Quaternion.Euler(0, 0, 0));
                Instantiate(_objs[randomNumber(2,_objs.Length-2)], new Vector3(randomNumber(-10,10), 1, zPosition + 30), Quaternion.Euler(0, 0, 0));
            }else{
                Instantiate(_objs[randomNumber(2,_objs.Length-2)], new Vector3(randomNumber(-10,10),1,zPosition),Quaternion.Euler(0,0,0));
                Instantiate(_objs[randomNumber(2,_objs.Length-2)], new Vector3(randomNumber(-10,10),1,zPosition+50),Quaternion.Euler(0,0,0));
            }
            step++;
            if (step == speedIncreaseStep)
            {
                step = 0;
                speedIncreaseStep+=3;
                if(speed<20){
                    speed += 10;
                    makeBlockRain(5,20);
                }else if(speed<30){
                    speed +=7;
                    makeBlockRain(10,30);
                }else if(speed<maxSpeed-20){
                    speed +=5;
                    makeBlockRain(15,40);
                }else{
                    speed +=2;
                    makeBlockRain(15,40);
                }


                if (speed > maxSpeed-10) {
                    speed = maxSpeed;
                    speedIncreaseStep=-1;
                }

            }

        
        }

        if (_playerTransform.position.y < -10)
        {
            Debug.Log("Game is over!");
            _gameOver.GetComponent<Text>().text="Game is over!";
            Invoke("reloadLevel",2);
        }
    }

    private void OnCollisionEnter(Collision _colliderObject){
        if(_colliderObject.gameObject.tag=="obstacle"){
            float h=Input.GetAxis("Horizontal");
            _rb.AddForce(new Vector3(0,1,-h) * Time.deltaTime * speed);
            //Destroy(_rb.gameObject);
            Debug.Log("Game is over");
            _gameOver.GetComponent<Text>().text="Game is over!";
            Invoke("reloadLevel",2);
        }
    }

    private void OnTriggerEnter(Collider _triggerObject){
            Debug.Log("TriggerEnter");
            if(_triggerObject.gameObject.tag=="SlowBallWall"){
                slowDownBall();
            }
    }

    private void OnTriggerStay(Collider _triggerObject){
            Debug.Log("TriggerStay");
            if(_triggerObject.gameObject.tag=="SlowBallWall"){
                slowDownBall();
            }else if(_triggerObject.gameObject.tag=="GameWon"){
                _gameOver.GetComponent<Text>().text="Congratulations! You Won the Level";
                Invoke("loadNextLevel",2);
            }
    }

    private void makeBlockRain(int a, int b){
        int n=randomNumber(a,b);
        GameObject fallingSound=GameObject.FindGameObjectWithTag("fallingSound");
        if(fallingSound){
            fallingSound.GetComponent<AudioSource>().Play();
        }
        
        for(int i=0;i<n;i++){
            if(playerScore>15000){
                Instantiate(_objs[randomNumber(2,7)],new Vector3(randomNumber(-20,20),randomNumber(50,100),randomNumber(zPosition-100,zPosition+200)),Quaternion.Euler(randomNumber(-90,90),randomNumber(-90,90),randomNumber(-90,90)));            
            }else{
                Instantiate(_objs[randomNumber(2,_objs.Length-2)],new Vector3(randomNumber(-20,20),randomNumber(50,100),randomNumber(zPosition-100,zPosition+200)),Quaternion.Euler(randomNumber(-90,90),randomNumber(-90,90),randomNumber(-90,90)));
            }
        }       
    }

    private void slowDownBall(){
            speed=10f;
            speedIncreaseStep=1;
            step=0;
            Debug.Log("The ball speed was slowed down");
    }

    private int randomNumber(int a,int b)
    {
        return  UnityEngine.Random.Range(a, b);
    }

    void reloadLevel(){
        Debug.Log("Game is being reloaded!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void loadNextLevel(){
        SceneManager.LoadScene(nextLevel);
    }

}