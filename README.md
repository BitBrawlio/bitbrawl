# **Bitbrawl**

BitBrawl's source code is now publicly available!

## About Third Party Assets

Some graphic files may be missing, as licenses for these assets must be purchased from the asset store. The relevant asset packs are: Epic Toon FX, Feel, and AllIn1SpriteShader.


## Code style

  

We use the default Resharper code style on the project with minor changes.

  

You can see the basic style code by clicking on the header below.

  

```csharp

public  delegate  int  MyDelegate();

  

public  event  Action  MyEvent; // UpperCase

public  const  string  PUBLIC_CONST_STRING = "Hello World"; // All Upper

public  int  Field; // UpperCase

public  int  Property { get; set; } // UpperCase

public  static  int  StaticField; // UpperCase

  

private  int  _field; // lowerCase

  

private  const  string  PRIVATE_CONST_STRING = "Hello World"; // All Upper

  

[SerializeField]

private  int  _field1; // private field with 1 attribute.

[Range(0, 1f)]

[SerializeField]

private  int  _field2; // private field with 2+ attributes

//BTS style

public  void  Method(int  param1 , int  param2)

{

Debug.Log("logic");

}

  

//BTS style

public  bool  Function()

{

return  true;

}

//In any case, try to avoid such telescopic methods, functions, constructors.

public  void  Method2(int  param1, int  param2, int  param3, int  param4,

int  param5, int  param6, int  param7, int  param8, int  param9,

int  param10)

{

//some logic

}

```

## Stack Technology

 
**We use on the project:**

  

**Unity** - **Unity 2020 LTS**

  

**LIBRARIES:**

  

**1.** Networking - **Quantum**

  

https://doc.photonengine.com/en-us/quantum/current/getting-started/quantum-intro

  

**2.** DI Container - **Zenject**

  

https://github.com/modesttree/Zenject

  

**3.** ECS Unity- **Entitas**

  

https://github.com/sschmid/Entitas-CSharp

  

**4.** Reactive Extenstions - **UniRx**

  

https://github.com/neuecc/UniRx

  

**5.** Animations - **Spine**

  

http://ru.esotericsoftware.com/spine-in-depth

  

## Code tips

  

### Coroutines

  

We dont use **Coroutines** in the project, use **Unitask** for asynchronous tasks.

  

**AVOID**:

  

```csharp

private  IEnumerator  TestCoroutine()

{

Debug.Log("start coroutine");

yield  return  new  WaitForSeconds(1f);

Debug.Log("some logic after delay");

}

```

  

**PREFER**:

  

```csharp

private  async  UnitaskVoid  TestUniTask(CancellationToken  token)

{

Debug.Log("start unitask");

await  UniTask.Delay(TimeSpan.FromSeconds(1f), cancellationToken: token);

Debug.Log("some logic after delay");

}

```

  

### Monobehaviour Lifecycle

  

Beware of using default **Monobehavior** methods such as **Awake**, **Start**, **Update**, **Fixed Update**, **Late Update**, **OnDestroy**. We usually use the implementation from **Zenject**.

  

**AVOID**:

  

```csharp

public  class  TestClass : Monobehaviour

{

private  void  Awake()

{

}

private  void  Start()

{

}

private  void  Update()

{

}

private  void  FixedUpdate()

{

}

private  void  LateUpdate()

{

}

private  void  OnDestroy()

{

}

}

```

  

**PREFER**:

  

```csharp

public  class  TestClass : Monobehaviour, IInitializable, IDisposable, ITickable, IFixedTickable, ILateTickable

{

  

//Inject constructor for Monobehaviours

[Inject]

private  void  Construct(int  param1, bool  param2)

{

//inject logic

}

  

public  void  Initialize()

{

//init logic

}

public  void  Dispose()

{

//destroy logic

}

public  void  Tick()

{

//logic

}

public  void  FixedTick()

{

//logic

}

public  void  LateTick()

{

//logic

}

}

```

