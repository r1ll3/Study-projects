using UnityEngine; // connecting tools

public class PlayerMonevement : MonoBehaviour // create a machine control class
{
    public float acceleration = 8f; // ускорение
    public float maxSpeed = 14f; //максималка
    public float reverseSpeed = 5f; //ограниченная скорость назад

    public float rotationSpeed = 180f; // rotation speed class

    public float grip = 5f; // насколько машина сопрот. бок. скольжению
    public float driftGrip = 1.5f; // ^- его сопротивление

    private Rigidbody2D rb; // рб - там, где хранится ссылка на физ тело машины

    private float moveinput;
    private float turninput;
    private bool isDrifting;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // ищет компонент указ. типа где и скрипт.
    }

    void Update() // update every frame
    {
        turninput = Input.GetAxisRaw("Horizontal"); // верт управл
        moveinput = Input.GetAxisRaw("Vertical"); //гориз управл

        isDrifting = Input.GetKey(KeyCode.Space);
    }

    void FixedUpdate()
    {
        // направление движение машинки по векторам и осям х и у
        Vector2 forward = transform.up; //у, трансформ - хранит положение, повороти масштаб объекта
        Vector2 right = transform.right; //х

        float forwardSpeed = Vector2.Dot(rb.linearVelocity, forward); // вектор2.дот - * двух векторо
        float sideSpeed = Vector2.Dot(rb.linearVelocity, right); // велоисити - скорость т.е. буквально "прямолин. скорость"

        rb.AddForce(forward * moveinput * acceleration);

        float limit = moveinput < 0 ? reverseSpeed : maxSpeed; // если .. < 0 то выбери или ... или ...

        if (Mathf.Abs(forwardSpeed) > limit) // матф - мат. функции (абс - модуль)
        {
            Vector2 forwardVelocity = forward * forwardSpeed;
            Vector2 sideVelocity = right * sideSpeed;

            forwardVelocity = forward * Mathf.Sign(forwardSpeed) * limit;

            rb.linearVelocity = forwardVelocity + sideVelocity; //присваиваем новую скорость
        }

        float currentGrip = isDrifting ? driftGrip : grip; // дрифтует - дрифтгрип, нет - грип.

        rb.linearVelocity -= right * sideSpeed * currentGrip * Time.fixedDeltaTime; // уменьшение бок. составл. скорости

        float speedFactor = Mathf.Clamp01( //коэф поворота
            Mathf.Abs(forwardSpeed) / 2f
            );

        float direction = forwardSpeed >= 0 ? 1f : -1f; //направление движухи

        float rotation = -turninput * rotationSpeed * speedFactor * direction * Time.fixedDeltaTime; //насколько повернуть машину

        rb.MoveRotation(rb.rotation + rotation); // сам поворот

    }
}
