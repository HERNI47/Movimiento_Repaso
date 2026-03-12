using UnityEngine;

public class Vector3D
{
    public float X { get; private set; }

    public float Y { get; private set; }

    public float Z { get; private set; }


    public Vector3D()
    {
        X = 0f;
        Y = 0f;
        Z = 0f;

    }

    public Vector3D(float x, float y, float z)
    {
        X =  x;
        Y = y;
        Z = z;
    }

    public float CalcularMagnitud()
    {
        return Mathf.Sqrt(X * X + Y * Y + Z * Z);
    }

    public Vector3D Sumar(Vector3D otro)
    {
        return new Vector3D(
          X + otro.X,
          Y + otro.Y,
          Z + otro.Z
        );
    }

    public Vector3D Restar(Vector3D otro)
    {


        return new Vector3D(
           X - otro.X,
           Y - otro.Y,
           Z - otro.Z
        );
    }
    public void Escalar(float valor)
    {
       X *= valor;
       Y *= valor;
       Z *= valor;
    }

    public float ProductoEscalar(Vector3D otro)
    {
        return (X * otro.X) + (Y * otro.Y) + (Z * otro.Z);
    }
    public Vector3D ProductoVectorial(Vector3D otro)
    {
        float nx = (Y * otro.Z) - (Z * otro.Y);
        float ny = (Z * otro.X) - (X * otro.Z);
        float nz = (X * otro.Y) - (Y * otro.X);

       return new Vector3D(nx, ny, nz);
    }

    public override string ToString()
    {
        return $"({X}, {Y}, {Z})";
    }
}